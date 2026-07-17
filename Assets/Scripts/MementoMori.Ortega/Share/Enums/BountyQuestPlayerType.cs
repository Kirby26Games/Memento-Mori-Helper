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
	[Description("祈りの泉：プレイヤータイプ")]
	public enum BountyQuestPlayerType
	{
		[Description("自分")]
		Self,
		[Description("フレンドとギルドメンバー")]
		FriendAndGuildMember
	}
}
