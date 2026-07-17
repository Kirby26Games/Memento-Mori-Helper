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
	[Description("カウントリセットタイプ")]
	public enum ShopCountResetType
	{
		[Description("日単位のカウントリセット")]
		Daily = 1,
		[Description("週単位のカウントリセット")]
		Weekly
	}
}
