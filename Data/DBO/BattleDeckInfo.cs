using Newtonsoft.Json;

namespace CSPS.Data.DBO
{
    public class BattleDeckInfo
    {
        public int DeckID { get; set; }
        public BattleDeckType DeckType { get; set; }
        public int ChapterID { get; set; }
        public long UserID { get; set; }
    }

    public class BattleDeckPlacementInfo
    {
        public int DeckID { get; set; }
        public int CharacterID { get; set; }
        public EPvPCharacterType CharacterType { get; set; }
        public int xLocation { get; set; }
        public int yLocation { get; set; }
        public bool IsLeader { get; set; }
    }

    public enum EPvPCharacterType
    {
        NONE = -1,
        CHARACTER = 0,
        NEXUS = 1
    }

    public enum BattleDeckType 
    { 
        PVP_DEFENSE = 0,
        PVP_OFFENSE = 1,
        GAME_CHAPTER = 2
    }
}