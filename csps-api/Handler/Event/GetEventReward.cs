using CSPS.Data.CSV;
using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetEventReward : GenericHandler<GetEventRewardRequest, GetEventRewardResponse>
    {
        public override async Task<AbstractResponse<GetEventRewardResponse>> HandleRequest(AbstractRequest<GetEventRewardRequest> request, AbstractDataProvider provider)
        {
            var result = new GetEventRewardResponse();

            var claimDetail = CSVManager.EventClaims.FirstOrDefault(x => x.eventID == request.Data.Params.EventID && x.claimID == request.Data.Params.ClaimID);
            if (claimDetail == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"There is no event reward claim with ID {request.Data.Params.ClaimID}."
                };
            }

            var claimData = await EventManager.GetEventClaim(request.Token.User_Id, claimDetail.eventID, claimDetail.claimID, provider);
            if (claimData.ClaimCount >= claimDetail.claimLimit)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Reward claim with ID {request.Data.Params.ClaimID} has already been received by this user."
                };
            }

            if (claimDetail.claimType == EventClaimType.COMPLETION)
            {
                foreach (var questID in claimDetail.extraData)
                {
                    var questProgress = await EventManager.GetEventQuestProgress(request.Token.User_Id, claimDetail.eventID, questID, provider);
                    if (questProgress == null)
                    {
                        return new()
                        {
                            ErrorCode = ResultConstants.RESULT_ERROR,
                            ErrorMessage = $"There is no quest progress for this user on quest with ID {claimDetail.extraData}."
                        };
                    }

                    var questDetail = CSVManager.EventQuests.FirstOrDefault(x => x.eventID == request.Data.Params.EventID && x.questID == questID);
                    if (questDetail == null)
                    {
                        return new()
                        {
                            ErrorCode = ResultConstants.RESULT_ERROR,
                            ErrorMessage = $"There is no event quest with ID {claimDetail.extraData}."
                        };
                    }

                    if (questProgress.Progress < questDetail.requirement)
                    {
                        return new()
                        {
                            ErrorCode = ResultConstants.RESULT_ERROR,
                            ErrorMessage = $"You have not made enough progress on this quest ({questProgress.Progress} / {questDetail.requirement})."
                        };
                    }
                }
            }
            else if (claimDetail.claimType == EventClaimType.PROGRESS)
            {
                var pointID = claimDetail.extraData[0];
                var requirement = claimDetail.extraData[1];

                var pointProgress = await EventManager.GetEventPointProgress(request.Token.User_Id, claimDetail.eventID, pointID, provider);
                if (pointProgress == null || pointProgress.TotalPointCount < requirement)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = $"You have not earned enough points ({pointProgress?.TotalPointCount} / {requirement})."
                    };
                }
            }
            else if (claimDetail.claimType == EventClaimType.PURCHASE)
            {
                var pointID = claimDetail.extraData[0];
                var requirement = claimDetail.extraData[1];

                var pointProgress = await EventManager.GetEventPointProgress(request.Token.User_Id, claimDetail.eventID, pointID, provider);
                if (pointProgress == null || pointProgress.PointCount < requirement)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = $"You have not earned enough points ({pointProgress?.PointCount} / {requirement})."
                    };
                }

                await EventManager.SubtractEventPoints(request.Token.User_Id, claimDetail.eventID, pointID, requirement, provider);
            }

            // complete the reward claim.
            await EventManager.ClaimEventReward(request.Token.User_Id, claimDetail.eventID, claimDetail.claimID, provider);

            if (claimDetail.pointID != 0)
            {
                await EventManager.AddEventPoints(request.Token.User_Id, claimDetail.eventID, claimDetail.pointID, claimDetail.rewardPoints, provider);
            }

            // grant the rewards. they go to mailbox.
            result.RewardItemObjList = new();
            var packageData = CSVManager.Packages.Where(x => x.id == claimDetail.rewardPackage);
            foreach (var reward in packageData)
            {
                // this is sketchy elsewhere because the game sometimes puts reward quantity in package quantity (why? idk)
                // but in events it should be fine.
                for (var count = 0; count < reward.quantity; count++)
                {
                    var rewardDetail = CSVManager.Rewards.Where(x => x.id == reward.rewardId).ToList();
                    var nextReward = CSPSUtil.GetRandomItem(rewardDetail, x => x.weight);
                    if (nextReward.value != 0)
                    {
                        var mailDetail = await UserManager.AddRewardToMailbox(request.Token.User_Id, nextReward, ItemConstants.MAIL_TYPE_EVENT, provider, limit: CSPSUtil.ToShortTimestamp(CSPSUtil.GetFourthWeekTimestamp()), description: "letter_event_reward_05");
                        if (mailDetail != null)
                        {
                            result.RewardItemObjList.Add(CSPSUtil.GetMailAsReward(mailDetail));
                        }
                    }
                }
            }

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}