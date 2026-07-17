using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.Chat
{
    [MessagePackObject(true)]
    public class Emoticon
    {
        public long EmoticonId { get; set; }
    }
}