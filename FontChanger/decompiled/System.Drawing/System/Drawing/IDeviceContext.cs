using System;

namespace System.Drawing
{
	// Token: 0x02000031 RID: 49
	public interface IDeviceContext : IDisposable
	{
		// Token: 0x060000E7 RID: 231
		IntPtr GetHdc();

		// Token: 0x060000E8 RID: 232
		void ReleaseHdc();
	}
}
