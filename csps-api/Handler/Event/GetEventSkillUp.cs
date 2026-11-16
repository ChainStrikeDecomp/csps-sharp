using CSPS.Data.CSV;
using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetEventSkillUp : GenericHandler<GetEventSkillUpRequest, GetEventSkillUpResponse>
    {
        public override async Task<AbstractResponse<GetEventSkillUpResponse>> HandleRequest(AbstractRequest<GetEventSkillUpRequest> request, AbstractDataProvider provider)
        {
            var result = new GetEventSkillUpResponse();

            // need to identify all CHARACTER_SKILLUP sections with a matching data ID.
            // if everything is set up properly, there must be exactly 1.
            var sectionData = CSVManager.EventSections.Where(x => x.eventID == request.Data.Params.EventID && x.sectionType == EventSectionType.CHARACTER_SKILLUP && x.sectionParameters[1] == request.Data.Params.DataID).ToList();
            if (sectionData.Count == 0)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"There is no event summon with ID {request.Data.Params.DataID}."
                };
            }
            if (sectionData.Count > 1)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Multiple event summons exist with ID {request.Data.Params.DataID} (this is a server configuration issue)."
                };
            }

            var pointID = sectionData[0].sectionParameters[2];
            var pointCost = sectionData[0].sectionParameters[3];

            var pointProgress = await EventManager.GetEventPointProgress(request.Token.User_Id, request.Data.Params.EventID, pointID, provider);
            if (pointProgress == null || pointProgress.PointCount < pointCost)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"You have not earned enough points ({pointProgress?.PointCount} / {pointCost})."
                };
            }

            await EventManager.SubtractEventPoints(request.Token.User_Id, request.Data.Params.EventID, pointID, pointCost, provider);

            // find the character
            var characterUID = await EventManager.GetEventExtraData(request.Token.User_Id, request.Data.Params.EventID, request.Data.Params.DataID, "summon_claimed_id", provider);
            if (characterUID == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"You need to select a Guardian."
                };
            }

            var characterDetail = await CharacterManager.GetCharacterByID(int.Parse(characterUID.DataValue), provider);
            if (characterDetail == null || characterDetail.OwnerID != request.Token.User_Id)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"The selected Guardian does not exist or is not owned by you."
                };
            }

            // pick a skill to level
            var characterData = CSVManager.Characters[characterDetail.ID];
            var availableSkills = new List<int>();

            for (var skillIndex = 0; skillIndex < characterData.skillIdList.Count; skillIndex++)
            {
                var skill = characterData.skillIdList[skillIndex];
                if (skill == 0) continue;

                var skillLevel = CSPSUtil.GetSkillLevel(characterDetail, skillIndex);
                if (CSVManager.SkillData.TryGetValue((skill, skillLevel + 1), out var skillData))
                {
                    if (skillLevel != 0
                        //&& skillData.requiredGrade < characterData.currentGrade -- this isn't correct?
                        && skillLevel < skillData.maxLevel
                        && (!skillData.isLegend || characterData.legendType != 0)
                    )
                        availableSkills.Add(skillIndex);
                }
            }

            // pick randomly
            if (availableSkills.Count == 0)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"This character's skill levels are already at the maximum."
                };
            }

            var selectedSkill = CSPSUtil.GetRandomItem(availableSkills, x => 1);
            await CharacterManager.IncreaseSkillLevel(characterDetail.UID, selectedSkill, provider);
            CSPSUtil.IncreaseSkillLevel(characterDetail, selectedSkill);

            await QuestManager.AddQuestProgressWithType(request.Token.User_Id, 1, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_LEVEL_UP_GUARDIAN_SKILL
            );

            result.Char = RequestExtension.CharacterObjFromCharacterInfo(characterDetail);

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}