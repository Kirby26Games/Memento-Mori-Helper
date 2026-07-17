using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.BountyQuest
{
	[MessagePackObject(true)]
	[OrtegaApi("bountyQuest/getList", true, false)]
	public class GetListRequest : ApiRequestBase
	{
		public GetListRequest()
		{
		}
	}
}
