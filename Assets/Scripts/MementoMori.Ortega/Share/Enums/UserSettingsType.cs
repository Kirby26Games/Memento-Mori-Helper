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
	[Description("ユーザー設定タイプ")]
	public enum UserSettingsType
	{
		[Description("不明")]
		None,
		[Description("テキスト言語")]
		TextLanguage,
		[Description("ボイス言語")]
		VoiceLanguage,
		[Description("オプトイン/アウト")]
		PrivacySettings
	}
}
