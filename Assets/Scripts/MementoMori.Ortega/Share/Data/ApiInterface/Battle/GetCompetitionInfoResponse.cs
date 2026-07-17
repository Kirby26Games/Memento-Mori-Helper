using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MementoMori.Ortega.Share.Enums;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.Battle
{
[MessagePackObject(true)]
public class GetCompetitionInfoResponse : ApiResponseBase
{
    public bool ExistDungeonBattleMissedCompensation { get; set; }

    public int DungeonBattleMissedCount { get; set; }

    public bool IsDungeonBattleEventOpen { get; set; }

    public ItemType DungeonBattleEventItemType { get; set; }

    public long DungeonBattleEventItemId { get; set; }
}
}
