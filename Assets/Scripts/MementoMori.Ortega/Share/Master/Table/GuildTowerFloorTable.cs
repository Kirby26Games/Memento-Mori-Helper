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
	public class GuildTowerFloorTable : TableBase<GuildTowerFloorMB>
	{
		public GuildTowerFloorMB GetByEventIdAndFloor(long eventId, int floor)
		{
			return _datas.FirstOrDefault(d => d.EventNo == eventId && d.FloorCount == floor);
		}

		public List<GuildTowerFloorMB> GetListByEventId(long eventId)
		{
			return _datas.Where(d => d.EventNo == eventId).ToList();
		}

		public int GetMaxFloor(long eventId)
		{
			return _datas.Where(d => d.EventNo == eventId).OrderByDescending(d => d.FloorCount).First().FloorCount;
		}

		public GuildTowerFloorMB GetMinFloor(long eventId)
        {
            return _datas.Where(d => d.EventNo == eventId).OrderBy(d => d.FloorCount).FirstOrDefault();
        }
	}
}
