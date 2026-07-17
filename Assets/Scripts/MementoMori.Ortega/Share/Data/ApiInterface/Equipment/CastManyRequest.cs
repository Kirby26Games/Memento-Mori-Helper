using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MementoMori.Ortega.Share.Enums;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.Equipment
{
	[MessagePackObject(true)]
	[OrtegaApi("equipment/castMany", true, false)]
	public class CastManyRequest : ApiRequestBase
	{
		public EquipmentRarityFlags RarityFlags
		{
			get;
			set;
		}

		public CastManyRequest()
		{
		}
	}
}
