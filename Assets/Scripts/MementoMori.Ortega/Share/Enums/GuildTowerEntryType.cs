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
	public enum GuildTowerEntryType
	{
		[Description("登録")]
		Entry,
		[Description("再登録")]
		Reentry
	}
}
