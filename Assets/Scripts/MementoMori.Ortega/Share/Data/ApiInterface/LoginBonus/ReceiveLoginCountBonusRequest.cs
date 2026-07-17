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
	[OrtegaApi("loginBonus/receiveLoginCountBonus", true, false)]
	public class ReceiveLoginCountBonusRequest : ApiRequestBase
	{
		public int ReceiveDayCount
		{
			get;
			set;
		}

		public ReceiveLoginCountBonusRequest()
		{
		}
	}
}
