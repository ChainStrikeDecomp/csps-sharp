using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetWorldBossMain : GenericHandler<GetWorldBossMainRequest, GetWorldBossMainResponse>
    {
        public override async Task<AbstractResponse<GetWorldBossMainResponse>> HandleRequest(AbstractRequest<GetWorldBossMainRequest> request, AbstractDataProvider provider)
        {
            var result = new GetWorldBossMainResponse();

            var season = await WorldBossManager.GetMainSeason(provider);
            if (season == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = "There is no active world boss season."
                };
            }

            var seasonRecord = await WorldBossManager.GetSeasonRecord(request.Token.User_Id, season.ID, provider);
            var bossRecord = await WorldBossManager.GetSeasonBossRank(request.Token.User_Id, season.ID, provider);

            if (seasonRecord == null) seasonRecord = new();

            result.SeasonInfo = WorldBossSeasonObj.FromInfo(season);
            result.MyInfo = WorldBossRecordObj.FromInfo(seasonRecord, bossRecord);
            result.RankID = result.MyInfo.SeasonRecord.Rank;

            // season rewards are delivered after the season closes.
            // if there's no pending rewards, this should be null.
            result.SeasonResult = null;

            var pendingRewards = await WorldBossManager.GetSeasonRewards(request.Token.User_Id, provider);
            if (pendingRewards.Count > 0)
            {
                var gradeMoonstones = 0;
                var gradeStarPieces = 0;
                var rankMoonstones = 0;
                var rankStarPieces = 0;

                var seasonDamage = pendingRewards.FirstOrDefault(x => x.RewardType == 0);
                result.SeasonResult = new()
                {
                    TotalReward = new(),
                    SeasonReward = new()
                    {
                        Rank = new(),
                        Grade = new()
                    },
                    SeasonRank = new()
                    {
                        Season = pendingRewards[0].SeasonID,
                        UserID = pendingRewards[0].UserID,
                        SeasonDamage = seasonDamage?.CalculateDamage ?? 0,
                        Rank = seasonDamage?.CalculateRank ?? 0
                    },
                    BossRankList = new()
                };

                if (seasonDamage != null)
                {
                    // calculate season reward from grade and rank
                    var seasonGrade = CSVManager.WorldBossGrades.Where(x => x.seasonScore < seasonDamage.CalculateDamage).OrderByDescending(x => x.score).First();
                    var seasonRank = CSVManager.WorldBossRanks.FirstOrDefault(x => x.minRank <= seasonDamage.CalculateRank && x.maxRank >= seasonDamage.CalculateRank);
                    if (seasonRank == null) seasonRank = CSVManager.WorldBossRanks.First(x => x.grade == 10);

                    // grant grade reward
                    var rewardDetail = CSVManager.Rewards.Where(x => x.id == seasonGrade.seasonReward).ToList();
                    var nextReward = CSPSUtil.GetRandomItem(rewardDetail, x => x.weight);
                    if (nextReward.value != 0)
                    {
                        var rewardData = await UserManager.AddRewardToMailbox(
                            request.Token.User_Id, nextReward, ItemConstants.MAIL_TYPE_PRESENT, provider,
                            limit: CSPSUtil.ToShortTimestamp(CSPSUtil.GetFourthWeekTimestamp()), description: "worldboss_letter_02"
                        );
                        if (rewardData.GoodsType == ItemConstants.GOODS_ELYON)
                        {
                            gradeMoonstones += rewardData.Count;
                        }
                        else if (rewardData.GoodsType == ItemConstants.GOODS_MOON_PIECE)
                        {
                            gradeStarPieces += rewardData.Count;
                        }
                    }

                    // grant rank rewards
                    rewardDetail = CSVManager.Rewards.Where(x => x.id == seasonRank.seasonReward[0]).ToList();
                    nextReward = CSPSUtil.GetRandomItem(rewardDetail, x => x.weight);
                    if (nextReward.value != 0)
                    {
                        var rewardData = await UserManager.AddRewardToMailbox(
                            request.Token.User_Id, nextReward, ItemConstants.MAIL_TYPE_PRESENT, provider,
                            limit: CSPSUtil.ToShortTimestamp(CSPSUtil.GetFourthWeekTimestamp()), description: "worldboss_letter_03"
                        );
                        if (rewardData.GoodsType == ItemConstants.GOODS_ELYON)
                        {
                            rankMoonstones += rewardData.Count;
                        }
                        else if (rewardData.GoodsType == ItemConstants.GOODS_MOON_PIECE)
                        {
                            rankStarPieces += rewardData.Count;
                        }
                    }

                    rewardDetail = CSVManager.Rewards.Where(x => x.id == seasonRank.seasonReward[1]).ToList();
                    nextReward = CSPSUtil.GetRandomItem(rewardDetail, x => x.weight);
                    if (nextReward.value != 0)
                    {
                        var rewardData = await UserManager.AddRewardToMailbox(
                            request.Token.User_Id, nextReward, ItemConstants.MAIL_TYPE_PRESENT, provider,
                            limit: CSPSUtil.ToShortTimestamp(CSPSUtil.GetFourthWeekTimestamp()), description: "worldboss_letter_03"
                        );
                        if (rewardData.GoodsType == ItemConstants.GOODS_ELYON)
                        {
                            rankMoonstones += rewardData.Count;
                        }
                        else if (rewardData.GoodsType == ItemConstants.GOODS_MOON_PIECE)
                        {
                            rankStarPieces += rewardData.Count;
                        }
                    }
                }

                foreach(var bossReward in pendingRewards.Where(x => x.RewardType != 0))
                {
                    // calculate boss reward from grade and rank
                    var bossGrade = CSVManager.WorldBossGrades.Where(x => x.score < bossReward.CalculateDamage).OrderByDescending(x => x.score).First();
                    var bossRank = CSVManager.WorldBossRanks.FirstOrDefault(x => x.minRank <= bossReward.CalculateRank && x.maxRank >= bossReward.CalculateRank);
                    if (bossRank == null) bossRank = CSVManager.WorldBossRanks.First(x => x.grade == 10);

                    result.SeasonResult.BossRankList.Add(new()
                    {
                        Season = bossReward.SeasonID,
                        UserID = bossReward.UserID,
                        BossID = bossReward.RewardType,
                        BestDamage = bossReward.CalculateDamage,
                        Rank = bossReward.CalculateRank,
                        CalculateDamage = bossReward.CalculateDamage,
                        CalculateRank = bossReward.CalculateRank
                    });

                    // grant grade reward
                    var rewardDetail = CSVManager.Rewards.Where(x => x.id == bossGrade.bossReward).ToList();
                    var nextReward = CSPSUtil.GetRandomItem(rewardDetail, x => x.weight);
                    if (nextReward.value != 0)
                    {
                        var rewardData = await UserManager.AddRewardToMailbox(
                            request.Token.User_Id, nextReward, ItemConstants.MAIL_TYPE_PRESENT, provider,
                            limit: CSPSUtil.ToShortTimestamp(CSPSUtil.GetFourthWeekTimestamp()), description: "worldboss_letter_02"
                        );
                        if (rewardData.GoodsType == ItemConstants.GOODS_ELYON)
                        {
                            gradeMoonstones += rewardData.Count;
                        }
                        else if (rewardData.GoodsType == ItemConstants.GOODS_MOON_PIECE)
                        {
                            gradeStarPieces += rewardData.Count;
                        }
                    }

                    // grant rank rewards
                    rewardDetail = CSVManager.Rewards.Where(x => x.id == bossRank.bossReward[0]).ToList();
                    nextReward = CSPSUtil.GetRandomItem(rewardDetail, x => x.weight);
                    if (nextReward.value != 0)
                    {
                        var rewardData = await UserManager.AddRewardToMailbox(
                            request.Token.User_Id, nextReward, ItemConstants.MAIL_TYPE_PRESENT, provider,
                            limit: CSPSUtil.ToShortTimestamp(CSPSUtil.GetFourthWeekTimestamp()), description: "worldboss_letter_03"
                        );
                        if (rewardData.GoodsType == ItemConstants.GOODS_ELYON)
                        {
                            rankMoonstones += rewardData.Count;
                        }
                        else if (rewardData.GoodsType == ItemConstants.GOODS_MOON_PIECE)
                        {
                            rankStarPieces += rewardData.Count;
                        }
                    }

                    rewardDetail = CSVManager.Rewards.Where(x => x.id == bossRank.bossReward[1]).ToList();
                    nextReward = CSPSUtil.GetRandomItem(rewardDetail, x => x.weight);
                    if (nextReward.value != 0)
                    {
                        var rewardData = await UserManager.AddRewardToMailbox(
                            request.Token.User_Id, nextReward, ItemConstants.MAIL_TYPE_PRESENT, provider,
                            limit: CSPSUtil.ToShortTimestamp(CSPSUtil.GetFourthWeekTimestamp()), description: "worldboss_letter_03"
                        );
                        if (rewardData.GoodsType == ItemConstants.GOODS_ELYON)
                        {
                            rankMoonstones += rewardData.Count;
                        }
                        else if (rewardData.GoodsType == ItemConstants.GOODS_MOON_PIECE)
                        {
                            rankStarPieces += rewardData.Count;
                        }
                    }
                }

                if (gradeMoonstones != 0)
                {
                    result.SeasonResult.SeasonReward.Grade.Add(new()
                    {
                        ItemId = 0,
                        ItemIndex = -1,
                        ItemType = ItemConstants.GOODS_ELYON,
                        RewardId = 0,
                        RewardItemObjList = new()
                        {
                            new RewardItem.Object() { ItemId = ItemConstants.GOODS_ELYON, Count = gradeMoonstones }
                        }
                    });
                }

                if (rankMoonstones != 0)
                {
                    result.SeasonResult.SeasonReward.Rank.Add(new()
                    {
                        ItemId = 0,
                        ItemIndex = -1,
                        ItemType = ItemConstants.GOODS_ELYON,
                        RewardId = 0,
                        RewardItemObjList = new()
                        {
                            new RewardItem.Object() { ItemId = ItemConstants.GOODS_ELYON, Count = rankMoonstones }
                        }
                    });
                }

                if (gradeStarPieces != 0)
                {
                    result.SeasonResult.SeasonReward.Grade.Add(new()
                    {
                        ItemId = 0,
                        ItemIndex = -1,
                        ItemType = ItemConstants.GOODS_MOON_PIECE,
                        RewardId = 0,
                        RewardItemObjList = new()
                        {
                            new RewardItem.Object() { ItemId = ItemConstants.GOODS_MOON_PIECE, Count = gradeStarPieces }
                        }
                    });
                }

                if (rankStarPieces != 0)
                {
                    result.SeasonResult.SeasonReward.Rank.Add(new()
                    {
                        ItemId = 0,
                        ItemIndex = -1,
                        ItemType = ItemConstants.GOODS_MOON_PIECE,
                        RewardId = 0,
                        RewardItemObjList = new()
                        {
                            new RewardItem.Object() { ItemId = ItemConstants.GOODS_MOON_PIECE, Count = rankStarPieces }
                        }
                    });
                }

                if (gradeMoonstones + rankMoonstones > 0)
                {
                    result.SeasonResult.TotalReward.Add(new()
                    {
                        ItemId = 0,
                        ItemIndex = -1,
                        ItemType = ItemConstants.GOODS_ELYON,
                        RewardId = 0,
                        RewardItemObjList = new()
                        {
                            new RewardItem.Object() { ItemId = ItemConstants.GOODS_ELYON, Count = gradeMoonstones + rankMoonstones }
                        }
                    });
                }

                if (gradeStarPieces + rankStarPieces > 0)
                {
                    result.SeasonResult.TotalReward.Add(new()
                    {
                        ItemId = 0,
                        ItemIndex = -1,
                        ItemType = ItemConstants.GOODS_MOON_PIECE,
                        RewardId = 0,
                        RewardItemObjList = new()
                        {
                            new RewardItem.Object() { ItemId = ItemConstants.GOODS_ELYON, Count = gradeStarPieces + rankStarPieces }
                        }
                    });
                }

                await WorldBossManager.CompleteSeasonRewards(request.Token.User_Id, provider);
            }

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}