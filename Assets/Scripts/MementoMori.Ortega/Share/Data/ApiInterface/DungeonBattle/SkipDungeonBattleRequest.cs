using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.DungeonBattle
{
	[MessagePackObject(true)]
	[OrtegaApi("dungeonBattle/skipBattle", true, false)]
	public class SkipDungeonBattleRequest : ApiRequestBase, IDungeonBattleRequest
	{
		public long CurrentTermId { get; set; }
	}
}
