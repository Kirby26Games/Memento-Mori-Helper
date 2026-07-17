using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MementoMori.Ortega.Share.Enums;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.Character
{
	[MessagePackObject(true)]
	[OrtegaApi("character/readCharacterStory", true, false)]
	public class ReadCharacterStoryRequest : ApiRequestBase
	{
		public long CharacterStoryId { get; set; }

		public bool IsSkip { get; set; }

		public MemoryLogType MemoryLogType { get; set; }
	}
}
