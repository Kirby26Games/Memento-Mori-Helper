using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
namespace MementoMori.Ortega.Common.Enums
{
	public enum NotificationMessageType
	{
		LocalRaidBattleReady,
		LocalRaidBattleStart,
		LocalRaidBattleInvitaion,
		LocalRaidBattleJoin,
		LocalRaidBattleDismiss,
		LocalRaidBattleRefuse,
		LocalRaidBattleError
	}
}
