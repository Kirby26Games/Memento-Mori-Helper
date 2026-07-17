using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.ComponentModel;
using MementoMori.Ortega.Share.Enums.Battle.Skill;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.Battle
{
	[MessagePackObject(true)]
	public class PassiveSkillTypeInfo
	{
		[Description("パッシブタイプ")]
		public PassiveType PassiveType
		{
			get;
			set;
		}

		[Description("パッシブスキルID")]
		public long PassiveSkillId
		{
			get;
			set;
		}

		public PassiveSkillTypeInfo()
		{
		}
	}
}
