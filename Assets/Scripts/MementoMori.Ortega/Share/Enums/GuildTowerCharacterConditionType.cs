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
	public enum GuildTowerCharacterConditionType
	{
		[Description("健康")]
		None,
		[Description("疲労(小)")]
		FatigueSmall,
		[Description("疲労(大)")]
		FatigueLarge
	}
}
