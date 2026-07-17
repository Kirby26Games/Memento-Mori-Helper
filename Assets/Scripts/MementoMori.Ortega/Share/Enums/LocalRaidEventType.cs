using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.ComponentModel;

namespace MementoMori.Ortega.Share.Enums
{
	public enum LocalRaidEventType
	{
		[Description("なし")]
		None,
		[Description("クエスト追加イベント")]
		PlusQuest,
		[Description("全日開催イベント")]
		FullOpen
	}
}
