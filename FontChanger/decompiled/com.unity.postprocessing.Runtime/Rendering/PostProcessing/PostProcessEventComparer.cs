using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000081 RID: 129
	public struct PostProcessEventComparer : IEqualityComparer<PostProcessEvent>
	{
		// Token: 0x0600021F RID: 543 RVA: 0x0000F836 File Offset: 0x0000DA36
		public bool Equals(PostProcessEvent x, PostProcessEvent y)
		{
			return x == y;
		}

		// Token: 0x06000220 RID: 544 RVA: 0x0000F83C File Offset: 0x0000DA3C
		public int GetHashCode(PostProcessEvent obj)
		{
			return (int)obj;
		}
	}
}
