using CSPS.Data.DBO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.Game;

public class CollectionBoardObj
{
    public int Idx { get; set; }
    public int CharGroup { get; set; }
    public int AttackRangeID { get; set; }
    public long UserID { get; set; }
    public string Nickname { get; set; }
    public int UserLevel { get; set; }
    public int CharUID { get; set; }
    public string Comment { get; set; }
    public int LikeCount { get; set; }
    public int LikeRank { get; set; }
    public int LikeState { get; set; }
    public long InsertTime { get; set; }

    public static List<CollectionBoardObj> FromInfo(List<CollectionPostRankInfo> postings, List<CollectionLikeInfo> likes)
    {
        return postings.Select((p) => FromInfo(p, likes)).ToList();
    }

    public static CollectionBoardObj FromInfo(CollectionPostRankInfo posting, List<CollectionLikeInfo> likes)
    {
        return new()
        {
            Idx = posting.PostID,
            CharGroup = posting.GroupID,
            AttackRangeID = posting.RangeID,
            UserID = posting.UserID,
            Nickname = posting.Nickname,
            UserLevel = posting.Level,
            CharUID = posting.CharacterID,
            Comment = posting.Comment,
            LikeCount = posting.LikeCount,
            LikeRank = posting.Rank,
            LikeState = likes.FirstOrDefault(x => x.PostID == posting.PostID)?.IsLiked ?? false ? 1 : 0,
            InsertTime = posting.InsertTime
        };
    }
}
