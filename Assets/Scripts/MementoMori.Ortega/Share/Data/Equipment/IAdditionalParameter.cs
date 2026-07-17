using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
namespace MementoMori.Ortega.Share.Data.Equipment
{
	public interface IAdditionalParameter
	{
		long AdditionalParameterHealth
		{
			get;
			set;
		}

		long AdditionalParameterIntelligence
		{
			get;
			set;
		}

		long AdditionalParameterMuscle
		{
			get;
			set;
		}

		long AdditionalParameterEnergy
		{
			get;
			set;
		}
	}
}
