using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.Character
{
	[MessagePackObject(true)]
	public class CharacterRarityCoefficientInfo
	{
		public double m
		{
			get;
			set;
		}

		public long b
		{
			get;
			set;
		}

		public CharacterRarityCoefficientInfo()
		{
		}
	}
}
