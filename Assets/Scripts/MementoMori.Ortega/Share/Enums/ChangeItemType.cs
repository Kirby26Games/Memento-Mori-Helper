using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.ComponentModel;

namespace MementoMori.Ortega.Share.Enums
{
	[Description("アイテム変換タイプ")]
	public enum ChangeItemType
	{
		[Description("販売")]
		Sell,
		[Description("ゴールド交換")]
		GoldExchange
	}
}
