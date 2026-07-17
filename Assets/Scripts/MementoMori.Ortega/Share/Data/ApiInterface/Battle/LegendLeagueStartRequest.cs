using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.Battle
{
	[MessagePackObject(true)]
	[OrtegaApi("battle/legendLeagueStart", true, false)]
	public class LegendLeagueStartRequest : ApiRequestBase
	{
		public long RivalPlayerId { get; set; }
	}
}
