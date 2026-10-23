using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class CronusInfo : GenericHandler<CronusInfoRequest, CronusInfoResponse>
    {
        public override AbstractResponse<CronusInfoResponse> HandleRequest(AbstractRequest<CronusInfoRequest> request, AbstractDataProvider provider)
        {
            var result = new CronusInfoResponse();

            var season = CronusManager.GetCurrentSeason(provider);
            if (season == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = "The server does not have a season set up for Forgotten Tower."
                };
            }

            var currentProgress = CronusManager.GetProgress(request.Token.User_Id, season.ID, request.Data.Params.CronusGrade, provider);
            var previousProgress = CronusManager.GetProgress(request.Token.User_Id, season.ID - 1, request.Data.Params.CronusGrade, provider);
            var bestProgress = CronusManager.GetBestProgress(request.Token.User_Id, request.Data.Params.CronusGrade, provider);

            var hiddenStages = CronusManager.GetHiddenStageProgress(request.Token.User_Id, season.ID, request.Data.Params.CronusGrade, provider);

            result.FriendCronusInfoList = new();
            var friends = UserManager.GetFriends(request.Token.User_Id, provider).Where(x => x.IsAccepted);
            foreach(var friend in friends)
            {
                var friendUserId = request.Token.User_Id == friend.SenderId ? friend.ReceiverId : friend.SenderId;
                var friendDetails = UserManager.GetGameUserByUserID(friendUserId, provider);
                var friendProgress = CronusManager.GetProgress(friendUserId, season.ID, request.Data.Params.CronusGrade, provider);
                result.FriendCronusInfoList.Add(new()
                {
                    UserId = friendUserId,
                    Level = friendDetails.Level,
                    HubPicture = string.Empty,
                    SeasonBestFloor = friendProgress?.BestFloor ?? 0,
                    RepresentativeId = friendDetails.RepresentativeId
                });
            }

            result.CronusSeason = CronusSeasonObj.FromInfo(season);
            result.CronusRecord = CronusRecordObj.FromInfo(currentProgress, previousProgress, request.Data.Params.CronusGrade, bestProgress?.BestFloor ?? 0);
            result.CronusHiddenStageList = CronusHiddenStageObj.FromInfo(hiddenStages);
            result.CharList = RequestExtension.CharacterObjFromCharacterInfo(CharacterManager.GetCharacters(request.Token.User_Id, provider));

            if (currentProgress == null)
            {
                result.IsNewSeason = true;
                CronusManager.CreateProgress(request.Token.User_Id, season.ID, 1, provider);
                CronusManager.CreateProgress(request.Token.User_Id, season.ID, 2, provider);
            }

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}