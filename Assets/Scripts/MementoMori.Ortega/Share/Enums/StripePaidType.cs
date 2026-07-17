using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.ComponentModel;

namespace MementoMori.Ortega.Share.Enums
{
	[Description("Stripe支払いタイプ")]
	public enum StripePaidType
	{
		[Description("クレジットカード")]
		Card,
		[Description("アップルペイ")]
		ApplePay,
		[Description("グーグルペイ")]
		GooglePay
	}
}
