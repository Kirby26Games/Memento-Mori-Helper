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
	[Description("運命ガチャタイプ")]
	public enum GachaDestinyType
	{
		[Description("なし")]
		None,
		[Description("愁、業、心、渇属性")]
		BlueAndRedAndGreenAndYellow,
		[Description("こちらの承認")]
		LightAndDark
	}
}
