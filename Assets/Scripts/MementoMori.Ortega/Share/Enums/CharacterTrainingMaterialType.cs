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
	[Description("キャラ育成素材")]
	public enum CharacterTrainingMaterialType
	{
		[Description("経験珠")]
		Exp = 1,
		[Description("潜在宝珠")]
		Seed
	}
}
