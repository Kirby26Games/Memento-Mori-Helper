using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using MementoMori.Ortega.Share.Data.GuildTower;
using MementoMori.Ortega.Share.Enums;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.GuildTower
{
	[MessagePackObject(true)]
	public class GetReinforcementJobDataResponse : ApiResponseBase
	{
		public Dictionary<JobFlags, List<GuildTowerReinforcementJobRankingData>> RankingDataListMap { get; set; }

		public List<GuildTowerReinforcementJobData> ReinforcementJobDataList { get; set; }
	}
}
