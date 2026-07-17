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
	public class CharacterLevelTable : TableBase<CharacterLevelMB>
	{
		public CharacterLevelMB GetByLevel(long level)
		{
			int num = 0;
			num++;
			throw new NullReferenceException();
		}

		public CharacterLevelMB GetByMaxLevel()
		{
			throw new NullReferenceException();
		}

		public CharacterLevelTable()
		{
		}
	}
}
