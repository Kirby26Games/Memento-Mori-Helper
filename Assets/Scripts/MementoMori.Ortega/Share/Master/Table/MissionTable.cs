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
	public class MissionTable : TableBase<MissionMB>
	{
		public List<MissionMB> GetListByMissionIds(List<long> missionIds)
		{
			// List<MissionMB> list = new List();
			// int num = 0;
			// bool flag;
			// if (flag)
			// {
			// }
			// num++;
			// return list;
			throw new NullReferenceException();
		}

		public MissionTable()
		{
		}
	}
}
