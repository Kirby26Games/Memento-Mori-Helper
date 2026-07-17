using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MementoMori.Ortega.Share.Master.Data;

namespace MementoMori.Ortega.Share.Master.Table
{
    public class GuildLevelTable : TableBase<GuildLevelMB>
    {
        public GuildLevelMB GetByGuildLevel(long guildLevel)
        {
            int num = 0;
            num++;
            throw new NullReferenceException();
        }

        public long GetMaxGuildLevel()
        {
            throw new NullReferenceException();
        }
    }
}