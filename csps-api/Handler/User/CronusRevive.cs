using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class CronusRevive : GenericHandler<CronusReviveRequest, CronusReviveResponse>
    {
        public override async Task<AbstractResponse<CronusReviveResponse>> HandleRequest(AbstractRequest<CronusReviveRequest> request, AbstractDataProvider provider)
        {
            var result = new CronusReviveResponse();

            var cronusSeason = await CronusManager.GetCurrentSeason(provider);
            if (cronusSeason == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_RESTART,
                    ErrorMessage = $"No Forgotten Tower season exists."
                };
            }

            var cronusProgress = await CronusManager.GetProgress(request.Token.User_Id, cronusSeason.ID, request.Data.Params.CronusGrade, provider);
            if (cronusProgress == null)
            {
                await CronusManager.CreateProgress(request.Token.User_Id, cronusSeason.ID, request.Data.Params.CronusGrade, provider);
                cronusProgress = new()
                {
                    SeasonID = cronusSeason.ID,
                    BestFloor = 0,
                    Grade = request.Data.Params.CronusGrade,
                    NextReviveTime = 0
                };
            }

            if (cronusProgress.NextReviveTime > CSPSUtil.GetShortTimestamp())
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_RESTART,
                    ErrorMessage = $"Revive is not yet available for this Tower difficulty."
                };
            }

            // revive all characters
            await CharacterManager.ReviveCronus(request.Token.User_Id, cronusSeason.ID, request.Data.Params.CronusGrade, provider);

            var currentProgress = await CronusManager.GetProgress(request.Token.User_Id, cronusSeason.ID, request.Data.Params.CronusGrade, provider);
            var previousProgress = await CronusManager.GetProgress(request.Token.User_Id, cronusSeason.ID - 1, request.Data.Params.CronusGrade, provider);
            var bestProgress = await CronusManager.GetBestProgress(request.Token.User_Id, request.Data.Params.CronusGrade, provider);

            result.CronusRecord = CronusRecordObj.FromInfo(currentProgress, previousProgress, request.Data.Params.CronusGrade, bestProgress?.BestFloor ?? 0);
            result.CharList = RequestExtension.CharacterObjFromCharacterInfo(await CharacterManager.GetCharacters(request.Token.User_Id, provider));

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}