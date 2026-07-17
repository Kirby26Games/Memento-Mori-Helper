using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MementoMori.Ortega.Share.Enums;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.Gacha
{
	[MessagePackObject(true)]
	[OrtegaApi("gacha/changeGachaRelic", true, false)]
	public class ChangeGachaRelicRequest : ApiRequestBase
	{
		public GachaRelicType GachaRelicType { get; set; }
	}
}
