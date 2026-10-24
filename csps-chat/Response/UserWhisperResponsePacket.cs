using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CSPS.Chat.ChatServer;

namespace CSPS.Chat.Response;

public class UserWhisperResponsePacket : AbstractResponsePacket
{
    public override int Length { get; set; } = 8;
    public override PACKET_ID Type { get; } = PACKET_ID.USER_WHISPER_RES;

    public override string ToString(PlayerContext ctx) => $"WhisperResponse(User: {ctx.nickname})";

    public override byte[] WriteData(PlayerContext ctx)
    {
        var result = base.WriteData(ctx);

        BinaryPrimitives.WriteInt32BigEndian(result.AsSpan()[4..], 1);

        return result;
    }
}
