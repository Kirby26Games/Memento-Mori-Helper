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
	[Description("ミッションパスタイプ")]
	public enum MissionPassType
	{
		[Description("なし")]
		None,
		[Description("デイリーミッションとウィークリーミッションの貢献メダル")]
		DailyAndWeeklyMissionActivityMedal
	}
}
