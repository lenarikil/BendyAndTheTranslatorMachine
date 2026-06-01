using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000066 RID: 102
	[Serializable]
	public sealed class HistogramMonitor : Monitor
	{
		// Token: 0x060001A2 RID: 418 RVA: 0x0000DC3F File Offset: 0x0000BE3F
		internal override void OnDisable()
		{
			base.OnDisable();
			if (this.m_Data != null)
			{
				this.m_Data.Release();
			}
			this.m_Data = null;
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x0000DC61 File Offset: 0x0000BE61
		internal override bool NeedsHalfRes()
		{
			return true;
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x0000DC64 File Offset: 0x0000BE64
		internal override bool ShaderResourcesAvailable(PostProcessRenderContext context)
		{
			return context.resources.computeShaders.gammaHistogram;
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0000DC7C File Offset: 0x0000BE7C
		internal override void Render(PostProcessRenderContext context)
		{
			base.CheckOutput(this.width, this.height);
			if (this.m_Data == null)
			{
				this.m_Data = new ComputeBuffer(256, 4);
			}
			ComputeShader gammaHistogram = context.resources.computeShaders.gammaHistogram;
			CommandBuffer command = context.command;
			command.BeginSample("GammaHistogram");
			int num = gammaHistogram.FindKernel("KHistogramClear");
			command.SetComputeBufferParam(gammaHistogram, num, "_HistogramBuffer", this.m_Data);
			command.DispatchCompute(gammaHistogram, num, Mathf.CeilToInt(16f), 1, 1);
			num = gammaHistogram.FindKernel("KHistogramGather");
			Vector4 vector = new Vector4((float)(context.width / 2), (float)(context.height / 2), (float)(RuntimeUtilities.isLinearColorSpace ? 1 : 0), (float)this.channel);
			command.SetComputeVectorParam(gammaHistogram, "_Params", vector);
			command.SetComputeTextureParam(gammaHistogram, num, "_Source", ShaderIDs.HalfResFinalCopy);
			command.SetComputeBufferParam(gammaHistogram, num, "_HistogramBuffer", this.m_Data);
			command.DispatchCompute(gammaHistogram, num, Mathf.CeilToInt(vector.x / 16f), Mathf.CeilToInt(vector.y / 16f), 1);
			PropertySheet propertySheet = context.propertySheets.Get(context.resources.shaders.gammaHistogram);
			propertySheet.properties.SetVector(ShaderIDs.Params, new Vector4((float)this.width, (float)this.height, 0f, 0f));
			propertySheet.properties.SetBuffer(ShaderIDs.HistogramBuffer, this.m_Data);
			command.BlitFullscreenTriangle(BuiltinRenderTextureType.None, base.output, propertySheet, 0, false);
			command.EndSample("GammaHistogram");
		}

		// Token: 0x0400015B RID: 347
		public int width = 512;

		// Token: 0x0400015C RID: 348
		public int height = 256;

		// Token: 0x0400015D RID: 349
		public HistogramMonitor.Channel channel = HistogramMonitor.Channel.Master;

		// Token: 0x0400015E RID: 350
		private ComputeBuffer m_Data;

		// Token: 0x0400015F RID: 351
		private const int k_NumBins = 256;

		// Token: 0x04000160 RID: 352
		private const int k_ThreadGroupSizeX = 16;

		// Token: 0x04000161 RID: 353
		private const int k_ThreadGroupSizeY = 16;

		// Token: 0x020000E7 RID: 231
		public enum Channel
		{
			// Token: 0x0400048B RID: 1163
			Red,
			// Token: 0x0400048C RID: 1164
			Green,
			// Token: 0x0400048D RID: 1165
			Blue,
			// Token: 0x0400048E RID: 1166
			Master
		}
	}
}
