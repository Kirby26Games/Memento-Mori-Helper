using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.ComponentModel;

namespace MementoMori.Ortega.Share.Enums
{
	public enum UnitIconType
	{
		[Description("キャラクター")]
		Character,
		[Description("敵キャラクター")]
		EnemyCharacter,
		[Description("魔女クリファ")]
		WitchQlipha,
		[Description("協力キャラクター")]
		ShareCharacter
	}
}
