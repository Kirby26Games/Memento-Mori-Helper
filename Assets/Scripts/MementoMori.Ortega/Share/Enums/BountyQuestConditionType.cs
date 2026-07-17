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
	[Description("懸賞カウンター条件タイプ")]
	public enum BountyQuestConditionType
	{
		[Description("属性")]
		Element,
		[Description("レアリティ")]
		Rarity
	}
}
