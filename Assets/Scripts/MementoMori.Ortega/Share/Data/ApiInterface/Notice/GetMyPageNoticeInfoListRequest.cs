using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MementoMori.Ortega.Share.Enums;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.Notice
{
[MessagePackObject(true)]
[OrtegaApi("notice/getMypageNoticeInfoList")]
public class GetMyPageNoticeInfoListRequest : ApiRequestBase
{
    public LanguageType LanguageType { get; set; }
}
}
