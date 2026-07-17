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
	public class PlayerRankTable : TableBase<PlayerRankMB>
	{
		public PlayerRankMB GetByRank(long rank)
		{
			int num = 0;
			num++;
			throw new NullReferenceException();
		}

		public List<PlayerRankMB> GetOpenPlayerRank(DateTime nowDateTime)
		{
			// List<PlayerRankMB> list = new List();
			// int num = 0;
			// int num2 = 0;
			// DateTime dateTime;
			// if (string.IsNullOrEmpty(num) || dateTime <= nowDateTime)
			// {
			// 	list.Add(num2);
			// }
			// num++;
			// return list;
			throw new NullReferenceException();
		}

        public long GetMaxPlayerRank(DateTime nowJstDateTime)
        {
            // bool flag;
            // if (!flag)
            // {
            // }
            throw new NullReferenceException();
        }
	}
}
