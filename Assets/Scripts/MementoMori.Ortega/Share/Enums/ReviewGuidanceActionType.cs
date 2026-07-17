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
	public enum ReviewGuidanceActionType
	{
		[Description("操作なし")]
		None,
		[Description("不満")]
		Negative,
		[Description("レビュー作成")]
		WriteReview,
		[Description("レビュースキップ")]
		ReviewSkipped
	}
}
