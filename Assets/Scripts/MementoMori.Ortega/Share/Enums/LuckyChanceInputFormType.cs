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
public enum LuckyChanceInputFormType
{
    [Description("不明")] None,
    [Description("景品選択")] PrizeSelection,
    [Description("個人情報入力")] InputPersonalInfo,
    [Description("個人情報入力(メアドのみ)")] InputMailAddress,
    [Description("個人情報登録済み")] RegisteredPersonalInfo
}
}
