using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000079 RID: 121
	[ExecuteInEditMode]
	[AddComponentMenu("Rendering/Post-process Debug", 1002)]
	public sealed class PostProcessDebug : MonoBehaviour
	{
		// Token: 0x060001F2 RID: 498 RVA: 0x0000ECC7 File Offset: 0x0000CEC7
		private void OnEnable()
		{
			this.m_CmdAfterEverything = new CommandBuffer
			{
				name = "Post-processing Debug Overlay"
			};
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x0000ECDF File Offset: 0x0000CEDF
		private void OnDisable()
		{
			if (this.m_CurrentCamera != null)
			{
				this.m_CurrentCamera.RemoveCommandBuffer(CameraEvent.AfterImageEffects, this.m_CmdAfterEverything);
			}
			this.m_CurrentCamera = null;
			this.m_PreviousPostProcessLayer = null;
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x0000ED10 File Offset: 0x0000CF10
		private void Update()
		{
			this.UpdateStates();
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x0000ED18 File Offset: 0x0000CF18
		private void Reset()
		{
			this.postProcessLayer = base.GetComponent<PostProcessLayer>();
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x0000ED28 File Offset: 0x0000CF28
		private void UpdateStates()
		{
			if (this.m_PreviousPostProcessLayer != this.postProcessLayer)
			{
				if (this.m_CurrentCamera != null)
				{
					this.m_CurrentCamera.RemoveCommandBuffer(CameraEvent.AfterImageEffects, this.m_CmdAfterEverything);
					this.m_CurrentCamera = null;
				}
				this.m_PreviousPostProcessLayer = this.postProcessLayer;
				if (this.postProcessLayer != null)
				{
					this.m_CurrentCamera = this.postProcessLayer.GetComponent<Camera>();
					this.m_CurrentCamera.AddCommandBuffer(CameraEvent.AfterImageEffects, this.m_CmdAfterEverything);
				}
			}
			if (this.postProcessLayer == null || !this.postProcessLayer.enabled)
			{
				return;
			}
			if (this.lightMeter)
			{
				this.postProcessLayer.debugLayer.RequestMonitorPass(MonitorType.LightMeter);
			}
			if (this.histogram)
			{
				this.postProcessLayer.debugLayer.RequestMonitorPass(MonitorType.Histogram);
			}
			if (this.waveform)
			{
				this.postProcessLayer.debugLayer.RequestMonitorPass(MonitorType.Waveform);
			}
			if (this.vectorscope)
			{
				this.postProcessLayer.debugLayer.RequestMonitorPass(MonitorType.Vectorscope);
			}
			this.postProcessLayer.debugLayer.RequestDebugOverlay(this.debugOverlay);
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x0000EE44 File Offset: 0x0000D044
		private void OnPostRender()
		{
			this.m_CmdAfterEverything.Clear();
			if (this.postProcessLayer == null || !this.postProcessLayer.enabled || !this.postProcessLayer.debugLayer.debugOverlayActive)
			{
				return;
			}
			this.m_CmdAfterEverything.Blit(this.postProcessLayer.debugLayer.debugOverlayTarget, BuiltinRenderTextureType.CameraTarget);
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x0000EEAC File Offset: 0x0000D0AC
		private void OnGUI()
		{
			if (this.postProcessLayer == null || !this.postProcessLayer.enabled)
			{
				return;
			}
			RenderTexture.active = null;
			Rect rect = new Rect(5f, 5f, 0f, 0f);
			PostProcessDebugLayer debugLayer = this.postProcessLayer.debugLayer;
			this.DrawMonitor(ref rect, debugLayer.lightMeter, this.lightMeter);
			this.DrawMonitor(ref rect, debugLayer.histogram, this.histogram);
			this.DrawMonitor(ref rect, debugLayer.waveform, this.waveform);
			this.DrawMonitor(ref rect, debugLayer.vectorscope, this.vectorscope);
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x0000EF54 File Offset: 0x0000D154
		private void DrawMonitor(ref Rect rect, Monitor monitor, bool enabled)
		{
			if (!enabled || monitor.output == null)
			{
				return;
			}
			rect.width = (float)monitor.output.width;
			rect.height = (float)monitor.output.height;
			GUI.DrawTexture(rect, monitor.output);
			rect.x += (float)monitor.output.width + 5f;
		}

		// Token: 0x04000183 RID: 387
		public PostProcessLayer postProcessLayer;

		// Token: 0x04000184 RID: 388
		private PostProcessLayer m_PreviousPostProcessLayer;

		// Token: 0x04000185 RID: 389
		public bool lightMeter;

		// Token: 0x04000186 RID: 390
		public bool histogram;

		// Token: 0x04000187 RID: 391
		public bool waveform;

		// Token: 0x04000188 RID: 392
		public bool vectorscope;

		// Token: 0x04000189 RID: 393
		public DebugOverlay debugOverlay;

		// Token: 0x0400018A RID: 394
		private Camera m_CurrentCamera;

		// Token: 0x0400018B RID: 395
		private CommandBuffer m_CmdAfterEverything;
	}
}
