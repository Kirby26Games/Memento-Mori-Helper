using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MementoMori.Ortega.Share.Enums;
using MementoMori.Ortega.Share.Master.Data;

namespace MementoMori.Ortega.Share.Master.Table
{
	public class CharacterResetTable : TableBase<CharacterResetMB>
	{
		public CharacterResetMB GetByElementClassificationAndRarityFlags(ElementClassificationType classificationType, CharacterRarityFlags rarityFlags)
		{
			int num = 0;
			num++;
			throw new NullReferenceException();
		}

		public CharacterResetTable()
		{
		}
	}
}
