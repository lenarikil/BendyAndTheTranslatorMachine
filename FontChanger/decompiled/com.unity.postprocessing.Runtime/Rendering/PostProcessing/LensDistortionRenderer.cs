using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000055 RID: 85
	public sealed class LensDistortionRenderer : PostProcessEffectRenderer<LensDistortion>
	{
		// Token: 0x0600015B RID: 347 RVA: 0x0000AF74 File Offset: 0x00009174
		public override void Render(PostProcessRenderContext context)
		{
			PropertySheet uberSheet = context.uberSheet;
			float num = 1.6f * Math.Max(Mathf.Abs(base.settings.intensity.value), 1f);
			float num2 = 0.017453292f * Math.Min(160f, num);
			float num3 = 2f * Mathf.Tan(num2 * 0.5f);
			Vector4 vector = new Vector4(base.settings.centerX.value, base.settings.centerY.value, Mathf.Max(base.settings.intensityX.value, 0.0001f), Mathf.Max(base.settings.intensityY.value, 0.0001f));
			Vector4 vector2 = new Vector4((base.settings.intensity.value >= 0f) ? num2 : (1f / num2), num3, 1f / base.settings.scale.value, base.settings.intensity.value);
			uberSheet.EnableKeyword("DISTORT");
			uberSheet.properties.SetVector(ShaderIDs.Distortion_CenterScale, vector);
			uberSheet.properties.SetVector(ShaderIDs.Distortion_Amount, vector2);
		}
	}
}
