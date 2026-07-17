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
	public enum ChatReactionType
	{
		[Description("リアクションなし")]
		None,
		[Description("ウインク")]
		Wink,
		[Description("乾杯")]
		Cheers,
		[Description("ハート")]
		Heart,
		[Description("悲しい")]
		Sad
	}
}
