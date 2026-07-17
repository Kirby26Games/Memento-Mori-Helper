using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.PopularityVote
{
	[MessagePackObject(true)]
	public class PopularityVoteRewardInfo
	{
		public long GoalVoteCount { get; set; }

		public bool IsReceived { get; set; }
	}
}
