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
	[Description("懸賞カウンタータイプ")]
	public enum BountyQuestType
	{
		[Description("ソロ")]
		Solo,
		[Description("チーム")]
		Team,
		[Description("ゲリラ")]
		Guerrilla
	}
}
