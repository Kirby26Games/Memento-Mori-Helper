using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MementoMori.Ortega.Share.Data.Item;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.Gvg
{
	[MessagePackObject(true)]
	public class CastleRewardInfo
	{
		public long CastleId { get; set; }

		public List<UserItem> LotteryRewardList { get; set; }
	}
}
