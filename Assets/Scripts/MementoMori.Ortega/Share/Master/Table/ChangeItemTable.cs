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
	public class ChangeItemTable : TableBase<ChangeItemMB>
	{
		public ChangeItemMB GetChangeItemByChangeItemTypeAndItemTypeAndItemId(ChangeItemType changeItemType, ItemType itemType, long itemId)
		{
			// ChangeItemMB changeItemMB;
			// return changeItemMB;
			throw new NotImplementedException();
		}

		public ChangeItemTable()
		{
		}
	}
}
