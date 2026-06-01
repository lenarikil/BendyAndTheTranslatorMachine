using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x0200004F RID: 79
	[Serializable]
	public sealed class Dithering
	{
		// Token: 0x0600014C RID: 332 RVA: 0x0000A9C8 File Offset: 0x00008BC8
		internal void Render(PostProcessRenderContext context)
		{
			Texture2D[] blueNoise = context.resources.blueNoise64;
			int num = this.m_NoiseTextureIndex + 1;
			this.m_NoiseTextureIndex = num;
			if (num >= blueNoise.Length)
			{
				this.m_NoiseTextureIndex = 0;
			}
			float value = Random.value;
			float value2 = Random.value;
			Texture2D texture2D = blueNoise[this.m_NoiseTextureIndex];
			PropertySheet uberSheet = context.uberSheet;
			uberSheet.properties.SetTexture(ShaderIDs.DitheringTex, texture2D);
			uberSheet.properties.SetVector(ShaderIDs.Dithering_Coords, new Vector4((float)context.screenWidth / (float)texture2D.width, (float)context.screenHeight / (float)texture2D.height, value, value2));
		}

		// Token: 0x04000105 RID: 261
		private int m_NoiseTextureIndex;
	}
}
