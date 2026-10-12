using CSPS.Chat.Data;
using Newtonsoft.Json;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CSPS.Chat.ChatServer;

namespace CSPS.Chat.Response;

public class UserChatNotifyPacket : AbstractResponsePacket
{
    public override int Length { get; set; } = -1;
    public override PACKET_ID Type { get; } = PACKET_ID.USER_CHAT_NOTIFY;

    private ChatMessage message;
    private string nickname;
    private long sender;

    public override string ToString(PlayerContext ctx) => $"ChatNotify(User: {ctx.nickname}, Length: {Length})";

    public override byte[] WriteData(PlayerContext ctx)
    {
        var notify = new ChatNotify()
        {
            ChatType = message.ChatType,
            AcquireType = CHAT_ACQUIRE_TYPE.None,
            LangCode = ctx.language,
            Nickname = nickname,
            Message = message.Message,
            UserID = sender
        };
        var messageBytes = Encoding.UTF8.GetBytes(Convert.ToBase64String(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(notify, ChainStrike.serializer))));
        this.Length = 6 + messageBytes.Length;

        var result = base.WriteData(ctx);

        BinaryPrimitives.WriteInt16BigEndian(result.AsSpan()[4..], (short)messageBytes.Length);
        Array.Copy(messageBytes, 0, result, 6, messageBytes.Length);

        return result;
    }

    public UserChatNotifyPacket(ChatMessage message, long sender, string nickname)
    {
        this.message = message;
        this.nickname = nickname;
        this.sender = sender;
    }
}