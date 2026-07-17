using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.User
{
    [MessagePackObject(true)]
    public class GetUserDataResponse : ApiResponseBase, IUserSyncApiResponse
    {
        public bool IsNotClearDungeonBattleMap { get; set; }

        public List<long> GachaSelectListCharacterIds { get; set; }

        public UserSyncData UserSyncData { get; set; }

        public GetUserDataResponse()
        {
        }
    }
}