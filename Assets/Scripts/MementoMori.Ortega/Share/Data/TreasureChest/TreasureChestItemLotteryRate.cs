using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.TreasureChest
{
	[MessagePackObject(true)]
	public class TreasureChestItemLotteryRate
	{
		public double LotteryRate { get; set; }

		public bool IsCeilingTarget { get; set; }

		public TreasureChestReward TreasureChestReward { get; set; }
	}
}
