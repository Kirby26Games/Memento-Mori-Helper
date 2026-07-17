using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.Debug
{
	[MessagePackObject(true)]
	[OrtegaApi("debug/setVipLevel", true, false)]
	public class SetVipLevelRequest : ApiRequestBase
	{
		public long VipLevel { get; set; }
	}
}
