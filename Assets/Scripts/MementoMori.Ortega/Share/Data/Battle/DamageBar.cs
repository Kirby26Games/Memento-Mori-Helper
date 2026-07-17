using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.Battle
{
	[MessagePackObject(true)]
	public class DamageBar
	{
		public int DamageBarCount { get; set; }

		public long DamageBarMaxValue { get; set; }
	}
}
