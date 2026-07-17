using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.ComponentModel;

namespace MementoMori.Ortega.Share.Enums
{
	public enum RentalRaidRankingServerType
	{
		None,
		[Description("ワールドランキング")]
		World,
		[Description("サーバーランキング")]
		Server
	}
}
