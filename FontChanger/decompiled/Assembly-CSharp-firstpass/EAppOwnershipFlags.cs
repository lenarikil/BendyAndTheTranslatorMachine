using System;

namespace Steamworks
{
	// Token: 0x0200010D RID: 269
	[Flags]
	public enum EAppOwnershipFlags
	{
		// Token: 0x04000619 RID: 1561
		k_EAppOwnershipFlags_None = 0,
		// Token: 0x0400061A RID: 1562
		k_EAppOwnershipFlags_OwnsLicense = 1,
		// Token: 0x0400061B RID: 1563
		k_EAppOwnershipFlags_FreeLicense = 2,
		// Token: 0x0400061C RID: 1564
		k_EAppOwnershipFlags_RegionRestricted = 4,
		// Token: 0x0400061D RID: 1565
		k_EAppOwnershipFlags_LowViolence = 8,
		// Token: 0x0400061E RID: 1566
		k_EAppOwnershipFlags_InvalidPlatform = 16,
		// Token: 0x0400061F RID: 1567
		k_EAppOwnershipFlags_SharedLicense = 32,
		// Token: 0x04000620 RID: 1568
		k_EAppOwnershipFlags_FreeWeekend = 64,
		// Token: 0x04000621 RID: 1569
		k_EAppOwnershipFlags_RetailLicense = 128,
		// Token: 0x04000622 RID: 1570
		k_EAppOwnershipFlags_LicenseLocked = 256,
		// Token: 0x04000623 RID: 1571
		k_EAppOwnershipFlags_LicensePending = 512,
		// Token: 0x04000624 RID: 1572
		k_EAppOwnershipFlags_LicenseExpired = 1024,
		// Token: 0x04000625 RID: 1573
		k_EAppOwnershipFlags_LicensePermanent = 2048,
		// Token: 0x04000626 RID: 1574
		k_EAppOwnershipFlags_LicenseRecurring = 4096,
		// Token: 0x04000627 RID: 1575
		k_EAppOwnershipFlags_LicenseCanceled = 8192,
		// Token: 0x04000628 RID: 1576
		k_EAppOwnershipFlags_AutoGrant = 16384,
		// Token: 0x04000629 RID: 1577
		k_EAppOwnershipFlags_PendingGift = 32768,
		// Token: 0x0400062A RID: 1578
		k_EAppOwnershipFlags_RentalNotActivated = 65536,
		// Token: 0x0400062B RID: 1579
		k_EAppOwnershipFlags_Rental = 131072
	}
}
