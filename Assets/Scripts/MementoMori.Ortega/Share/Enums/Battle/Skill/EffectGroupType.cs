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
	[Description("バフ・デバフ効果グループ種別")]
	public enum EffectGroupType
	{
		[Description("なし")]
		None,
		[Description("スタン")]
		Stun
	}
}
