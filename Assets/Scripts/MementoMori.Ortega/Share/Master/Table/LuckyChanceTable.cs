using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MementoMori.Ortega.Share.Master.Data;

namespace MementoMori.Ortega.Share.Master.Table
{
	public class LuckyChanceTable : TableBase<LuckyChanceMB>
	{
		public LuckyChanceMB GetByInTime(OrtegaTimeManager timeManager)
		{
			return null;
		}

		public LuckyChanceMB GetByInInputFormTime(OrtegaTimeManager timeManager)
		{
			return null;
		}

		public LuckyChanceMB GetByEndEventInputFormTime(OrtegaTimeManager timeManager)
		{
			return null;
		}
	}
}
