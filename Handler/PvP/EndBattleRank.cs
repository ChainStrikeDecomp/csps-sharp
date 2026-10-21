using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class EndBattleRank : GenericHandler<EndBattleRankRequest, EndBattleRankResponse>
    {
        public override AbstractResponse<EndBattleRankResponse> HandleRequest(AbstractRequest<EndBattleRankRequest> request, AbstractDataProvider provider)
        {
            var result = new EndBattleRankResponse();

            var season = BattleManager.GetActiveBattleSeasons(provider).First(x => x.ID == 2);
            BattleManager.EnsurePlayerBattleData(request.Token.User_Id, season.Idx, provider);
            BattleManager.EnsurePlayerBattleData(request.Data.Params.DefenseID, season.Idx, provider);

            // get starting stats
            var offenseStats = BattleManager.GetBattleRankProgressInfo(request.Token.User_Id, season.Idx, provider);
            if (offenseStats == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_RESTART,
                    ErrorMessage = "Player PVP stats do not exist."
                };
            }

            var defenseStats = BattleManager.GetBattleRankProgressInfo(request.Data.Params.DefenseID, season.Idx, provider);
            if (defenseStats == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_RESTART,
                    ErrorMessage = "Opponent PVP stats do not exist."
                };
            }

            // compute score change for the winner and loser.
            var offenseScoreChange = 0;
            var defenseScoreChange = 0;
            if (request.Data.Params.WinnerID == request.Token.User_Id)
            {
                (offenseScoreChange, defenseScoreChange) = CSPSUtil.CalculateRatingChange(offenseStats.Score, defenseStats.Score);
            }
            else
            {
                (defenseScoreChange, offenseScoreChange) = CSPSUtil.CalculateRatingChange(defenseStats.Score, offenseStats.Score);
            }

            // update scores
            BattleManager.UpdatePlayerScore(request.Token.User_Id, season.Idx, offenseScoreChange, provider);
            BattleManager.UpdatePlayerScore(request.Data.Params.DefenseID, season.Idx, defenseScoreChange, provider);

            var offenseWinner = request.Data.Params.WinnerID == request.Token.User_Id;

            // determine honor gain
            var pvpGrade = CSVManager.PvPGrades.FirstOrDefault(x => x.id == 1 && x.minScore <= defenseStats.Score && x.maxScore >= defenseStats.Score);
            if (pvpGrade == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_RESTART,
                    ErrorMessage = "PvP grade does not exist for defense score."
                };
            }
            if (offenseWinner)
            {
                ItemManager.UpdateGoods(request.Token.User_Id, ItemConstants.GOODS_HONOR_POINT, pvpGrade.honorPoint, provider);
            }            

            // determine stats updates
            var offenseStatsChange = new PvPBattleStatsInfo()
            {
                UserID = request.Token.User_Id,
                SeasonID = season.Idx,
                Type = BattleStatsType.ATTACK,
                WinCount = offenseWinner ? 1 : 0,
                LoseCount = offenseWinner ? 0 : 1,
                NexusWins = (offenseWinner && request.Data.Params.IsDefenseNexus != 0) ? 1 : 0,
                // note: doing this based on chars surviving because the game sends 'IsOffenseNexus' wrongly for unknown reasons
                NexusLosses = (!offenseWinner && request.Data.Params.OffenseSurviveChar > 0) ? 1 : 0,
                EnemiesKilled = request.Data.Params.DefenseCharCnt - request.Data.Params.DefenseSurviveChar,
                ArmiesKilled = request.Data.Params.DefenseSurviveChar == 0 ? 1 : 0,
                HonorGained = offenseWinner ? pvpGrade.honorPoint : 0,
                ScoreGained = offenseScoreChange
            };
            BattleManager.PutUpdatedStats(request.Token.User_Id, season.Idx, offenseStatsChange, provider);

            var defenseStatsChange = new PvPBattleStatsInfo()
            {
                UserID = request.Data.Params.DefenseID,
                SeasonID = season.Idx,
                Type = BattleStatsType.DEFENSE,
                WinCount = offenseWinner ? 0 : 1,
                LoseCount = offenseWinner ? 1 : 0,
                // note: doing this based on chars surviving because the game sends 'IsOffenseNexus' wrongly for unknown reasons
                NexusWins = (!offenseWinner && request.Data.Params.OffenseSurviveChar > 0) ? 1 : 0,
                NexusLosses = (offenseWinner && request.Data.Params.IsDefenseNexus != 0) ? 1 : 0,
                EnemiesKilled = request.Data.Params.OffenseCharCnt - request.Data.Params.OffenseSurviveChar,
                ArmiesKilled = request.Data.Params.OffenseSurviveChar == 0 ? 1 : 0,
                HonorGained = 0,
                ScoreGained = defenseScoreChange
            };
            BattleManager.PutUpdatedStats(request.Data.Params.DefenseID, season.Idx, defenseStatsChange, provider);

            // update winstreak
            if (offenseWinner)
                BattleManager.UpdateWinStreak(request.Token.User_Id, season.Idx, offenseStats.ConsecutiveWins + 1, provider);

            // finalize revenge log
            BattleManager.UpdateBattleLogWinner(request.Token.User_Id, request.Data.Params.DefenseID, request.Data.Params.WinnerID, season.Idx, pvpGrade.honorPoint, provider);

            // re-fetch
            var offenseProgress = BattleManager.GetBattleRankProgress(request.Token.User_Id, season.Idx, provider);
            result.MyScore = offenseProgress.Score;
            result.MyRank = offenseProgress.Rank;
            if (offenseWinner)
                result.WinScore = offenseScoreChange;
            else
                result.LoseScore = -1 * offenseScoreChange;
            result.Successive = offenseProgress.ConsecutiveWins;

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}