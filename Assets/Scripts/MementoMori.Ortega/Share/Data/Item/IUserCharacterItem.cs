using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.ComponentModel;
using MementoMori.Ortega.Share.Enums;

namespace MementoMori.Ortega.Share.Data.Item
{
	[Description("キャラクターレアリティを持つ可能性があるアイテムが実装するインターフェース")]
	public interface IUserCharacterItem
	{
		UserItem Item
		{
			get;
		}

		CharacterRarityFlags RarityFlags
		{
			get;
		}
	}
}
