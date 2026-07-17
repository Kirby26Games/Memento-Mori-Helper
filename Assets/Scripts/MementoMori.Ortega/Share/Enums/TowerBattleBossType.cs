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
	[Description("TowerBattleのボスのタイプ")]
	public enum TowerBattleBossType
	{
		[Description("通常ボス")]
		NormalBoss,
		[Description("中ボス")]
		StrongBoss,
		[Description("大ボス")]
		StrongestBoss
	}
}
