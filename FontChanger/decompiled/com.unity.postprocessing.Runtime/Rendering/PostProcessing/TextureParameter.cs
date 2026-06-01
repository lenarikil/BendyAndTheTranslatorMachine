using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000077 RID: 119
	[Serializable]
	public sealed class TextureParameter : ParameterOverride<Texture>
	{
		// Token: 0x060001E6 RID: 486 RVA: 0x0000EA70 File Offset: 0x0000CC70
		public override void Interp(Texture from, Texture to, float t)
		{
			if (from == null && to == null)
			{
				this.value = null;
				return;
			}
			if (from != null && to != null)
			{
				this.value = TextureLerper.instance.Lerp(from, to, t);
				return;
			}
			bool flag;
			if (to != null)
			{
				flag = to is Texture3D || (to is RenderTexture && ((RenderTexture)to).volumeDepth > 1);
			}
			else
			{
				flag = from is Texture3D || (from is RenderTexture && ((RenderTexture)from).volumeDepth > 1);
			}
			Texture texture;
			switch (this.defaultState)
			{
			case TextureParameterDefault.Black:
				texture = (flag ? RuntimeUtilities.blackTexture3D : RuntimeUtilities.blackTexture);
				break;
			case TextureParameterDefault.White:
				texture = (flag ? RuntimeUtilities.whiteTexture3D : RuntimeUtilities.whiteTexture);
				break;
			case TextureParameterDefault.Transparent:
				texture = (flag ? RuntimeUtilities.transparentTexture3D : RuntimeUtilities.transparentTexture);
				break;
			case TextureParameterDefault.Lut2D:
				texture = RuntimeUtilities.GetLutStrip((from != null) ? from.height : to.height);
				break;
			default:
				texture = null;
				break;
			}
			if (from == null)
			{
				from = texture;
			}
			if (to == null)
			{
				to = texture;
			}
			if (from == null || to == null)
			{
				base.Interp(from, to, t);
				return;
			}
			this.value = TextureLerper.instance.Lerp(from, to, t);
		}

		// Token: 0x0400017F RID: 383
		public TextureParameterDefault defaultState = TextureParameterDefault.Black;
	}
}
