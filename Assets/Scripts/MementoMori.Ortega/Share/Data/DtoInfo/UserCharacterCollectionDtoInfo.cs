using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.DtoInfo
{
    [MessagePackObject(true)]
    public class UserCharacterCollectionDtoInfo
    {
        public long CharacterCollectionId { get; set; }

        public int CollectionLevel { get; set; }
    }
}