using CSPS.Chat;
using CSPS.Data.CSV;
using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Manager;
using CSPS.Shared;
using GenHTTP.Api.Protocol;
using System.Security.Cryptography;

namespace CSPS
{
    public class CSPSUtil
    {
        private static readonly Random _rand = new Random();

        public static T GetRandomItem<T>(IEnumerable<T> items, Func<T, double> weightSelector)
        {
            double roll = _rand.NextDouble() * items.Sum(weightSelector);
            double sum = 0;

            return items.First(item => (sum += weightSelector(item)) >= roll);
        }

        public static bool RandomChoice(int weight) => (_rand.NextDouble() * 100) <= weight;

        public static long GetTimestamp() => (DateTime.UtcNow - DateTime.UnixEpoch).Ticks;

        public static long GetTimestamp(DateTime time) => (time - DateTime.UnixEpoch).Ticks;

        public static DateTime GetMidnight() => DateTime.UtcNow.Date;
        public static long GetMidnightTimestamp() => (DateTime.UtcNow.Date - DateTime.UnixEpoch).Ticks;

        public static long GetYesterdayTimestamp() => GetMidnightTimestamp() - TimeSpan.TicksPerDay;
        public static long GetTomorrowTimestamp() => GetMidnightTimestamp() + TimeSpan.TicksPerDay;

        public static long GetMonthStartTimestamp() => (new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1) - DateTime.UnixEpoch).Ticks;
        public static long GetMonthEndTimestamp() => (new DateTime(DateTime.UtcNow.AddMonths(1).Year, DateTime.UtcNow.AddMonths(1).Month, 1) - DateTime.UnixEpoch).Ticks - 1;

        public static long GetNextWeekTimestamp()
        {
            int daysUntilNextSunday = ((int)DayOfWeek.Sunday - (int)DateTime.UtcNow.DayOfWeek + 7) % 7;
            if (daysUntilNextSunday == 0) daysUntilNextSunday = 7;

            return (GetMidnight().AddDays(daysUntilNextSunday) - DateTime.UnixEpoch).Ticks;
        }

        public static long GetThisWeekTimestamp() => GetNextWeekTimestamp() - (TimeSpan.TicksPerDay * 7);

        public static long GetFourthWeekTimestamp()
        {
            int daysUntilNextSunday = ((int)DayOfWeek.Sunday - (int)DateTime.UtcNow.DayOfWeek + 7) % 7;
            if (daysUntilNextSunday == 0) daysUntilNextSunday = 7;

            return (DateTime.UtcNow.AddDays(daysUntilNextSunday).AddDays(21) - DateTime.UnixEpoch).Ticks;
        }

        public static int GetShortTimestamp() => (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        public static long GetNextShopTimestamp() => (new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, DateTime.UtcNow.Day, DateTime.UtcNow.Hour, 0, 0, DateTime.UtcNow.Kind).AddHours(1) - DateTime.UnixEpoch).Ticks;

        public static string MakeGoodsName(int itemID)
        {
            var goodsName = CSVManager.Goods[itemID].name;
            if (itemID == ItemConstants.GOODS_FOURSTAR_SUMMON_TICKET)
            {
                goodsName = "fourstar_summon_ticket";
            }
            else if (itemID == ItemConstants.GOODS_FIVESTAR_SELECT_SUMMON_TICKET)
            {
                goodsName = "fivestar_select_summon_ticket";
            }
            else if (itemID == ItemConstants.GOODS_FOURSTAR_SELECT_SUMMON_TICKET)
            {
                goodsName = "fourstar_select_summon_ticket";
            }
            else if (itemID == ItemConstants.GOODS_LEGEND_SELECT_SUMMON_TICKET)
            {
                goodsName = "legendary_select_summon_ticket";
            }
            else if (itemID == ItemConstants.GOODS_FRIENDSHIP_POINT)
            {
                goodsName = "friendship_point";
            }
            else if (itemID == ItemConstants.GOODS_MORIA_PIECE)
            {
                goodsName = "moria_piece";
            }
            else if (itemID == ItemConstants.GOODS_KIRKE_PIECE)
            {
                goodsName = "kirke_piece";
            }
            else if (itemID == ItemConstants.GOODS_LEGEND_MORIA_PIECE)
            {
                goodsName = "legend_moria_piece";
            }
            else if (itemID == ItemConstants.GOODS_EVENT_CASH)
            {
                goodsName = "event_goods";
            }
            else if (itemID == ItemConstants.GOODS_EQUIP_CHALLENGE_TICKET)
            {
                goodsName = "mystery_key";
            }
            else if (itemID == ItemConstants.GOODS_DIMENSION_ENERGY)
            {
                goodsName = "energy_of_dimension";
            }
            else if (itemID == ItemConstants.GOODS_DIMENSION_ENERGY_ATTACK)
            {
                goodsName = "dimension_energy_attack";
            }
            else if (itemID == ItemConstants.GOODS_MOON_PIECE)
            {
                goodsName = "piece_of_star";
            }

            return goodsName;
        }

        public static async Task<List<MailBoxObj>> GetMailList(long userID, AbstractDataProvider provider)
        {
            var result = new List<MailBoxObj>();
            var playerMail = await UserManager.GetMail(userID, provider);
            foreach (var mail in playerMail)
            {
                var representativeId = 0;
                var costumeId = 0;
                var senderNickname = "";

                if (mail.SenderId != 0)
                {
                    var sender = await UserManager.GetGameUserByUserID(mail.SenderId, provider);
                    representativeId = sender.RepresentativeId;
                    costumeId = sender.RepresentativeCostumeId;
                    senderNickname = sender.Nickname;
                }

                result.Add(new()
                {
                    Idx = mail.Id,
                    MsgId = mail.DescriptionId,
                    Msg = !string.IsNullOrEmpty(mail.Message) ? mail.Message : null,
                    UserId = mail.UserId,
                    ItemId = mail.ItemId,
                    ItemType = mail.GoodsType,
                    ItemCount = mail.Count,
                    State = mail.State,
                    SenderId = mail.SenderId,
                    MailType = mail.MailType,
                    SenderNickname = senderNickname,
                    MailLimitTime = mail.LimitTime,
                    SenderRepresentativeId = representativeId,
                    ShopId = mail.ShopId,
                    RepresentativeCostumeId = costumeId
                });
            }
            return result;
        }

        public static async Task<List<UserBoosterObj>> GetBoosterList(long userID, AbstractDataProvider provider)
        {
            var result = new List<UserBoosterObj>();
            var boosterData = await UserManager.GetActiveBoosts(userID, provider);
            foreach (var booster in boosterData)
            {
                result.Add(new()
                {
                    BoosterType = booster.BoostType,
                    StartTime = booster.StartTime,
                    EndTime = booster.EndTime
                });
            }
            return result;
        }

        public static long ToShortTimestamp(long timestamp)
        {
            return timestamp / TimeSpan.TicksPerSecond;
        }

        public static long ToLongTimestamp(long timestamp)
        {
            return DateTimeOffset.FromUnixTimeSeconds(timestamp).UtcDateTime.Ticks;
        }

        public static async Task<CharacterObj> GrantCharacterExperience(int characterID, int experience, bool boosted, AbstractDataProvider provider)
        {
            var character = await CharacterManager.GetCharacterByID(characterID, provider);
            var characterDetails = CSVManager.Characters[character.ID];
            var characterGrade = characterDetails.currentGrade;
            if (characterDetails.legendType != 0)
            {
                characterGrade = characterDetails.currentGrade == 5 ? 7 : 8;
            }

            var experienceDetails = CSVManager.CharacterLevels.First(x => x.grade == characterGrade && x.level == character.Level);
            var transcendenceData = CSVManager.UltimateTranscendence.FirstOrDefault(x => x.transLevel == character.TranscendenceLevel);

            var maxLevel = transcendenceData == null ? characterDetails.maxLevel : transcendenceData.maxLevel;

            if (boosted) experience *= 2;

            // increase the character's level each time they reach an exp threshold.
            character.Experience += experience;
            while (character.Experience >= experienceDetails.nextLevelExp)
            {
                // check if the level is maxed for the current grade.
                if (experienceDetails.nextLevelExp == 0)
                {
                    character.Experience = 0;
                    break;
                }

                // increase level, remove required exp
                character.Experience -= experienceDetails.nextLevelExp;
                character.Level += 1;
                experienceDetails = CSVManager.CharacterLevels.First(x => x.grade == characterGrade && x.level == character.Level);
            }

            if (character.Level >= maxLevel)
            {
                character.Level = maxLevel;
                character.Experience = 0;
                await QuestManager.AddQuestProgressWithType(character.OwnerID, 1, provider,
                    conditionMode: QuestConstants.QUEST_CONDITION_GUARDIAN_MAX_LEVEL, conditionType: characterGrade, includeEmptyType: true
                );
            }

            // update
            await CharacterManager.SetCharacterExperience(characterID, character.Level, character.Experience, provider);
            return RequestExtension.CharacterObjFromCharacterInfo(character);
        }

        public static int GetSkillLevel(CharacterInfo character, int index)
        {
            return index switch
            {
                0 => character.Skill1Level,
                1 => character.Skill2Level,
                2 => character.Skill3Level,
                3 => character.Skill4Level,
                4 => character.Skill5Level,
                5 => character.Skill6Level,
                6 => character.Skill7Level,
                _ => 0
            };
        }

        public static void IncreaseSkillLevel(CharacterInfo character, int index)
        {
            switch(index)
            {
                case 0:
                    character.Skill1Level += 1;
                    break;
                case 1:
                    character.Skill2Level += 1;
                    break;
                case 2:
                    character.Skill3Level += 1;
                    break;
                case 3:
                    character.Skill4Level += 1;
                    break;
                case 4:
                    character.Skill5Level += 1;
                    break;
                case 5:
                    character.Skill6Level += 1;
                    break;
                case 6:
                    character.Skill7Level += 1;
                    break;
            }
        }

        public static long GetShopRenewalTimestamp(PurchaseLimitType limit)
        {
            return limit switch
            {
                PurchaseLimitType.DAILY => GetTomorrowTimestamp(),
                PurchaseLimitType.WEEKLY => GetNextWeekTimestamp(),
                PurchaseLimitType.MONTHLY => GetMonthEndTimestamp(),
                PurchaseLimitType.WEEKLY_4 => GetFourthWeekTimestamp(),
                _ => 0
            };
        }

        public static async Task<float> GetLuckBonus(long userID, AbstractDataProvider provider)
        {
            if (!ChainStrikeConfigManager.Instance.LuckSystemEnabled) return 1.0f;

            var baseLuck = 1.0f;

            var bonusLuck = 0.0f;

            var clearedStages = (await DungeonManager.GetStageClearListByUserID(userID, provider))
                .Where(x => CSVManager.DungeonChapters[CSVManager.DungeonStages[x.StageID].chapterId].type == GameConstants.CHAPTER_TYPE_NORMAL_BATTLE)
                .Count(x => x.ClearRank == GameConstants.STAGE_RANK_S);
            bonusLuck += (clearedStages * GameConstants.LUCK_BONUS_PER_S_RANK) / 100.0f;

            var clearedDungeons = (await DungeonManager.GetStageClearListByUserID(userID, provider))
                .Where(x => GameConstants.CHAPTER_TYPE_DUNGEON.Contains(CSVManager.DungeonChapters[CSVManager.DungeonStages[x.StageID].chapterId].type))
                .Count(x => x.ClearRank != 0);
            bonusLuck += (clearedDungeons * GameConstants.LUCK_BONUS_PER_DUNGEON_CLEAR) / 100.0f;

            var normalCronus = await CronusManager.GetBestProgress(userID, 1, provider);
            var hardCronus = await CronusManager.GetBestProgress(userID, 2, provider);
            bonusLuck += (normalCronus?.BestFloor ?? 0 * GameConstants.LUCK_BONUS_PER_CRONUS_NORMAL) / 100.0f;
            bonusLuck += (hardCronus?.BestFloor ?? 0 * GameConstants.LUCK_BONUS_PER_CRONUS_HARD) / 100.0f;

            return baseLuck + bonusLuck;
        }

        public static (int winner, int loser) CalculateRatingChange(double winner, double loser)
        {
            // some sort of very rough ELO implementation, but with inflationary rating gains (more pts gained than lost overall)
            double expectedWinner = 1.0 / (1.0 + Math.Pow(10, (loser - winner) / 400.0));
            double expectedLoser = 1.0 / (1.0 + Math.Pow(10, (winner - loser) / 400.0));

            double ratingGain = GameConstants.PVP_WINNER_K_VALUE * (1.0 - expectedWinner);
            double ratingLoss = GameConstants.PVP_LOSER_K_VALUE * (0.0 - expectedLoser);

            return ((int)ratingGain, (int)ratingLoss);
        }

        public static async Task MakeAcquire(long userID, CHAT_ACQUIRE_TYPE acquireType, CharacterObj character)
        {
            var characterData = CSVManager.Characters[character.ID];
            if (characterData.materialType != 0) return;

            await APIService.SendAcquire(new()
            {
                Message = "alarm",
                ChatType = CHAT_TYPE.ACQUIRE,
                AcquireType = acquireType,
                UserID = userID,
                CharGrade = characterData.currentGrade,
                CharObj = character
            });
        }

        public static async Task MakeAcquire(long userID, CHAT_ACQUIRE_TYPE acquireType, EquipmentInfo equipment)
        {
            await APIService.SendAcquire(new()
            {
                Message = "alarm",
                ChatType = CHAT_TYPE.ACQUIRE,
                AcquireType = acquireType,
                UserID = userID,
                EquipmentObj = equipment.ConvertToObj()
            });
        }

        public static async Task<List<RewardItem>> GetPackageReward(long userID, PackageData package, AbstractDataProvider provider)
        {
            var rewardItemList = new List<RewardItem>();

            for (var quantity = 0; quantity < package.quantity; quantity++)
            {
                
            }

            return rewardItemList;
        }

        public static void MergeRewardList(List<RewardItem> list, List<object>? source, RewardData rewardData)
        {
            if (source != null)
            {
                if (rewardData.type == ItemConstants.GOODS_CHAR)
                {
                    foreach (var obj in source)
                    {
                        list.Add(new()
                        {
                            RewardId = rewardData.id,
                            ItemType = rewardData.type,
                            ItemId = rewardData.output,
                            ItemIndex = -1,
                            RewardItemObjList = new() { obj }
                        });
                    }
                }
                else
                {
                    list.Add(new()
                    {
                        RewardId = rewardData.id,
                        ItemType = rewardData.type,
                        ItemId = rewardData.output,
                        ItemIndex = -1,
                        RewardItemObjList = source
                    });
                }
            }
        }

        public static RewardItem GetMailAsReward(MailInfo source)
        {
            switch(source.GoodsType)
            {
                case ItemConstants.GOODS_CHAR:
                    return new()
                    {
                        RewardId = source.Id,
                        ItemType = source.GoodsType,
                        ItemId = source.ItemId,
                        ItemIndex = -1,
                        RewardItemObjList = new()
                        {
                            new CharacterObj()
                            {
                                UID = -1,
                                ID = source.ItemId,
                                InsertTime = 0
                            }
                        }
                    };
                case ItemConstants.GOODS_ITEM:
                    return new()
                    {
                        RewardId = source.Id,
                        ItemType = source.GoodsType,
                        ItemId = source.ItemId,
                        ItemIndex = -1,
                        RewardItemObjList = new()
                        {
                            new RewardItem.Object()
                            {
                                ItemId = source.ItemId,
                                Count = source.Count
                            }
                        }
                    };
                case ItemConstants.GOODS_EQUIPMENT:
                    return new()
                    {
                        RewardId = source.Id,
                        ItemType = source.GoodsType,
                        ItemId = source.ItemId,
                        ItemIndex = -1,
                        RewardItemObjList = new()
                        {
                            new EquipmentObj()
                            {
                                OwnerID = 0,
                                UID = -1,
                                ID = source.ItemId,
                                InsertTime = 0
                            }
                        }
                    };
                case ItemConstants.GOODS_COSTUME:
                    return new()
                    {
                        RewardId = source.Id,
                        ItemType = source.GoodsType,
                        ItemId = source.ItemId,
                        ItemIndex = -1,
                        RewardItemObjList = new()
                        {
                            new CharacterCostumeObj()
                            {
                                Uid = -1,
                                Id = source.ItemId,
                                InsertTime = 0
                            }
                        }
                    };
                default:
                    return new()
                    {
                        RewardId = source.Id,
                        ItemType = source.GoodsType,
                        ItemId = source.ItemId,
                        ItemIndex = -1,
                        RewardItemObjList = new()
                        {
                            new RewardItem.Object()
                            {
                                ItemId = source.GoodsType,
                                Count = source.Count
                            }
                        }
                    };
            }
        }
    }
}