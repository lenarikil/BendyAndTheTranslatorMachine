using System;

namespace UnityEngine.PostProcessing
{
	// Token: 0x02000003 RID: 3
	public sealed class GetSetAttribute : PropertyAttribute
	{
		// Token: 0x06000003 RID: 3 RVA: 0x000020C3 File Offset: 0x000002C3
		public GetSetAttribute(string name)
		{
			this.name = name;
		}

		// Token: 0x04000001 RID: 1
		public readonly string name;

		// Token: 0x04000002 RID: 2
		public bool dirty;
	}
}
