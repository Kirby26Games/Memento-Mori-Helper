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
	[OrtegaApi("dungeonBattle/useRecoveryItem", true, false)]
	public class UseRecoveryItemRequest : ApiRequestBase, IDungeonBattleRequest
	{
		public long CurrentTermId { get; set; }
	}
}
