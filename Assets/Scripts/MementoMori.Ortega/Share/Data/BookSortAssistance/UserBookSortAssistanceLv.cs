using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.BookSortAssistance
{
	[MessagePackObject(true)]
	public class UserBookSortAssistanceLv
	{
		public long AssistanceLv { get; set; }

		public long DispatchCount { get; set; }
	}
}
