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
[Description("チャット背景タイプ")]
public enum ChatBackgroundType
{
    [Description("デフォルト")] Default,

    [Description("ベースの色変更(暖色)＋とけねこワンポイント")]
    Warm,
    [Description("ベースの色変更(寒色)＋タイトルロゴ")] Cool,
    [Description("とけねこスタンプちりばめ")] Studded,

    [Description("メメモリ調の筆跡やインクのにじみのようなデザイン")]
    Smear
}
}
