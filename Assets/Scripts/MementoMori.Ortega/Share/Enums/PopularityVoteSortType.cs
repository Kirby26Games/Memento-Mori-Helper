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
	[Description("人気投票キャラソートタイプ")]
	public enum PopularityVoteSortType
	{
		[Description("なし")]
		None,
		[Description("キャラID順")]
		Id,
		[Description("ランダム順")]
		Random
	}
}
