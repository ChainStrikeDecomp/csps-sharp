using CSPS.Data.CSV;
using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SellCostume : GenericHandler<SellCostumeRequest, SellCostumeResponse>
    {
        public override async Task<AbstractResponse<SellCostumeResponse>> HandleRequest(AbstractRequest<SellCostumeRequest> request, AbstractDataProvider provider)
        {
            var result = new SellCostumeResponse();

            var totalGold = 0;
            var costumeData = await UserManager.GetAllCostumes(request.Token.User_Id, provider);
            foreach(var costume in request.Data.Params.CostumeUidList)
            {
                var costumeDetail = costumeData.FirstOrDefault(x => x.UID == costume);
                if (costumeDetail == null)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = $"Costume with ID {costume} is not owned by current player."
                    };
                }

                if (costumeDetail.Locked)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = $"Costume with ID {costume} is locked."
                    };
                }

                if (costumeDetail.EquippedCharacterID != 0)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = $"Costume with ID {costume} is equipped by character {costumeDetail.EquippedCharacterID} and cannot be sold."
                    };
                }

                await EquipmentManager.DeleteCostume(costume, provider);
                totalGold += CSVManager.Costumes[costumeDetail.ID].sellValue;
            }

            await ItemManager.UpdateGoods(request.Token.User_Id, ItemConstants.GOODS_GOLD, totalGold, provider);

            result.CostumeList = CharacterCostumeObj.FromCostumeInfo(await UserManager.GetAllCostumes(request.Token.User_Id, provider));
            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}