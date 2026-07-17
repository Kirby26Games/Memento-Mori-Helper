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
    [Description("レジェンドリーグアイコン報酬交換制限タイプ")]
    public enum LegendLeagueIconRewardLimitTradeType
    {
        [Description("永続")]
        Permanent = 1,
        [Description("月間")]
        Monthly
    }
}