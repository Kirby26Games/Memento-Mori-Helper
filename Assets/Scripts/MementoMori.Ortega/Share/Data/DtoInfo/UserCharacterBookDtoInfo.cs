using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MementoMori.Ortega.Share.Enums;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.DtoInfo
{
    [MessagePackObject(true)]
    public class UserCharacterBookDtoInfo
    {
        public long CharacterId { get; set; }

        public long MaxCharacterLevel { get; set; }

        public CharacterRarityFlags MaxCharacterRarityFlags { get; set; }

        public long MaxEpisodeId { get; set; }

        public UserCharacterBookDtoInfo()
        {
        }
    }
}