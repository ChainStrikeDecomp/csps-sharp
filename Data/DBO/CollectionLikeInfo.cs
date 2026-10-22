using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.DBO;

public class CollectionLikeInfo
{
    public int PostID { get; set; }
    public long UserID { get; set; }
    public bool IsLiked { get; set; }
}
