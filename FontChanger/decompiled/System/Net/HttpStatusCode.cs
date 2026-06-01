using System;

namespace System.Net
{
	// Token: 0x0200057A RID: 1402
	public enum HttpStatusCode
	{
		// Token: 0x0400189E RID: 6302
		Continue = 100,
		// Token: 0x0400189F RID: 6303
		SwitchingProtocols,
		// Token: 0x040018A0 RID: 6304
		Processing,
		// Token: 0x040018A1 RID: 6305
		EarlyHints,
		// Token: 0x040018A2 RID: 6306
		OK = 200,
		// Token: 0x040018A3 RID: 6307
		Created,
		// Token: 0x040018A4 RID: 6308
		Accepted,
		// Token: 0x040018A5 RID: 6309
		NonAuthoritativeInformation,
		// Token: 0x040018A6 RID: 6310
		NoContent,
		// Token: 0x040018A7 RID: 6311
		ResetContent,
		// Token: 0x040018A8 RID: 6312
		PartialContent,
		// Token: 0x040018A9 RID: 6313
		MultiStatus,
		// Token: 0x040018AA RID: 6314
		AlreadyReported,
		// Token: 0x040018AB RID: 6315
		IMUsed = 226,
		// Token: 0x040018AC RID: 6316
		MultipleChoices = 300,
		// Token: 0x040018AD RID: 6317
		Ambiguous = 300,
		// Token: 0x040018AE RID: 6318
		MovedPermanently,
		// Token: 0x040018AF RID: 6319
		Moved = 301,
		// Token: 0x040018B0 RID: 6320
		Found,
		// Token: 0x040018B1 RID: 6321
		Redirect = 302,
		// Token: 0x040018B2 RID: 6322
		SeeOther,
		// Token: 0x040018B3 RID: 6323
		RedirectMethod = 303,
		// Token: 0x040018B4 RID: 6324
		NotModified,
		// Token: 0x040018B5 RID: 6325
		UseProxy,
		// Token: 0x040018B6 RID: 6326
		Unused,
		// Token: 0x040018B7 RID: 6327
		TemporaryRedirect,
		// Token: 0x040018B8 RID: 6328
		RedirectKeepVerb = 307,
		// Token: 0x040018B9 RID: 6329
		PermanentRedirect,
		// Token: 0x040018BA RID: 6330
		BadRequest = 400,
		// Token: 0x040018BB RID: 6331
		Unauthorized,
		// Token: 0x040018BC RID: 6332
		PaymentRequired,
		// Token: 0x040018BD RID: 6333
		Forbidden,
		// Token: 0x040018BE RID: 6334
		NotFound,
		// Token: 0x040018BF RID: 6335
		MethodNotAllowed,
		// Token: 0x040018C0 RID: 6336
		NotAcceptable,
		// Token: 0x040018C1 RID: 6337
		ProxyAuthenticationRequired,
		// Token: 0x040018C2 RID: 6338
		RequestTimeout,
		// Token: 0x040018C3 RID: 6339
		Conflict,
		// Token: 0x040018C4 RID: 6340
		Gone,
		// Token: 0x040018C5 RID: 6341
		LengthRequired,
		// Token: 0x040018C6 RID: 6342
		PreconditionFailed,
		// Token: 0x040018C7 RID: 6343
		RequestEntityTooLarge,
		// Token: 0x040018C8 RID: 6344
		RequestUriTooLong,
		// Token: 0x040018C9 RID: 6345
		UnsupportedMediaType,
		// Token: 0x040018CA RID: 6346
		RequestedRangeNotSatisfiable,
		// Token: 0x040018CB RID: 6347
		ExpectationFailed,
		// Token: 0x040018CC RID: 6348
		MisdirectedRequest = 421,
		// Token: 0x040018CD RID: 6349
		UnprocessableEntity,
		// Token: 0x040018CE RID: 6350
		Locked,
		// Token: 0x040018CF RID: 6351
		FailedDependency,
		// Token: 0x040018D0 RID: 6352
		UpgradeRequired = 426,
		// Token: 0x040018D1 RID: 6353
		PreconditionRequired = 428,
		// Token: 0x040018D2 RID: 6354
		TooManyRequests,
		// Token: 0x040018D3 RID: 6355
		RequestHeaderFieldsTooLarge = 431,
		// Token: 0x040018D4 RID: 6356
		UnavailableForLegalReasons = 451,
		// Token: 0x040018D5 RID: 6357
		InternalServerError = 500,
		// Token: 0x040018D6 RID: 6358
		NotImplemented,
		// Token: 0x040018D7 RID: 6359
		BadGateway,
		// Token: 0x040018D8 RID: 6360
		ServiceUnavailable,
		// Token: 0x040018D9 RID: 6361
		GatewayTimeout,
		// Token: 0x040018DA RID: 6362
		HttpVersionNotSupported,
		// Token: 0x040018DB RID: 6363
		VariantAlsoNegotiates,
		// Token: 0x040018DC RID: 6364
		InsufficientStorage,
		// Token: 0x040018DD RID: 6365
		LoopDetected,
		// Token: 0x040018DE RID: 6366
		NotExtended = 510,
		// Token: 0x040018DF RID: 6367
		NetworkAuthenticationRequired
	}
}
