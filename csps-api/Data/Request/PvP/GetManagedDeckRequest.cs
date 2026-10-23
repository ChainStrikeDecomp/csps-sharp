using System;
using System.Collections.Generic;

namespace CSPS.Data.Request
{
    public class GetManagedDeckRequest : GenericRequestParams
    {
        public int ChapterID { get; set; }
    }
}