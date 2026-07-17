using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.PopularityVote
{
	[MessagePackObject(true)]
	public class PastChampionCharacter
	{
		public long CharacterId { get; set; }

		public int EventNo { get; set; }

		public List<long> SubDisplayCharacterIdList { get; set; }
	}
}
