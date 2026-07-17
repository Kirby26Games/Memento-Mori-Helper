using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MementoMori.Ortega.Share.Enums;

namespace MementoMori.Ortega.Share.Data
{
	public interface IErrorResponse
	{
		ErrorHandlingType ErrorHandlingType { get; set; }

		long ErrorMessageId { get; set; }

		string[] MessageParams { get; set; }
	}
}
