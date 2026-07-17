using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
namespace MementoMori.Ortega.Common.Enums
{
	public enum OrtegaEnvironment
	{
		Origin,
		Local,
		Dev1,
		Dev2,
		Dev3,
		Pln1,
		Stg1,
		Sbx1,
		Prd,
		Prd2,
		Unknown
	}
}
