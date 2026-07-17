using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.Gacha
{
	[OrtegaApi("gacha/draw", true, false)]
	[MessagePackObject(true)]
	public class DrawRequest : ApiRequestBase
	{
		public long GachaButtonId { get; set; }
	}
}
