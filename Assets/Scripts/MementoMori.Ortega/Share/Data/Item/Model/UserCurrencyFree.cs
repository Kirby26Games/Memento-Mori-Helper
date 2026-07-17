using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MementoMori.Ortega.Share.Enums;

namespace MementoMori.Ortega.Share.Data.Item.Model
{
	public class UserCurrencyFree : IUserItem
	{
		public UserCurrencyFree(long itemCount)
		{
			this.ItemCount = itemCount;
		}

		public long ItemCount
		{
			get;
		}

		public long ItemId
		{
			get;
		} = (long)((ulong)1L);

		public ItemType ItemType
		{
			get;
		} = (ItemType)((ulong)1L);
	}
}
