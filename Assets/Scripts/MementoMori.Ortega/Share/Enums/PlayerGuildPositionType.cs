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
	public enum PlayerGuildPositionType
	{
		None,
		[Description("マスター")]
		Leader,
		[Description("ベテラン")]
		Veteran,
		[Description("メンバー")]
		Member,
		[Description("サブマスター")]
		SubLeader,
		[Description("指揮官")]
		Commander
	}
}
