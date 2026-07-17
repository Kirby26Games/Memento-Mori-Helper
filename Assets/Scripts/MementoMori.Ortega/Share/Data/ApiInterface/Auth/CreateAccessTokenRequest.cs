using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.Auth
{
	[MessagePackObject(true)]
	[OrtegaAuth("auth/createAccessToken", false, true)]
	public class CreateAccessTokenRequest : ApiRequestBase
	{
		public string ClientKey { get; set; }

		public long UserId { get; set; }
	}
}
