using System;
using System.Runtime.InteropServices;

namespace System.Security
{
	// Token: 0x0200028D RID: 653
	public static class SecureStringMarshal
	{
		// Token: 0x060014AA RID: 5290 RVA: 0x000543AE File Offset: 0x000525AE
		public static IntPtr SecureStringToCoTaskMemAnsi(SecureString s)
		{
			return Marshal.SecureStringToCoTaskMemAnsi(s);
		}

		// Token: 0x060014AB RID: 5291 RVA: 0x000543B6 File Offset: 0x000525B6
		public static IntPtr SecureStringToGlobalAllocAnsi(SecureString s)
		{
			return Marshal.SecureStringToGlobalAllocAnsi(s);
		}

		// Token: 0x060014AC RID: 5292 RVA: 0x000543BE File Offset: 0x000525BE
		public static IntPtr SecureStringToCoTaskMemUnicode(SecureString s)
		{
			return Marshal.SecureStringToCoTaskMemUnicode(s);
		}

		// Token: 0x060014AD RID: 5293 RVA: 0x000543C6 File Offset: 0x000525C6
		public static IntPtr SecureStringToGlobalAllocUnicode(SecureString s)
		{
			return Marshal.SecureStringToGlobalAllocUnicode(s);
		}
	}
}
