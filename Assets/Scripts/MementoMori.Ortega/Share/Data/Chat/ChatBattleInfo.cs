using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.Chat
{
	[MessagePackObject(false)]
	public class ChatBattleInfo
	{
		[Key(0)]
		public ChatBattlePropertyInfo ChatBattlePropertyInfo { get; set; }

		[Key(1)]
		public List<ChatBattlePartyInfo> ChatBattlePartyInfoList { get; set; }
	}
}
