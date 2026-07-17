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
	[Description("エラーレベル")]
	public enum ErrorLevel
	{
		[Description("デバッグ")]
		Debug,
		[Description("情報")]
		Info,
		[Description("警告")]
		Warning,
		[Description("エラー")]
		Error
	}
}
