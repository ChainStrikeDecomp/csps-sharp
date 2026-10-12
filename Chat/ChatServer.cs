using CSPS.Chat.Data;
using CSPS.Chat.Request;
using CSPS.Chat.Response;
using CSPS.Manager;
using GenHTTP.Api.Protocol;
using GenHTTP.Engine.Shared.Types;
using System;
using System.Buffers.Binary;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace CSPS.Chat;

public class ChatServer
{
    public static ConcurrentDictionary<int, List<PlayerContext>> channelList = new();
    public static ConcurrentDictionary<long, PlayerContext> userList = new();

    public static async Task RunChatServer()
    {
        var port = 5555;
        var localAddr = IPAddress.Any;
        var server = new TcpListener(localAddr, port);

        server.Start();
        Console.WriteLine($"Chat server started on port {port}.");

        channelList.TryAdd(0, new());
        channelList.TryAdd(1, new());

        while (true)
        {
            // Accept incoming client connections asynchronously
            var client = await server.AcceptTcpClientAsync();
            Console.WriteLine("ChatServer :: Client connected!");

            // Handle each client in a separate task to avoid blocking the main loop
            _ = HandleClientAsync(client);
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
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ChatServer :: Client Error ({ex})");
            }
            finally
            {
                Console.WriteLine("ChatServer :: Client disconnect.");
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

                        userList.TryAdd(ctx.playerID, ctx);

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
            read += await stream.ReadAsync(buffer, 0, count, token);
        }
        if (read > count)
        {
            Console.WriteLine("ChatServer :: Read too large!!");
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

    public enum COMMON_CHAT_REQ_PACKET
    {
        NONE = 0,
        REQ_WHISPER_TIMESTAMP = 1,
        REQ_WHISPER_HISTORY = 2,
        REQ_GUILD_HISTORY = 3
    }

    public enum PACKET_ID
    {
        ERROR = 200,
        LOGIN_REQ = 1001,
        LOGIN_RES = 1002,
        PING_REQ = 1003,
        PING_RES = 1004,
        GROUP_CHANGE_REQ = 1005,
        GROUP_CHANGE_RES = 1006,
        USER_CHAT_REQ = 1007,
        USER_CHAT_RES = 1008,
        USER_CHAT_NOTIFY = 1010,
        SERVER_CHAT_NOTIFY = 1012,
        USER_CHAT_USER_LIST_REQ = 1015,
        USER_CHAT_USER_LIST_RES = 1016,
        LOGIN_V2_REQ = 1017,
        LOGIN_V2_RES = 1018,
        LANG_CODE_CHANGE_REQ = 1019,
        LANG_CODE_CHANGE_RES = 1020,
        GUILD_NUM_CHANGE_REQ = 1021,
        GUILD_NUM_CHANGE_RES = 1022,
        USER_GUILD_CHAT_REQ = 1023,
        USER_GUILD_CHAT_RES = 1024,
        USER_GUILD_CHAT_NOTIFY = 1026,
        USER_INFO_LIST_REQ = 1027,
        USER_INFO_LIST_RES = 1028,
        USER_DATA_USER_LIST_REQ = 1029,
        USER_DATA_USER_LIST_RES = 1030,
        USER_DATA_NOTIFY = 1032,
        USER_WHISPER_REQ = 1033,
        USER_WHISPER_RES = 1034,
        USER_WHISPER_NOTIFY = 1036,
        USER_GUILD_CHAT_V2_REQ = 1039
    }

    public enum CHAT_ID_ERROR
    {
        ERROR_SAME_USER_CONNECT = 201,
        ERROR_INVALID_USER = 202,
        ERROR_INVALID_SERVER_ID = 203,
        ERROR_MAX_USER = 204,
        ERROR_MANY_CHAT_MSG = 205
    }

    public enum CHAT_TYPE
    {
        NORMAL = 1,
        MINE = 2,
        WHISPHER = 10,
        GUILD = 50,
        GUILD_ALARM_NOTICE = 51,
        GUILD_ALARM_JOIN = 52,
        GUILD_ALARM_WITHDRAW = 53,
        GUILD_ALARM_MASTER = 54,
        GUILD_ALARM_SUBMASTER = 55,
        NOTICE_NORMAL = 100,
        NOTICE_GUILD = 101,
        NOTICE_WHISPER = 102,
        ALARM = 130,
        ACQUIRE = 160,
        ACQUIRE_GUILD = 161,
        DEBUG_LOG_DAMAGE = 500,
        DEBUG_LOG_AI = 501,
        DEBUG_LOG_SPELL = 502,
        GUILD_BATTLE_DAY_START = 706,
        GUILD_BATTLE_DAT_WIN = 707,
        GUILD_BATTLE_DAY_LOSE = 708,
        GUILD_BATTLE_GUARDSTONE_START = 709,
        GUILD_BATTLE_GUARDSTONE_WIN = 710,
        GUILD_BATTLE_GUARDSTONE_LOSE = 711,
        GUILD_BATTLE_GUARDIAN_START = 712,
        GUILD_BATTLE_GUARDIAN_END = 713,
        DEBUG = 999
    }

    public enum CHAT_ACQUIRE_TYPE
    {
        None = 0,
        CharSummon = 100,
        CharEvolution = 101,
        CharAwaken = 102,
        CharTranscend = 103,
        CharTranscendTwo = 104,
        CharCombination = 105,
        CharDimensionShift = 106,
        charUltimateTranscendence = 107,
        EquipMaking = 300,
        RelicMaking = 301,
        EquipEnchant = 302,
        EquipAwaken = 303,
        RelicTranscend = 304,
        FindCronus = 500,
        NoticeChat = 600,
        NoticeChatFix = 601,
        NoticeDisplay = 602,
        GuildBatleSeasonResultNotice = 714,
        GuildAlarmWithdrawReserve = 715,
        PVP_Number_One = 800,
        WorldBoss_Start = 900,
        WorldBoss_Each_No1 = 901,
        WorldBoss_Total_No1 = 902,
        WorldBoss_Attack_Start = 911,
        WorldBoss_Attack_Reward_Kill = 912,
        WorldBoss_Attack_Reward_Join = 913,
        WorldBoss_Attack_LastAttack = 914,
        WorldBoss_Attack_Fail = 915
    }
}
