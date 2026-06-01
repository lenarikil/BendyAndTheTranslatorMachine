using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x0200007C RID: 124
	[Serializable]
	public sealed class PostProcessDebugLayer
	{
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060001FB RID: 507 RVA: 0x0000EFCF File Offset: 0x0000D1CF
		// (set) Token: 0x060001FC RID: 508 RVA: 0x0000EFD7 File Offset: 0x0000D1D7
		public RenderTexture debugOverlayTarget { get; private set; }

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060001FD RID: 509 RVA: 0x0000EFE0 File Offset: 0x0000D1E0
		// (set) Token: 0x060001FE RID: 510 RVA: 0x0000EFE8 File Offset: 0x0000D1E8
		public bool debugOverlayActive { get; private set; }

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060001FF RID: 511 RVA: 0x0000EFF1 File Offset: 0x0000D1F1
		// (set) Token: 0x06000200 RID: 512 RVA: 0x0000EFF9 File Offset: 0x0000D1F9
		public DebugOverlay debugOverlay { get; private set; }

		// Token: 0x06000201 RID: 513 RVA: 0x0000F004 File Offset: 0x0000D204
		internal void OnEnable()
		{
			RuntimeUtilities.CreateIfNull<LightMeterMonitor>(ref this.lightMeter);
			RuntimeUtilities.CreateIfNull<HistogramMonitor>(ref this.histogram);
			RuntimeUtilities.CreateIfNull<WaveformMonitor>(ref this.waveform);
			RuntimeUtilities.CreateIfNull<VectorscopeMonitor>(ref this.vectorscope);
			RuntimeUtilities.CreateIfNull<PostProcessDebugLayer.OverlaySettings>(ref this.overlaySettings);
			this.m_Monitors = new Dictionary<MonitorType, Monitor>
			{
				{
					MonitorType.LightMeter,
					this.lightMeter
				},
				{
					MonitorType.Histogram,
					this.histogram
				},
				{
					MonitorType.Waveform,
					this.waveform
				},
				{
					MonitorType.Vectorscope,
					this.vectorscope
				}
			};
			foreach (KeyValuePair<MonitorType, Monitor> keyValuePair in this.m_Monitors)
			{
				keyValuePair.Value.OnEnable();
			}
		}

		// Token: 0x06000202 RID: 514 RVA: 0x0000F0D4 File Offset: 0x0000D2D4
		internal void OnDisable()
		{
			foreach (KeyValuePair<MonitorType, Monitor> keyValuePair in this.m_Monitors)
			{
				keyValuePair.Value.OnDisable();
			}
			this.DestroyDebugOverlayTarget();
		}

		// Token: 0x06000203 RID: 515 RVA: 0x0000F134 File Offset: 0x0000D334
		private void DestroyDebugOverlayTarget()
		{
			RuntimeUtilities.Destroy(this.debugOverlayTarget);
			this.debugOverlayTarget = null;
		}

		// Token: 0x06000204 RID: 516 RVA: 0x0000F148 File Offset: 0x0000D348
		public void RequestMonitorPass(MonitorType monitor)
		{
			this.m_Monitors[monitor].requested = true;
		}

		// Token: 0x06000205 RID: 517 RVA: 0x0000F15C File Offset: 0x0000D35C
		public void RequestDebugOverlay(DebugOverlay mode)
		{
			this.debugOverlay = mode;
		}

		// Token: 0x06000206 RID: 518 RVA: 0x0000F165 File Offset: 0x0000D365
		internal void SetFrameSize(int width, int height)
		{
			this.frameWidth = width;
			this.frameHeight = height;
			this.debugOverlayActive = false;
		}

		// Token: 0x06000207 RID: 519 RVA: 0x0000F17C File Offset: 0x0000D37C
		public void PushDebugOverlay(CommandBuffer cmd, RenderTargetIdentifier source, PropertySheet sheet, int pass)
		{
			if (this.debugOverlayTarget == null || !this.debugOverlayTarget.IsCreated() || this.debugOverlayTarget.width != this.frameWidth || this.debugOverlayTarget.height != this.frameHeight)
			{
				RuntimeUtilities.Destroy(this.debugOverlayTarget);
				this.debugOverlayTarget = new RenderTexture(this.frameWidth, this.frameHeight, 0, RenderTextureFormat.ARGB32)
				{
					name = "Debug Overlay Target",
					anisoLevel = 1,
					filterMode = FilterMode.Bilinear,
					wrapMode = TextureWrapMode.Clamp,
					hideFlags = HideFlags.HideAndDontSave
				};
				this.debugOverlayTarget.Create();
			}
			cmd.BlitFullscreenTriangle(source, this.debugOverlayTarget, sheet, pass, false);
			this.debugOverlayActive = true;
		}

		// Token: 0x06000208 RID: 520 RVA: 0x0000F23F File Offset: 0x0000D43F
		internal DepthTextureMode GetCameraFlags()
		{
			if (this.debugOverlay == DebugOverlay.Depth)
			{
				return DepthTextureMode.Depth;
			}
			if (this.debugOverlay == DebugOverlay.Normals)
			{
				return DepthTextureMode.DepthNormals;
			}
			if (this.debugOverlay == DebugOverlay.MotionVectors)
			{
				return DepthTextureMode.Depth | DepthTextureMode.MotionVectors;
			}
			return DepthTextureMode.None;
		}

		// Token: 0x06000209 RID: 521 RVA: 0x0000F264 File Offset: 0x0000D464
		internal void RenderMonitors(PostProcessRenderContext context)
		{
			bool flag = false;
			bool flag2 = false;
			foreach (KeyValuePair<MonitorType, Monitor> keyValuePair in this.m_Monitors)
			{
				bool flag3 = keyValuePair.Value.IsRequestedAndSupported(context);
				flag = flag || flag3;
				flag2 |= flag3 && keyValuePair.Value.NeedsHalfRes();
			}
			if (!flag)
			{
				return;
			}
			CommandBuffer command = context.command;
			command.BeginSample("Monitors");
			if (flag2)
			{
				command.GetTemporaryRT(ShaderIDs.HalfResFinalCopy, context.width / 2, context.height / 2, 0, FilterMode.Bilinear, context.sourceFormat);
				command.Blit(context.destination, ShaderIDs.HalfResFinalCopy);
			}
			foreach (KeyValuePair<MonitorType, Monitor> keyValuePair2 in this.m_Monitors)
			{
				Monitor value = keyValuePair2.Value;
				if (value.requested)
				{
					value.Render(context);
				}
			}
			if (flag2)
			{
				command.ReleaseTemporaryRT(ShaderIDs.HalfResFinalCopy);
			}
			command.EndSample("Monitors");
		}

		// Token: 0x0600020A RID: 522 RVA: 0x0000F3A0 File Offset: 0x0000D5A0
		internal void RenderSpecialOverlays(PostProcessRenderContext context)
		{
			if (this.debugOverlay == DebugOverlay.Depth)
			{
				PropertySheet propertySheet = context.propertySheets.Get(context.resources.shaders.debugOverlays);
				this.PushDebugOverlay(context.command, BuiltinRenderTextureType.None, propertySheet, 0);
				return;
			}
			if (this.debugOverlay == DebugOverlay.Normals)
			{
				PropertySheet propertySheet2 = context.propertySheets.Get(context.resources.shaders.debugOverlays);
				propertySheet2.ClearKeywords();
				if (context.camera.actualRenderingPath == RenderingPath.DeferredLighting)
				{
					propertySheet2.EnableKeyword("SOURCE_GBUFFER");
				}
				this.PushDebugOverlay(context.command, BuiltinRenderTextureType.None, propertySheet2, 1);
				return;
			}
			if (this.debugOverlay == DebugOverlay.MotionVectors)
			{
				PropertySheet propertySheet3 = context.propertySheets.Get(context.resources.shaders.debugOverlays);
				propertySheet3.properties.SetVector(ShaderIDs.Params, new Vector4(this.overlaySettings.motionColorIntensity, (float)this.overlaySettings.motionGridSize, 0f, 0f));
				this.PushDebugOverlay(context.command, context.source, propertySheet3, 2);
				return;
			}
			if (this.debugOverlay == DebugOverlay.NANTracker)
			{
				PropertySheet propertySheet4 = context.propertySheets.Get(context.resources.shaders.debugOverlays);
				this.PushDebugOverlay(context.command, context.source, propertySheet4, 3);
				return;
			}
			if (this.debugOverlay == DebugOverlay.ColorBlindnessSimulation)
			{
				PropertySheet propertySheet5 = context.propertySheets.Get(context.resources.shaders.debugOverlays);
				propertySheet5.properties.SetVector(ShaderIDs.Params, new Vector4(this.overlaySettings.colorBlindnessStrength, 0f, 0f, 0f));
				this.PushDebugOverlay(context.command, context.source, propertySheet5, (int)(4 + this.overlaySettings.colorBlindnessType));
			}
		}

		// Token: 0x0600020B RID: 523 RVA: 0x0000F564 File Offset: 0x0000D764
		internal void EndFrame()
		{
			foreach (KeyValuePair<MonitorType, Monitor> keyValuePair in this.m_Monitors)
			{
				keyValuePair.Value.requested = false;
			}
			if (!this.debugOverlayActive)
			{
				this.DestroyDebugOverlayTarget();
			}
			this.debugOverlay = DebugOverlay.None;
		}

		// Token: 0x0400019C RID: 412
		public LightMeterMonitor lightMeter;

		// Token: 0x0400019D RID: 413
		public HistogramMonitor histogram;

		// Token: 0x0400019E RID: 414
		public WaveformMonitor waveform;

		// Token: 0x0400019F RID: 415
		public VectorscopeMonitor vectorscope;

		// Token: 0x040001A0 RID: 416
		private Dictionary<MonitorType, Monitor> m_Monitors;

		// Token: 0x040001A1 RID: 417
		private int frameWidth;

		// Token: 0x040001A2 RID: 418
		private int frameHeight;

		// Token: 0x040001A6 RID: 422
		public PostProcessDebugLayer.OverlaySettings overlaySettings;

		// Token: 0x020000E8 RID: 232
		[Serializable]
		public class OverlaySettings
		{
			// Token: 0x0400048F RID: 1167
			[Range(0f, 16f)]
			public float motionColorIntensity = 4f;

			// Token: 0x04000490 RID: 1168
			[Range(4f, 128f)]
			public int motionGridSize = 64;

			// Token: 0x04000491 RID: 1169
			public ColorBlindnessType colorBlindnessType;

			// Token: 0x04000492 RID: 1170
			[Range(0f, 1f)]
			public float colorBlindnessStrength = 1f;
		}
	}
}
