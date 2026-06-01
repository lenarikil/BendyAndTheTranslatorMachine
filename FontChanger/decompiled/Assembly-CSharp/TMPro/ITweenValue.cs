using System;

namespace TMPro
{
	// Token: 0x02000298 RID: 664
	internal interface ITweenValue
	{
		// Token: 0x06001BFE RID: 7166
		void TweenValue(float floatPercentage);

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06001BFF RID: 7167
		bool ignoreTimeScale { get; }

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06001C00 RID: 7168
		float duration { get; }

		// Token: 0x06001C01 RID: 7169
		bool ValidTarget();
	}
}
