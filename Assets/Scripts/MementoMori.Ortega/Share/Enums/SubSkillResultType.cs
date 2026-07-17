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
	[Description("サブスキルリザルトの種類")]
	public enum SubSkillResultType
	{
		
		[Description("なし")]
		None,
		[Description("ダメージ")]
		Damage,
		[Description("効果")]
		Effect,
		[Description("パッシブ")]
		Passive,
		[Description("臨時処理")]
		Temp
	}
}
