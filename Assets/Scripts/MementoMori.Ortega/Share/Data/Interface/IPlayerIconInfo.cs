using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MementoMori.Ortega.Share.Enums;

namespace MementoMori.Ortega.Share.Data.Interface
{
	public interface IPlayerIconInfo
	{
		long GetIconId();

		long GetIconEffectId();

		LegendLeagueClassType GetLegendLeagueClass();
	}
}
