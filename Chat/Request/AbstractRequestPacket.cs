using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CSPS.Chat.ChatServer;

namespace CSPS.Chat.Request;

public class AbstractRequestPacket
{
    public virtual int Length { get; }
    public virtual PACKET_ID Type { get; }

    public AbstractRequestPacket(byte[] data) { }
}
