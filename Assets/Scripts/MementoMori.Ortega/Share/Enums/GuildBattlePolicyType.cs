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
	public enum GuildBattlePolicyType
	{
		[Description("指定なし")]
		None,
		[Description("自由参加")]
		Freely,
		[Description("気軽に参加")]
		Leisurely,
		[Description("上位を狙う")]
		Seriously
	}
}
