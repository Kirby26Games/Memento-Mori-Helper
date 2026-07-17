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
	[Description("イベント交換所アイテムタイプ")]
	public enum EventExchangePlaceItemType
	{
		[Description("不明")]
		None,
		[Description("イベントコイン")]
		EventCoin
	}
}
