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
	[Description("新規ユーザー管理種別")]
	public enum ManagementNewUserType
	{
		[Description("タイムサーバー単位")]
		TimeServer,
		[Description("ワールド単位")]
		World
	}
}
