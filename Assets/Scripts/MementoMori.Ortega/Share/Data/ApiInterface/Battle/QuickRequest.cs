using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MementoMori.Ortega.Share.Enums;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.Battle
{
	[MessagePackObject(true)]
	[OrtegaApi("battle/quick", true, false)]
	public class QuickRequest : ApiRequestBase
	{
		public QuestQuickExecuteType QuestQuickExecuteType
		{
			get;
			set;
		}

		public int QuickCount
		{
			get;
			set;
		}

		public QuickRequest()
		{
		}
	}
}
