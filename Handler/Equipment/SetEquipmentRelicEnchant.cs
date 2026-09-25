using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SetEquipmentRelicEnchant : GenericHandler<SetEquipmentRelicEnchantRequest, SetEquipmentRelicEnchantResponse>
    {
        public override AbstractResponse<SetEquipmentRelicEnchantResponse> HandleRequest(AbstractRequest<SetEquipmentRelicEnchantRequest> request, AbstractDataProvider provider)
        {
            var result = new SetEquipmentRelicEnchantResponse();

            throw new Exception("Unimplemented, have no relics to test. Come back later.");

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}