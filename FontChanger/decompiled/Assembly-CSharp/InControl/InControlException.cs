using System;

namespace InControl
{
	// Token: 0x02000308 RID: 776
	[Serializable]
	public class InControlException : Exception
	{
		// Token: 0x0600217E RID: 8574 RVA: 0x000B865B File Offset: 0x000B685B
		public InControlException()
		{
		}

		// Token: 0x0600217F RID: 8575 RVA: 0x000B8663 File Offset: 0x000B6863
		public InControlException(string message)
			: base(message)
		{
		}

		// Token: 0x06002180 RID: 8576 RVA: 0x000B866C File Offset: 0x000B686C
		public InControlException(string message, Exception inner)
			: base(message, inner)
		{
		}
	}
}
