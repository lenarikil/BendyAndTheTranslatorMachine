using System;

namespace UnityEngine.Android
{
	// Token: 0x02000015 RID: 21
	public class AndroidAssetPackUseMobileDataRequestResult
	{
		// Token: 0x06000225 RID: 549 RVA: 0x000095B0 File Offset: 0x000077B0
		internal AndroidAssetPackUseMobileDataRequestResult(bool allowed)
		{
			this.allowed = allowed;
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000226 RID: 550 RVA: 0x000095C1 File Offset: 0x000077C1
		public bool allowed { get; }
	}
}
