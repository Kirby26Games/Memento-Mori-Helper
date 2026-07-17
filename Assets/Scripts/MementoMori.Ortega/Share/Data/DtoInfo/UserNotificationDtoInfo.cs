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
    public class UserNotificationDtoInfo
    {
        public NotificationType NotificationType { get; set; }

        public long Value { get; set; }

        public UserNotificationDtoInfo()
        {
        }
    }
}