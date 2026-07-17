using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
namespace MementoMori.Ortega.Common.Enums
{
	public enum CharacterBasePointType
	{
		None = -1,
		Face,
		Chest,
		MyPage,
		BattleSkill,
		TalkFace,
		MemoryFace = 1000,
		MemoryChest,
		MemoryFull,
		NewCharacter = 2000,
		Monologue = 3000
	}
}
