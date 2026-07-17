using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MementoMori.Ortega.Share.Master.Data;
using MementoMori.Ortega.Share.Utils;

namespace MementoMori.Ortega.Share.Master.Table
{
	public class RecitationTable : TableBase<RecitationMB>
	{
		public RecitationMB GetByCharacterId(long characterId)
		{
			// int num = 0;
			// bool flag;
			// if (flag)
			// {
			// 	DateTime jstNowDateTime = TimeUtil.JstNowDateTime;
			// 	if (num > jstNowDateTime)
			// 	{
			// 		goto IL_25;
			// 	}
			// }
			// string text = "StartTimeFixJSTの値が正しくありません。\u3000StartTimeFixJST：" + num;
			// IL_25:
			// num++;
			// throw new NullReferenceException();
            throw new System.NotImplementedException();
		}
	}
}
