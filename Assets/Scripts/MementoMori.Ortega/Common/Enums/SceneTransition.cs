using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
namespace MementoMori.Ortega.Common.Enums
{
	public enum SceneTransition
	{
		None = -1,
		EntryPoint,
		Title,
		Main,
		BattleSimulation,
		Scenario
	}
}
