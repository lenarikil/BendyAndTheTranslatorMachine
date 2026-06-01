using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000092 RID: 146
	internal class TargetPool
	{
		// Token: 0x06000302 RID: 770 RVA: 0x000147D6 File Offset: 0x000129D6
		internal TargetPool()
		{
			this.m_Pool = new List<int>();
			this.Get();
		}

		// Token: 0x06000303 RID: 771 RVA: 0x000147F0 File Offset: 0x000129F0
		internal int Get()
		{
			int num = this.Get(this.m_Current);
			this.m_Current++;
			return num;
		}

		// Token: 0x06000304 RID: 772 RVA: 0x0001480C File Offset: 0x00012A0C
		private int Get(int i)
		{
			int num;
			if (this.m_Pool.Count > i)
			{
				num = this.m_Pool[i];
			}
			else
			{
				while (this.m_Pool.Count <= i)
				{
					this.m_Pool.Add(Shader.PropertyToID("_TargetPool" + i.ToString()));
				}
				num = this.m_Pool[i];
			}
			return num;
		}

		// Token: 0x06000305 RID: 773 RVA: 0x00014873 File Offset: 0x00012A73
		internal void Reset()
		{
			this.m_Current = 0;
		}

		// Token: 0x040002AE RID: 686
		private readonly List<int> m_Pool;

		// Token: 0x040002AF RID: 687
		private int m_Current;
	}
}
