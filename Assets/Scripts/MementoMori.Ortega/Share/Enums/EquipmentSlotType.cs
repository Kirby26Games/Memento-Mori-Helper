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
    [Description("武具の種類")]
    public enum EquipmentSlotType
    {
        [Description("武器")] Weapon = 1,
        [Description("装飾品")] Sub,
        [Description("アーム")] Gauntlet,
        [Description("メット")] Helmet,
        [Description("メイル")] Armor,
        [Description("ブーツ")] Shoes
    }
}