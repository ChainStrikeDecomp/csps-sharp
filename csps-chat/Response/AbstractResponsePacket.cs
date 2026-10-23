using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using static CSPS.Chat.ChatServer;

namespace CSPS.Chat.Response;

public class AbstractResponsePacket
{
    public virtual int Length { get; set; }
    public virtual PACKET_ID Type { get; }

    public virtual string ToString(PlayerContext ctx) => this.GetType().Name;

    public virtual byte[] WriteData(PlayerContext ctx) 
    {
        var result = new byte[this.Length];

        BinaryPrimitives.WriteInt16BigEndian(result.AsSpan(), (short)this.Length);
        BinaryPrimitives.WriteInt16BigEndian(result.AsSpan()[2..], (short)this.Type);

        return result;
    }
}
