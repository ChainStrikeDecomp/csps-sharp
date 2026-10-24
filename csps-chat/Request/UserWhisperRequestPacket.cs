using CSPS.Chat.Data;
using Newtonsoft.Json;
using System.Buffers.Binary;
using System.Text;
using static CSPS.Chat.ChatServer;

namespace CSPS.Chat.Request;

public class UserWhisperRequestPacket : AbstractRequestPacket
{
    public ChatMessage message;

    public UserWhisperRequestPacket(byte[] data) : base(data)
    {
        var targetUser = BinaryPrimitives.ReadInt64BigEndian(data[16..24]);
        var messageLength = BinaryPrimitives.ReadInt16BigEndian(data[24..26]);
        var messageData = Encoding.UTF8.GetString(Convert.FromBase64String(Encoding.UTF8.GetString(data[26..(26 + messageLength)])));
        this.message = JsonConvert.DeserializeObject<ChatMessage>(messageData, ChainStrikeConfigManager.Serializer) ?? new();
        this.message.WhisperID = targetUser;
    }

    public override int Length { get; } = -1;
    public override PACKET_ID Type { get; } = PACKET_ID.USER_WHISPER_REQ;
}
