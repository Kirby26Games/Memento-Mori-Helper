using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.LoginBonus
{
    [MessagePackObject(true)]
    public class GetLimitedLoginBonusInfoResponse : ApiResponseBase
    {
        public long EndLocalTimeStamp { get; set; }

        public bool IsReceivedSpecialReward { get; set; }

        public List<int> ReceivedDateList { get; set; }

        public int TotalLoginCount { get; set; }
        
        public List<long> ReceivedSwitchingDailyRewardIdList { get; set; }
    }
}