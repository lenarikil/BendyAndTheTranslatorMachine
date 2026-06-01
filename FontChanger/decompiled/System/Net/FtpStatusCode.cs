using System;

namespace System.Net
{
	// Token: 0x020005CC RID: 1484
	public enum FtpStatusCode
	{
		// Token: 0x04001A78 RID: 6776
		Undefined,
		// Token: 0x04001A79 RID: 6777
		RestartMarker = 110,
		// Token: 0x04001A7A RID: 6778
		ServiceTemporarilyNotAvailable = 120,
		// Token: 0x04001A7B RID: 6779
		DataAlreadyOpen = 125,
		// Token: 0x04001A7C RID: 6780
		OpeningData = 150,
		// Token: 0x04001A7D RID: 6781
		CommandOK = 200,
		// Token: 0x04001A7E RID: 6782
		CommandExtraneous = 202,
		// Token: 0x04001A7F RID: 6783
		DirectoryStatus = 212,
		// Token: 0x04001A80 RID: 6784
		FileStatus,
		// Token: 0x04001A81 RID: 6785
		SystemType = 215,
		// Token: 0x04001A82 RID: 6786
		SendUserCommand = 220,
		// Token: 0x04001A83 RID: 6787
		ClosingControl,
		// Token: 0x04001A84 RID: 6788
		ClosingData = 226,
		// Token: 0x04001A85 RID: 6789
		EnteringPassive,
		// Token: 0x04001A86 RID: 6790
		LoggedInProceed = 230,
		// Token: 0x04001A87 RID: 6791
		ServerWantsSecureSession = 234,
		// Token: 0x04001A88 RID: 6792
		FileActionOK = 250,
		// Token: 0x04001A89 RID: 6793
		PathnameCreated = 257,
		// Token: 0x04001A8A RID: 6794
		SendPasswordCommand = 331,
		// Token: 0x04001A8B RID: 6795
		NeedLoginAccount,
		// Token: 0x04001A8C RID: 6796
		FileCommandPending = 350,
		// Token: 0x04001A8D RID: 6797
		ServiceNotAvailable = 421,
		// Token: 0x04001A8E RID: 6798
		CantOpenData = 425,
		// Token: 0x04001A8F RID: 6799
		ConnectionClosed,
		// Token: 0x04001A90 RID: 6800
		ActionNotTakenFileUnavailableOrBusy = 450,
		// Token: 0x04001A91 RID: 6801
		ActionAbortedLocalProcessingError,
		// Token: 0x04001A92 RID: 6802
		ActionNotTakenInsufficientSpace,
		// Token: 0x04001A93 RID: 6803
		CommandSyntaxError = 500,
		// Token: 0x04001A94 RID: 6804
		ArgumentSyntaxError,
		// Token: 0x04001A95 RID: 6805
		CommandNotImplemented,
		// Token: 0x04001A96 RID: 6806
		BadCommandSequence,
		// Token: 0x04001A97 RID: 6807
		NotLoggedIn = 530,
		// Token: 0x04001A98 RID: 6808
		AccountNeeded = 532,
		// Token: 0x04001A99 RID: 6809
		ActionNotTakenFileUnavailable = 550,
		// Token: 0x04001A9A RID: 6810
		ActionAbortedUnknownPageType,
		// Token: 0x04001A9B RID: 6811
		FileActionAborted,
		// Token: 0x04001A9C RID: 6812
		ActionNotTakenFilenameNotAllowed
	}
}
