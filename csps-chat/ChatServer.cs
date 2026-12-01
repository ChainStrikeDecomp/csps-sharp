using CSPS.Chat.Data;
using CSPS.Chat.Handler;
using CSPS.Chat.Request;
using CSPS.Chat.Response;
using Newtonsoft.Json;
using System.Buffers.Binary;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Numerics;

namespace CSPS.Chat;

public class ChatServer
{
    public static ConcurrentDictionary<int, List<PlayerContext>> channelList = new();
    public static ConcurrentDictionary<long, PlayerContext> userList = new();

    public static async Task RunChatServer()
    {
        var port = 5554;
        var localAddr = IPAddress.Any;
        var server = new TcpListener(localAddr, port);

        server.Start();
        Console.WriteLine($"Chat server started on port {port}.");

        channelList.TryAdd(0, new());
        channelList.TryAdd(1, new());

        _ = Task.Run(BackgroundUserList);

        while (true)
        {
            // Accept incoming client connections asynchronously
            var client = await server.AcceptTcpClientAsync();
            Console.WriteLine($"ChatServer :: Client connected :: {client.Client.RemoteEndPoint}");

            // Handle each client in a separate task to avoid blocking the main loop
            _ = Task.Run(() => HandleClientAsync(client));
            Console.WriteLine($"ChatServer :: Triggered client handler :: {client.Client.RemoteEndPoint}");
        }
    }

    private static async Task HandleClientAsync(TcpClient client)
    {
        var sizeBuffer = new byte[2];
        var messageBuffer = new byte[4096];

        // player starts in channel 0 (= no channel)
        var ctx = new PlayerContext() { client = client };

        lock (channelList[0])
        {
            channelList[0].Add(ctx);
        }

        Console.WriteLine($"ChatServer :: Added client context to channel list :: {client.Client.RemoteEndPoint}");

        using (client)
        await using (NetworkStream stream = client.GetStream())
        {
            // Read data stream from the client
            using var cts = new CancellationTokenSource();
            var timeout = TimeSpan.FromSeconds(60);
            cts.CancelAfter(timeout);

            try
            {
                while (true)
                {
                    // block while reading chat packet size
                    await ReadUntil(stream, sizeBuffer, sizeBuffer.Length, cts.Token);
                    var messageSize = BinaryPrimitives.ReadInt16BigEndian(sizeBuffer);
                    Console.WriteLine($"ChatServer :: New message size = {messageSize}");

                    // read message
                    await ReadUntil(stream, messageBuffer, messageSize - 2, cts.Token);
                    var packetType = (PACKET_ID) BinaryPrimitives.ReadInt16BigEndian(messageBuffer);

                    var response = await ProcessInboundPacket(packetType, messageBuffer.Skip(2).ToArray(), ctx);
                    Console.WriteLine($"ChatServer :: Prepare response packet with type {response.Type} :: {response.ToString(ctx)}");

                    // Echo a response back to the client
                    await stream.WriteAsync(response.WriteData(ctx), 0, response.Length);
                    cts.CancelAfter(timeout);
                }
            }
            catch (OperationCanceledException)
            {
                // pass
                Console.WriteLine($"ChatServer :: Client cancelled :: {client.Client.RemoteEndPoint}.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ChatServer :: Client error ({ex}) :: {client.Client.RemoteEndPoint}");
            }
            finally
            {
                Console.WriteLine($"ChatServer :: Client disconnect :: {client.Client.RemoteEndPoint}");
                if (ctx.authenticated)
                {
                    lock (channelList[ctx.channel])
                    {
                        channelList[ctx.channel].Remove(ctx);
                    }
                    userList.Remove(ctx.playerID, out _);
                }
            }
        }
    }

    private static async Task BackgroundUserList()
    {
        while (true)
        {
            var usersDetail = new List<string>();
            foreach (var player in userList)
            {
                usersDetail.Add($"UserID={player.Key} Channel={player.Value.channel} {player.Value.nickname}");
            }
            Console.WriteLine(string.Join(", ", usersDetail));

            await Task.Delay(60000);
        }
    }

    private static async Task<AbstractResponsePacket> ProcessInboundPacket(PACKET_ID type, byte[] data, PlayerContext ctx)
    {
        Console.WriteLine($"ChatServer :: Received packet with type {type}, len {data.Length}, user {ctx.playerID}");

        if (type != PACKET_ID.LOGIN_V2_REQ && !ctx.authenticated)
        {
            Console.WriteLine($"ChatServer :: Attempt to run authenticated packet without authenticated context!");
            return CreateErrorPacket(CHAT_ID_ERROR.ERROR_INVALID_USER, ctx);
        }

        switch (type)
        {
            case PACKET_ID.LOGIN_V2_REQ:
                {
                    var packet = new LoginRequestV2Packet(data);
                    if (packet.token != null)
                    {
                        ctx.nickname = packet.token.Nickname;
                        ctx.playerID = packet.token.User_Id;
                        ctx.authenticated = true;
                        ctx.channel = 1;

                        // initialize in channel 1.
                        lock (channelList[0])
                        {
                            channelList[0].Remove(ctx);
                        }

                        lock (channelList[1])
                        {
                            channelList[1].Add(ctx);
                        }

                        userList[ctx.playerID] = ctx;

                        return new LoginResponseV2Packet();
                    }
                    return CreateErrorPacket(CHAT_ID_ERROR.ERROR_INVALID_USER, ctx);
                }
            case PACKET_ID.USER_INFO_LIST_REQ:
                {
                    var packet = new UserInfoListRequestPacket(data);
                    var users = new List<ChatUserInfo>();
                    foreach(var user in packet.userIdList)
                    {
                        if (userList.TryGetValue(user, out var info))
                        {
                            users.Add(new() { UserId = user, ChannelId = info.channel });
                        }
                        else
                        {
                            users.Add(new() { UserId = user, ChannelId = 0 });
                        }
                    }
                    return new UserInfoListResponsePacket(users);
                }
            case PACKET_ID.PING_REQ:
                {
                    // refresh list entry in case it was dropped during disconnect
                    userList[ctx.playerID] = ctx;
                    return new PingPacket();
                }
            case PACKET_ID.GROUP_CHANGE_REQ:
                {
                    var packet = new ChannelChangeRequestPacket(data);

                    channelList.TryAdd(packet.channel, new());

                    lock (channelList[ctx.channel])
                    {
                        channelList[ctx.channel].Remove(ctx);
                    }

                    ctx.channel = packet.channel;

                    lock (channelList[ctx.channel])
                    {
                        channelList[ctx.channel].Add(ctx);
                    }

                    return new ChannelChangeResponsePacket();
                }
            case PACKET_ID.GUILD_NUM_CHANGE_REQ:
                {
                    var packet = new GuildChannelChangeRequestPacket(data);

                    // TODO: handle guild channels.

                    return new GuildChannelChangeResponsePacket();
                }
            case PACKET_ID.USER_CHAT_REQ:
                {
                    var packet = new UserChatRequestPacket(data);

                    if (!string.IsNullOrEmpty(packet.message.Message))
                    {
                        var nickname = string.IsNullOrEmpty(ctx.nickname) ? packet.message.Nickname : ctx.nickname;

                        if (packet.message.ChatType == CHAT_TYPE.NORMAL)
                        {
                            var notify = new UserChatNotifyPacket(packet.message, ctx.playerID, nickname);

                            List<PlayerContext> notifyPlayers = new();
                            lock (channelList[ctx.channel])
                            {
                                foreach (var player in channelList[ctx.channel])
                                {
                                    notifyPlayers.Add(player);
                                }
                            }

                            foreach (var player in channelList[ctx.channel])
                            {
                                // no 'using' here so the stream does not get disposed.
                                NetworkStream stream = player.client.GetStream();
                                await stream.WriteAsync(notify.WriteData(ctx), 0, notify.Length);
                            }
                        }
                    }

                    return new UserChatResponsePacket();
                }
            case PACKET_ID.USER_WHISPER_REQ:
                {
                    var packet = new UserWhisperRequestPacket(data);

                    if (!string.IsNullOrEmpty(packet.message.Message))
                    {
                        var nickname = string.IsNullOrEmpty(ctx.nickname) ? packet.message.Nickname : ctx.nickname;

                        if (packet.message.ChatType == CHAT_TYPE.WHISPHER)
                        {
                            // write to the DB.
                            var timestamp = await WhisperRequestHandler.WriteWhisper(ctx.playerID, packet.message.WhisperID, packet.message);

                            var notify = new UserWhisperNotifyPacket(packet.message, ctx.playerID, nickname, timestamp);

                            // the notify targets the specific user ID which is named in the packet.
                            if (userList.TryGetValue(packet.message.WhisperID, out var target))
                            {
                                NetworkStream stream = target.client.GetStream();
                                await stream.WriteAsync(notify.WriteData(ctx), 0, notify.Length);
                            }

                            // the whisperID for the notify to the sender needs to point at the receiver.
                            notify.SetTarget(packet.message.WhisperID);
                            NetworkStream clientStream = ctx.client.GetStream();
                            await clientStream.WriteAsync(notify.WriteData(ctx), 0, notify.Length);
                        }
                    }

                    return new UserWhisperResponsePacket();
                }
            default:
                return CreateErrorPacket(CHAT_ID_ERROR.ERROR_INVALID_SERVER_ID, ctx);
        }
    }

    private static AbstractResponsePacket CreateErrorPacket(CHAT_ID_ERROR eRROR_INVALID_SERVER_ID, PlayerContext ctx)
    {
        throw new NotImplementedException();
    }

    private static async Task ReadUntil(NetworkStream stream, byte[] buffer, int count, CancellationToken token)
    {
        var read = 0;
        while (read < count)
        {
            read += await stream.ReadAsync(buffer, read, count - read, token);
        }
        if (read > count)
        {
            Console.WriteLine("ChatServer :: Read too large!!");
        }
    }

    public static async Task AcquireMessage(ChatNotify message)
    {
        if (userList.TryGetValue(message.UserID, out var ctx))
        {
            Console.WriteLine($"ChatServer :: Acquire :: {JsonConvert.SerializeObject(message, ChainStrikeConfigManager.Serializer)}");
            message.Nickname = ctx.nickname;
            var notify = new UserChatNotifyPacket(message);

            List<PlayerContext> notifyPlayers = new();
            lock (channelList[ctx.channel])
            {
                foreach (var player in channelList[ctx.channel])
                {
                    notifyPlayers.Add(player);
                }
            }

            foreach (var player in notifyPlayers)
            {
                // no 'using' here so the stream does not get disposed.
                NetworkStream stream = player.client.GetStream();
                await stream.WriteAsync(notify.WriteData(ctx), 0, notify.Length);
            }
        }
        else if (message.UserID == 0)
        {
            // broadcast on all channels
            Console.WriteLine($"ChatServer :: Acquire :: {JsonConvert.SerializeObject(message, ChainStrikeConfigManager.Serializer)}");
            var notify = new UserChatNotifyPacket(message);

            List<PlayerContext> notifyPlayers = [.. userList.Values];
            foreach (var player in notifyPlayers)
            {
                // no 'using' here so the stream does not get disposed.
                NetworkStream stream = player.client.GetStream();
                await stream.WriteAsync(notify.WriteData(new() { language = 6 }), 0, notify.Length);
            }
        }
    }

    public class PlayerContext
    {
        public long playerID;
        public string nickname;
        public int channel;
        public TcpClient client;
        public int language = 6;
        public int guildID = 0;
        public bool authenticated = false;
    }
}
