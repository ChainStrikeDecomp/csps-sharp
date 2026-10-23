using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.DBO;

public class CronusCreditInfo
{
    public int SeasonID { get; set; }
    public int StageID { get; set; }
    public long FirstUser { get; set; }
    public string FirstUserName { get; set; }
}
