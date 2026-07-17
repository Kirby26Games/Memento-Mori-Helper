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
	[Description("アクティブスキル種別")]
	public enum ActiveSkillType
	{
		[Description("通常攻撃")]
		NormalSkill,
		[Description("スキル1")]
		ActiveSkill1,
		[Description("スキル2")]
		ActiveSkill2
	}
}
