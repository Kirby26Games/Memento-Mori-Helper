using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MementoMori.Ortega.Share.Data.Item;

namespace MementoMori.Ortega.Common.Data
{
	public class SphereSynthesisMaterialData
	{
		public SphereSynthesisMaterialData()
		{
		}

		public List<UserItem> Spheres = new List<UserItem>();

		public long RequiredCurrency;

		public long RequiredGold;
	}
}
