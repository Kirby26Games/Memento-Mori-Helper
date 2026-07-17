using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using MementoMori.Ortega.Share.Data.Item;
using MementoMori.Ortega.Share.Enums;
using MementoMori.Ortega.Share.Master.Attributes;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.TreatureChest
{
	[Description("宝箱固定アイテム")]
	[MessagePackObject(true)]
	public class TreasureChestFixItem
	{
		[Nest(true, 2)]
		[Description("アイテム")]
		public UserItem FixItem
		{
			get;
			set;
		}

		[Description("神器タイプ")]
		public SacredTreasureType SacredTreasureType
		{
			get;
			set;
		}

		public TreasureChestFixItem()
		{
		}
	}
}
