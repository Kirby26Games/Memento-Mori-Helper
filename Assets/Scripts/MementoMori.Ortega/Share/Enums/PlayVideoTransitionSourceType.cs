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
	[Description("動画再生機能全般の遷移元情報")]
	public enum PlayVideoTransitionSourceType
	{
		[Description("なし")]
		None,
		[Description("マイページ")]
		MyPage,
		[Description("イベントポータル/サブイベントポータル")]
		EventPortal
	}
}
