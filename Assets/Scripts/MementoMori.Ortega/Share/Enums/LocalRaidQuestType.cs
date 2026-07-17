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
	public enum LocalRaidQuestType
	{
		[Description("知恵の間")]
		Wisdom = 1,
		[Description("慈悲の間")]
		Mercy,
		[Description("修験の間")]
		Ascetic,
		[Description("美の間")]
		Beauty,
		[Description("理解の間")]
		Conception
	}
}
