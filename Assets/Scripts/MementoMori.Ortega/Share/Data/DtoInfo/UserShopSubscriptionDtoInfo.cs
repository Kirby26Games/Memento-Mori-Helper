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
    public class UserShopSubscriptionDtoInfo
    {
        public string ProductId { get; set; }

        public DeviceType DeviceType { get; set; }

        public string TransactionId { get; set; }

        public long ExpirationTimeStamp { get; set; }

        public UserShopSubscriptionDtoInfo()
        {
        }
    }
}