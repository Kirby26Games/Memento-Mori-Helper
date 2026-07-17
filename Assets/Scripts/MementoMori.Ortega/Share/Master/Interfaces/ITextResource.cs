using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
namespace MementoMori.Ortega.Share.Master.Interfaces
{
	public interface ITextResource
	{
		string StringKey { get; }

		string Text { get; }
	}
}
