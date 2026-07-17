using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
namespace MementoMori.Ortega.Share.Master
{
    [AttributeUsage(AttributeTargets.Property)]
    public class MasterBookIdsAttribute : Attribute
    {
        public bool IsAllowDuplicate { get; }

        public Type Type { get; }

        public MasterBookIdsAttribute(Type type, bool isAllowDuplicate)
        {
            this.Type = type;
            this.IsAllowDuplicate = isAllowDuplicate;
        }
    }
}