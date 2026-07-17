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
	[OrtegaApi("battle/getLegendLeagueInfo", true, false)]
	public class GetLegendLeagueInfoRequest : ApiRequestBase
	{
		public bool IsRankingTab { get; set; }
	}
}
