using CSPS.Data;
using CSPS.Manager;
using System.Buffers.Binary;
using System.Text;
using static CSPS.Chat.ChatServer;

namespace CSPS.Chat.Request;

public class LoginRequestV2Packet : AbstractRequestPacket
{
    public ChatToken token;

    public LoginRequestV2Packet(byte[] data) : base(data)
    {
        var userTokenLen = BinaryPrimitives.ReadInt16BigEndian(data[16..18]);
        var userTokenData = Encoding.UTF8.GetString(data[18..(18 + userTokenLen)]);
        this.token = AuthManager.DecodeChatToken(userTokenData);
    }

    public override int Length { get; } = -1;
    public override PACKET_ID Type { get; } = PACKET_ID.LOGIN_V2_REQ;
}
