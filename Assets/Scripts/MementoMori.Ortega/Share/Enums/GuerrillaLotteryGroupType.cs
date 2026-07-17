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
	[Description("ゲリラクエスト抽選グループ")]
	public enum GuerrillaLotteryGroupType
	{
		[Description("None")]
		None,
		[Description("グループA")]
		A,
		[Description("グループB")]
		B
	}
}
