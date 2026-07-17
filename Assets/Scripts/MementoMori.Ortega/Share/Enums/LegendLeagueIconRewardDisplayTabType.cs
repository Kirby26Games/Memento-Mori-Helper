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
	[Description("ジェンドリーグアイコン報酬表示タブタイプ")]
	public enum LegendLeagueIconRewardDisplayTabType
	{
		[Description("期間限定タブ")]
		Limited = 1,
		[Description("常設タブ")]
		Permanent
	}
}
