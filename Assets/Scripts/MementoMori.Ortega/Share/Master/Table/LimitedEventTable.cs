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
	public class LimitedEventTable : TableBase<LimitedEventMB>
	{
		// public bool IsInTime(LimitedEventType limitedEventType, OrtegaTimeManager timeManager)
		// {
		// 	int num = 0;
		// 	bool flag;
		// 	if (!flag)
		// 	{
		// 		num++;
		// 	}
		// 	return true;
		// }

		public LimitedEventTable()
		{
		}
	}
}
