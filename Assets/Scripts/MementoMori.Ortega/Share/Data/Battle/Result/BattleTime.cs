using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.Battle.Result
{
    [MessagePackObject(true)]
    public class BattleTime
    {
        public long StartBattle { get; set; }

        public long EndBattle { get; }

        public long TotalCommand { get; set; }

        public long TotalCommandOrMinBattleTime { get; set; }

        public BattleTime()
        {
        }
    }
}