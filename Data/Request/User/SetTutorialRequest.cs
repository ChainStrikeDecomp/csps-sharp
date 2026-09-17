namespace CSPS.Data.Request
{
    public class SetTutorialRequest : GenericRequestParams
    {
        public long UserId { get; set; }
        public List<int> TutorialIdList { get; set; }
        public int Order { get; set; }
    }
}