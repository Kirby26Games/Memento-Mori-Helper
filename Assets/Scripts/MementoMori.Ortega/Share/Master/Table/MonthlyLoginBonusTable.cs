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
	public class MonthlyLoginBonusTable : TableBase<MonthlyLoginBonusMB>
	{
		public MonthlyLoginBonusMB GetByYearMonth(string yearMonth)
		{
			int num = 0;
			if (num == 0)
			{
				num++;
			}
			throw new NullReferenceException();
		}

		public MonthlyLoginBonusTable()
		{
		}
	}
}
