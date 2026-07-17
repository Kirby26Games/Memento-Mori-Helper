using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.Friend
{
	[MessagePackObject(true)]
	[OrtegaApi("friend/bulkApplyFriends", true, false)]
	public class BulkApplyFriendsRequest : ApiRequestBase
	{
		public List<long> TargetPlayerIdList { get; set; }
	}
}
