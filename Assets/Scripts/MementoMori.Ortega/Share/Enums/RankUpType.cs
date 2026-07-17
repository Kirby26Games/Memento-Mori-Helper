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
	[Description("ランクアップ·タイプ")]
	public enum RankUpType
	{
		[Description("None")]
		None,
		[Description("同一属性")]
		ElementType,
		[Description("同じキャラクターID")]
		SameName
	}
}
