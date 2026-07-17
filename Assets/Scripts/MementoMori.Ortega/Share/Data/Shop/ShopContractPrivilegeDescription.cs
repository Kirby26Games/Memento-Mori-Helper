using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.Shop
{
	[MessagePackObject(true)]
	public class ShopContractPrivilegeDescription
	{
		[Description("説明キー")]
		public string DescriptionKey { get; set; }

        [Description("表示番号")]
		public int DisplayNumber { get; set; }
	}
}
