using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.Auth
{
    [MessagePackObject(true)]
    [OrtegaAuth("auth/getServerHost", true, false)]
    public class GetServerHostRequest : ApiRequestBase
    {
        public long WorldId { get; set; }

        public GetServerHostRequest()
        {
        }
    }
}