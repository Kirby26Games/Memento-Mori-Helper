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
	public enum LocalRaidQuestGroupType
	{
		[Description("1欄")]
		First = 1,
		[Description("2欄")]
		Second,
		[Description("3欄")]
		Third,
		[Description("4欄")]
		Fourth,
		[Description("5欄")]
		Fifth
	}
}
