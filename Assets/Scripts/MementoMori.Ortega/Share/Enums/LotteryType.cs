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
	[Description("抽選タイプ")]
	public enum LotteryType
	{
		[Description("確率")]
		Percent,
		[Description("比率")]
		Weight
	}
}
