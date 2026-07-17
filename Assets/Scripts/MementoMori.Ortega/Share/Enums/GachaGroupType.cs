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
	[Description("ガチャグループタイプ")]
	public enum GachaGroupType
	{
		[Description("グループ無し")]
		None,
		[Description("属性")]
		Element,
		[Description("聖天使の神託")]
		HolyAngel
	}
}
