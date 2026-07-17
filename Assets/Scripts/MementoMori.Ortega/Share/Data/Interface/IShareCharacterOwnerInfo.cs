using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
namespace MementoMori.Ortega.Share.Data.Interface
{
	public interface IShareCharacterOwnerInfo
	{
		IPlayerIconInfo PlayerIconInfo { get; }

		string PlayerName { get; }

		long WorldId { get; }
	}
}
