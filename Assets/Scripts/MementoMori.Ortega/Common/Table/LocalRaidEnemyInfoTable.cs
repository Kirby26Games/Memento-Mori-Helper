using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MementoMori.Ortega.Share.Data.LocalRaid;

namespace MementoMori.Ortega.Common.Table
{
public static class LocalRaidEnemyInfoTable
{
    public static void Reset()
    {
    }

    public static void Merge(List<LocalRaidEnemyInfo> localRaidEnemyInfos)
    {
    }

    public static LocalRaidEnemyInfo GetById(long id)
    {
        return null;
    }

    private static Dictionary<long, LocalRaidEnemyInfo> _localRaidEnemyInfoDict;
}
}
