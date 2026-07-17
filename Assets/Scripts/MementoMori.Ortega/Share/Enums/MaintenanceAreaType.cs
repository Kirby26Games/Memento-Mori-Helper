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
	[Description("ターゲット領域タイプ")]
	public enum MaintenanceAreaType
	{
		[Description("全て")]
		All,
		[Description("ゲームサーバー単位")]
		GameServer,
		[Description("ワールド単位")]
		World
	}
}
