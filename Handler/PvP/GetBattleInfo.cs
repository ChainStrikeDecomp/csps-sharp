using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetBattleInfo : GenericHandler<GetBattleInfoRequest, GetBattleInfoResponse>
    {
        public override AbstractResponse<GetBattleInfoResponse> HandleRequest(AbstractRequest<GetBattleInfoRequest> request, AbstractDataProvider provider)
        {
            var result = new GetBattleInfoResponse();

            var season = BattleManager.GetActiveBattleSeasons(provider).First(x => x.ID == 2);
            BattleManager.EnsurePlayerBattleData(request.Token.User_Id, season.Idx, provider);

            var progress = BattleManager.GetBattleRankProgress(request.Token.User_Id, season.Idx, provider);
            result.MyRank = UserBattleRankObj.FromInfo(progress);

            var allBattleCharacters = BattleManager.GetRecentBattleDefenseCharacterList(request.Token.User_Id, provider);
            result.BattleDefenseLogList = BattleDefenseLogObj.FromInfo(
                BattleManager.GetUserDefenseLog(request.Token.User_Id, season.Idx, provider),
                allBattleCharacters.Where(x => x.UserID != request.Token.User_Id).ToList(),
                allBattleCharacters.Where(x => x.UserID == request.Token.User_Id).ToList()
            );

            result.BattleListData = BattleData.FromInfo(
                BattleManager.GetUserOffenseLog(request.Token.User_Id, season.Idx, provider),
                provider
            );

            result.BattleStats = TotalBattleStatsObj.FromInfo(BattleManager.GetBattleStats(request.Token.User_Id, season.Idx, provider));
            result.BattleListCompleteReward = null; // TODO!!

            var previousRank = BattleManager.GetBattleRankUser(request.Token.User_Id, season.Idx - 1, provider);
            var bestSeason = BattleManager.GetBestRankInfo(request.Token.User_Id, provider);
            var bestRank = BattleManager.GetBattleRankUser(request.Token.User_Id, bestSeason?.SeasonID ?? 0, provider);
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