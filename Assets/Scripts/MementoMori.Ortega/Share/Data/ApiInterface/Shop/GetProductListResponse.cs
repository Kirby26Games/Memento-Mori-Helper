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
public class GetProductListResponse : ApiResponseBase
{
    public List<ShopProductSubInfo> ProductSubInfoList { get; set; }

    public List<ShopProductSubInfo> ContractPrivilegeProductSubInfoList { get; set; }
}
}
