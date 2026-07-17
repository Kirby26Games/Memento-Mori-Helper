using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MementoMori.Ortega.Share.Data.LocalRaid;

namespace MementoMori.Ortega.Share.Data.Interface
{
public interface ILocalRaidInfoApiResponse
{
    List<LocalRaidQuestInfo> LocalRaidQuestInfos { get; set; }

    List<LocalRaidEnemyInfo> LocalRaidEnemyInfos { get; set; }
}
}
