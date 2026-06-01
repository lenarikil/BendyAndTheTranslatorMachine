using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.XR;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000082 RID: 130
	[DisallowMultipleComponent]
	[ExecuteInEditMode]
	[ImageEffectAllowedInSceneView]
	[AddComponentMenu("Rendering/Post-process Layer", 1000)]
	[RequireComponent(typeof(Camera))]
	public sealed class PostProcessLayer : MonoBehaviour
	{
		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000221 RID: 545 RVA: 0x0000F83F File Offset: 0x0000DA3F
		// (set) Token: 0x06000222 RID: 546 RVA: 0x0000F847 File Offset: 0x0000DA47
		public Dictionary<PostProcessEvent, List<PostProcessLayer.SerializedBundleRef>> sortedBundles { get; private set; }

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000223 RID: 547 RVA: 0x0000F850 File Offset: 0x0000DA50
		// (set) Token: 0x06000224 RID: 548 RVA: 0x0000F858 File Offset: 0x0000DA58
		public bool haveBundlesBeenInited { get; private set; }

		// Token: 0x06000225 RID: 549 RVA: 0x0000F864 File Offset: 0x0000DA64
		private void OnEnable()
		{
			this.Init(null);
			if (!this.haveBundlesBeenInited)
			{
				this.InitBundles();
			}
			this.m_LogHistogram = new LogHistogram();
			this.m_PropertySheetFactory = new PropertySheetFactory();
			this.m_TargetPool = new TargetPool();
			this.debugLayer.OnEnable();
			if (RuntimeUtilities.scriptableRenderPipelineActive)
			{
				return;
			}
			this.InitLegacy();
		}

		// Token: 0x06000226 RID: 550 RVA: 0x0000F8C0 File Offset: 0x0000DAC0
		private void InitLegacy()
		{
			this.m_LegacyCmdBufferBeforeReflections = new CommandBuffer
			{
				name = "Deferred Ambient Occlusion"
			};
			this.m_LegacyCmdBufferBeforeLighting = new CommandBuffer
			{
				name = "Deferred Ambient Occlusion"
			};
			this.m_LegacyCmdBufferOpaque = new CommandBuffer
			{
				name = "Opaque Only Post-processing"
			};
			this.m_LegacyCmdBuffer = new CommandBuffer
			{
				name = "Post-processing"
			};
			this.m_Camera = base.GetComponent<Camera>();
			this.m_Camera.forceIntoRenderTexture = true;
			this.m_Camera.AddCommandBuffer(CameraEvent.BeforeReflections, this.m_LegacyCmdBufferBeforeReflections);
			this.m_Camera.AddCommandBuffer(CameraEvent.BeforeLighting, this.m_LegacyCmdBufferBeforeLighting);
			this.m_Camera.AddCommandBuffer(CameraEvent.BeforeImageEffectsOpaque, this.m_LegacyCmdBufferOpaque);
			this.m_Camera.AddCommandBuffer(CameraEvent.BeforeImageEffects, this.m_LegacyCmdBuffer);
			this.m_CurrentContext = new PostProcessRenderContext();
		}

		// Token: 0x06000227 RID: 551 RVA: 0x0000F994 File Offset: 0x0000DB94
		public void Init(PostProcessResources resources)
		{
			if (resources != null)
			{
				this.m_Resources = resources;
			}
			RuntimeUtilities.CreateIfNull<TemporalAntialiasing>(ref this.temporalAntialiasing);
			RuntimeUtilities.CreateIfNull<SubpixelMorphologicalAntialiasing>(ref this.subpixelMorphologicalAntialiasing);
			RuntimeUtilities.CreateIfNull<FastApproximateAntialiasing>(ref this.fastApproximateAntialiasing);
			RuntimeUtilities.CreateIfNull<Dithering>(ref this.dithering);
			RuntimeUtilities.CreateIfNull<Fog>(ref this.fog);
			RuntimeUtilities.CreateIfNull<PostProcessDebugLayer>(ref this.debugLayer);
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0000F9F4 File Offset: 0x0000DBF4
		public void InitBundles()
		{
			if (this.haveBundlesBeenInited)
			{
				return;
			}
			RuntimeUtilities.CreateIfNull<List<PostProcessLayer.SerializedBundleRef>>(ref this.m_BeforeTransparentBundles);
			RuntimeUtilities.CreateIfNull<List<PostProcessLayer.SerializedBundleRef>>(ref this.m_BeforeStackBundles);
			RuntimeUtilities.CreateIfNull<List<PostProcessLayer.SerializedBundleRef>>(ref this.m_AfterStackBundles);
			this.m_Bundles = new Dictionary<Type, PostProcessBundle>();
			foreach (Type type in PostProcessManager.instance.settingsTypes.Keys)
			{
				PostProcessBundle postProcessBundle = new PostProcessBundle((PostProcessEffectSettings)ScriptableObject.CreateInstance(type));
				this.m_Bundles.Add(type, postProcessBundle);
			}
			this.UpdateBundleSortList(this.m_BeforeTransparentBundles, PostProcessEvent.BeforeTransparent);
			this.UpdateBundleSortList(this.m_BeforeStackBundles, PostProcessEvent.BeforeStack);
			this.UpdateBundleSortList(this.m_AfterStackBundles, PostProcessEvent.AfterStack);
			this.sortedBundles = new Dictionary<PostProcessEvent, List<PostProcessLayer.SerializedBundleRef>>(default(PostProcessEventComparer))
			{
				{
					PostProcessEvent.BeforeTransparent,
					this.m_BeforeTransparentBundles
				},
				{
					PostProcessEvent.BeforeStack,
					this.m_BeforeStackBundles
				},
				{
					PostProcessEvent.AfterStack,
					this.m_AfterStackBundles
				}
			};
			this.haveBundlesBeenInited = true;
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0000FB0C File Offset: 0x0000DD0C
		private void UpdateBundleSortList(List<PostProcessLayer.SerializedBundleRef> sortedList, PostProcessEvent evt)
		{
			List<PostProcessBundle> effects = (from kvp in this.m_Bundles
				where kvp.Value.attribute.eventType == evt && !kvp.Value.attribute.builtinEffect
				select kvp.Value).ToList<PostProcessBundle>();
			sortedList.RemoveAll(delegate(PostProcessLayer.SerializedBundleRef x)
			{
				string searchStr = x.assemblyQualifiedName;
				return !effects.Exists((PostProcessBundle b) => b.settings.GetType().AssemblyQualifiedName == searchStr);
			});
			foreach (PostProcessBundle postProcessBundle in effects)
			{
				string typeName2 = postProcessBundle.settings.GetType().AssemblyQualifiedName;
				if (!sortedList.Exists((PostProcessLayer.SerializedBundleRef b) => b.assemblyQualifiedName == typeName2))
				{
					PostProcessLayer.SerializedBundleRef serializedBundleRef = new PostProcessLayer.SerializedBundleRef
					{
						assemblyQualifiedName = typeName2
					};
					sortedList.Add(serializedBundleRef);
				}
			}
			foreach (PostProcessLayer.SerializedBundleRef serializedBundleRef2 in sortedList)
			{
				string typeName = serializedBundleRef2.assemblyQualifiedName;
				PostProcessBundle postProcessBundle2 = effects.Find((PostProcessBundle b) => b.settings.GetType().AssemblyQualifiedName == typeName);
				serializedBundleRef2.bundle = postProcessBundle2;
			}
		}

		// Token: 0x0600022A RID: 554 RVA: 0x0000FC7C File Offset: 0x0000DE7C
		private void OnDisable()
		{
			if (!RuntimeUtilities.scriptableRenderPipelineActive)
			{
				this.m_Camera.RemoveCommandBuffer(CameraEvent.BeforeReflections, this.m_LegacyCmdBufferBeforeReflections);
				this.m_Camera.RemoveCommandBuffer(CameraEvent.BeforeLighting, this.m_LegacyCmdBufferBeforeLighting);
				this.m_Camera.RemoveCommandBuffer(CameraEvent.BeforeImageEffectsOpaque, this.m_LegacyCmdBufferOpaque);
				this.m_Camera.RemoveCommandBuffer(CameraEvent.BeforeImageEffects, this.m_LegacyCmdBuffer);
			}
			this.temporalAntialiasing.Release();
			this.m_LogHistogram.Release();
			foreach (PostProcessBundle postProcessBundle in this.m_Bundles.Values)
			{
				postProcessBundle.Release();
			}
			this.m_Bundles.Clear();
			this.m_PropertySheetFactory.Release();
			if (this.debugLayer != null)
			{
				this.debugLayer.OnDisable();
			}
			TextureLerper.instance.Clear();
			this.haveBundlesBeenInited = false;
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0000FD74 File Offset: 0x0000DF74
		private void Reset()
		{
			this.volumeTrigger = base.transform;
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0000FD84 File Offset: 0x0000DF84
		private void OnPreCull()
		{
			if (RuntimeUtilities.scriptableRenderPipelineActive)
			{
				return;
			}
			if (this.m_Camera == null || this.m_CurrentContext == null)
			{
				this.InitLegacy();
			}
			this.m_Camera.ResetProjectionMatrix();
			this.m_Camera.nonJitteredProjectionMatrix = this.m_Camera.projectionMatrix;
			if (this.m_Camera.stereoEnabled)
			{
				this.m_Camera.ResetStereoProjectionMatrices();
				Shader.SetGlobalFloat(ShaderIDs.RenderViewportScaleFactor, XRSettings.renderViewportScale);
			}
			else
			{
				Shader.SetGlobalFloat(ShaderIDs.RenderViewportScaleFactor, 1f);
			}
			this.BuildCommandBuffers();
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0000FE14 File Offset: 0x0000E014
		private void OnPreRender()
		{
			if (RuntimeUtilities.scriptableRenderPipelineActive || this.m_Camera.stereoActiveEye != Camera.MonoOrStereoscopicEye.Right)
			{
				return;
			}
			this.BuildCommandBuffers();
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0000FE34 File Offset: 0x0000E034
		private void BuildCommandBuffers()
		{
			PostProcessRenderContext currentContext = this.m_CurrentContext;
			RenderTextureFormat renderTextureFormat = (this.m_Camera.allowHDR ? RuntimeUtilities.defaultHDRRenderTextureFormat : RenderTextureFormat.Default);
			if (!RuntimeUtilities.isFloatingPointFormat(renderTextureFormat))
			{
				this.m_NaNKilled = true;
			}
			currentContext.Reset();
			currentContext.camera = this.m_Camera;
			currentContext.sourceFormat = renderTextureFormat;
			this.m_LegacyCmdBufferBeforeReflections.Clear();
			this.m_LegacyCmdBufferBeforeLighting.Clear();
			this.m_LegacyCmdBufferOpaque.Clear();
			this.m_LegacyCmdBuffer.Clear();
			this.SetupContext(currentContext);
			currentContext.command = this.m_LegacyCmdBufferOpaque;
			TextureLerper.instance.BeginFrame(currentContext);
			this.UpdateSettingsIfNeeded(currentContext);
			PostProcessBundle bundle = this.GetBundle<AmbientOcclusion>();
			AmbientOcclusion ambientOcclusion = bundle.CastSettings<AmbientOcclusion>();
			AmbientOcclusionRenderer ambientOcclusionRenderer = bundle.CastRenderer<AmbientOcclusionRenderer>();
			bool flag = ambientOcclusion.IsEnabledAndSupported(currentContext);
			bool flag2 = ambientOcclusionRenderer.IsAmbientOnly(currentContext);
			bool flag3 = flag && flag2;
			bool flag4 = flag && !flag2;
			PostProcessBundle bundle2 = this.GetBundle<ScreenSpaceReflections>();
			PostProcessEffectSettings settings = bundle2.settings;
			PostProcessEffectRenderer renderer = bundle2.renderer;
			bool flag5 = settings.IsEnabledAndSupported(currentContext);
			if (flag3)
			{
				IAmbientOcclusionMethod ambientOcclusionMethod = ambientOcclusionRenderer.Get();
				currentContext.command = this.m_LegacyCmdBufferBeforeReflections;
				ambientOcclusionMethod.RenderAmbientOnly(currentContext);
				currentContext.command = this.m_LegacyCmdBufferBeforeLighting;
				ambientOcclusionMethod.CompositeAmbientOnly(currentContext);
			}
			else if (flag4)
			{
				currentContext.command = this.m_LegacyCmdBufferOpaque;
				ambientOcclusionRenderer.Get().RenderAfterOpaque(currentContext);
			}
			bool flag6 = this.fog.IsEnabledAndSupported(currentContext);
			bool flag7 = this.HasOpaqueOnlyEffects(currentContext);
			int num = 0;
			num += (flag5 ? 1 : 0);
			num += (flag6 ? 1 : 0);
			num += (flag7 ? 1 : 0);
			RenderTargetIdentifier renderTargetIdentifier = new RenderTargetIdentifier(BuiltinRenderTextureType.CameraTarget);
			if (num > 0)
			{
				CommandBuffer legacyCmdBufferOpaque = this.m_LegacyCmdBufferOpaque;
				currentContext.command = legacyCmdBufferOpaque;
				int num2 = this.m_TargetPool.Get();
				currentContext.GetScreenSpaceTemporaryRT(legacyCmdBufferOpaque, num2, 0, renderTextureFormat, RenderTextureReadWrite.Default, FilterMode.Bilinear, 0, 0);
				legacyCmdBufferOpaque.BuiltinBlit(renderTargetIdentifier, num2, RuntimeUtilities.copyStdMaterial, this.stopNaNPropagation ? 1 : 0);
				currentContext.source = num2;
				int num3 = -1;
				if (num > 1)
				{
					num3 = this.m_TargetPool.Get();
					currentContext.GetScreenSpaceTemporaryRT(legacyCmdBufferOpaque, num3, 0, renderTextureFormat, RenderTextureReadWrite.Default, FilterMode.Bilinear, 0, 0);
					currentContext.destination = num3;
				}
				else
				{
					currentContext.destination = renderTargetIdentifier;
				}
				if (flag5)
				{
					renderer.Render(currentContext);
					num--;
					RenderTargetIdentifier source = currentContext.source;
					currentContext.source = currentContext.destination;
					currentContext.destination = ((num == 1) ? renderTargetIdentifier : source);
				}
				if (flag6)
				{
					this.fog.Render(currentContext);
					num--;
					RenderTargetIdentifier source2 = currentContext.source;
					currentContext.source = currentContext.destination;
					currentContext.destination = ((num == 1) ? renderTargetIdentifier : source2);
				}
				if (flag7)
				{
					this.RenderOpaqueOnly(currentContext);
				}
				if (num > 1)
				{
					legacyCmdBufferOpaque.ReleaseTemporaryRT(num3);
				}
				legacyCmdBufferOpaque.ReleaseTemporaryRT(num2);
			}
			int num4 = this.m_TargetPool.Get();
			currentContext.GetScreenSpaceTemporaryRT(this.m_LegacyCmdBuffer, num4, 0, renderTextureFormat, RenderTextureReadWrite.sRGB, FilterMode.Bilinear, 0, 0);
			this.m_LegacyCmdBuffer.BuiltinBlit(renderTargetIdentifier, num4, RuntimeUtilities.copyStdMaterial, this.stopNaNPropagation ? 1 : 0);
			if (!this.m_NaNKilled)
			{
				this.m_NaNKilled = this.stopNaNPropagation;
			}
			currentContext.command = this.m_LegacyCmdBuffer;
			currentContext.source = num4;
			currentContext.destination = renderTargetIdentifier;
			this.Render(currentContext);
			this.m_LegacyCmdBuffer.ReleaseTemporaryRT(num4);
		}

		// Token: 0x0600022F RID: 559 RVA: 0x00010188 File Offset: 0x0000E388
		private void OnPostRender()
		{
			if (RuntimeUtilities.scriptableRenderPipelineActive)
			{
				return;
			}
			if (this.m_CurrentContext.IsTemporalAntialiasingActive())
			{
				this.m_Camera.ResetProjectionMatrix();
				if (this.m_CurrentContext.stereoActive && (RuntimeUtilities.isSinglePassStereoEnabled || this.m_Camera.stereoActiveEye == Camera.MonoOrStereoscopicEye.Right))
				{
					this.m_Camera.ResetStereoProjectionMatrices();
				}
			}
		}

		// Token: 0x06000230 RID: 560 RVA: 0x000101E2 File Offset: 0x0000E3E2
		public PostProcessBundle GetBundle<T>() where T : PostProcessEffectSettings
		{
			return this.GetBundle(typeof(T));
		}

		// Token: 0x06000231 RID: 561 RVA: 0x000101F4 File Offset: 0x0000E3F4
		public PostProcessBundle GetBundle(Type settingsType)
		{
			return this.m_Bundles[settingsType];
		}

		// Token: 0x06000232 RID: 562 RVA: 0x00010202 File Offset: 0x0000E402
		public T GetSettings<T>() where T : PostProcessEffectSettings
		{
			return this.GetBundle<T>().CastSettings<T>();
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0001020F File Offset: 0x0000E40F
		public void BakeMSVOMap(CommandBuffer cmd, Camera camera, RenderTargetIdentifier destination, RenderTargetIdentifier? depthMap, bool invert)
		{
			MultiScaleVO multiScaleVO = this.GetBundle<AmbientOcclusion>().CastRenderer<AmbientOcclusionRenderer>().GetMultiScaleVO();
			multiScaleVO.SetResources(this.m_Resources);
			multiScaleVO.GenerateAOMap(cmd, camera, destination, depthMap, invert);
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0001023C File Offset: 0x0000E43C
		internal void OverrideSettings(List<PostProcessEffectSettings> baseSettings, float interpFactor)
		{
			foreach (PostProcessEffectSettings postProcessEffectSettings in baseSettings)
			{
				if (postProcessEffectSettings.active)
				{
					PostProcessEffectSettings settings = this.GetBundle(postProcessEffectSettings.GetType()).settings;
					int count = postProcessEffectSettings.parameters.Count;
					for (int i = 0; i < count; i++)
					{
						ParameterOverride parameterOverride = postProcessEffectSettings.parameters[i];
						if (parameterOverride.overrideState)
						{
							ParameterOverride parameterOverride2 = settings.parameters[i];
							parameterOverride2.Interp(parameterOverride2, parameterOverride, interpFactor);
						}
					}
				}
			}
		}

		// Token: 0x06000235 RID: 565 RVA: 0x000102E8 File Offset: 0x0000E4E8
		private void SetLegacyCameraFlags(PostProcessRenderContext context)
		{
			DepthTextureMode depthTextureMode = context.camera.depthTextureMode;
			foreach (KeyValuePair<Type, PostProcessBundle> keyValuePair in this.m_Bundles)
			{
				if (keyValuePair.Value.settings.IsEnabledAndSupported(context))
				{
					depthTextureMode |= keyValuePair.Value.renderer.GetCameraFlags();
				}
			}
			if (context.IsTemporalAntialiasingActive())
			{
				depthTextureMode |= this.temporalAntialiasing.GetCameraFlags();
			}
			if (this.fog.IsEnabledAndSupported(context))
			{
				depthTextureMode |= this.fog.GetCameraFlags();
			}
			if (this.debugLayer.debugOverlay != DebugOverlay.None)
			{
				depthTextureMode |= this.debugLayer.GetCameraFlags();
			}
			context.camera.depthTextureMode = depthTextureMode;
		}

		// Token: 0x06000236 RID: 566 RVA: 0x000103C4 File Offset: 0x0000E5C4
		public void ResetHistory()
		{
			foreach (KeyValuePair<Type, PostProcessBundle> keyValuePair in this.m_Bundles)
			{
				keyValuePair.Value.ResetHistory();
			}
			this.temporalAntialiasing.ResetHistory();
		}

		// Token: 0x06000237 RID: 567 RVA: 0x00010428 File Offset: 0x0000E628
		public bool HasOpaqueOnlyEffects(PostProcessRenderContext context)
		{
			return this.HasActiveEffects(PostProcessEvent.BeforeTransparent, context);
		}

		// Token: 0x06000238 RID: 568 RVA: 0x00010434 File Offset: 0x0000E634
		public bool HasActiveEffects(PostProcessEvent evt, PostProcessRenderContext context)
		{
			using (List<PostProcessLayer.SerializedBundleRef>.Enumerator enumerator = this.sortedBundles[evt].GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.bundle.settings.IsEnabledAndSupported(context))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06000239 RID: 569 RVA: 0x000104A0 File Offset: 0x0000E6A0
		private void SetupContext(PostProcessRenderContext context)
		{
			this.m_IsRenderingInSceneView = context.camera.cameraType == CameraType.SceneView;
			context.isSceneView = this.m_IsRenderingInSceneView;
			context.resources = this.m_Resources;
			context.propertySheets = this.m_PropertySheetFactory;
			context.debugLayer = this.debugLayer;
			context.antialiasing = this.antialiasingMode;
			context.temporalAntialiasing = this.temporalAntialiasing;
			context.logHistogram = this.m_LogHistogram;
			this.SetLegacyCameraFlags(context);
			this.debugLayer.SetFrameSize(context.width, context.height);
			this.m_CurrentContext = context;
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0001053C File Offset: 0x0000E73C
		private void UpdateSettingsIfNeeded(PostProcessRenderContext context)
		{
			if (this.m_SettingsUpdateNeeded)
			{
				context.command.BeginSample("VolumeBlending");
				PostProcessManager.instance.UpdateSettings(this, context.camera);
				context.command.EndSample("VolumeBlending");
				this.m_TargetPool.Reset();
				if (RuntimeUtilities.scriptableRenderPipelineActive)
				{
					Shader.SetGlobalFloat(ShaderIDs.RenderViewportScaleFactor, 1f);
				}
			}
			this.m_SettingsUpdateNeeded = false;
		}

		// Token: 0x0600023B RID: 571 RVA: 0x000105AA File Offset: 0x0000E7AA
		public void RenderOpaqueOnly(PostProcessRenderContext context)
		{
			if (RuntimeUtilities.scriptableRenderPipelineActive)
			{
				this.SetupContext(context);
			}
			TextureLerper.instance.BeginFrame(context);
			this.UpdateSettingsIfNeeded(context);
			this.RenderList(this.sortedBundles[PostProcessEvent.BeforeTransparent], context, "OpaqueOnly");
		}

		// Token: 0x0600023C RID: 572 RVA: 0x000105E4 File Offset: 0x0000E7E4
		public void Render(PostProcessRenderContext context)
		{
			if (RuntimeUtilities.scriptableRenderPipelineActive)
			{
				this.SetupContext(context);
			}
			TextureLerper.instance.BeginFrame(context);
			CommandBuffer command = context.command;
			this.UpdateSettingsIfNeeded(context);
			int num = -1;
			if (this.stopNaNPropagation && !this.m_NaNKilled)
			{
				num = this.m_TargetPool.Get();
				context.GetScreenSpaceTemporaryRT(command, num, 0, context.sourceFormat, RenderTextureReadWrite.Default, FilterMode.Bilinear, 0, 0);
				command.BlitFullscreenTriangle(context.source, num, RuntimeUtilities.copySheet, 1, false);
				context.source = num;
				this.m_NaNKilled = true;
			}
			if (context.IsTemporalAntialiasingActive())
			{
				if (!RuntimeUtilities.scriptableRenderPipelineActive)
				{
					if (context.stereoActive)
					{
						if (context.camera.stereoActiveEye != Camera.MonoOrStereoscopicEye.Right)
						{
							this.temporalAntialiasing.ConfigureStereoJitteredProjectionMatrices(context);
						}
					}
					else
					{
						this.temporalAntialiasing.ConfigureJitteredProjectionMatrix(context);
					}
				}
				int num2 = this.m_TargetPool.Get();
				RenderTargetIdentifier destination = context.destination;
				context.GetScreenSpaceTemporaryRT(command, num2, 0, context.sourceFormat, RenderTextureReadWrite.Default, FilterMode.Bilinear, 0, 0);
				context.destination = num2;
				this.temporalAntialiasing.Render(context);
				context.source = num2;
				context.destination = destination;
				if (num > -1)
				{
					command.ReleaseTemporaryRT(num);
				}
				num = num2;
			}
			bool flag = this.HasActiveEffects(PostProcessEvent.BeforeStack, context);
			bool flag2 = this.HasActiveEffects(PostProcessEvent.AfterStack, context) && !this.breakBeforeColorGrading;
			bool flag3 = (flag2 || this.antialiasingMode == PostProcessLayer.Antialiasing.FastApproximateAntialiasing || (this.antialiasingMode == PostProcessLayer.Antialiasing.SubpixelMorphologicalAntialiasing && this.subpixelMorphologicalAntialiasing.IsSupported())) && !this.breakBeforeColorGrading;
			if (flag)
			{
				num = this.RenderInjectionPoint(PostProcessEvent.BeforeStack, context, "BeforeStack", num);
			}
			num = this.RenderBuiltins(context, !flag3, num);
			if (flag2)
			{
				num = this.RenderInjectionPoint(PostProcessEvent.AfterStack, context, "AfterStack", num);
			}
			if (flag3)
			{
				this.RenderFinalPass(context, num);
			}
			this.debugLayer.RenderSpecialOverlays(context);
			this.debugLayer.RenderMonitors(context);
			TextureLerper.instance.EndFrame();
			this.debugLayer.EndFrame();
			this.m_SettingsUpdateNeeded = true;
			this.m_NaNKilled = false;
		}

		// Token: 0x0600023D RID: 573 RVA: 0x000107E0 File Offset: 0x0000E9E0
		private int RenderInjectionPoint(PostProcessEvent evt, PostProcessRenderContext context, string marker, int releaseTargetAfterUse = -1)
		{
			int num = this.m_TargetPool.Get();
			RenderTargetIdentifier destination = context.destination;
			CommandBuffer command = context.command;
			context.GetScreenSpaceTemporaryRT(command, num, 0, context.sourceFormat, RenderTextureReadWrite.Default, FilterMode.Bilinear, 0, 0);
			context.destination = num;
			this.RenderList(this.sortedBundles[evt], context, marker);
			context.source = num;
			context.destination = destination;
			if (releaseTargetAfterUse > -1)
			{
				command.ReleaseTemporaryRT(releaseTargetAfterUse);
			}
			return num;
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0001085C File Offset: 0x0000EA5C
		private void RenderList(List<PostProcessLayer.SerializedBundleRef> list, PostProcessRenderContext context, string marker)
		{
			CommandBuffer command = context.command;
			command.BeginSample(marker);
			this.m_ActiveEffects.Clear();
			for (int i = 0; i < list.Count; i++)
			{
				PostProcessBundle bundle = list[i].bundle;
				if (bundle.settings.IsEnabledAndSupported(context) && (!context.isSceneView || (context.isSceneView && bundle.attribute.allowInSceneView)))
				{
					this.m_ActiveEffects.Add(bundle.renderer);
				}
			}
			int count = this.m_ActiveEffects.Count;
			if (count == 1)
			{
				this.m_ActiveEffects[0].Render(context);
			}
			else
			{
				this.m_Targets.Clear();
				this.m_Targets.Add(context.source);
				int num = this.m_TargetPool.Get();
				int num2 = this.m_TargetPool.Get();
				for (int j = 0; j < count - 1; j++)
				{
					this.m_Targets.Add((j % 2 == 0) ? num : num2);
				}
				this.m_Targets.Add(context.destination);
				context.GetScreenSpaceTemporaryRT(command, num, 0, context.sourceFormat, RenderTextureReadWrite.Default, FilterMode.Bilinear, 0, 0);
				if (count > 2)
				{
					context.GetScreenSpaceTemporaryRT(command, num2, 0, context.sourceFormat, RenderTextureReadWrite.Default, FilterMode.Bilinear, 0, 0);
				}
				for (int k = 0; k < count; k++)
				{
					context.source = this.m_Targets[k];
					context.destination = this.m_Targets[k + 1];
					this.m_ActiveEffects[k].Render(context);
				}
				command.ReleaseTemporaryRT(num);
				if (count > 2)
				{
					command.ReleaseTemporaryRT(num2);
				}
			}
			command.EndSample(marker);
		}

		// Token: 0x0600023F RID: 575 RVA: 0x00010A0A File Offset: 0x0000EC0A
		private void ApplyFlip(PostProcessRenderContext context, MaterialPropertyBlock properties)
		{
			if (context.flip && !context.isSceneView)
			{
				properties.SetVector(ShaderIDs.UVTransform, new Vector4(1f, 1f, 0f, 0f));
				return;
			}
			this.ApplyDefaultFlip(properties);
		}

		// Token: 0x06000240 RID: 576 RVA: 0x00010A48 File Offset: 0x0000EC48
		private void ApplyDefaultFlip(MaterialPropertyBlock properties)
		{
			properties.SetVector(ShaderIDs.UVTransform, SystemInfo.graphicsUVStartsAtTop ? new Vector4(1f, -1f, 0f, 1f) : new Vector4(1f, 1f, 0f, 0f));
		}

		// Token: 0x06000241 RID: 577 RVA: 0x00010A9C File Offset: 0x0000EC9C
		private int RenderBuiltins(PostProcessRenderContext context, bool isFinalPass, int releaseTargetAfterUse = -1)
		{
			PropertySheet propertySheet = context.propertySheets.Get(context.resources.shaders.uber);
			propertySheet.ClearKeywords();
			propertySheet.properties.Clear();
			context.uberSheet = propertySheet;
			context.autoExposureTexture = RuntimeUtilities.whiteTexture;
			context.bloomBufferNameID = -1;
			CommandBuffer command = context.command;
			command.BeginSample("BuiltinStack");
			int num = -1;
			RenderTargetIdentifier destination = context.destination;
			if (!isFinalPass)
			{
				num = this.m_TargetPool.Get();
				context.GetScreenSpaceTemporaryRT(command, num, 0, context.sourceFormat, RenderTextureReadWrite.Default, FilterMode.Bilinear, 0, 0);
				context.destination = num;
				if (this.antialiasingMode == PostProcessLayer.Antialiasing.FastApproximateAntialiasing && !this.fastApproximateAntialiasing.keepAlpha)
				{
					propertySheet.properties.SetFloat(ShaderIDs.LumaInAlpha, 1f);
				}
			}
			int num2 = this.RenderEffect<DepthOfField>(context, true);
			int num3 = this.RenderEffect<MotionBlur>(context, true);
			if (this.ShouldGenerateLogHistogram(context))
			{
				this.m_LogHistogram.Generate(context);
			}
			this.RenderEffect<AutoExposure>(context, false);
			propertySheet.properties.SetTexture(ShaderIDs.AutoExposureTex, context.autoExposureTexture);
			this.RenderEffect<LensDistortion>(context, false);
			this.RenderEffect<ChromaticAberration>(context, false);
			this.RenderEffect<Bloom>(context, false);
			this.RenderEffect<Vignette>(context, false);
			this.RenderEffect<Grain>(context, false);
			if (!this.breakBeforeColorGrading)
			{
				this.RenderEffect<ColorGrading>(context, false);
			}
			if (isFinalPass)
			{
				propertySheet.EnableKeyword("FINALPASS");
				this.dithering.Render(context);
				this.ApplyFlip(context, propertySheet.properties);
			}
			else
			{
				this.ApplyDefaultFlip(propertySheet.properties);
			}
			command.BlitFullscreenTriangle(context.source, context.destination, propertySheet, 0, false);
			context.source = context.destination;
			context.destination = destination;
			if (releaseTargetAfterUse > -1)
			{
				command.ReleaseTemporaryRT(releaseTargetAfterUse);
			}
			if (num3 > -1)
			{
				command.ReleaseTemporaryRT(num3);
			}
			if (num2 > -1)
			{
				command.ReleaseTemporaryRT(num2);
			}
			if (context.bloomBufferNameID > -1)
			{
				command.ReleaseTemporaryRT(context.bloomBufferNameID);
			}
			command.EndSample("BuiltinStack");
			return num;
		}

		// Token: 0x06000242 RID: 578 RVA: 0x00010C8C File Offset: 0x0000EE8C
		private void RenderFinalPass(PostProcessRenderContext context, int releaseTargetAfterUse = -1)
		{
			CommandBuffer command = context.command;
			command.BeginSample("FinalPass");
			if (this.breakBeforeColorGrading)
			{
				PropertySheet propertySheet = context.propertySheets.Get(context.resources.shaders.discardAlpha);
				command.BlitFullscreenTriangle(context.source, context.destination, propertySheet, 0, false);
			}
			else
			{
				PropertySheet propertySheet2 = context.propertySheets.Get(context.resources.shaders.finalPass);
				propertySheet2.ClearKeywords();
				propertySheet2.properties.Clear();
				context.uberSheet = propertySheet2;
				int num = -1;
				if (this.antialiasingMode == PostProcessLayer.Antialiasing.FastApproximateAntialiasing)
				{
					propertySheet2.EnableKeyword(this.fastApproximateAntialiasing.fastMode ? "FXAA_LOW" : "FXAA");
					if (this.fastApproximateAntialiasing.keepAlpha)
					{
						propertySheet2.EnableKeyword("FXAA_KEEP_ALPHA");
					}
				}
				else if (this.antialiasingMode == PostProcessLayer.Antialiasing.SubpixelMorphologicalAntialiasing && this.subpixelMorphologicalAntialiasing.IsSupported())
				{
					num = this.m_TargetPool.Get();
					RenderTargetIdentifier destination = context.destination;
					context.GetScreenSpaceTemporaryRT(context.command, num, 0, context.sourceFormat, RenderTextureReadWrite.Default, FilterMode.Bilinear, 0, 0);
					context.destination = num;
					this.subpixelMorphologicalAntialiasing.Render(context);
					context.source = num;
					context.destination = destination;
				}
				this.dithering.Render(context);
				this.ApplyFlip(context, propertySheet2.properties);
				command.BlitFullscreenTriangle(context.source, context.destination, propertySheet2, 0, false);
				if (num > -1)
				{
					command.ReleaseTemporaryRT(num);
				}
			}
			if (releaseTargetAfterUse > -1)
			{
				command.ReleaseTemporaryRT(releaseTargetAfterUse);
			}
			command.EndSample("FinalPass");
		}

		// Token: 0x06000243 RID: 579 RVA: 0x00010E20 File Offset: 0x0000F020
		private int RenderEffect<T>(PostProcessRenderContext context, bool useTempTarget = false) where T : PostProcessEffectSettings
		{
			PostProcessBundle bundle = this.GetBundle<T>();
			if (!bundle.settings.IsEnabledAndSupported(context))
			{
				return -1;
			}
			if (this.m_IsRenderingInSceneView && !bundle.attribute.allowInSceneView)
			{
				return -1;
			}
			if (!useTempTarget)
			{
				bundle.renderer.Render(context);
				return -1;
			}
			RenderTargetIdentifier destination = context.destination;
			int num = this.m_TargetPool.Get();
			context.GetScreenSpaceTemporaryRT(context.command, num, 0, context.sourceFormat, RenderTextureReadWrite.Default, FilterMode.Bilinear, 0, 0);
			context.destination = num;
			bundle.renderer.Render(context);
			context.source = num;
			context.destination = destination;
			return num;
		}

		// Token: 0x06000244 RID: 580 RVA: 0x00010EC4 File Offset: 0x0000F0C4
		private bool ShouldGenerateLogHistogram(PostProcessRenderContext context)
		{
			bool flag = this.GetBundle<AutoExposure>().settings.IsEnabledAndSupported(context);
			bool flag2 = this.debugLayer.lightMeter.IsRequestedAndSupported(context);
			return flag || flag2;
		}

		// Token: 0x040001B0 RID: 432
		public Transform volumeTrigger;

		// Token: 0x040001B1 RID: 433
		public LayerMask volumeLayer;

		// Token: 0x040001B2 RID: 434
		public bool stopNaNPropagation = true;

		// Token: 0x040001B3 RID: 435
		public PostProcessLayer.Antialiasing antialiasingMode;

		// Token: 0x040001B4 RID: 436
		public TemporalAntialiasing temporalAntialiasing;

		// Token: 0x040001B5 RID: 437
		public SubpixelMorphologicalAntialiasing subpixelMorphologicalAntialiasing;

		// Token: 0x040001B6 RID: 438
		public FastApproximateAntialiasing fastApproximateAntialiasing;

		// Token: 0x040001B7 RID: 439
		public Fog fog;

		// Token: 0x040001B8 RID: 440
		public Dithering dithering;

		// Token: 0x040001B9 RID: 441
		public PostProcessDebugLayer debugLayer;

		// Token: 0x040001BA RID: 442
		[SerializeField]
		private PostProcessResources m_Resources;

		// Token: 0x040001BB RID: 443
		[SerializeField]
		private bool m_ShowToolkit;

		// Token: 0x040001BC RID: 444
		[SerializeField]
		private bool m_ShowCustomSorter;

		// Token: 0x040001BD RID: 445
		public bool breakBeforeColorGrading;

		// Token: 0x040001BE RID: 446
		[SerializeField]
		private List<PostProcessLayer.SerializedBundleRef> m_BeforeTransparentBundles;

		// Token: 0x040001BF RID: 447
		[SerializeField]
		private List<PostProcessLayer.SerializedBundleRef> m_BeforeStackBundles;

		// Token: 0x040001C0 RID: 448
		[SerializeField]
		private List<PostProcessLayer.SerializedBundleRef> m_AfterStackBundles;

		// Token: 0x040001C3 RID: 451
		private Dictionary<Type, PostProcessBundle> m_Bundles;

		// Token: 0x040001C4 RID: 452
		private PropertySheetFactory m_PropertySheetFactory;

		// Token: 0x040001C5 RID: 453
		private CommandBuffer m_LegacyCmdBufferBeforeReflections;

		// Token: 0x040001C6 RID: 454
		private CommandBuffer m_LegacyCmdBufferBeforeLighting;

		// Token: 0x040001C7 RID: 455
		private CommandBuffer m_LegacyCmdBufferOpaque;

		// Token: 0x040001C8 RID: 456
		private CommandBuffer m_LegacyCmdBuffer;

		// Token: 0x040001C9 RID: 457
		private Camera m_Camera;

		// Token: 0x040001CA RID: 458
		private PostProcessRenderContext m_CurrentContext;

		// Token: 0x040001CB RID: 459
		private LogHistogram m_LogHistogram;

		// Token: 0x040001CC RID: 460
		private bool m_SettingsUpdateNeeded = true;

		// Token: 0x040001CD RID: 461
		private bool m_IsRenderingInSceneView;

		// Token: 0x040001CE RID: 462
		private TargetPool m_TargetPool;

		// Token: 0x040001CF RID: 463
		private bool m_NaNKilled;

		// Token: 0x040001D0 RID: 464
		private readonly List<PostProcessEffectRenderer> m_ActiveEffects = new List<PostProcessEffectRenderer>();

		// Token: 0x040001D1 RID: 465
		private readonly List<RenderTargetIdentifier> m_Targets = new List<RenderTargetIdentifier>();

		// Token: 0x020000EA RID: 234
		public enum Antialiasing
		{
			// Token: 0x04000497 RID: 1175
			None,
			// Token: 0x04000498 RID: 1176
			FastApproximateAntialiasing,
			// Token: 0x04000499 RID: 1177
			SubpixelMorphologicalAntialiasing,
			// Token: 0x0400049A RID: 1178
			TemporalAntialiasing
		}

		// Token: 0x020000EB RID: 235
		[Serializable]
		public sealed class SerializedBundleRef
		{
			// Token: 0x0400049B RID: 1179
			public string assemblyQualifiedName;

			// Token: 0x0400049C RID: 1180
			public PostProcessBundle bundle;
		}
	}
}
