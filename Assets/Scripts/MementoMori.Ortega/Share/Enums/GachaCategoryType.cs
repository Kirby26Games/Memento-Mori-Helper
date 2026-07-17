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
	[Description("ガチャカテゴリータイプ")]
	public enum GachaCategoryType
	{
		[Description("キャラ")]
		Character,
		[Description("武具")]
		Equipment
	}
}
