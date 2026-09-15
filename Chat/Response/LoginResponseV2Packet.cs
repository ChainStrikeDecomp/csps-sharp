using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using static CSPS.Chat.ChatServer;

namespace CSPS.Chat.Response;

public class LoginResponseV2Packet : AbstractResponsePacket
{
    public override int Length { get; } = 24;
    public override PACKET_ID Type { get; } = PACKET_ID.LOGIN_V2_RES;

    public override string ToString(PlayerContext ctx) => $"Login(User: {ctx.nickname})";

    public override byte[] WriteData(PlayerContext ctx)
    {
        var result = base.WriteData(ctx);

        BinaryPrimitives.WriteInt32BigEndian(result.AsSpan()[4..], 0);
        BinaryPrimitives.WriteInt32BigEndian(result.AsSpan()[8..], ctx.playerID);
        BinaryPrimitives.WriteInt32BigEndian(result.AsSpan()[12..], ctx.channel);
        BinaryPrimitives.WriteInt32BigEndian(result.AsSpan()[16..], 6);
        BinaryPrimitives.WriteInt32BigEndian(result.AsSpan()[20..], 0);

        return result;
    }
}
