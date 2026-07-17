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
	[Description("お知らせをどこから開いたか")]
	public enum NoticeAccessType
	{
		[Description("不明")]
		None,
		[Description("タイトル")]
		Title,
		[Description("マイページ")]
		MyPage
	}
}
