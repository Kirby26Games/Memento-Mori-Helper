using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MementoMori.Ortega.Share.Enums;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.User
{
	[MessagePackObject(true)]
	[OrtegaApi("user/getMypage", true, false)]
	public class GetMypageRequest : ApiRequestBase
	{
        public LanguageType LanguageType { get; set; }
	}
}
