using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
namespace MementoMori.Ortega.Common.Enums
{
	public enum TutorialStartConditionType
	{
		None,
		Quest,
		TutorialChapter,
		OpenContent,
		BattleLose,
		BattleLose2,
		BattleLoseEquipmentStrengthening,
		BattleLoseSphereSet,
		BattleLoseEquipmentAscend,
		BattleLoseRankUp,
		BattleLoseEquipmentRefine,
		EquipmentSynchro
	}
}
