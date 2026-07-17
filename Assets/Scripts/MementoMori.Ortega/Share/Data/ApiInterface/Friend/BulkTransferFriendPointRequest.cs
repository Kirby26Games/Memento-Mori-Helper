using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.Friend
{
	[MessagePackObject(true)]
	[OrtegaApi("friend/bulkTransferFriendPoint", true, false)]
	public class BulkTransferFriendPointRequest : ApiRequestBase
	{
		public BulkTransferFriendPointRequest()
		{
		}
	}
}
