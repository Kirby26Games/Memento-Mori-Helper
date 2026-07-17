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
	public enum BanChatType
	{
		[Description("不明")]
		None,
		[Description("全てのチャット")]
		All,
		[Description("ワールド、ワールドグループチャット")]
		WorldAndWorldGroup
	}
}
