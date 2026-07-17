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
	[OrtegaApi("battle/rewardAutoBattle", true, false)]
	[MessagePackObject(true)]
	public class RewardAutoBattleRequest : ApiRequestBase
	{
		public RewardAutoBattleRequest()
		{
		}
	}
}
