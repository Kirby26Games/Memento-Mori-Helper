using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.Music
{
	[MessagePackObject(true)]
	public class UserPlaylistMusicInfo
	{
		public string Guid { get; set; }

		public long MusicId { get; set; }
	}
}
