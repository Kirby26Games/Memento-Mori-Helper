using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MementoMori.Ortega.Share.Data.Character;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.Character
{
	[MessagePackObject(true)]
	public class GetDetailsInfoResponse : ApiErrorResponse
	{
		public List<CharacterDetailInfo> CharacterDetailInfos { get; set; }
	}
}
