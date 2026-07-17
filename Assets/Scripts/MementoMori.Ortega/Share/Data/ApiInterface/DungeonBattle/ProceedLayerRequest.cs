using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MementoMori.Ortega.Share.Enums;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.DungeonBattle
{
	[MessagePackObject(true)]
	[OrtegaApi("dungeonBattle/proceedLayer", true, false)]
	public class ProceedLayerRequest : ApiRequestBase, IDungeonBattleRequest
	{
		public DungeonBattleDifficultyType DungeonDifficultyType
		{
			get;
			set;
		}

		public long CurrentTermId
		{
			get;
			set;
		}

		public ProceedLayerRequest()
		{
		}
	}
}
