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
	[Description("レジェンドリーグ階級の種類")]
	public enum LegendLeagueClassType
	{
		None,
		[Description("シュバリエ")]
		Chevalier,
		[Description("パラディン")]
		Paladin,
		[Description("デューク")]
		Duke,
		[Description("ロイヤルランク")]
		Royal,
		[Description("レジェンドランク")]
		Legend,
		[Description("ワールド・ルーラー")]
		WorldRuler
	}
}
