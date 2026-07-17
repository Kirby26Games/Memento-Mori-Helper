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
	public class LocalRaidQuestGroupTable : TableBase<LocalRaidQuestGroupMB>
	{
		public LocalRaidQuestGroupMB GetByLocalNowTimeAndWorldCreatedTime(long localNowTimeStamp, long worldCreatedTime)
		{
			// int num = 0;
			// if ((long)num < worldCreatedTime)
			// {
			// 	long num2;
			// 	num2 += worldCreatedTime;
			// 	if (num != 0)
			// 	{
			// 	}
			// 	num++;
			// }
			throw new NullReferenceException();
		}

		public LocalRaidQuestGroupTable()
		{
		}
	}
}
