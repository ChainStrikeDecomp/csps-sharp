using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SetCostumeInstall : GenericHandler<SetCostumeInstallRequest, SetCostumeInstallResponse>
    {
        public override async Task<AbstractResponse<SetCostumeInstallResponse>> HandleRequest(AbstractRequest<SetCostumeInstallRequest> request, AbstractDataProvider provider)
        {
            var result = new SetCostumeInstallResponse();

            var characterData = await CharacterManager.GetCharacterByID(request.Data.Params.CharUid, provider);
            if (characterData == null || characterData.OwnerID != request.Token.User_Id)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Character with ID {request.Data.Params.CharUid} is not owned by current player."
                };
            }

            var costumeData = await EquipmentManager.GetCostumeByID(request.Data.Params.CostumeUid, provider);
            if (costumeData == null || costumeData.OwnerID != request.Token.User_Id)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Costume with ID {request.Data.Params.CostumeUid} is not owned by current player."
                };
            }

            // check for existing costume; must be removed first.
            if (await EquipmentManager.GetCharacterCostume(request.Data.Params.CharUid, provider) != null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Character {request.Data.Params.CharUid} already has a costume equipped!"
                };
            }

            if (await EquipmentManager.GetCostumeAssignmentInfo(request.Data.Params.CostumeUid, provider) != null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Tried to assign costume which is in use by another character."
                };
            }

            var costumeDetail = CSVManager.Costumes[costumeData.ID];
            var characterDetail = CSVManager.Characters[characterData.ID];
            if (costumeDetail.group != characterDetail.groupId)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Tried to assign costume to a character which cannot use it."
                };
            }

            await EquipmentManager.InstallCharacterCostume(request.Data.Params.CharUid, request.Data.Params.CostumeUid, provider);
            result.CostumeObj = CharacterCostumeObj.FromCostumeInfo(await EquipmentManager.GetCostumeByID(request.Data.Params.CostumeUid, provider));

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}