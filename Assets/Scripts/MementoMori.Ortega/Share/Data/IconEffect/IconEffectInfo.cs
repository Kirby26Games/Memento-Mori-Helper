using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.IconEffect
{
	[MessagePackObject(true)]
	public class IconEffectInfo
	{
		public long IconId { get; set; }

		public long IconEffectId { get; set; }
	}
}
