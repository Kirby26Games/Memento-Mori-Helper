using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MessagePack;

namespace MementoMori.Ortega.ServerLib.Models.MySql.Dto
{
	[MessagePackObject(true)]
	public class UserShopCurrencyMissionRewardDtoInfo
	{
		public bool IsReceiveCommon { get; set; }

		public bool IsReceivePremium { get; set; }

		public long RequiredPoint { get; set; }
	}
}
