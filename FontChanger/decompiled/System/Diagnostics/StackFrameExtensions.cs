using System;

namespace System.Diagnostics
{
	// Token: 0x02000210 RID: 528
	public static class StackFrameExtensions
	{
		// Token: 0x06000F3C RID: 3900 RVA: 0x00044A07 File Offset: 0x00042C07
		public static bool HasNativeImage(this StackFrame stackFrame)
		{
			return stackFrame.GetNativeImageBase() != IntPtr.Zero;
		}

		// Token: 0x06000F3D RID: 3901 RVA: 0x00044A19 File Offset: 0x00042C19
		public static bool HasMethod(this StackFrame stackFrame)
		{
			return stackFrame.GetMethod() != null;
		}

		// Token: 0x06000F3E RID: 3902 RVA: 0x00044A27 File Offset: 0x00042C27
		public static bool HasILOffset(this StackFrame stackFrame)
		{
			return stackFrame.GetILOffset() != -1;
		}

		// Token: 0x06000F3F RID: 3903 RVA: 0x00044A35 File Offset: 0x00042C35
		public static bool HasSource(this StackFrame stackFrame)
		{
			return stackFrame.GetFileName() != null;
		}

		// Token: 0x06000F40 RID: 3904 RVA: 0x00011E31 File Offset: 0x00010031
		public static IntPtr GetNativeIP(this StackFrame stackFrame)
		{
			return IntPtr.Zero;
		}

		// Token: 0x06000F41 RID: 3905 RVA: 0x00011E31 File Offset: 0x00010031
		public static IntPtr GetNativeImageBase(this StackFrame stackFrame)
		{
			return IntPtr.Zero;
		}
	}
}
