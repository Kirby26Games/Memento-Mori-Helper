using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.Debug
{
	[MessagePackObject(true)]
	public class GiveAllSrCharacterResponse : ApiResponseBase, IUserSyncApiResponse
	{
		public UserSyncData UserSyncData
		{
			get;
			set;
		}
	}
}
