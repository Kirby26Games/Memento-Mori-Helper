using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MementoMori.Ortega.Share.Extensions;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.Gacha
{
[MessagePackObject(true)]
public class GachaLotteryItemListInfo : ILotteryWeight
{
    public long GachaLotteryItemListId { get; set; }

    public int LotteryWeight { get; set; }
}
}
