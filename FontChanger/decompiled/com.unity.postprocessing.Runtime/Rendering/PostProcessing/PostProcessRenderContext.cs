using System;
using System.Collections.Generic;
using UnityEngine.XR;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000085 RID: 133
	public sealed class PostProcessRenderContext
	{
		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000265 RID: 613 RVA: 0x00011BBA File Offset: 0x0000FDBA
		// (set) Token: 0x06000266 RID: 614 RVA: 0x00011BC4 File Offset: 0x0000FDC4
		public Camera camera
		{
			get
			{
				return this.m_Camera;
			}
			set
			{
				this.m_Camera = value;
				if (this.m_Camera.stereoEnabled)
				{
					RenderTextureDescriptor eyeTextureDesc = XRSettings.eyeTextureDesc;
					this.width = eyeTextureDesc.width;
					this.height = eyeTextureDesc.height;
					this.m_sourceDescriptor = eyeTextureDesc;
					if (this.m_Camera.stereoActiveEye == Camera.MonoOrStereoscopicEye.Right)
					{
						this.xrActiveEye = 1;
					}
					this.screenWidth = XRSettings.eyeTextureWidth;
					this.screenHeight = XRSettings.eyeTextureHeight;
					this.stereoActive = true;
					return;
				}
				this.width = this.m_Camera.pixelWidth;
				this.height = this.m_Camera.pixelHeight;
				this.m_sourceDescriptor.width = this.width;
				this.m_sourceDescriptor.height = this.height;
				this.screenWidth = this.width;
				this.screenHeight = this.height;
				this.stereoActive = false;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000267 RID: 615 RVA: 0x00011CA2 File Offset: 0x0000FEA2
		// (set) Token: 0x06000268 RID: 616 RVA: 0x00011CAA File Offset: 0x0000FEAA
		public CommandBuffer command { get; set; }

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000269 RID: 617 RVA: 0x00011CB3 File Offset: 0x0000FEB3
		// (set) Token: 0x0600026A RID: 618 RVA: 0x00011CBB File Offset: 0x0000FEBB
		public RenderTargetIdentifier source { get; set; }

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600026B RID: 619 RVA: 0x00011CC4 File Offset: 0x0000FEC4
		// (set) Token: 0x0600026C RID: 620 RVA: 0x00011CCC File Offset: 0x0000FECC
		public RenderTargetIdentifier destination { get; set; }

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600026D RID: 621 RVA: 0x00011CD5 File Offset: 0x0000FED5
		// (set) Token: 0x0600026E RID: 622 RVA: 0x00011CDD File Offset: 0x0000FEDD
		public RenderTextureFormat sourceFormat { get; set; }

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600026F RID: 623 RVA: 0x00011CE6 File Offset: 0x0000FEE6
		// (set) Token: 0x06000270 RID: 624 RVA: 0x00011CEE File Offset: 0x0000FEEE
		public bool flip { get; set; }

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000271 RID: 625 RVA: 0x00011CF7 File Offset: 0x0000FEF7
		// (set) Token: 0x06000272 RID: 626 RVA: 0x00011CFF File Offset: 0x0000FEFF
		public PostProcessResources resources { get; internal set; }

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000273 RID: 627 RVA: 0x00011D08 File Offset: 0x0000FF08
		// (set) Token: 0x06000274 RID: 628 RVA: 0x00011D10 File Offset: 0x0000FF10
		public PropertySheetFactory propertySheets { get; internal set; }

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000275 RID: 629 RVA: 0x00011D19 File Offset: 0x0000FF19
		// (set) Token: 0x06000276 RID: 630 RVA: 0x00011D21 File Offset: 0x0000FF21
		public Dictionary<string, object> userData { get; private set; }

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000277 RID: 631 RVA: 0x00011D2A File Offset: 0x0000FF2A
		// (set) Token: 0x06000278 RID: 632 RVA: 0x00011D32 File Offset: 0x0000FF32
		public PostProcessDebugLayer debugLayer { get; internal set; }

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000279 RID: 633 RVA: 0x00011D3B File Offset: 0x0000FF3B
		// (set) Token: 0x0600027A RID: 634 RVA: 0x00011D43 File Offset: 0x0000FF43
		public int width { get; private set; }

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600027B RID: 635 RVA: 0x00011D4C File Offset: 0x0000FF4C
		// (set) Token: 0x0600027C RID: 636 RVA: 0x00011D54 File Offset: 0x0000FF54
		public int height { get; private set; }

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600027D RID: 637 RVA: 0x00011D5D File Offset: 0x0000FF5D
		// (set) Token: 0x0600027E RID: 638 RVA: 0x00011D65 File Offset: 0x0000FF65
		public bool stereoActive { get; private set; }

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600027F RID: 639 RVA: 0x00011D6E File Offset: 0x0000FF6E
		// (set) Token: 0x06000280 RID: 640 RVA: 0x00011D76 File Offset: 0x0000FF76
		public int xrActiveEye { get; private set; }

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000281 RID: 641 RVA: 0x00011D7F File Offset: 0x0000FF7F
		// (set) Token: 0x06000282 RID: 642 RVA: 0x00011D87 File Offset: 0x0000FF87
		public int screenWidth { get; private set; }

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000283 RID: 643 RVA: 0x00011D90 File Offset: 0x0000FF90
		// (set) Token: 0x06000284 RID: 644 RVA: 0x00011D98 File Offset: 0x0000FF98
		public int screenHeight { get; private set; }

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000285 RID: 645 RVA: 0x00011DA1 File Offset: 0x0000FFA1
		// (set) Token: 0x06000286 RID: 646 RVA: 0x00011DA9 File Offset: 0x0000FFA9
		public bool isSceneView { get; internal set; }

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000287 RID: 647 RVA: 0x00011DB2 File Offset: 0x0000FFB2
		// (set) Token: 0x06000288 RID: 648 RVA: 0x00011DBA File Offset: 0x0000FFBA
		public PostProcessLayer.Antialiasing antialiasing { get; internal set; }

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000289 RID: 649 RVA: 0x00011DC3 File Offset: 0x0000FFC3
		// (set) Token: 0x0600028A RID: 650 RVA: 0x00011DCB File Offset: 0x0000FFCB
		public TemporalAntialiasing temporalAntialiasing { get; internal set; }

		// Token: 0x0600028B RID: 651 RVA: 0x00011DD4 File Offset: 0x0000FFD4
		public void Reset()
		{
			this.m_Camera = null;
			this.width = 0;
			this.height = 0;
			this.m_sourceDescriptor = new RenderTextureDescriptor(0, 0);
			this.stereoActive = false;
			this.xrActiveEye = 0;
			this.screenWidth = 0;
			this.screenHeight = 0;
			this.command = null;
			this.source = 0;
			this.destination = 0;
			this.sourceFormat = RenderTextureFormat.ARGB32;
			this.flip = false;
			this.resources = null;
			this.propertySheets = null;
			this.debugLayer = null;
			this.isSceneView = false;
			this.antialiasing = PostProcessLayer.Antialiasing.None;
			this.temporalAntialiasing = null;
			this.uberSheet = null;
			this.autoExposureTexture = null;
			this.logLut = null;
			this.autoExposure = null;
			this.bloomBufferNameID = -1;
			if (this.userData == null)
			{
				this.userData = new Dictionary<string, object>();
			}
			this.userData.Clear();
		}

		// Token: 0x0600028C RID: 652 RVA: 0x00011EB7 File Offset: 0x000100B7
		public bool IsTemporalAntialiasingActive()
		{
			return this.antialiasing == PostProcessLayer.Antialiasing.TemporalAntialiasing && !this.isSceneView && this.temporalAntialiasing.IsSupported();
		}

		// Token: 0x0600028D RID: 653 RVA: 0x00011ED7 File Offset: 0x000100D7
		public bool IsDebugOverlayEnabled(DebugOverlay overlay)
		{
			return this.debugLayer.debugOverlay == overlay;
		}

		// Token: 0x0600028E RID: 654 RVA: 0x00011EE7 File Offset: 0x000100E7
		public void PushDebugOverlay(CommandBuffer cmd, RenderTargetIdentifier source, PropertySheet sheet, int pass)
		{
			this.debugLayer.PushDebugOverlay(cmd, source, sheet, pass);
		}

		// Token: 0x0600028F RID: 655 RVA: 0x00011EFC File Offset: 0x000100FC
		private RenderTextureDescriptor GetDescriptor(int depthBufferBits = 0, RenderTextureFormat colorFormat = RenderTextureFormat.Default, RenderTextureReadWrite readWrite = RenderTextureReadWrite.Default)
		{
			RenderTextureDescriptor renderTextureDescriptor = new RenderTextureDescriptor(this.m_sourceDescriptor.width, this.m_sourceDescriptor.height, this.m_sourceDescriptor.colorFormat, depthBufferBits);
			renderTextureDescriptor.dimension = this.m_sourceDescriptor.dimension;
			renderTextureDescriptor.volumeDepth = this.m_sourceDescriptor.volumeDepth;
			renderTextureDescriptor.vrUsage = this.m_sourceDescriptor.vrUsage;
			renderTextureDescriptor.msaaSamples = this.m_sourceDescriptor.msaaSamples;
			renderTextureDescriptor.memoryless = this.m_sourceDescriptor.memoryless;
			renderTextureDescriptor.useMipMap = this.m_sourceDescriptor.useMipMap;
			renderTextureDescriptor.autoGenerateMips = this.m_sourceDescriptor.autoGenerateMips;
			renderTextureDescriptor.enableRandomWrite = this.m_sourceDescriptor.enableRandomWrite;
			renderTextureDescriptor.shadowSamplingMode = this.m_sourceDescriptor.shadowSamplingMode;
			if (colorFormat != RenderTextureFormat.Default)
			{
				renderTextureDescriptor.colorFormat = colorFormat;
			}
			renderTextureDescriptor.sRGB = readWrite != RenderTextureReadWrite.Linear;
			return renderTextureDescriptor;
		}

		// Token: 0x06000290 RID: 656 RVA: 0x00011FF0 File Offset: 0x000101F0
		public void GetScreenSpaceTemporaryRT(CommandBuffer cmd, int nameID, int depthBufferBits = 0, RenderTextureFormat colorFormat = RenderTextureFormat.Default, RenderTextureReadWrite readWrite = RenderTextureReadWrite.Default, FilterMode filter = FilterMode.Bilinear, int widthOverride = 0, int heightOverride = 0)
		{
			RenderTextureDescriptor descriptor = this.GetDescriptor(depthBufferBits, colorFormat, readWrite);
			if (widthOverride > 0)
			{
				descriptor.width = widthOverride;
			}
			if (heightOverride > 0)
			{
				descriptor.height = heightOverride;
			}
			cmd.GetTemporaryRT(nameID, descriptor, filter);
		}

		// Token: 0x06000291 RID: 657 RVA: 0x00012030 File Offset: 0x00010230
		public RenderTexture GetScreenSpaceTemporaryRT(int depthBufferBits = 0, RenderTextureFormat colorFormat = RenderTextureFormat.Default, RenderTextureReadWrite readWrite = RenderTextureReadWrite.Default, int widthOverride = 0, int heightOverride = 0)
		{
			RenderTextureDescriptor descriptor = this.GetDescriptor(depthBufferBits, colorFormat, readWrite);
			if (widthOverride > 0)
			{
				descriptor.width = widthOverride;
			}
			if (heightOverride > 0)
			{
				descriptor.height = heightOverride;
			}
			return RenderTexture.GetTemporary(descriptor);
		}

		// Token: 0x040001DC RID: 476
		private Camera m_Camera;

		// Token: 0x040001EF RID: 495
		internal PropertySheet uberSheet;

		// Token: 0x040001F0 RID: 496
		internal Texture autoExposureTexture;

		// Token: 0x040001F1 RID: 497
		internal LogHistogram logHistogram;

		// Token: 0x040001F2 RID: 498
		internal Texture logLut;

		// Token: 0x040001F3 RID: 499
		internal AutoExposure autoExposure;

		// Token: 0x040001F4 RID: 500
		internal int bloomBufferNameID;

		// Token: 0x040001F5 RID: 501
		private RenderTextureDescriptor m_sourceDescriptor;
	}
}
