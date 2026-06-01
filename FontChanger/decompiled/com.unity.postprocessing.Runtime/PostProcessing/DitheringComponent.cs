using System;

namespace UnityEngine.PostProcessing
{
	// Token: 0x0200000D RID: 13
	public sealed class DitheringComponent : PostProcessingComponentRenderTexture<DitheringModel>
	{
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000041 RID: 65 RVA: 0x0000411A File Offset: 0x0000231A
		public override bool active
		{
			get
			{
				return base.model.enabled && !this.context.interrupted;
			}
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00004139 File Offset: 0x00002339
		public override void OnDisable()
		{
			this.noiseTextures = null;
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00004144 File Offset: 0x00002344
		private void LoadNoiseTextures()
		{
			this.noiseTextures = new Texture2D[64];
			for (int i = 0; i < 64; i++)
			{
				this.noiseTextures[i] = Resources.Load<Texture2D>("Bluenoise64/LDR_LLL1_" + i.ToString());
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x0000418C File Offset: 0x0000238C
		public override void Prepare(Material uberMaterial)
		{
			int num = this.textureIndex + 1;
			this.textureIndex = num;
			if (num >= 64)
			{
				this.textureIndex = 0;
			}
			float value = Random.value;
			float value2 = Random.value;
			if (this.noiseTextures == null)
			{
				this.LoadNoiseTextures();
			}
			Texture2D texture2D = this.noiseTextures[this.textureIndex];
			uberMaterial.EnableKeyword("DITHERING");
			uberMaterial.SetTexture(DitheringComponent.Uniforms._DitheringTex, texture2D);
			uberMaterial.SetVector(DitheringComponent.Uniforms._DitheringCoords, new Vector4((float)this.context.width / (float)texture2D.width, (float)this.context.height / (float)texture2D.height, value, value2));
		}

		// Token: 0x04000016 RID: 22
		private Texture2D[] noiseTextures;

		// Token: 0x04000017 RID: 23
		private int textureIndex;

		// Token: 0x04000018 RID: 24
		private const int k_TextureCount = 64;

		// Token: 0x020000A0 RID: 160
		private static class Uniforms
		{
			// Token: 0x0400030C RID: 780
			internal static readonly int _DitheringTex = Shader.PropertyToID("_DitheringTex");

			// Token: 0x0400030D RID: 781
			internal static readonly int _DitheringCoords = Shader.PropertyToID("_DitheringCoords");
		}
	}
}
