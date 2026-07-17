using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MementoMori.Ortega.Share.Enums.Battle.Skill;
using MessagePack;

namespace MementoMori.Ortega.Share.Data.Battle
{
[MessagePackObject(true)]
public class BattlePassiveSkill
{
    public long PassiveSkillId { get; set; }

    public List<PassiveSubSetSkillInfo> PassiveSubSetSkillInfos { get; set; }

    public PassiveSkillGrantorType PassiveSkillGrantorType { get; set; }
}
}
