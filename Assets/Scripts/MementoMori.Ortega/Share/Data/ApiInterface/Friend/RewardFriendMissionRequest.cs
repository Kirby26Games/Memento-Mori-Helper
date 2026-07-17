using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MementoMori.Ortega.Share.Enums;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.ApiInterface.Friend
{
	[MessagePackObject(true)]
	[OrtegaApi("friend/rewardFriendMission", true, false)]
	public class RewardFriendMissionRequest : ApiRequestBase
	{
		public long FriendCampaignId { get; set; }

		public MissionAchievementType AchievementType { get; set; }

		public long FriendMissionId { get; set; }
	}
}
