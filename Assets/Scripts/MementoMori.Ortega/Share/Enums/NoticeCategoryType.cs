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
	[Description("お知らせカテゴリー")]
	public enum NoticeCategoryType
	{
		[Description("イベントタブ")]
		EventTab,
		[Description("お知らせタブ")]
		NoticeTab
	}
}
