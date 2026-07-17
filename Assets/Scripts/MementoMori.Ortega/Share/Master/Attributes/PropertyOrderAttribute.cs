using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
namespace MementoMori.Ortega.Share.Master.Attributes
{
	[AttributeUsage(AttributeTargets.Property)]
	public class PropertyOrderAttribute : Attribute
	{
		public int Order
		{
			get;
		}

		public PropertyOrderAttribute(int order)
		{
			this.Order = order;
		}
	}
}
