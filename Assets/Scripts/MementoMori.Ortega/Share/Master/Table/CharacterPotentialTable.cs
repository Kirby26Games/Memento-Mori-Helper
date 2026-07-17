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
	public class CharacterPotentialTable : TableBase<CharacterPotentialMB>
	{
		public CharacterPotentialMB GetByLevelAndSubLevel(long level, long subLevel)
		{
			foreach (var data in _datas)
			{
				if (data.CharacterLevel == level && data.CharacterSubLevel == subLevel)
				{
					return data;
				}

                if (data.CharacterLevel == level && data.CharacterSubLevel == 0)
                {
                    return data;
                }
			}

			return null;
		}

		public CharacterPotentialTable()
		{
		}
	}
}
