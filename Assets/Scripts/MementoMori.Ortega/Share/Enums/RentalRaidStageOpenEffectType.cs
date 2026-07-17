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
	public enum RentalRaidStageOpenEffectType
	{
		None,
		[Description("前半レイド(ステージ2)")]
		FirstHalfBoss,
		[Description("後半ノーマル(ステージ3)")]
		SecondHalfNormal,
		[Description("後半レイド(ステージ4)")]
		SecondHalfBoss
	}
}
