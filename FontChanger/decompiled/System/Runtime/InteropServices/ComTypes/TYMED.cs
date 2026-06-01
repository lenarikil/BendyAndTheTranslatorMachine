using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x02000191 RID: 401
	[Flags]
	public enum TYMED
	{
		// Token: 0x0400070D RID: 1805
		TYMED_HGLOBAL = 1,
		// Token: 0x0400070E RID: 1806
		TYMED_FILE = 2,
		// Token: 0x0400070F RID: 1807
		TYMED_ISTREAM = 4,
		// Token: 0x04000710 RID: 1808
		TYMED_ISTORAGE = 8,
		// Token: 0x04000711 RID: 1809
		TYMED_GDI = 16,
		// Token: 0x04000712 RID: 1810
		TYMED_MFPICT = 32,
		// Token: 0x04000713 RID: 1811
		TYMED_ENHMF = 64,
		// Token: 0x04000714 RID: 1812
		TYMED_NULL = 0
	}
}
