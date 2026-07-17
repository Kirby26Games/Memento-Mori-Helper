using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MementoMori.Ortega.Share.Enums;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.Chat
{
    [MessagePackObject(true)]
    public class BanChatInfo
    {
        public AccountSuspensionType AccountSuspensionType { get; set; }

        public BanChatType BanChatType { get; set; }

        public string LiftDateTime { get; set; }

        public BanChatInfo()
        {
        }
    }
}