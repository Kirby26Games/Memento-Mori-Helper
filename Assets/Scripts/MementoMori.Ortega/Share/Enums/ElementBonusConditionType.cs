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
	[Description("属性条件タイプ")]
	public enum ElementBonusConditionType
	{
		[Description("4属性+天")]
		Default,
		[Description("冥属性")]
		Dark
	}
}
