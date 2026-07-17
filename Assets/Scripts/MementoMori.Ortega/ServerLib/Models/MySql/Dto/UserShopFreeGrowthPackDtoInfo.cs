using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MessagePack;

namespace MementoMori.Ortega.ServerLib.Models.MySql.Dto
{
    [MessagePackObject(true)]
    public class UserShopFreeGrowthPackDtoInfo
    {
        public long ShopGrowthPackId { get; set; }

        public bool IsBuff { get; set; }

        public long PlayerId { get; set; }

        public DateTime ReceiveDateTime { get; set; }

        public long ShopProductGrowthPackId { get; set; }

        public UserShopFreeGrowthPackDtoInfo()
        {
        }
    }
}