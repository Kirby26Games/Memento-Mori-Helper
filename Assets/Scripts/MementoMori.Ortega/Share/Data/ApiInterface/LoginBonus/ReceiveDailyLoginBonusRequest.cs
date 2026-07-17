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
	[MessagePackObject(true)]
	[OrtegaApi("loginBonus/receiveDailyLoginBonus", true, false)]
	public class ReceiveDailyLoginBonusRequest : ApiRequestBase
	{
		public int ReceiveDay
		{
			get;
			set;
		}

		public ReceiveDailyLoginBonusRequest()
		{
		}
	}
}
