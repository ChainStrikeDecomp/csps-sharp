using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SetCostumeReplace : GenericHandler<SetCostumeReplaceRequest, SetCostumeReplaceResponse>
    {
        public override async Task<AbstractResponse<SetCostumeReplaceResponse>> HandleRequest(AbstractRequest<SetCostumeReplaceRequest> request, AbstractDataProvider provider)
        {
            var result = new SetCostumeReplaceResponse();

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
            var currentCostume = await EquipmentManager.GetCharacterCostume(request.Data.Params.CharUid, provider);
            if (currentCostume != null)
            {
                // do removal
                var currentCostumeData = await EquipmentManager.GetCostumeByID(currentCostume.CostumeId, provider);
                var currentCostumeCost = CSVManager.Costumes[currentCostumeData.ID].unequipCost;
                if (await ItemManager.GetTotalGoldCount(request.Token.User_Id, provider) < currentCostumeCost)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = $"Not enough gold to unequip existing costume."
                    };
                }
                await ItemManager.SubtractTotalGold(request.Token.User_Id, currentCostumeCost, provider);
                await EquipmentManager.UninstallCharacterCostume(currentCostume.CostumeId, provider);
            }

            if (EquipmentManager.GetCostumeAssignmentInfo(request.Data.Params.CostumeUid, provider) != null)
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