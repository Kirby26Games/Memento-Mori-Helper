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
	public enum PlayerRecruitType
	{
		[Description("希望しない")]
		None,
		[Description("希望する")]
		Desire,
		[Description("興味がある")]
		Interested
	}
}
