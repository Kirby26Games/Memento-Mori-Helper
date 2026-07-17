using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MementoMori.Ortega.Share.Enums;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.Gacha
{
[MessagePackObject(true)]
public class GachaElementInfo
{
    public long EndTimeOpenBlue { get; set; }

    public long EndTimeOpenGreen { get; set; }

    public long EndTimeOpenRed { get; set; }

    public long EndTimeOpenYellow { get; set; }

    public ElementType ServerOpenElementType { get; set; }
}
}
