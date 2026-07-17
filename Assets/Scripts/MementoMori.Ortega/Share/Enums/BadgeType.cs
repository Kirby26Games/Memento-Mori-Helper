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
	[Description("バッジタイプ")]
	public enum BadgeType
	{
		[Description("通常バッジ")]
		Normal,
		[Description("豪華バッジ")]
		Special
	}
}
