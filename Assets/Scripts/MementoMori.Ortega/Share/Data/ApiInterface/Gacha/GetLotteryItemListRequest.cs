using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.Gacha
{
	[MessagePackObject(true)]
	[OrtegaApi("gacha/getLotteryItemList", true, false)]
	public class GetLotteryItemListRequest : ApiRequestBase
	{
		public long GachaButtonId { get; set; }
	}
}
