using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MementoMori.Ortega.Share.Data.Item;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.Gacha
{
[MessagePackObject(true)]
public class GachaBonusInfo
{
    public int GachaBonusCount { get; set; }

    public UserItem GachaBonusItem { get; set; }

    public int LotteryProbability { get; set; }
}
}
