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
	[Description("貢献メダルタイプ")]
	public enum ActivityMedalType
	{
		[Description("デイリー")]
		Daily = 1,
		[Description("ウィークリー")]
		Weekly,
		[Description("初心者ミッション")]
		Beginner,
		[Description("課金ミッション")]
		Currency,
		[Description("期間限定")]
		Limited,
		[Description("ギルド")]
		Guild,
		[Description("コラボ")]
		Collab,
		[Description("コラボ2")]
		Collab2
	}
}
