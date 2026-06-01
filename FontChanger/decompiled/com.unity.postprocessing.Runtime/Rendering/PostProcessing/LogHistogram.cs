using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x0200008B RID: 139
	public sealed class LogHistogram
	{
		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x00012DC6 File Offset: 0x00010FC6
		// (set) Token: 0x060002B8 RID: 696 RVA: 0x00012DCE File Offset: 0x00010FCE
		public ComputeBuffer data { get; private set; }

		// Token: 0x060002B9 RID: 697 RVA: 0x00012DD8 File Offset: 0x00010FD8
		public void Generate(PostProcessRenderContext context)
		{
			if (this.data == null)
			{
				this.m_ThreadX = 16;
				this.m_ThreadY = (RuntimeUtilities.isAndroidOpenGL ? 8 : 16);
				this.data = new ComputeBuffer(128, 4);
			}
			Vector4 histogramScaleOffsetRes = this.GetHistogramScaleOffsetRes(context);
			ComputeShader exposureHistogram = context.resources.computeShaders.exposureHistogram;
			CommandBuffer command = context.command;
			command.BeginSample("LogHistogram");
			int num = exposureHistogram.FindKernel("KEyeHistogramClear");
			command.SetComputeBufferParam(exposureHistogram, num, "_HistogramBuffer", this.data);
			command.DispatchCompute(exposureHistogram, num, Mathf.CeilToInt(128f / (float)this.m_ThreadX), 1, 1);
			num = exposureHistogram.FindKernel("KEyeHistogram");
			command.SetComputeBufferParam(exposureHistogram, num, "_HistogramBuffer", this.data);
			command.SetComputeTextureParam(exposureHistogram, num, "_Source", context.source);
			command.SetComputeVectorParam(exposureHistogram, "_ScaleOffsetRes", histogramScaleOffsetRes);
			command.DispatchCompute(exposureHistogram, num, Mathf.CeilToInt(histogramScaleOffsetRes.z / 2f / (float)this.m_ThreadX), Mathf.CeilToInt(histogramScaleOffsetRes.w / 2f / (float)this.m_ThreadY), 1);
			command.EndSample("LogHistogram");
		}

		// Token: 0x060002BA RID: 698 RVA: 0x00012F04 File Offset: 0x00011104
		public Vector4 GetHistogramScaleOffsetRes(PostProcessRenderContext context)
		{
			float num = 18f;
			float num2 = 1f / num;
			float num3 = 9f * num2;
			return new Vector4(num2, num3, (float)context.width, (float)context.height);
		}

		// Token: 0x060002BB RID: 699 RVA: 0x00012F3C File Offset: 0x0001113C
		public void Release()
		{
			if (this.data != null)
			{
				this.data.Release();
			}
			this.data = null;
		}

		// Token: 0x04000211 RID: 529
		public const int rangeMin = -9;

		// Token: 0x04000212 RID: 530
		public const int rangeMax = 9;

		// Token: 0x04000213 RID: 531
		private const int k_Bins = 128;

		// Token: 0x04000214 RID: 532
		private int m_ThreadX;

		// Token: 0x04000215 RID: 533
		private int m_ThreadY;
	}
}
