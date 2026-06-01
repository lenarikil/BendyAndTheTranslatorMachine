using System;

namespace Steamworks
{
	// Token: 0x02000105 RID: 261
	public enum EResult
	{
		// Token: 0x0400056A RID: 1386
		k_EResultOK = 1,
		// Token: 0x0400056B RID: 1387
		k_EResultFail,
		// Token: 0x0400056C RID: 1388
		k_EResultNoConnection,
		// Token: 0x0400056D RID: 1389
		k_EResultInvalidPassword = 5,
		// Token: 0x0400056E RID: 1390
		k_EResultLoggedInElsewhere,
		// Token: 0x0400056F RID: 1391
		k_EResultInvalidProtocolVer,
		// Token: 0x04000570 RID: 1392
		k_EResultInvalidParam,
		// Token: 0x04000571 RID: 1393
		k_EResultFileNotFound,
		// Token: 0x04000572 RID: 1394
		k_EResultBusy,
		// Token: 0x04000573 RID: 1395
		k_EResultInvalidState,
		// Token: 0x04000574 RID: 1396
		k_EResultInvalidName,
		// Token: 0x04000575 RID: 1397
		k_EResultInvalidEmail,
		// Token: 0x04000576 RID: 1398
		k_EResultDuplicateName,
		// Token: 0x04000577 RID: 1399
		k_EResultAccessDenied,
		// Token: 0x04000578 RID: 1400
		k_EResultTimeout,
		// Token: 0x04000579 RID: 1401
		k_EResultBanned,
		// Token: 0x0400057A RID: 1402
		k_EResultAccountNotFound,
		// Token: 0x0400057B RID: 1403
		k_EResultInvalidSteamID,
		// Token: 0x0400057C RID: 1404
		k_EResultServiceUnavailable,
		// Token: 0x0400057D RID: 1405
		k_EResultNotLoggedOn,
		// Token: 0x0400057E RID: 1406
		k_EResultPending,
		// Token: 0x0400057F RID: 1407
		k_EResultEncryptionFailure,
		// Token: 0x04000580 RID: 1408
		k_EResultInsufficientPrivilege,
		// Token: 0x04000581 RID: 1409
		k_EResultLimitExceeded,
		// Token: 0x04000582 RID: 1410
		k_EResultRevoked,
		// Token: 0x04000583 RID: 1411
		k_EResultExpired,
		// Token: 0x04000584 RID: 1412
		k_EResultAlreadyRedeemed,
		// Token: 0x04000585 RID: 1413
		k_EResultDuplicateRequest,
		// Token: 0x04000586 RID: 1414
		k_EResultAlreadyOwned,
		// Token: 0x04000587 RID: 1415
		k_EResultIPNotFound,
		// Token: 0x04000588 RID: 1416
		k_EResultPersistFailed,
		// Token: 0x04000589 RID: 1417
		k_EResultLockingFailed,
		// Token: 0x0400058A RID: 1418
		k_EResultLogonSessionReplaced,
		// Token: 0x0400058B RID: 1419
		k_EResultConnectFailed,
		// Token: 0x0400058C RID: 1420
		k_EResultHandshakeFailed,
		// Token: 0x0400058D RID: 1421
		k_EResultIOFailure,
		// Token: 0x0400058E RID: 1422
		k_EResultRemoteDisconnect,
		// Token: 0x0400058F RID: 1423
		k_EResultShoppingCartNotFound,
		// Token: 0x04000590 RID: 1424
		k_EResultBlocked,
		// Token: 0x04000591 RID: 1425
		k_EResultIgnored,
		// Token: 0x04000592 RID: 1426
		k_EResultNoMatch,
		// Token: 0x04000593 RID: 1427
		k_EResultAccountDisabled,
		// Token: 0x04000594 RID: 1428
		k_EResultServiceReadOnly,
		// Token: 0x04000595 RID: 1429
		k_EResultAccountNotFeatured,
		// Token: 0x04000596 RID: 1430
		k_EResultAdministratorOK,
		// Token: 0x04000597 RID: 1431
		k_EResultContentVersion,
		// Token: 0x04000598 RID: 1432
		k_EResultTryAnotherCM,
		// Token: 0x04000599 RID: 1433
		k_EResultPasswordRequiredToKickSession,
		// Token: 0x0400059A RID: 1434
		k_EResultAlreadyLoggedInElsewhere,
		// Token: 0x0400059B RID: 1435
		k_EResultSuspended,
		// Token: 0x0400059C RID: 1436
		k_EResultCancelled,
		// Token: 0x0400059D RID: 1437
		k_EResultDataCorruption,
		// Token: 0x0400059E RID: 1438
		k_EResultDiskFull,
		// Token: 0x0400059F RID: 1439
		k_EResultRemoteCallFailed,
		// Token: 0x040005A0 RID: 1440
		k_EResultPasswordUnset,
		// Token: 0x040005A1 RID: 1441
		k_EResultExternalAccountUnlinked,
		// Token: 0x040005A2 RID: 1442
		k_EResultPSNTicketInvalid,
		// Token: 0x040005A3 RID: 1443
		k_EResultExternalAccountAlreadyLinked,
		// Token: 0x040005A4 RID: 1444
		k_EResultRemoteFileConflict,
		// Token: 0x040005A5 RID: 1445
		k_EResultIllegalPassword,
		// Token: 0x040005A6 RID: 1446
		k_EResultSameAsPreviousValue,
		// Token: 0x040005A7 RID: 1447
		k_EResultAccountLogonDenied,
		// Token: 0x040005A8 RID: 1448
		k_EResultCannotUseOldPassword,
		// Token: 0x040005A9 RID: 1449
		k_EResultInvalidLoginAuthCode,
		// Token: 0x040005AA RID: 1450
		k_EResultAccountLogonDeniedNoMail,
		// Token: 0x040005AB RID: 1451
		k_EResultHardwareNotCapableOfIPT,
		// Token: 0x040005AC RID: 1452
		k_EResultIPTInitError,
		// Token: 0x040005AD RID: 1453
		k_EResultParentalControlRestricted,
		// Token: 0x040005AE RID: 1454
		k_EResultFacebookQueryError,
		// Token: 0x040005AF RID: 1455
		k_EResultExpiredLoginAuthCode,
		// Token: 0x040005B0 RID: 1456
		k_EResultIPLoginRestrictionFailed,
		// Token: 0x040005B1 RID: 1457
		k_EResultAccountLockedDown,
		// Token: 0x040005B2 RID: 1458
		k_EResultAccountLogonDeniedVerifiedEmailRequired,
		// Token: 0x040005B3 RID: 1459
		k_EResultNoMatchingURL,
		// Token: 0x040005B4 RID: 1460
		k_EResultBadResponse,
		// Token: 0x040005B5 RID: 1461
		k_EResultRequirePasswordReEntry,
		// Token: 0x040005B6 RID: 1462
		k_EResultValueOutOfRange,
		// Token: 0x040005B7 RID: 1463
		k_EResultUnexpectedError,
		// Token: 0x040005B8 RID: 1464
		k_EResultDisabled,
		// Token: 0x040005B9 RID: 1465
		k_EResultInvalidCEGSubmission,
		// Token: 0x040005BA RID: 1466
		k_EResultRestrictedDevice,
		// Token: 0x040005BB RID: 1467
		k_EResultRegionLocked,
		// Token: 0x040005BC RID: 1468
		k_EResultRateLimitExceeded,
		// Token: 0x040005BD RID: 1469
		k_EResultAccountLoginDeniedNeedTwoFactor,
		// Token: 0x040005BE RID: 1470
		k_EResultItemDeleted,
		// Token: 0x040005BF RID: 1471
		k_EResultAccountLoginDeniedThrottle,
		// Token: 0x040005C0 RID: 1472
		k_EResultTwoFactorCodeMismatch,
		// Token: 0x040005C1 RID: 1473
		k_EResultTwoFactorActivationCodeMismatch,
		// Token: 0x040005C2 RID: 1474
		k_EResultAccountAssociatedToMultiplePartners,
		// Token: 0x040005C3 RID: 1475
		k_EResultNotModified,
		// Token: 0x040005C4 RID: 1476
		k_EResultNoMobileDevice,
		// Token: 0x040005C5 RID: 1477
		k_EResultTimeNotSynced,
		// Token: 0x040005C6 RID: 1478
		k_EResultSmsCodeFailed,
		// Token: 0x040005C7 RID: 1479
		k_EResultAccountLimitExceeded,
		// Token: 0x040005C8 RID: 1480
		k_EResultAccountActivityLimitExceeded,
		// Token: 0x040005C9 RID: 1481
		k_EResultPhoneActivityLimitExceeded,
		// Token: 0x040005CA RID: 1482
		k_EResultRefundToWallet,
		// Token: 0x040005CB RID: 1483
		k_EResultEmailSendFailure,
		// Token: 0x040005CC RID: 1484
		k_EResultNotSettled,
		// Token: 0x040005CD RID: 1485
		k_EResultNeedCaptcha,
		// Token: 0x040005CE RID: 1486
		k_EResultGSLTDenied,
		// Token: 0x040005CF RID: 1487
		k_EResultGSOwnerDenied,
		// Token: 0x040005D0 RID: 1488
		k_EResultInvalidItemType,
		// Token: 0x040005D1 RID: 1489
		k_EResultIPBanned,
		// Token: 0x040005D2 RID: 1490
		k_EResultGSLTExpired
	}
}
