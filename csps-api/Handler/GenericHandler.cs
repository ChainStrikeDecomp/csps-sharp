using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Shared;
using System;

namespace CSPS.Handler
{
    public abstract class GenericHandler<Request, Response>
        where Request : GenericRequestParams, new()
        where Response : GenericResponseParams, new()
    {
        // if this were c#11, this could be static abstract...
        public abstract Task<AbstractResponse<Response>> HandleRequest(AbstractRequest<Request> request, AbstractDataProvider provider);
    }
}