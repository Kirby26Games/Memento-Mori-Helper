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
[Description("パネル図鑑の短冊の表示形式")]
public enum PanelPictureBookDisplayFormatType
{
    [Description("見出し")] Headline,
    [Description("PanelMBに登録されている動画")] MoviePanelMB,
    [Description("オープニング動画")] MovieOpening
}
}
