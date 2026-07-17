using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MementoMori.Ortega.Share.Enums;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.DtoInfo
{
[MessagePackObject(true)]
public class UserSyncGvgDeckDtoInfo
{
    public long PlayerId { get; set; }

    public long EndIntervalTimestamp { get; set; }

    public DeckUseContentType SelectedDeckType { get; set; }
}
}
