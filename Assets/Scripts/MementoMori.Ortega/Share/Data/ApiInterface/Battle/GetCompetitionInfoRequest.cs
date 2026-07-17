using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.Battle
{
[MessagePackObject(true)]
[OrtegaApi("badge/getCompetitionInfo", true, false)]
public class GetCompetitionInfoRequest : ApiRequestBase
{
}
}
