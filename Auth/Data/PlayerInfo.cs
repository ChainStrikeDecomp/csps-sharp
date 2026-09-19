using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Auth.Data;

public class PlayerInfo
{
    public string PlayerToken { get; set; }
    public string DID { get; set; }
    public int ProviderType { get; set; }
    public string ProviderUser { get; set; }
    public long PlayerID { get; set; }
    public string PlayerName { get; set; }
}
