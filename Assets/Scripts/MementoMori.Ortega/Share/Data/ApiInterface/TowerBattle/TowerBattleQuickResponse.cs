using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using MementoMori.Ortega.Share.Data.Battle.Result;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.TowerBattle
{
    [MessagePackObject(true)]
    public class TowerBattleQuickResponse : ApiResponseBase, IUserSyncApiResponse
    {
        public List<BattleReward> BattleRewardList { get; set; }

        public BattleRewardResult BattleRewardResult { get; set; }

        public UserSyncData UserSyncData { get; set; }
    }
}