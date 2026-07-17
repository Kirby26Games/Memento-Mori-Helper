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
	[OrtegaApi("friend/replyAllFriend", true, false)]
	public class ReplyAllFriendRequest : ApiRequestBase
	{
		public bool IsApproval { get; set; }
	}
}
