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
	[Description("GvGのダイアログタイプ")]
	public enum GvgDialogType
	{
		[Description("不明")]
		None,
		[Description("バトルダイアログ")]
		Battle,
		[Description("編成ダイアログ")]
		Deploy
	}
}
