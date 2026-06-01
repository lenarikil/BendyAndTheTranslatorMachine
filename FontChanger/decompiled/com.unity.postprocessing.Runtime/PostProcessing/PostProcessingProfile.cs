using System;

namespace UnityEngine.PostProcessing
{
	// Token: 0x0200002D RID: 45
	public class PostProcessingProfile : ScriptableObject
	{
		// Token: 0x0400006B RID: 107
		public BuiltinDebugViewsModel debugViews = new BuiltinDebugViewsModel();

		// Token: 0x0400006C RID: 108
		public FogModel fog = new FogModel();

		// Token: 0x0400006D RID: 109
		public AntialiasingModel antialiasing = new AntialiasingModel();

		// Token: 0x0400006E RID: 110
		public AmbientOcclusionModel ambientOcclusion = new AmbientOcclusionModel();

		// Token: 0x0400006F RID: 111
		public ScreenSpaceReflectionModel screenSpaceReflection = new ScreenSpaceReflectionModel();

		// Token: 0x04000070 RID: 112
		public DepthOfFieldModel depthOfField = new DepthOfFieldModel();

		// Token: 0x04000071 RID: 113
		public MotionBlurModel motionBlur = new MotionBlurModel();

		// Token: 0x04000072 RID: 114
		public EyeAdaptationModel eyeAdaptation = new EyeAdaptationModel();

		// Token: 0x04000073 RID: 115
		public BloomModel bloom = new BloomModel();

		// Token: 0x04000074 RID: 116
		public ColorGradingModel colorGrading = new ColorGradingModel();

		// Token: 0x04000075 RID: 117
		public UserLutModel userLut = new UserLutModel();

		// Token: 0x04000076 RID: 118
		public ChromaticAberrationModel chromaticAberration = new ChromaticAberrationModel();

		// Token: 0x04000077 RID: 119
		public GrainModel grain = new GrainModel();

		// Token: 0x04000078 RID: 120
		public VignetteModel vignette = new VignetteModel();

		// Token: 0x04000079 RID: 121
		public DitheringModel dithering = new DitheringModel();
	}
}
