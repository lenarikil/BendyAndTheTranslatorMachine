using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000056 RID: 86
	[PostProcess(typeof(MotionBlurRenderer), "Unity/Motion Blur", false)]
	[Serializable]
	public sealed class MotionBlur : PostProcessEffectSettings
	{
		// Token: 0x0600015D RID: 349 RVA: 0x0000B0B1 File Offset: 0x000092B1
		public override bool IsEnabledAndSupported(PostProcessRenderContext context)
		{
			return this.enabled.value && this.shutterAngle.value > 0f && SystemInfo.supportsMotionVectors && RenderTextureFormat.RGHalf.IsSupported() && !RuntimeUtilities.isVREnabled;
		}

		// Token: 0x04000117 RID: 279
		[Range(0f, 360f)]
		[Tooltip("The angle of rotary shutter. Larger values give longer exposure.")]
		public FloatParameter shutterAngle = new FloatParameter
		{
			value = 270f
		};

		// Token: 0x04000118 RID: 280
		[Range(4f, 32f)]
		[Tooltip("The amount of sample points, which affects quality and performances.")]
		public IntParameter sampleCount = new IntParameter
		{
			value = 10
		};
	}
}
