using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
namespace MementoMori.Ortega.Share.Enums
{
	public enum StartEndTimeZoneType
	{
		LocalStartLocalEnd,
		LocalStartJstEnd,
		JstStartLocalEnd = 10,
		JstStartJstEnd
	}
}
