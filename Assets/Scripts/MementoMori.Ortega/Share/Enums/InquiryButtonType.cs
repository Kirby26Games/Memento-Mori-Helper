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
	[Description("問い合わせボタンタイプ")]
	public enum InquiryButtonType
	{
		[Description("不明")]
		None,
		[Description("URL")]
		Url,
		[Description("メール")]
		Mail,
		[Description("アカウント削除")]
		AccountDelete
	}
}
