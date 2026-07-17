using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MementoMori.Ortega.Share.Data.Item;
using MementoMori.Ortega.Share.Master.Data;

namespace MementoMori.Ortega.Share.Master.Table
{
	public class BookSortBonusFloorRewardTable : TableBase<BookSortBonusFloorRewardMB>
	{
		public BookSortBonusFloorRewardMB GetByFloor(int floor)
		{
			return null;
		}

		public IReadOnlyList<BookSortBonusFloorSelectItems> GetSelectItemsListByFloor(int floor)
		{
			return null;
		}
	}
}
