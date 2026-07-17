using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
namespace MementoMori.Ortega.Share.Utils
{
	public interface IHasEventStartEndTime
	{
		string EventEndTime
		{
			get;
		}

		string EventStartTime
		{
			get;
		}
	}
}
