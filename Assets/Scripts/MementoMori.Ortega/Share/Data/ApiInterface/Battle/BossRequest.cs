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
	[OrtegaApi("battle/boss", true, false)]
	[MessagePackObject(true)]
	public class BossRequest : ApiRequestBase
	{
		public long QuestId { get; set; }
	}
}
