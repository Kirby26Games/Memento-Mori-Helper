using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MementoMori.Ortega.Share.Data.Chat;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.User
{
    [MessagePackObject(true)]
    public class LoginPlayerResponse : ApiResponseBase, IUserSyncApiResponse
    {
        public string AuthTokenOfMagicOnion { get; set; }

        public BanChatInfo BanChatInfo { get; set; }

        public UserSyncData UserSyncData { get; set; }

        public LoginPlayerResponse()
        {
        }
    }
}