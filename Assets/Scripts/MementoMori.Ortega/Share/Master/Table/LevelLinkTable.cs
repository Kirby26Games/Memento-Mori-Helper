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
	public class LevelLinkTable : TableBase<LevelLinkMB>
	{
		public LevelLinkMB GetByLevel(int level, int subLevel)
		{
			int num = 0;
			num++;
			throw new NullReferenceException();
		}

		public int GetMaxLevel()
		{
			throw new NullReferenceException();
		}

		public LevelLinkTable()
		{
		}
	}
}
