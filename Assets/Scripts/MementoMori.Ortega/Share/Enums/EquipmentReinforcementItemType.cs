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
	[Description("武具強化アイテムのタイプ")]
	public enum EquipmentReinforcementItemType
	{
		[Description("強化石")]
		ReinforcedStone = 1,
		[Description("強化結晶")]
		ReinforcedCrystal
	}
}
