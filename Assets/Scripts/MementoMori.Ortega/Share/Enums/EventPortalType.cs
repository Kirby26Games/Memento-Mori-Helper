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
	[Description("イベントポータルタイプ")]
	public enum EventPortalType
	{
		[Description("イベントポータル")]
		EventPortal,
		[Description("イベントポータル（サブ）")]
		SubEventPortal
	}
}
