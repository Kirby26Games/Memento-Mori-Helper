using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using MementoMori.Ortega.Share.Data.Shop;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.Shop
{
[MessagePackObject(true)]
public class ReceiveRewardResponse : ApiResponseBase, IUserSyncApiResponse
{
    public AcquisitionShopRewardInfo RewardInfo { get; set; }

    public ShopProductInfo ShopProductInfo { get; set; }

    public UserSyncData UserSyncData { get; set; }
}
}
