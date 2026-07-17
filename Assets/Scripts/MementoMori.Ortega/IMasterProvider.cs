using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MementoMori.Ortega.Share.Master;

namespace MementoMori.Ortega
{
	public interface IMasterProvider
	{
		M GetById<M>(long id) where M : MasterBookBase;

		List<M> GetAll<M>() where M : MasterBookBase;
	}
}
