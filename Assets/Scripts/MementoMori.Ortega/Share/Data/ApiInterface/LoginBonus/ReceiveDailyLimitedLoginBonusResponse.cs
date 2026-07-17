using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using MementoMori.Ortega.Share.Data.Item;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.LoginBonus
{
    [MessagePackObject(true)]
    public class ReceiveDailyLimitedLoginBonusResponse : ApiResponseBase, IUserSyncApiResponse
    {
        public List<LimitedLoginBonusRewardItem> RewardItemList { get; set; }
        
        public List<long> ReceivedSwitchingDailyRewardIdList { get; set; }

        public UserSyncData UserSyncData { get; set; }
    }
}