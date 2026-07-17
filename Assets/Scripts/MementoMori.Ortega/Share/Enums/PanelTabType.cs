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
	[Description("パネル図鑑のタブタイプ")]
	public enum PanelTabType : byte
	{
		[Description("イベント")]
		Event = 1,
		[Description("タイトル")]
		Title
	}
}
