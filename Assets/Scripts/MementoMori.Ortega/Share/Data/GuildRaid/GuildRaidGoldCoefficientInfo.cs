using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.GuildRaid
{
	[MessagePackObject(true)]
	public class GuildRaidGoldCoefficientInfo
	{
		public long AdditiveCoefficient { get; set; }

		public long DivisionCoefficient { get; set; }
	}
}
