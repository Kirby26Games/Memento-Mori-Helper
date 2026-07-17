using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using MementoMori.Ortega.Share.Enums;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.Equipment
{
	[OrtegaApi("equipment/inheritanceEquipment", true, false)]
	[MessagePackObject(true)]
	public class InheritanceEquipmentRequest : ApiRequestBase
	{
		public string InheritanceEquipmentGuid
		{
			get;
			set;
		}

		public string SourceEquipmentGuid
		{
			get;
			set;
		}

        public List<EquipmentInheritanceType> EquipmentInheritanceTypeList { get; set; }
	}
}
