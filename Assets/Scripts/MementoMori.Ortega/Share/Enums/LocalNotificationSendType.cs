using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.ComponentModel;

namespace MementoMori.Ortega.Share.Enums
{
[Description("ローカル通知種別")]
public enum LocalNotificationSendType
{
    None,
    [Description("時刻指定")] TimeSpecified,
    [Description("放置報酬上限到達")] AutoBattle,
    [Description("一週間限定パック終了直前")] OneWeekLimitedPack
}
}
