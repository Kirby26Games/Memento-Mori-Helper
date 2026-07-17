using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.ComponentModel;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.Battle
{
	[MessagePackObject(true)]
	[Description("エフェクトグループ情報")]
	public class EffectGroupInfo
	{
		[Description("エフェクトグループID")]
		public long EffectGroupId { get; set; }

		[Description("優先度")]
		public int OrderNumber { get; set; }
	}
}
