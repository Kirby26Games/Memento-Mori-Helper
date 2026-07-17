using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MessagePack;

namespace MementoMori.Ortega.Share.Data
{
	[MessagePackObject(true)]
	public class WinningLotteryCoefficient
	{
		public int CellThreshold { get; set; }

		public int Coefficient { get; set; }
	}
}
