using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using MementoMori.Ortega.Share.Enums;
using MementoMori.Ortega.Share.Master.Attributes;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.Item
{
	[MessagePackObject(true)]
	public class MissionReward : IUserCharacterItem
	{
		[PropertyOrder(1)]
		[Nest(true, 1)]
		public UserItem Item
		{
			get;
			set;
		}

		[PropertyOrder(2)]
		public CharacterRarityFlags RarityFlags
		{
			get;
			set;
		}

		public MissionReward()
		{
		}
	}
}
