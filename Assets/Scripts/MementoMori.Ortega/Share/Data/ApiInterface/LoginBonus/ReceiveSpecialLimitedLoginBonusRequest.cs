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
	[OrtegaApi("loginBonus/receiveSpecialLimitedLoginBonus", true, false)]
	public class ReceiveSpecialLimitedLoginBonusRequest : ApiRequestBase
	{
		public long LimitedLoginBonusId
		{
			get;
			set;
		}

		public ReceiveSpecialLimitedLoginBonusRequest()
		{
		}
	}
}
