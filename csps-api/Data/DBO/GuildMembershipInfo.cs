using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.DBO
{
    public class GuildMembershipInfo
    {
        public long UserId { get; set; }
        public int GuildUid { get; set; }
        public int GuildAttendance { get; set; }
        public int BlueSword { get; set; }
        public int RedSword { get; set; }
    }
}
