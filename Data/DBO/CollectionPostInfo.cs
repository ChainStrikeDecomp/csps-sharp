using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.DBO;

public class CollectionPostInfo
{
    public int PostID { get; set; }
    public long UserID { get; set; }
    public int CharacterID { get; set; }
    public int GroupID { get; set; }
    public int RangeID { get; set; }
    public string Comment { get; set; }
    public long InsertTime { get; set; }
}

public class CollectionPostRankInfo
{
    public int PostID { get; set; }
    public long UserID { get; set; }
    public int CharacterID { get; set; }
    public int GroupID { get; set; }
    public int RangeID { get; set; }
    public string Nickname { get; set; }
    public int Level { get; set; }
    public string Comment { get; set; }
    public int LikeCount { get; set; }
    public int Rank { get; set; }
    public long InsertTime { get; set; }
}
