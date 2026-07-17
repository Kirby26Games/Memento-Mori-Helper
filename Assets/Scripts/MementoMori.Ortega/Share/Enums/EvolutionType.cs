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
	[Description("武具進化の種類")]
	public enum EvolutionType
	{
		[Description("レベル最大値上昇")]
		ReinforcementLevelMaximumUp,
		[Description("レアリティ上昇")]
		RarityUp
	}
}
