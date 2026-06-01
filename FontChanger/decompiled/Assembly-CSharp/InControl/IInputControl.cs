using System;

namespace InControl
{
	// Token: 0x020002FE RID: 766
	public interface IInputControl
	{
		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06002108 RID: 8456
		bool HasChanged { get; }

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x06002109 RID: 8457
		bool IsPressed { get; }

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x0600210A RID: 8458
		bool WasPressed { get; }

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x0600210B RID: 8459
		bool WasReleased { get; }

		// Token: 0x0600210C RID: 8460
		void ClearInputState();
	}
}
