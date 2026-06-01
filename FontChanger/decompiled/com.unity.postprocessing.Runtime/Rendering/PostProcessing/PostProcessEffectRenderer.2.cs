using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x0200007E RID: 126
	public abstract class PostProcessEffectRenderer<T> : PostProcessEffectRenderer where T : PostProcessEffectSettings
	{
		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000214 RID: 532 RVA: 0x0000F601 File Offset: 0x0000D801
		// (set) Token: 0x06000215 RID: 533 RVA: 0x0000F609 File Offset: 0x0000D809
		public T settings { get; internal set; }

		// Token: 0x06000216 RID: 534 RVA: 0x0000F612 File Offset: 0x0000D812
		internal override void SetSettings(PostProcessEffectSettings settings)
		{
			this.settings = (T)((object)settings);
		}
	}
}
