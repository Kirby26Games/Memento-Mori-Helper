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
    public class UserMapBuildingDtoInfo
    {
        public int SelectedIndex { get; set; }

        public long QuestMapBuildingId { get; set; }

        public UserMapBuildingDtoInfo()
        {
        }
    }
}