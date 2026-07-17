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
	public class LocalRaidEventScheduleTable : TableBase<LocalRaidEventScheduleMB>
	{
		public LocalRaidEventScheduleMB GetByNowDateTime(DateTime nowDateTime)
		{
			// DateTime dateTime;
			// DateTime dateTime2;
			// if (!(dateTime <= nowDateTime) || !(nowDateTime <= dateTime2))
			// {
			// }
			throw new NullReferenceException();
		}

		public LocalRaidEventScheduleTable()
		{
		}
	}
}
