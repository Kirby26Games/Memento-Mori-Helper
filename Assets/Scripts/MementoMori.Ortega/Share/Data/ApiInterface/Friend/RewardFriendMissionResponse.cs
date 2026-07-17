using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MementoMori.Ortega.Share.Data.DtoInfo;
using MementoMori.Ortega.Share.Data.Item;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.Friend
{
    [MessagePackObject(true)]
    public class RewardFriendMissionResponse : ApiResponseBase, IUserSyncApiResponse
    {
        public List<UserItem> RewardItemList { get; set; }

        public List<UserFriendMissionDtoInfo> UserFriendMissionDtoInfoList { get; set; }

        public UserSyncData UserSyncData { get; set; }
    }
}