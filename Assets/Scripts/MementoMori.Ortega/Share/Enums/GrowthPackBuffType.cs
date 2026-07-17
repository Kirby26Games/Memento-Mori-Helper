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
	[Description("成長パックバフタイプ")]
	public enum GrowthPackBuffType
	{
		[Description("放置バトル")]
		Auto = 1,
		[Description("バトルリーグ")]
		BattleLeague,
		[Description("ギルドレイド")]
		GuildRaid
	}
}
