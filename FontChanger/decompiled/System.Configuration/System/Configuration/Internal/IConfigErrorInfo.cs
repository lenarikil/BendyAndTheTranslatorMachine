using System;

namespace System.Configuration.Internal
{
	// Token: 0x0200007B RID: 123
	public interface IConfigErrorInfo
	{
		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000427 RID: 1063
		string Filename { get; }

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000428 RID: 1064
		int LineNumber { get; }
	}
}
