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
    public class UserShopAchievementPackDtoInfo
    {
        public long ChapterId { get; set; }

        public long ShopAchievementPackId { get; set; }

        public UserShopAchievementPackDtoInfo()
        {
        }
    }
}