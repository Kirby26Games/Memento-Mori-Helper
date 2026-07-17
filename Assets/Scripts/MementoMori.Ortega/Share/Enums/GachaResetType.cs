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
	[Description("ガチャリセットタイプ")]
	public enum GachaResetType
	{
		[Description("リセット無し")]
		None,
		[Description("毎日4:00")]
		Daily,
		[Description("毎週月曜4:00")]
		Weekly
	}
}
