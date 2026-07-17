using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MementoMori.Ortega.Share.Data.Notice;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.Notice
{
[MessagePackObject(true)]
public class GetNoticeInfoListResponse : ApiResponseBase
{
    public List<NoticeInfo> NoticeInfoList { get; set; }

    public List<NoticeInfo> EventInfoList { get; set; }
}
}
