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
	[Description("時空の洞窟 マス状態")]
	public enum DungeonBattleGridState
	{
		[Description("すべて完了し、次のマスに進むことができる")]
		Done,
		[Description("選択した")]
		Selected,
		[Description("報酬が未受け取り")]
		Reward,
		[Description("スキップ時のミステリーショップ")]
		SkipShop
	}
}
