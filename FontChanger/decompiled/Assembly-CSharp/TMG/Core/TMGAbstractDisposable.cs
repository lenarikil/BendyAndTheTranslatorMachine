using System;

namespace TMG.Core
{
	// Token: 0x020002D1 RID: 721
	public abstract class TMGAbstractDisposable : IDisposable
	{
		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06001F67 RID: 8039 RVA: 0x000B263F File Offset: 0x000B083F
		// (set) Token: 0x06001F68 RID: 8040 RVA: 0x000B2647 File Offset: 0x000B0847
		public bool IsDisposed { get; private set; }

		// Token: 0x06001F69 RID: 8041 RVA: 0x000B2650 File Offset: 0x000B0850
		public void Dispose()
		{
			if (this.IsDisposed)
			{
				return;
			}
			this.OnDisposed();
			this.IsDisposed = true;
			GC.SuppressFinalize(this);
		}

		// Token: 0x06001F6A RID: 8042 RVA: 0x000B266E File Offset: 0x000B086E
		protected virtual void OnDisposed()
		{
		}
	}
}
