using System;

namespace System.IO.MemoryMappedFiles
{
	// Token: 0x02000334 RID: 820
	[Serializable]
	public enum MemoryMappedFileAccess
	{
		// Token: 0x04000BEF RID: 3055
		ReadWrite,
		// Token: 0x04000BF0 RID: 3056
		Read,
		// Token: 0x04000BF1 RID: 3057
		Write,
		// Token: 0x04000BF2 RID: 3058
		CopyOnWrite,
		// Token: 0x04000BF3 RID: 3059
		ReadExecute,
		// Token: 0x04000BF4 RID: 3060
		ReadWriteExecute
	}
}
