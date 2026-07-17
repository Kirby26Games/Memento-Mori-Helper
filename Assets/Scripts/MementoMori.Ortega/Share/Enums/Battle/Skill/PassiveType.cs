using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.ComponentModel;

namespace MementoMori.Ortega.Share.Enums.Battle.Skill
{
	[Description("パッシブスキル種別")]
	public enum PassiveType
	{
		[Description("なし")]
		None,
		[Description("キャラパッシブタイプ")]
		EachUnit,
		[Description("チームパッシブタイプ")]
		Team
	}
}
