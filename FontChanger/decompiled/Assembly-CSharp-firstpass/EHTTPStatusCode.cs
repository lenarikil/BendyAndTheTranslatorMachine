using System;

namespace Steamworks
{
	// Token: 0x02000119 RID: 281
	public enum EHTTPStatusCode
	{
		// Token: 0x040006A7 RID: 1703
		k_EHTTPStatusCodeInvalid,
		// Token: 0x040006A8 RID: 1704
		k_EHTTPStatusCode100Continue = 100,
		// Token: 0x040006A9 RID: 1705
		k_EHTTPStatusCode101SwitchingProtocols,
		// Token: 0x040006AA RID: 1706
		k_EHTTPStatusCode200OK = 200,
		// Token: 0x040006AB RID: 1707
		k_EHTTPStatusCode201Created,
		// Token: 0x040006AC RID: 1708
		k_EHTTPStatusCode202Accepted,
		// Token: 0x040006AD RID: 1709
		k_EHTTPStatusCode203NonAuthoritative,
		// Token: 0x040006AE RID: 1710
		k_EHTTPStatusCode204NoContent,
		// Token: 0x040006AF RID: 1711
		k_EHTTPStatusCode205ResetContent,
		// Token: 0x040006B0 RID: 1712
		k_EHTTPStatusCode206PartialContent,
		// Token: 0x040006B1 RID: 1713
		k_EHTTPStatusCode300MultipleChoices = 300,
		// Token: 0x040006B2 RID: 1714
		k_EHTTPStatusCode301MovedPermanently,
		// Token: 0x040006B3 RID: 1715
		k_EHTTPStatusCode302Found,
		// Token: 0x040006B4 RID: 1716
		k_EHTTPStatusCode303SeeOther,
		// Token: 0x040006B5 RID: 1717
		k_EHTTPStatusCode304NotModified,
		// Token: 0x040006B6 RID: 1718
		k_EHTTPStatusCode305UseProxy,
		// Token: 0x040006B7 RID: 1719
		k_EHTTPStatusCode307TemporaryRedirect = 307,
		// Token: 0x040006B8 RID: 1720
		k_EHTTPStatusCode400BadRequest = 400,
		// Token: 0x040006B9 RID: 1721
		k_EHTTPStatusCode401Unauthorized,
		// Token: 0x040006BA RID: 1722
		k_EHTTPStatusCode402PaymentRequired,
		// Token: 0x040006BB RID: 1723
		k_EHTTPStatusCode403Forbidden,
		// Token: 0x040006BC RID: 1724
		k_EHTTPStatusCode404NotFound,
		// Token: 0x040006BD RID: 1725
		k_EHTTPStatusCode405MethodNotAllowed,
		// Token: 0x040006BE RID: 1726
		k_EHTTPStatusCode406NotAcceptable,
		// Token: 0x040006BF RID: 1727
		k_EHTTPStatusCode407ProxyAuthRequired,
		// Token: 0x040006C0 RID: 1728
		k_EHTTPStatusCode408RequestTimeout,
		// Token: 0x040006C1 RID: 1729
		k_EHTTPStatusCode409Conflict,
		// Token: 0x040006C2 RID: 1730
		k_EHTTPStatusCode410Gone,
		// Token: 0x040006C3 RID: 1731
		k_EHTTPStatusCode411LengthRequired,
		// Token: 0x040006C4 RID: 1732
		k_EHTTPStatusCode412PreconditionFailed,
		// Token: 0x040006C5 RID: 1733
		k_EHTTPStatusCode413RequestEntityTooLarge,
		// Token: 0x040006C6 RID: 1734
		k_EHTTPStatusCode414RequestURITooLong,
		// Token: 0x040006C7 RID: 1735
		k_EHTTPStatusCode415UnsupportedMediaType,
		// Token: 0x040006C8 RID: 1736
		k_EHTTPStatusCode416RequestedRangeNotSatisfiable,
		// Token: 0x040006C9 RID: 1737
		k_EHTTPStatusCode417ExpectationFailed,
		// Token: 0x040006CA RID: 1738
		k_EHTTPStatusCode4xxUnknown,
		// Token: 0x040006CB RID: 1739
		k_EHTTPStatusCode429TooManyRequests = 429,
		// Token: 0x040006CC RID: 1740
		k_EHTTPStatusCode500InternalServerError = 500,
		// Token: 0x040006CD RID: 1741
		k_EHTTPStatusCode501NotImplemented,
		// Token: 0x040006CE RID: 1742
		k_EHTTPStatusCode502BadGateway,
		// Token: 0x040006CF RID: 1743
		k_EHTTPStatusCode503ServiceUnavailable,
		// Token: 0x040006D0 RID: 1744
		k_EHTTPStatusCode504GatewayTimeout,
		// Token: 0x040006D1 RID: 1745
		k_EHTTPStatusCode505HTTPVersionNotSupported,
		// Token: 0x040006D2 RID: 1746
		k_EHTTPStatusCode5xxUnknown = 599
	}
}
