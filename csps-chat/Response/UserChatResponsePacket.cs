using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CSPS.Chat.ChatServer;

namespace CSPS.Chat.Response;

public class UserChatResponsePacket : AbstractResponsePacket
{
    public override int Length { get; set; } = 8;
    public override PACKET_ID Type { get; } = PACKET_ID.USER_CHAT_RES;

    public override string ToString(PlayerContext ctx) => $"ChatResponse(User: {ctx.nickname})";

    public override byte[] WriteData(PlayerContext ctx)
    {
        var result = base.WriteData(ctx);

        BinaryPrimitives.WriteInt32BigEndian(result.AsSpan()[4..], 1);

        return result;
    }
}
