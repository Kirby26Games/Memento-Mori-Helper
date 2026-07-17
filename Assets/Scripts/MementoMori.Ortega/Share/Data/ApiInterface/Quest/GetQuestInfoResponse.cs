using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MementoMori.Ortega.Share.Data.Battle;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.Quest
{
    [MessagePackObject(true)]
    public class GetQuestInfoResponse : ApiResponseBase
    {
        public BossBattleInfo TargetBossBattleInfo { get; set; }
    }
}