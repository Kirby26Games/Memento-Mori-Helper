using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
namespace MementoMori.Ortega.Common.Enums
{
	public enum AppNotificationType
	{
		AutoBattle = 1,
		LocalRaid,
		BattleLeagueReward,
		OneWeekLimitedPack,
		GvgProclaim,
		GvgBattle,
		GuildChat = 1001,
		Chat,
		GuildRaid
	}
}
