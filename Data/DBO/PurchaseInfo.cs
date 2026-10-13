using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.DBO;

public class PurchaseInfo
{
    public long UserID { get; set; }
    public int ShopID { get; set; }
    public int PurchaseCount { get; set; }
    public long PurchaseTime { get; set; }
    public long RenewalTime { get; set; }
}
