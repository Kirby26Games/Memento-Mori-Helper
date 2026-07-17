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
	public class TreasureChestItemLotteryRateListInfo
	{
		public int CeilingCount { get; set; }

		public List<TreasureChestItemLotteryRate> LotteryRateList { get; set; }

		public long TreasureChestItemId { get; set; }
	}
}
