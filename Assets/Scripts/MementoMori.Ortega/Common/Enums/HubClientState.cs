using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
namespace MementoMori.Ortega.Common.Enums
{
	public enum HubClientState
	{
		Idle,
		Connecting,
		Authenticating,
		Ready,
		FailedAuthentication,
		Disconnected
	}
}
