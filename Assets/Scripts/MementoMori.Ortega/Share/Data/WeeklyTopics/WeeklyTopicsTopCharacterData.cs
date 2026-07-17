using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MementoMori.Ortega.Share.Enums;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.WeeklyTopics
{
[MessagePackObject(true)]
public class WeeklyTopicsTopCharacterData
{
    public string PlayerName { get; set; }

    public long CharacterId { get; set; }

    public ElementType ElementType { get; set; }

    public CharacterRarityFlags RarityFlags { get; set; }

    public long BattlePower { get; set; }
}
}
