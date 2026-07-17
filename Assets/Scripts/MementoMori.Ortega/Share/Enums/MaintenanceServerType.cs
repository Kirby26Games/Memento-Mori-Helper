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
	[Description("ターゲットサーバータイプ")]
	public enum MaintenanceServerType
	{
		[Description("全て")]
		All,
		[Description("認証サーバー")]
		AuthServer,
		[Description("ゲームサーバー")]
		GameServer
	}
}
