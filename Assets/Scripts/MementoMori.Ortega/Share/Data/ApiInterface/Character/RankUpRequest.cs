using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using MementoMori.Ortega.Share.Data.Character;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.Character
{
	[MessagePackObject(true)]
	[OrtegaApi("character/rankUp", true, false)]
	public class RankUpRequest : ApiRequestBase
	{
		public List<CharacterRankUpMaterialInfo> RankUpList { get; set; }
	}
}
