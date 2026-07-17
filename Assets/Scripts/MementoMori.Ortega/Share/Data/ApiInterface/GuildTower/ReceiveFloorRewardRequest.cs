using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.GuildTower
{
	[MessagePackObject(true)]
	[OrtegaApi("guildTower/receiveFloorReward", true, false)]
	public class ReceiveFloorRewardRequest : ApiRequestBase
	{
		public List<long> FloorRewardMBIdList { get; set; }
	}
}
