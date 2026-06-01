using System;

namespace UnityEngine.PostProcessing
{
	// Token: 0x0200002C RID: 44
	[Serializable]
	public abstract class PostProcessingModel
	{
		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x0000708D File Offset: 0x0000528D
		// (set) Token: 0x060000F1 RID: 241 RVA: 0x00007095 File Offset: 0x00005295
		public bool enabled
		{
			get
			{
				return this.m_Enabled;
			}
			set
			{
				this.m_Enabled = value;
				if (value)
				{
					this.OnValidate();
				}
			}
		}

		// Token: 0x060000F2 RID: 242
		public abstract void Reset();

		// Token: 0x060000F3 RID: 243 RVA: 0x000070A7 File Offset: 0x000052A7
		public virtual void OnValidate()
		{
		}

		// Token: 0x0400006A RID: 106
		[SerializeField]
		[GetSet("enabled")]
		private bool m_Enabled;
	}
}
