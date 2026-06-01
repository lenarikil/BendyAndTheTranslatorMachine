using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000035 RID: 53
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
	public sealed class PostProcessAttribute : Attribute
	{
		// Token: 0x0600010D RID: 269 RVA: 0x00007837 File Offset: 0x00005A37
		public PostProcessAttribute(Type renderer, PostProcessEvent eventType, string menuItem, bool allowInSceneView = true)
		{
			this.renderer = renderer;
			this.eventType = eventType;
			this.menuItem = menuItem;
			this.allowInSceneView = allowInSceneView;
			this.builtinEffect = false;
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00007863 File Offset: 0x00005A63
		internal PostProcessAttribute(Type renderer, string menuItem, bool allowInSceneView = true)
		{
			this.renderer = renderer;
			this.menuItem = menuItem;
			this.allowInSceneView = allowInSceneView;
			this.builtinEffect = true;
		}

		// Token: 0x04000087 RID: 135
		public readonly Type renderer;

		// Token: 0x04000088 RID: 136
		public readonly PostProcessEvent eventType;

		// Token: 0x04000089 RID: 137
		public readonly string menuItem;

		// Token: 0x0400008A RID: 138
		public readonly bool allowInSceneView;

		// Token: 0x0400008B RID: 139
		internal readonly bool builtinEffect;
	}
}
