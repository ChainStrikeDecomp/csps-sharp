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

public class UserWhisperNotifyPacket : AbstractResponsePacket
{
    public override int Length { get; set; } = -1;
    public override PACKET_ID Type { get; } = PACKET_ID.USER_WHISPER_NOTIFY;

    private ChatNotify notify;
    private long timestamp;

    public override string ToString(PlayerContext ctx) => $"WhisperNotify(User: {ctx.nickname}, Length: {Length})";

    public override byte[] WriteData(PlayerContext ctx)
    {
        notify.LangCode = ctx.language;

        var messageBytes = Encoding.UTF8.GetBytes(Convert.ToBase64String(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(notify, ChainStrikeConfigManager.Serializer))));
        this.Length = 30 + messageBytes.Length;

        var result = base.WriteData(ctx);

        BinaryPrimitives.WriteInt64BigEndian(result.AsSpan()[4..], notify.UserID);
        BinaryPrimitives.WriteInt64BigEndian(result.AsSpan()[12..], notify.WhisperID ?? 0);
        BinaryPrimitives.WriteInt64BigEndian(result.AsSpan()[20..], this.timestamp);
        BinaryPrimitives.WriteInt16BigEndian(result.AsSpan()[28..], (short)messageBytes.Length);
        Array.Copy(messageBytes, 0, result, 30, messageBytes.Length);

        return result;
    }

    public UserWhisperNotifyPacket(ChatMessage message, long sender, string nickname, long timestamp)
    {
        this.notify = new ChatNotify()
        {
            ChatType = CHAT_TYPE.WHISPHER,
            AcquireType = CHAT_ACQUIRE_TYPE.None,
            LangCode = 6,
            Nickname = nickname,
            Message = message.Message,
            UserID = sender,
            WhisperID = sender
        };
        this.timestamp = timestamp;
    }

    public void SetTarget(long target)
    {
        this.notify.WhisperID = target;
    }
}