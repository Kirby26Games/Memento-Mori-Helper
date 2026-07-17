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
	[Description("武具継承項目")]
	public enum EquipmentInheritanceType
	{
		[Description("None")]
		None,
		[Description("強化Lv")]
		ReinforcementLv,
		[Description("魔装Lv")]
		MatchlessSacredTreasureLv,
		[Description("聖装LV")]
		LegendSacredTreasureLv,
		[Description("ルーン")]
		Sphere
	}
}
