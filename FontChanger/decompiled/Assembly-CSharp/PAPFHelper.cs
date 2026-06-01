using System;
using UnityEngine;

// Token: 0x02000039 RID: 57
public class PAPFHelper
{
	// Token: 0x060001B5 RID: 437 RVA: 0x00009C18 File Offset: 0x00007E18
	public static void GetPropertyIDs()
	{
		if (PAPFHelper.hasInitialized)
		{
			return;
		}
		PAPFHelper._IsUnserialized = Shader.PropertyToID("_IsUnserialized");
		PAPFHelper._Editor = Shader.PropertyToID("_Editor");
		PAPFHelper._UserFacing = Shader.PropertyToID("_UserFacing");
		PAPFHelper._EdgeAlpha = Shader.PropertyToID("_EdgeAlpha");
		PAPFHelper._EdgeScale = Shader.PropertyToID("_EdgeScale");
		PAPFHelper._ParticleSize = Shader.PropertyToID("_ParticleSize");
		PAPFHelper._FieldSize = Shader.PropertyToID("_FieldSize");
		PAPFHelper._Speed = Shader.PropertyToID("_Speed");
		PAPFHelper._SpinSpeed = Shader.PropertyToID("_SpinSpeed");
		PAPFHelper._Force = Shader.PropertyToID("_Force");
		PAPFHelper._SpeedScale = Shader.PropertyToID("_SpeedScale");
		PAPFHelper._UOffset = Shader.PropertyToID("_UOffset");
		PAPFHelper._EdgeThreshold = Shader.PropertyToID("_EdgeThreshold");
		PAPFHelper._InverseEdgeThreshold = Shader.PropertyToID("_InverseEdgeThreshold");
		PAPFHelper._FaceDirection = Shader.PropertyToID("_FaceDirection");
		PAPFHelper._UpDirection = Shader.PropertyToID("_UpDirection");
		PAPFHelper._ParticleCount = Shader.PropertyToID("_ParticleCount");
		PAPFHelper._CountMask = Shader.PropertyToID("_CountMask");
		PAPFHelper._TotalTime = Shader.PropertyToID("_TotalTime");
		PAPFHelper._DeltaSpeed = Shader.PropertyToID("_DeltaSpeed");
		PAPFHelper._DeltaForce = Shader.PropertyToID("_DeltaForce");
		PAPFHelper._DeltaPosition = Shader.PropertyToID("_DeltaPosition");
		PAPFHelper._NearFadeDistance = Shader.PropertyToID("_NearFadeDistance");
		PAPFHelper._NearFadeOffset = Shader.PropertyToID("_NearFadeOffset");
		PAPFHelper._ExclusionMatrix = new int[3];
		PAPFHelper._ExclusionThreshold = new int[3];
		PAPFHelper._InverseExclusionThreshold = new int[3];
		PAPFHelper._ExclusionMatrix[0] = Shader.PropertyToID("_ExclusionMatrix0");
		PAPFHelper._ExclusionMatrix[1] = Shader.PropertyToID("_ExclusionMatrix1");
		PAPFHelper._ExclusionMatrix[2] = Shader.PropertyToID("_ExclusionMatrix2");
		PAPFHelper._ExclusionThreshold[0] = Shader.PropertyToID("_ExclusionThreshold0");
		PAPFHelper._ExclusionThreshold[1] = Shader.PropertyToID("_ExclusionThreshold1");
		PAPFHelper._ExclusionThreshold[2] = Shader.PropertyToID("_ExclusionThreshold2");
		PAPFHelper._InverseExclusionThreshold[0] = Shader.PropertyToID("_InverseExclusionThreshold0");
		PAPFHelper._InverseExclusionThreshold[1] = Shader.PropertyToID("_InverseExclusionThreshold1");
		PAPFHelper._InverseExclusionThreshold[2] = Shader.PropertyToID("_InverseExclusionThreshold2");
		PAPFHelper._TurbulenceOffset = Shader.PropertyToID("_TurbulenceOffset");
		PAPFHelper._TurbulenceFrequency = Shader.PropertyToID("_TurbulenceFrequency");
		PAPFHelper._TurbulenceScale = Shader.PropertyToID("_TurbulenceScale");
		PAPFHelper._TurbulenceDeltaOffset = Shader.PropertyToID("_TurbulenceDeltaOffset");
		PAPFHelper._MainTex = Shader.PropertyToID("_MainTex");
		PAPFHelper._Color = Shader.PropertyToID("_Color");
		PAPFHelper._CutOff = Shader.PropertyToID("_CutOff");
		PAPFHelper._Softness = Shader.PropertyToID("_Softness");
		PAPFHelper.hasInitialized = true;
	}

	// Token: 0x04000123 RID: 291
	private static bool hasInitialized;

	// Token: 0x04000124 RID: 292
	public static int _IsUnserialized;

	// Token: 0x04000125 RID: 293
	public static int _Editor;

	// Token: 0x04000126 RID: 294
	public static int _UserFacing;

	// Token: 0x04000127 RID: 295
	public static int _EdgeAlpha;

	// Token: 0x04000128 RID: 296
	public static int _EdgeScale;

	// Token: 0x04000129 RID: 297
	public static int _ParticleSize;

	// Token: 0x0400012A RID: 298
	public static int _FieldSize;

	// Token: 0x0400012B RID: 299
	public static int _Speed;

	// Token: 0x0400012C RID: 300
	public static int _SpinSpeed;

	// Token: 0x0400012D RID: 301
	public static int _Force;

	// Token: 0x0400012E RID: 302
	public static int _SpeedScale;

	// Token: 0x0400012F RID: 303
	public static int _UOffset;

	// Token: 0x04000130 RID: 304
	public static int _EdgeThreshold;

	// Token: 0x04000131 RID: 305
	public static int _InverseEdgeThreshold;

	// Token: 0x04000132 RID: 306
	public static int _FaceDirection;

	// Token: 0x04000133 RID: 307
	public static int _UpDirection;

	// Token: 0x04000134 RID: 308
	public static int _ParticleCount;

	// Token: 0x04000135 RID: 309
	public static int _CountMask;

	// Token: 0x04000136 RID: 310
	public static int _TotalTime;

	// Token: 0x04000137 RID: 311
	public static int _DeltaSpeed;

	// Token: 0x04000138 RID: 312
	public static int _DeltaForce;

	// Token: 0x04000139 RID: 313
	public static int _DeltaPosition;

	// Token: 0x0400013A RID: 314
	public static int _NearFadeDistance;

	// Token: 0x0400013B RID: 315
	public static int _NearFadeOffset;

	// Token: 0x0400013C RID: 316
	public static int[] _ExclusionMatrix;

	// Token: 0x0400013D RID: 317
	public static int[] _ExclusionThreshold;

	// Token: 0x0400013E RID: 318
	public static int[] _InverseExclusionThreshold;

	// Token: 0x0400013F RID: 319
	public static int _TurbulenceOffset;

	// Token: 0x04000140 RID: 320
	public static int _TurbulenceFrequency;

	// Token: 0x04000141 RID: 321
	public static int _TurbulenceScale;

	// Token: 0x04000142 RID: 322
	public static int _TurbulenceDeltaOffset;

	// Token: 0x04000143 RID: 323
	public static int _MainTex;

	// Token: 0x04000144 RID: 324
	public static int _Color;

	// Token: 0x04000145 RID: 325
	public static int _CutOff;

	// Token: 0x04000146 RID: 326
	public static int _Softness;
}
