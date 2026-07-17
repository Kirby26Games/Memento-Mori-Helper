using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.Ranking
{
	[MessagePackObject(true)]
	[OrtegaApi("ranking/receiveAchieveRankingReward", true, false)]
	public class ReceiveAchieveRankingRewardRequest : ApiRequestBase
	{
		public long AchieveRankingRewardMBId { get; set; }
	}
}
