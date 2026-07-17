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
	[Description("ヘルプ付加情報タイプ")]
	public enum HelpParameterType
	{
		[Description("無し")]
		None,
		[Description("所属するワールド")]
		BelongingWorlds,
		[Description("ギルドバトル最小配置数")]
		GuildBattleMinPlacement,
		[Description("グランドバトル最小配置数")]
		GrandBattleMinPlacement,
		[Description("人気投票期間情報")]
		PopularityVoteTimeInfo,
		[Description("グランドバトルの開催が月2回かどうかを表示")]
		GrandBattleMonthlyOpenCount
	}
}
