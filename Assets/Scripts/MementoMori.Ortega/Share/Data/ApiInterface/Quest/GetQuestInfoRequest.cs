using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.Quest
{
    [MessagePackObject(true)]
    [OrtegaApi("quest/getQuestInfo ", true, false)]
    public class GetQuestInfoRequest : ApiRequestBase
    {
        public long TargetQuestId { get; set; }
    }
}