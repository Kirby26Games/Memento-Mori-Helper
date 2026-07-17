using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using MementoMori.Ortega.Share.Data.GuildRaid;
using MementoMori.Ortega.Share.Data.Item;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.GuildRaid
{
	[MessagePackObject(true)]
	public class GiveGuildRaidWorldRewardItemResponse : ApiResponseBase, IUserSyncApiResponse
	{
		public List<UserItem> RewardItems{ get; set; }

        public long TotalWorldDamage { get; set; }

        public List<WorldRewardInfo> WorldRewardInfos { get; set; }

		public UserSyncData UserSyncData{ get; set; }
	}
}
