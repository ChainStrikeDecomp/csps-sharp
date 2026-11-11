using CSPS.Data.CSV;
using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetMailBoxItemReward : GenericHandler<GetMailBoxItemRewardRequest, GetMailBoxItemRewardResponse>
    {
        public override async Task<AbstractResponse<GetMailBoxItemRewardResponse>> HandleRequest(AbstractRequest<GetMailBoxItemRewardRequest> request, AbstractDataProvider provider)
        {
            var result = new GetMailBoxItemRewardResponse();
            result.RewardItemList = new();

            if (request.Data.Params.SwitchRewardIdList != null && request.Data.Params.SwitchRewardIdList.Count != 0)
            {
                throw new Exception("GetMailBoxItemRewardResponse cannot currently handle switched rewards.");
            }

            var userMail = await UserManager.GetMail(request.Token.User_Id, provider);
            foreach(var mailId in request.Data.Params.MailIndexList)
            {
                var mailData = userMail.FirstOrDefault(x => x.Id == mailId);
                if (mailData != null)
                {
                    var nextReward = new RewardData() { id = 0, output = mailData.ItemId, type = mailData.GoodsType, value = mailData.Count, weight = 1000000 };
                    if (nextReward != null)
                    {
                        if (mailData.GoodsType == ItemConstants.GOODS_ITEM && CSVManager.ItemDetails[mailData.ItemId].type == ItemType.randombox_mail)
                        {
                            var packageData = CSVManager.Packages.Where(x => x.id == CSVManager.ItemDetails[mailData.ItemId].package);
                            foreach (var innerReward in packageData)
                            {
                                var rewardDetail = CSVManager.Rewards.Where(x => x.id == innerReward.rewardId).ToList();
                                var nextInnerReward = CSPSUtil.GetRandomItem(rewardDetail, x => x.weight);
                                if (nextInnerReward.value != 0)
                                {
                                    var rewardData = await UserManager.GrantReward(request.Token.User_Id, nextInnerReward, provider);
                                    if (rewardData == null)
                                    {
                                        return new()
                                        {
                                            ErrorCode = ResultConstants.RESULT_ERROR,
                                            ErrorMessage = "Not enough character or equipment slots to receive mail contents."
                                        };
                                    }
                                    result.RewardItemList.Add(new()
                                    {
                                        RewardId = 0,
                                        ItemType = nextInnerReward.type,
                                        ItemId = 0,
                                        ItemIndex = -1,
                                        RewardItemObjList = rewardData
                                    });
                                }
                            }
                        }
                        else
                        {
                            var rewardData = await UserManager.GrantReward(request.Token.User_Id, nextReward, provider);
                            if (rewardData == null)
                            {
                                return new()
                                {
                                    ErrorCode = ResultConstants.RESULT_ERROR,
                                    ErrorMessage = "Not enough character or equipment slots to receive mail contents."
                                };
                            }
                            result.RewardItemList.Add(new()
                            {
                                RewardId = 0,
                                ItemType = nextReward.type,
                                ItemId = 0,
                                ItemIndex = -1,
                                RewardItemObjList = rewardData
                            });
                        }
                    }
                }
                await UserManager.DeleteMail(request.Token.User_Id, mailId, provider);
            }

            var userData = await UserManager.GetGameUserByUserID(request.Token.User_Id, provider);
            result.MailBoxList = await CSPSUtil.GetMailList(request.Token.User_Id, provider);
            result.BoosterList = await CSPSUtil.GetBoosterList(request.Token.User_Id, provider);
            result.TotalCharSlotCnt = userData.CharSlotCnt;

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}