using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class CheckPatchResponse : AbstractResponse
    {
        public override Dictionary<string, object> SpecificToObject()
        {
            return new();
        }
    }
}