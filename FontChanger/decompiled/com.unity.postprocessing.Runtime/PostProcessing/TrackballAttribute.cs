using System;

namespace UnityEngine.PostProcessing
{
	// Token: 0x02000005 RID: 5
	public sealed class TrackballAttribute : PropertyAttribute
	{
		// Token: 0x06000005 RID: 5 RVA: 0x000020E1 File Offset: 0x000002E1
		public TrackballAttribute(string method)
		{
			this.method = method;
		}

		// Token: 0x04000004 RID: 4
		public readonly string method;
	}
}
