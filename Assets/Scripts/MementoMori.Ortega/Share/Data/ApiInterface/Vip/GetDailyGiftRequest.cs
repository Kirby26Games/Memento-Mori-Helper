using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.Vip
{
	[OrtegaApi("vip/getDailyGift", true, false)]
	[MessagePackObject(true)]
	public class GetDailyGiftRequest : ApiRequestBase
	{
		public GetDailyGiftRequest()
		{
		}
	}
}
