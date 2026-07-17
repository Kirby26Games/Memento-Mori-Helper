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
	[Description("時差グループ")]
	public enum TimeServerType
	{
		None,
		[Description("日本")]
		JP,
		[Description("韓国")]
		KR,
		[Description("アジア")]
		Asia,
		[Description("アメリカ")]
		US,
		[Description("ヨーロッパ")]
		EU,
		[Description("グローバル")]
		Global
	}
}
