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
	[Description("訓練アイテムタイプ")]
	public enum TrainingItemType
	{
		[Description("訓練書1")]
		Size1 = 1,
		[Description("訓練書2")]
		Size2,
		[Description("訓練書3")]
		Size3,
		[Description("訓練書4")]
		Size4
	}
}
