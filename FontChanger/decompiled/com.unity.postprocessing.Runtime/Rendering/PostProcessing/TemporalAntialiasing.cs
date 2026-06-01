using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000061 RID: 97
	[Serializable]
	public sealed class TemporalAntialiasing
	{
		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600018D RID: 397 RVA: 0x0000D381 File Offset: 0x0000B581
		// (set) Token: 0x0600018E RID: 398 RVA: 0x0000D389 File Offset: 0x0000B589
		public Vector2 jitter { get; private set; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600018F RID: 399 RVA: 0x0000D392 File Offset: 0x0000B592
		// (set) Token: 0x06000190 RID: 400 RVA: 0x0000D39A File Offset: 0x0000B59A
		public int sampleIndex { get; private set; }

		// Token: 0x06000191 RID: 401 RVA: 0x0000D3A3 File Offset: 0x0000B5A3
		public bool IsSupported()
		{
			return SystemInfo.supportedRenderTargetCount >= 2 && SystemInfo.supportsMotionVectors && SystemInfo.graphicsDeviceType != GraphicsDeviceType.OpenGLES2;
		}

		// Token: 0x06000192 RID: 402 RVA: 0x0000D3C1 File Offset: 0x0000B5C1
		internal DepthTextureMode GetCameraFlags()
		{
			return DepthTextureMode.Depth | DepthTextureMode.MotionVectors;
		}

		// Token: 0x06000193 RID: 403 RVA: 0x0000D3C4 File Offset: 0x0000B5C4
		internal void ResetHistory()
		{
			this.m_ResetHistory = true;
		}

		// Token: 0x06000194 RID: 404 RVA: 0x0000D3D0 File Offset: 0x0000B5D0
		private Vector2 GenerateRandomOffset()
		{
			Vector2 vector = new Vector2(HaltonSeq.Get((this.sampleIndex & 1023) + 1, 2) - 0.5f, HaltonSeq.Get((this.sampleIndex & 1023) + 1, 3) - 0.5f);
			int num = this.sampleIndex + 1;
			this.sampleIndex = num;
			if (num >= 8)
			{
				this.sampleIndex = 0;
			}
			return vector;
		}

		// Token: 0x06000195 RID: 405 RVA: 0x0000D434 File Offset: 0x0000B634
		public Matrix4x4 GetJitteredProjectionMatrix(Camera camera)
		{
			this.jitter = this.GenerateRandomOffset();
			this.jitter *= this.jitterSpread;
			Matrix4x4 matrix4x;
			if (this.jitteredMatrixFunc != null)
			{
				matrix4x = this.jitteredMatrixFunc(camera, this.jitter);
			}
			else
			{
				matrix4x = (camera.orthographic ? RuntimeUtilities.GetJitteredOrthographicProjectionMatrix(camera, this.jitter) : RuntimeUtilities.GetJitteredPerspectiveProjectionMatrix(camera, this.jitter));
			}
			this.jitter = new Vector2(this.jitter.x / (float)camera.pixelWidth, this.jitter.y / (float)camera.pixelHeight);
			return matrix4x;
		}

		// Token: 0x06000196 RID: 406 RVA: 0x0000D4D8 File Offset: 0x0000B6D8
		public void ConfigureJitteredProjectionMatrix(PostProcessRenderContext context)
		{
			Camera camera = context.camera;
			camera.nonJitteredProjectionMatrix = camera.projectionMatrix;
			camera.projectionMatrix = this.GetJitteredProjectionMatrix(camera);
			camera.useJitteredProjectionMatrixForTransparentRendering = false;
		}

		// Token: 0x06000197 RID: 407 RVA: 0x0000D50C File Offset: 0x0000B70C
		public void ConfigureStereoJitteredProjectionMatrices(PostProcessRenderContext context)
		{
			Camera camera = context.camera;
			this.jitter = this.GenerateRandomOffset();
			this.jitter *= this.jitterSpread;
			for (Camera.StereoscopicEye stereoscopicEye = Camera.StereoscopicEye.Left; stereoscopicEye <= Camera.StereoscopicEye.Right; stereoscopicEye++)
			{
				context.camera.CopyStereoDeviceProjectionMatrixToNonJittered(stereoscopicEye);
				Matrix4x4 stereoNonJitteredProjectionMatrix = context.camera.GetStereoNonJitteredProjectionMatrix(stereoscopicEye);
				Matrix4x4 matrix4x = RuntimeUtilities.GenerateJitteredProjectionMatrixFromOriginal(context, stereoNonJitteredProjectionMatrix, this.jitter);
				context.camera.SetStereoProjectionMatrix(stereoscopicEye, matrix4x);
			}
			this.jitter = new Vector2(this.jitter.x / (float)context.screenWidth, this.jitter.y / (float)context.screenHeight);
			camera.useJitteredProjectionMatrixForTransparentRendering = false;
		}

		// Token: 0x06000198 RID: 408 RVA: 0x0000D5BC File Offset: 0x0000B7BC
		private void GenerateHistoryName(RenderTexture rt, int id, PostProcessRenderContext context)
		{
			rt.name = "Temporal Anti-aliasing History id #" + id.ToString();
			if (context.stereoActive)
			{
				rt.name = rt.name + " for eye " + context.xrActiveEye.ToString();
			}
		}

		// Token: 0x06000199 RID: 409 RVA: 0x0000D60C File Offset: 0x0000B80C
		private RenderTexture CheckHistory(int id, PostProcessRenderContext context)
		{
			int xrActiveEye = context.xrActiveEye;
			if (this.m_HistoryTextures[xrActiveEye] == null)
			{
				this.m_HistoryTextures[xrActiveEye] = new RenderTexture[2];
			}
			RenderTexture renderTexture = this.m_HistoryTextures[xrActiveEye][id];
			if (this.m_ResetHistory || renderTexture == null || !renderTexture.IsCreated())
			{
				RenderTexture.ReleaseTemporary(renderTexture);
				renderTexture = context.GetScreenSpaceTemporaryRT(0, context.sourceFormat, RenderTextureReadWrite.Default, 0, 0);
				this.GenerateHistoryName(renderTexture, id, context);
				renderTexture.filterMode = FilterMode.Bilinear;
				this.m_HistoryTextures[xrActiveEye][id] = renderTexture;
				context.command.BlitFullscreenTriangle(context.source, renderTexture, false);
			}
			else if (renderTexture.width != context.width || renderTexture.height != context.height)
			{
				RenderTexture screenSpaceTemporaryRT = context.GetScreenSpaceTemporaryRT(0, context.sourceFormat, RenderTextureReadWrite.Default, 0, 0);
				this.GenerateHistoryName(screenSpaceTemporaryRT, id, context);
				screenSpaceTemporaryRT.filterMode = FilterMode.Bilinear;
				this.m_HistoryTextures[xrActiveEye][id] = screenSpaceTemporaryRT;
				context.command.BlitFullscreenTriangle(renderTexture, screenSpaceTemporaryRT, false);
				RenderTexture.ReleaseTemporary(renderTexture);
			}
			return this.m_HistoryTextures[xrActiveEye][id];
		}

		// Token: 0x0600019A RID: 410 RVA: 0x0000D718 File Offset: 0x0000B918
		internal void Render(PostProcessRenderContext context)
		{
			PropertySheet propertySheet = context.propertySheets.Get(context.resources.shaders.temporalAntialiasing);
			CommandBuffer command = context.command;
			command.BeginSample("TemporalAntialiasing");
			int num = this.m_HistoryPingPong[context.xrActiveEye];
			RenderTexture renderTexture = this.CheckHistory(++num % 2, context);
			RenderTexture renderTexture2 = this.CheckHistory(++num % 2, context);
			this.m_HistoryPingPong[context.xrActiveEye] = (num + 1) % 2;
			propertySheet.properties.SetVector(ShaderIDs.Jitter, this.jitter);
			propertySheet.properties.SetFloat(ShaderIDs.Sharpness, this.sharpness);
			propertySheet.properties.SetVector(ShaderIDs.FinalBlendParameters, new Vector4(this.stationaryBlending, this.motionBlending, 6000f, 0f));
			propertySheet.properties.SetTexture(ShaderIDs.HistoryTex, renderTexture);
			int num2 = (context.camera.orthographic ? 1 : 0);
			this.m_Mrt[0] = context.destination;
			this.m_Mrt[1] = renderTexture2;
			command.BlitFullscreenTriangle(context.source, this.m_Mrt, context.source, propertySheet, num2, false);
			command.EndSample("TemporalAntialiasing");
			this.m_ResetHistory = false;
		}

		// Token: 0x0600019B RID: 411 RVA: 0x0000D864 File Offset: 0x0000BA64
		internal void Release()
		{
			if (this.m_HistoryTextures != null)
			{
				for (int i = 0; i < this.m_HistoryTextures.Length; i++)
				{
					if (this.m_HistoryTextures[i] != null)
					{
						for (int j = 0; j < this.m_HistoryTextures[i].Length; j++)
						{
							RenderTexture.ReleaseTemporary(this.m_HistoryTextures[i][j]);
							this.m_HistoryTextures[i][j] = null;
						}
						this.m_HistoryTextures[i] = null;
					}
				}
			}
			this.sampleIndex = 0;
			this.m_HistoryPingPong[0] = 0;
			this.m_HistoryPingPong[1] = 0;
			this.ResetHistory();
		}

		// Token: 0x04000141 RID: 321
		[Tooltip("The diameter (in texels) inside which jitter samples are spread. Smaller values result in crisper but more aliased output, while larger values result in more stable but blurrier output.")]
		[Range(0.1f, 1f)]
		public float jitterSpread = 0.75f;

		// Token: 0x04000142 RID: 322
		[Tooltip("Controls the amount of sharpening applied to the color buffer. High values may introduce dark-border artifacts.")]
		[Range(0f, 3f)]
		public float sharpness = 0.25f;

		// Token: 0x04000143 RID: 323
		[Tooltip("The blend coefficient for a stationary fragment. Controls the percentage of history sample blended into the final color.")]
		[Range(0f, 0.99f)]
		public float stationaryBlending = 0.95f;

		// Token: 0x04000144 RID: 324
		[Tooltip("The blend coefficient for a fragment with significant motion. Controls the percentage of history sample blended into the final color.")]
		[Range(0f, 0.99f)]
		public float motionBlending = 0.85f;

		// Token: 0x04000145 RID: 325
		public Func<Camera, Vector2, Matrix4x4> jitteredMatrixFunc;

		// Token: 0x04000147 RID: 327
		private readonly RenderTargetIdentifier[] m_Mrt = new RenderTargetIdentifier[2];

		// Token: 0x04000148 RID: 328
		private bool m_ResetHistory = true;

		// Token: 0x04000149 RID: 329
		private const int k_SampleCount = 8;

		// Token: 0x0400014B RID: 331
		private const int k_NumEyes = 2;

		// Token: 0x0400014C RID: 332
		private const int k_NumHistoryTextures = 2;

		// Token: 0x0400014D RID: 333
		private readonly RenderTexture[][] m_HistoryTextures = new RenderTexture[2][];

		// Token: 0x0400014E RID: 334
		private int[] m_HistoryPingPong = new int[2];

		// Token: 0x020000E6 RID: 230
		private enum Pass
		{
			// Token: 0x04000488 RID: 1160
			SolverDilate,
			// Token: 0x04000489 RID: 1161
			SolverNoDilate
		}
	}
}
