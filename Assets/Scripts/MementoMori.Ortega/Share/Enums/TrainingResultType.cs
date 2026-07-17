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
	[Description("訓練結果タイプ")]
	public enum TrainingResultType
	{
		[Description("成功")]
		Success,
		[Description("大成功")]
		SuperSuccess,
		[Description("超成功")]
		SuperSuperSuccess
	}
}
