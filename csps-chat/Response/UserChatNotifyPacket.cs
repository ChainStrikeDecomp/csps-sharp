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

    private ChatNotify notify;

    public override string ToString(PlayerContext ctx) => $"ChatNotify(User: {ctx.nickname}, Length: {Length})";

    public override byte[] WriteData(PlayerContext ctx)
    {
        notify.LangCode = ctx.language;

        var messageBytes = Encoding.UTF8.GetBytes(Convert.ToBase64String(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(notify, ChainStrikeConfigManager.Serializer))));
        this.Length = 6 + messageBytes.Length;

        var result = base.WriteData(ctx);

        BinaryPrimitives.WriteInt16BigEndian(result.AsSpan()[4..], (short)messageBytes.Length);
        Array.Copy(messageBytes, 0, result, 6, messageBytes.Length);

        return result;
    }

    public UserChatNotifyPacket(ChatMessage message, long sender, string nickname)
    {
        this.notify = new ChatNotify()
        {
            ChatType = message.ChatType,
            AcquireType = CHAT_ACQUIRE_TYPE.None,
            LangCode = 6,
            Nickname = nickname,
            Message = message.Message,
            UserID = sender
        };
    }

    public UserChatNotifyPacket(ChatNotify notify)
    {
        this.notify = notify;
    }
}