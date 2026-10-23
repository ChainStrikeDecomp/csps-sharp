using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSPS.Data.Game;

public class CollectionRangeObj
{
    public long UserId { get; set; }
    public int CharGroupId { get; set; }
    public List<int> CollectionRange { get; set; }
}