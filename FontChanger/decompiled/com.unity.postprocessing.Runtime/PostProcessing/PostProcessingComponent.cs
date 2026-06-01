using System;

namespace UnityEngine.PostProcessing
{
	// Token: 0x02000028 RID: 40
	public abstract class PostProcessingComponent<T> : PostProcessingComponentBase where T : PostProcessingModel
	{
		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000DB RID: 219 RVA: 0x00006FB9 File Offset: 0x000051B9
		// (set) Token: 0x060000DC RID: 220 RVA: 0x00006FC1 File Offset: 0x000051C1
		public T model { get; internal set; }

		// Token: 0x060000DD RID: 221 RVA: 0x00006FCA File Offset: 0x000051CA
		public virtual void Init(PostProcessingContext pcontext, T pmodel)
		{
			this.context = pcontext;
			this.model = pmodel;
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00006FDA File Offset: 0x000051DA
		public override PostProcessingModel GetModel()
		{
			return this.model;
		}
	}
}
