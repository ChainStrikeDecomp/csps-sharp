using CSPS.Data.CSV;
using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetBattleRankInfo : GenericHandler<GetBattleRankInfoRequest, GetBattleRankInfoResponse>
    {
        public override async Task<AbstractResponse<GetBattleRankInfoResponse>> HandleRequest(AbstractRequest<GetBattleRankInfoRequest> request, AbstractDataProvider provider)
        {
            var result = new GetBattleRankInfoResponse();

            var season = (await BattleManager.GetActiveBattleSeasons(provider)).First(x => x.ID == 2);
            await BattleManager.EnsurePlayerBattleData(request.Token.User_Id, season.Idx, provider);

            var guildData = await GuildManager.GetGuildInfoByUserID(request.Token.User_Id, provider);

            var progress = await BattleManager.GetBattleRankProgress(request.Token.User_Id, season.Idx, provider);
            result.MyRank = UserBattleRankObj.FromInfo(progress);

            var grade = CSVManager.PvPGrades.FirstOrDefault(x => x.id == PVP_GRADE_TYPE.PVP && x.minScore <= result.MyRank.Score && x.maxScore >= result.MyRank.Score);
            if (grade == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"No PvP grade exists for score of {result.MyRank.Score}."
                };
            }

            await QuestManager.SetQuestProgressWithType(request.Token.User_Id, 1, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_PROMOTION_BATTLE_RANK, conditionType: grade.grade
            );

            result.BattleTopRankList = BattleRankObj.FromInfo(await BattleManager.GetBattleRankList(season.Idx, provider));
            result.BattleGradeRankList = BattleRankObj.FromInfo(await BattleManager.GetGradeBattleRankList(season.Idx, provider, grade.minScore, grade.maxScore));
            result.BattleFriendRankList = BattleRankObj.FromInfo(await BattleManager.GetFriendBattleRankList(season.Idx, provider, request.Token.User_Id));
            result.BattleGuildRankList = BattleRankObj.FromInfo(await BattleManager.GetGuildBattleRankList(season.Idx, provider, guildData?.GuildUID ?? 0));

            var allBattleCharacters = await BattleManager.GetRecentBattleDefenseCharacterList(request.Token.User_Id, provider);
            result.BattleDefenseLogList = BattleDefenseLogObj.FromInfo(
                await BattleManager.GetUserDefenseLog(request.Token.User_Id, season.Idx, provider),
                allBattleCharacters.Where(x => x.UserID != request.Token.User_Id).ToList(),
                allBattleCharacters.Where(x => x.UserID == request.Token.User_Id).ToList()
            );

            result.BattleListData = await BattleData.FromInfo(
                await BattleManager.GetUserOffenseLog(request.Token.User_Id, season.Idx, provider),
                provider
            );

            result.BattleStats = TotalBattleStatsObj.FromInfo(await BattleManager.GetBattleStats(request.Token.User_Id, season.Idx, provider));
            result.BattleListCompleteReward = null; // TODO!!

            var previousRank = await BattleManager.GetBattleRankUser(request.Token.User_Id, season.Idx - 1, provider);
            var bestSeason = await BattleManager.GetBestRankInfo(request.Token.User_Id, provider);
            var bestRank = await BattleManager.GetBattleRankUser(request.Token.User_Id, bestSeason?.SeasonID ?? 0, provider);
            result.BattleRankStats = BattleRankStatsObj.FromInfo(previousRank, bestRank, CSPSUtil.GetTimestamp());

            result.BattleDailyMission = new()
            {
                BattleWinCount = progress.DailyWins,
                ResetTime = progress.WinResetTime,
                RewardID = 0
            };

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}