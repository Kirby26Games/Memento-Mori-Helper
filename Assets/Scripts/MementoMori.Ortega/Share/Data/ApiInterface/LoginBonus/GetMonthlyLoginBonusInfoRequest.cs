using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.LoginBonus
{
	[OrtegaApi("loginBonus/getMonthlyLoginBonusInfo", true, false)]
	[MessagePackObject(true)]
	public class GetMonthlyLoginBonusInfoRequest : ApiRequestBase
	{
		public GetMonthlyLoginBonusInfoRequest()
		{
		}
	}
}
