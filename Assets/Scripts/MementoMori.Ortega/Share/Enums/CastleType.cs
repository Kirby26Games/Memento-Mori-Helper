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
	[Description("城タイプ")]
	public enum CastleType
	{
		[Description("下位")]
		Small,
		[Description("中位")]
		Medium,
		[Description("上位")]
		Large
	}
}
