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
	[Description("時空の洞窟 加護レアリティ")]
	public enum DungeonBattleRelicRarityType
	{
		None,
		[Description("R")]
		R,
		[Description("SR")]
		SR,
		[Description("SSR")]
		SSR
	}
}
