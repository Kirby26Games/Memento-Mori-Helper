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
	public enum RentalRaidRankingFetchType
	{
		None,
		[Description("前半レイド")]
		FirstHalf,
		[Description("後半レイド")]
		SecondHalf
	}
}
