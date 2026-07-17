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
    [OrtegaApi("quest/mapInfo", true, false)]
    public class MapInfoRequest : ApiRequestBase
    {
        public bool IsUpdateOtherPlayerInfo { get; set; }
    }
}