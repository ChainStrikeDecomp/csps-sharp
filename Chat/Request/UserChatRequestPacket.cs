using CSPS.Chat.Data;
using CSPS.Data.DBO;
using CSPS.Manager;
using Newtonsoft.Json;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CSPS.Chat.ChatServer;

namespace CSPS.Chat.Request;

public class UserChatRequestPacket : AbstractRequestPacket
{
    public ChatMessage message;

    public UserChatRequestPacket(byte[] data) : base(data)
    {
        var messageLength = BinaryPrimitives.ReadInt16BigEndian(data[16..18]);
        var messageData = Encoding.UTF8.GetString(Convert.FromBase64String(Encoding.UTF8.GetString(data[18..(18 + messageLength)])));
        this.message = JsonConvert.DeserializeObject<ChatMessage>(messageData, ChainStrike.serializer) ?? new();
    }

    public override int Length { get; } = -1;
    public override PACKET_ID Type { get; } = PACKET_ID.USER_CHAT_REQ;
}
