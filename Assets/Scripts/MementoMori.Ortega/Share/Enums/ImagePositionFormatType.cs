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
	[Description("画像位置フォーマット")]
	public enum ImagePositionFormatType
	{
		[Description("不明")]
		None,
		[Description("時空の洞窟イベント")]
		DungeonBattleEvent,
		[Description("神殿イベント")]
		LocalRaidEvent,
        [Description("ギルドレイドイベント")]
        GuildRaidEvent
	}
}
