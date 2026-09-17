using System.Collections.Generic;

namespace CSPS.Data.DBO
{
    public class ObjectBuffInfo
    {
        public long UserID { get; set; }
        public int ID { get; set; }
        public int Level { get; set; } = 1;

        public static Dictionary<int, ObjectBuffInfo> FromList(List<ObjectBuffInfo> list)
        {
            var result = new Dictionary<int, ObjectBuffInfo>();
            foreach(var buff in list)
            {
                result[buff.ID] = buff;
            }
            return result;
        }
    }
}