using System;

namespace I2.Loc
{
	// Token: 0x02000493 RID: 1171
	public class TranslationJob : IDisposable
	{
		// Token: 0x06002663 RID: 9827 RVA: 0x000F3FCE File Offset: 0x000F21CE
		public virtual TranslationJob.eJobState GetState()
		{
			return this.mJobState;
		}

		// Token: 0x06002664 RID: 9828 RVA: 0x000F3FD6 File Offset: 0x000F21D6
		public virtual void Dispose()
		{
		}

		// Token: 0x04001EDD RID: 7901
		public TranslationJob.eJobState mJobState;

		// Token: 0x0200062A RID: 1578
		public enum eJobState
		{
			// Token: 0x040031A6 RID: 12710
			Running,
			// Token: 0x040031A7 RID: 12711
			Succeeded,
			// Token: 0x040031A8 RID: 12712
			Failed
		}
	}
}
