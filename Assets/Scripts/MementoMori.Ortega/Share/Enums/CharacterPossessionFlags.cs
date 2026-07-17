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
	[Description("キャラクターの所持状態")]
	[Flags]
	public enum CharacterPossessionFlags
	{
		Unowned = 1,
		Possession = 2,
		Available = 4
	}
}
