using System;

namespace System.Text.RegularExpressions
{
	// Token: 0x02000208 RID: 520
	[Flags]
	public enum RegexOptions
	{
		// Token: 0x04000938 RID: 2360
		None = 0,
		// Token: 0x04000939 RID: 2361
		IgnoreCase = 1,
		// Token: 0x0400093A RID: 2362
		Multiline = 2,
		// Token: 0x0400093B RID: 2363
		ExplicitCapture = 4,
		// Token: 0x0400093C RID: 2364
		Compiled = 8,
		// Token: 0x0400093D RID: 2365
		Singleline = 16,
		// Token: 0x0400093E RID: 2366
		IgnorePatternWhitespace = 32,
		// Token: 0x0400093F RID: 2367
		RightToLeft = 64,
		// Token: 0x04000940 RID: 2368
		ECMAScript = 256,
		// Token: 0x04000941 RID: 2369
		CultureInvariant = 512
	}
}
