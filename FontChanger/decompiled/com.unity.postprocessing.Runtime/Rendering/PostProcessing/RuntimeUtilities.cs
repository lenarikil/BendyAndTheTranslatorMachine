using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using UnityEngine.SceneManagement;
using UnityEngine.XR;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x0200008F RID: 143
	public static class RuntimeUtilities
	{
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060002CE RID: 718 RVA: 0x000131F8 File Offset: 0x000113F8
		public static Texture2D whiteTexture
		{
			get
			{
				if (RuntimeUtilities.m_WhiteTexture == null)
				{
					RuntimeUtilities.m_WhiteTexture = new Texture2D(1, 1, TextureFormat.ARGB32, false)
					{
						name = "White Texture"
					};
					RuntimeUtilities.m_WhiteTexture.SetPixel(0, 0, Color.white);
					RuntimeUtilities.m_WhiteTexture.Apply();
				}
				return RuntimeUtilities.m_WhiteTexture;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060002CF RID: 719 RVA: 0x0001324C File Offset: 0x0001144C
		public static Texture3D whiteTexture3D
		{
			get
			{
				if (RuntimeUtilities.m_WhiteTexture3D == null)
				{
					RuntimeUtilities.m_WhiteTexture3D = new Texture3D(1, 1, 1, TextureFormat.ARGB32, false)
					{
						name = "White Texture 3D"
					};
					RuntimeUtilities.m_WhiteTexture3D.SetPixels(new Color[] { Color.white });
					RuntimeUtilities.m_WhiteTexture3D.Apply();
				}
				return RuntimeUtilities.m_WhiteTexture3D;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060002D0 RID: 720 RVA: 0x000132AC File Offset: 0x000114AC
		public static Texture2D blackTexture
		{
			get
			{
				if (RuntimeUtilities.m_BlackTexture == null)
				{
					RuntimeUtilities.m_BlackTexture = new Texture2D(1, 1, TextureFormat.ARGB32, false)
					{
						name = "Black Texture"
					};
					RuntimeUtilities.m_BlackTexture.SetPixel(0, 0, Color.black);
					RuntimeUtilities.m_BlackTexture.Apply();
				}
				return RuntimeUtilities.m_BlackTexture;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060002D1 RID: 721 RVA: 0x00013300 File Offset: 0x00011500
		public static Texture3D blackTexture3D
		{
			get
			{
				if (RuntimeUtilities.m_BlackTexture3D == null)
				{
					RuntimeUtilities.m_BlackTexture3D = new Texture3D(1, 1, 1, TextureFormat.ARGB32, false)
					{
						name = "Black Texture 3D"
					};
					RuntimeUtilities.m_BlackTexture3D.SetPixels(new Color[] { Color.black });
					RuntimeUtilities.m_BlackTexture3D.Apply();
				}
				return RuntimeUtilities.m_BlackTexture3D;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060002D2 RID: 722 RVA: 0x00013360 File Offset: 0x00011560
		public static Texture2D transparentTexture
		{
			get
			{
				if (RuntimeUtilities.m_TransparentTexture == null)
				{
					RuntimeUtilities.m_TransparentTexture = new Texture2D(1, 1, TextureFormat.ARGB32, false)
					{
						name = "Transparent Texture"
					};
					RuntimeUtilities.m_TransparentTexture.SetPixel(0, 0, Color.clear);
					RuntimeUtilities.m_TransparentTexture.Apply();
				}
				return RuntimeUtilities.m_TransparentTexture;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060002D3 RID: 723 RVA: 0x000133B4 File Offset: 0x000115B4
		public static Texture3D transparentTexture3D
		{
			get
			{
				if (RuntimeUtilities.m_TransparentTexture3D == null)
				{
					RuntimeUtilities.m_TransparentTexture3D = new Texture3D(1, 1, 1, TextureFormat.ARGB32, false)
					{
						name = "Transparent Texture 3D"
					};
					RuntimeUtilities.m_TransparentTexture3D.SetPixels(new Color[] { Color.clear });
					RuntimeUtilities.m_TransparentTexture3D.Apply();
				}
				return RuntimeUtilities.m_TransparentTexture3D;
			}
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x00013414 File Offset: 0x00011614
		public static Texture2D GetLutStrip(int size)
		{
			Texture2D texture2D;
			if (!RuntimeUtilities.m_LutStrips.TryGetValue(size, out texture2D))
			{
				int num = size * size;
				int num2 = size;
				Color[] array = new Color[num * num2];
				float num3 = 1f / ((float)size - 1f);
				for (int i = 0; i < size; i++)
				{
					int num4 = i * size;
					float num5 = (float)i * num3;
					for (int j = 0; j < size; j++)
					{
						float num6 = (float)j * num3;
						for (int k = 0; k < size; k++)
						{
							float num7 = (float)k * num3;
							array[j * num + num4 + k] = new Color(num7, num6, num5);
						}
					}
				}
				TextureFormat textureFormat = TextureFormat.RGBAHalf;
				if (!textureFormat.IsSupported())
				{
					textureFormat = TextureFormat.ARGB32;
				}
				texture2D = new Texture2D(size * size, size, textureFormat, false, true)
				{
					name = "Strip Lut" + size.ToString(),
					hideFlags = HideFlags.DontSave,
					filterMode = FilterMode.Bilinear,
					wrapMode = TextureWrapMode.Clamp,
					anisoLevel = 0
				};
				texture2D.SetPixels(array);
				texture2D.Apply();
				RuntimeUtilities.m_LutStrips.Add(size, texture2D);
			}
			return texture2D;
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060002D5 RID: 725 RVA: 0x00013528 File Offset: 0x00011728
		public static Mesh fullscreenTriangle
		{
			get
			{
				if (RuntimeUtilities.s_FullscreenTriangle != null)
				{
					return RuntimeUtilities.s_FullscreenTriangle;
				}
				RuntimeUtilities.s_FullscreenTriangle = new Mesh
				{
					name = "Fullscreen Triangle"
				};
				RuntimeUtilities.s_FullscreenTriangle.SetVertices(new List<Vector3>
				{
					new Vector3(-1f, -1f, 0f),
					new Vector3(-1f, 3f, 0f),
					new Vector3(3f, -1f, 0f)
				});
				RuntimeUtilities.s_FullscreenTriangle.SetIndices(new int[] { 0, 1, 2 }, MeshTopology.Triangles, 0, false);
				RuntimeUtilities.s_FullscreenTriangle.UploadMeshData(false);
				return RuntimeUtilities.s_FullscreenTriangle;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060002D6 RID: 726 RVA: 0x000135E8 File Offset: 0x000117E8
		public static Material copyStdMaterial
		{
			get
			{
				if (RuntimeUtilities.s_CopyStdMaterial != null)
				{
					return RuntimeUtilities.s_CopyStdMaterial;
				}
				RuntimeUtilities.s_CopyStdMaterial = new Material(Shader.Find("Hidden/PostProcessing/CopyStd"))
				{
					name = "PostProcess - CopyStd",
					hideFlags = HideFlags.HideAndDontSave
				};
				return RuntimeUtilities.s_CopyStdMaterial;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060002D7 RID: 727 RVA: 0x00013634 File Offset: 0x00011834
		public static Material copyMaterial
		{
			get
			{
				if (RuntimeUtilities.s_CopyMaterial != null)
				{
					return RuntimeUtilities.s_CopyMaterial;
				}
				RuntimeUtilities.s_CopyMaterial = new Material(Shader.Find("Hidden/PostProcessing/Copy"))
				{
					name = "PostProcess - Copy",
					hideFlags = HideFlags.HideAndDontSave
				};
				return RuntimeUtilities.s_CopyMaterial;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060002D8 RID: 728 RVA: 0x00013680 File Offset: 0x00011880
		public static PropertySheet copySheet
		{
			get
			{
				if (RuntimeUtilities.s_CopySheet == null)
				{
					RuntimeUtilities.s_CopySheet = new PropertySheet(RuntimeUtilities.copyMaterial);
				}
				return RuntimeUtilities.s_CopySheet;
			}
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x0001369D File Offset: 0x0001189D
		public static void SetRenderTargetWithLoadStoreAction(this CommandBuffer cmd, RenderTargetIdentifier rt, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction)
		{
			cmd.SetRenderTarget(rt, loadAction, storeAction);
		}

		// Token: 0x060002DA RID: 730 RVA: 0x000136A8 File Offset: 0x000118A8
		public static void SetRenderTargetWithLoadStoreAction(this CommandBuffer cmd, RenderTargetIdentifier color, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderTargetIdentifier depth, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction)
		{
			cmd.SetRenderTarget(color, colorLoadAction, colorStoreAction, depth, depthLoadAction, depthStoreAction);
		}

		// Token: 0x060002DB RID: 731 RVA: 0x000136B9 File Offset: 0x000118B9
		public static void BlitFullscreenTriangle(this CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, bool clear = false)
		{
			cmd.SetGlobalTexture(ShaderIDs.MainTex, source);
			cmd.SetRenderTargetWithLoadStoreAction(destination, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store);
			if (clear)
			{
				cmd.ClearRenderTarget(true, true, Color.clear);
			}
			cmd.DrawMesh(RuntimeUtilities.fullscreenTriangle, Matrix4x4.identity, RuntimeUtilities.copyMaterial, 0, 0);
		}

		// Token: 0x060002DC RID: 732 RVA: 0x000136F8 File Offset: 0x000118F8
		public static void BlitFullscreenTriangle(this CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, PropertySheet propertySheet, int pass, bool clear = false)
		{
			cmd.SetGlobalTexture(ShaderIDs.MainTex, source);
			cmd.SetRenderTargetWithLoadStoreAction(destination, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store);
			if (clear)
			{
				cmd.ClearRenderTarget(true, true, Color.clear);
			}
			cmd.DrawMesh(RuntimeUtilities.fullscreenTriangle, Matrix4x4.identity, propertySheet.material, 0, pass, propertySheet.properties);
		}

		// Token: 0x060002DD RID: 733 RVA: 0x0001374C File Offset: 0x0001194C
		public static void BlitFullscreenTriangle(this CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, RenderTargetIdentifier depth, PropertySheet propertySheet, int pass, bool clear = false)
		{
			cmd.SetGlobalTexture(ShaderIDs.MainTex, source);
			if (clear)
			{
				cmd.SetRenderTargetWithLoadStoreAction(destination, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, depth, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store);
				cmd.ClearRenderTarget(true, true, Color.clear);
			}
			else
			{
				cmd.SetRenderTargetWithLoadStoreAction(destination, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, depth, RenderBufferLoadAction.Load, RenderBufferStoreAction.Store);
			}
			cmd.DrawMesh(RuntimeUtilities.fullscreenTriangle, Matrix4x4.identity, propertySheet.material, 0, pass, propertySheet.properties);
		}

		// Token: 0x060002DE RID: 734 RVA: 0x000137B4 File Offset: 0x000119B4
		public static void BlitFullscreenTriangle(this CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier[] destinations, RenderTargetIdentifier depth, PropertySheet propertySheet, int pass, bool clear = false)
		{
			cmd.SetGlobalTexture(ShaderIDs.MainTex, source);
			cmd.SetRenderTarget(destinations, depth);
			if (clear)
			{
				cmd.ClearRenderTarget(true, true, Color.clear);
			}
			cmd.DrawMesh(RuntimeUtilities.fullscreenTriangle, Matrix4x4.identity, propertySheet.material, 0, pass, propertySheet.properties);
		}

		// Token: 0x060002DF RID: 735 RVA: 0x00013808 File Offset: 0x00011A08
		public static void BlitFullscreenTriangle(Texture source, RenderTexture destination, Material material, int pass)
		{
			RenderTexture active = RenderTexture.active;
			material.SetPass(pass);
			if (source != null)
			{
				material.SetTexture(ShaderIDs.MainTex, source);
			}
			if (destination != null)
			{
				destination.DiscardContents(true, false);
			}
			Graphics.SetRenderTarget(destination);
			Graphics.DrawMeshNow(RuntimeUtilities.fullscreenTriangle, Matrix4x4.identity);
			RenderTexture.active = active;
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x00013862 File Offset: 0x00011A62
		public static void BuiltinBlit(this CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier dest)
		{
			cmd.SetRenderTarget(dest, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store);
			dest = BuiltinRenderTextureType.CurrentActive;
			cmd.Blit(source, dest);
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x0001387D File Offset: 0x00011A7D
		public static void BuiltinBlit(this CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier dest, Material mat, int pass = 0)
		{
			cmd.SetRenderTarget(dest, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store);
			dest = BuiltinRenderTextureType.CurrentActive;
			cmd.Blit(source, dest, mat, pass);
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x0001389B File Offset: 0x00011A9B
		public static void CopyTexture(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination)
		{
			if (SystemInfo.copyTextureSupport > CopyTextureSupport.None)
			{
				cmd.CopyTexture(source, destination);
				return;
			}
			cmd.BlitFullscreenTriangle(source, destination, false);
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060002E3 RID: 739 RVA: 0x000138B7 File Offset: 0x00011AB7
		public static bool scriptableRenderPipelineActive
		{
			get
			{
				return GraphicsSettings.renderPipelineAsset != null;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060002E4 RID: 740 RVA: 0x000138C4 File Offset: 0x00011AC4
		public static bool supportsDeferredShading
		{
			get
			{
				return RuntimeUtilities.scriptableRenderPipelineActive || GraphicsSettings.GetShaderMode(BuiltinShaderType.DeferredShading) > BuiltinShaderMode.Disabled;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060002E5 RID: 741 RVA: 0x000138D8 File Offset: 0x00011AD8
		public static bool supportsDepthNormals
		{
			get
			{
				return RuntimeUtilities.scriptableRenderPipelineActive || GraphicsSettings.GetShaderMode(BuiltinShaderType.DepthNormals) > BuiltinShaderMode.Disabled;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060002E6 RID: 742 RVA: 0x000138EC File Offset: 0x00011AEC
		public static bool isSinglePassStereoEnabled
		{
			get
			{
				return XRSettings.eyeTextureDesc.vrUsage == VRTextureUsage.TwoEyes;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060002E7 RID: 743 RVA: 0x00013909 File Offset: 0x00011B09
		public static bool isVREnabled
		{
			get
			{
				return XRSettings.enabled;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060002E8 RID: 744 RVA: 0x00013910 File Offset: 0x00011B10
		public static bool isAndroidOpenGL
		{
			get
			{
				return Application.platform == RuntimePlatform.Android && SystemInfo.graphicsDeviceType != GraphicsDeviceType.Vulkan;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060002E9 RID: 745 RVA: 0x00013929 File Offset: 0x00011B29
		public static RenderTextureFormat defaultHDRRenderTextureFormat
		{
			get
			{
				return RenderTextureFormat.DefaultHDR;
			}
		}

		// Token: 0x060002EA RID: 746 RVA: 0x0001392D File Offset: 0x00011B2D
		public static bool isFloatingPointFormat(RenderTextureFormat format)
		{
			return format == RenderTextureFormat.DefaultHDR || format == RenderTextureFormat.ARGBHalf || format == RenderTextureFormat.ARGBFloat || format == RenderTextureFormat.RGFloat || format == RenderTextureFormat.RGHalf || format == RenderTextureFormat.RFloat || format == RenderTextureFormat.RHalf || format == RenderTextureFormat.RGB111110Float;
		}

		// Token: 0x060002EB RID: 747 RVA: 0x00013958 File Offset: 0x00011B58
		public static void Destroy(Object obj)
		{
			if (obj != null)
			{
				Object.Destroy(obj);
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060002EC RID: 748 RVA: 0x00013969 File Offset: 0x00011B69
		public static bool isLinearColorSpace
		{
			get
			{
				return QualitySettings.activeColorSpace == ColorSpace.Linear;
			}
		}

		// Token: 0x060002ED RID: 749 RVA: 0x00013974 File Offset: 0x00011B74
		public static bool IsResolvedDepthAvailable(Camera camera)
		{
			GraphicsDeviceType graphicsDeviceType = SystemInfo.graphicsDeviceType;
			return camera.actualRenderingPath == RenderingPath.DeferredShading && (graphicsDeviceType == GraphicsDeviceType.Direct3D11 || graphicsDeviceType == GraphicsDeviceType.Direct3D12 || graphicsDeviceType == GraphicsDeviceType.XboxOne);
		}

		// Token: 0x060002EE RID: 750 RVA: 0x000139A4 File Offset: 0x00011BA4
		public static void DestroyProfile(PostProcessProfile profile, bool destroyEffects)
		{
			if (destroyEffects)
			{
				foreach (PostProcessEffectSettings postProcessEffectSettings in profile.settings)
				{
					RuntimeUtilities.Destroy(postProcessEffectSettings);
				}
			}
			RuntimeUtilities.Destroy(profile);
		}

		// Token: 0x060002EF RID: 751 RVA: 0x00013A00 File Offset: 0x00011C00
		public static void DestroyVolume(PostProcessVolume volume, bool destroySharedProfile)
		{
			if (destroySharedProfile)
			{
				RuntimeUtilities.DestroyProfile(volume.sharedProfile, true);
			}
			RuntimeUtilities.Destroy(volume);
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x00013A17 File Offset: 0x00011C17
		public static IEnumerable<T> GetAllSceneObjects<T>() where T : Component
		{
			Queue<Transform> queue = new Queue<Transform>();
			GameObject[] rootGameObjects = SceneManager.GetActiveScene().GetRootGameObjects();
			foreach (GameObject gameObject in rootGameObjects)
			{
				queue.Enqueue(gameObject.transform);
				T component = gameObject.GetComponent<T>();
				if (component != null)
				{
					yield return component;
				}
			}
			GameObject[] array = null;
			while (queue.Count > 0)
			{
				foreach (object obj in queue.Dequeue())
				{
					Transform transform = (Transform)obj;
					queue.Enqueue(transform);
					T component2 = transform.GetComponent<T>();
					if (component2 != null)
					{
						yield return component2;
					}
				}
				IEnumerator enumerator = null;
			}
			yield break;
			yield break;
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x00013A20 File Offset: 0x00011C20
		public static void CreateIfNull<T>(ref T obj) where T : class, new()
		{
			if (obj == null)
			{
				obj = new T();
			}
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x00013A3A File Offset: 0x00011C3A
		public static float Exp2(float x)
		{
			return Mathf.Exp(x * 0.6931472f);
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x00013A48 File Offset: 0x00011C48
		public static Matrix4x4 GetJitteredPerspectiveProjectionMatrix(Camera camera, Vector2 offset)
		{
			float num = Mathf.Tan(0.008726646f * camera.fieldOfView);
			float num2 = num * camera.aspect;
			float nearClipPlane = camera.nearClipPlane;
			float farClipPlane = camera.farClipPlane;
			offset.x *= num2 / (0.5f * (float)camera.pixelWidth);
			offset.y *= num / (0.5f * (float)camera.pixelHeight);
			float num3 = (offset.x - num2) * nearClipPlane;
			float num4 = (offset.x + num2) * nearClipPlane;
			float num5 = (offset.y + num) * nearClipPlane;
			float num6 = (offset.y - num) * nearClipPlane;
			Matrix4x4 matrix4x = default(Matrix4x4);
			matrix4x[0, 0] = 2f * nearClipPlane / (num4 - num3);
			matrix4x[0, 1] = 0f;
			matrix4x[0, 2] = (num4 + num3) / (num4 - num3);
			matrix4x[0, 3] = 0f;
			matrix4x[1, 0] = 0f;
			matrix4x[1, 1] = 2f * nearClipPlane / (num5 - num6);
			matrix4x[1, 2] = (num5 + num6) / (num5 - num6);
			matrix4x[1, 3] = 0f;
			matrix4x[2, 0] = 0f;
			matrix4x[2, 1] = 0f;
			matrix4x[2, 2] = -(farClipPlane + nearClipPlane) / (farClipPlane - nearClipPlane);
			matrix4x[2, 3] = -(2f * farClipPlane * nearClipPlane) / (farClipPlane - nearClipPlane);
			matrix4x[3, 0] = 0f;
			matrix4x[3, 1] = 0f;
			matrix4x[3, 2] = -1f;
			matrix4x[3, 3] = 0f;
			return matrix4x;
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x00013BF4 File Offset: 0x00011DF4
		public static Matrix4x4 GetJitteredOrthographicProjectionMatrix(Camera camera, Vector2 offset)
		{
			float orthographicSize = camera.orthographicSize;
			float num = orthographicSize * camera.aspect;
			offset.x *= num / (0.5f * (float)camera.pixelWidth);
			offset.y *= orthographicSize / (0.5f * (float)camera.pixelHeight);
			float num2 = offset.x - num;
			float num3 = offset.x + num;
			float num4 = offset.y + orthographicSize;
			float num5 = offset.y - orthographicSize;
			return Matrix4x4.Ortho(num2, num3, num5, num4, camera.nearClipPlane, camera.farClipPlane);
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x00013C80 File Offset: 0x00011E80
		public static Matrix4x4 GenerateJitteredProjectionMatrixFromOriginal(PostProcessRenderContext context, Matrix4x4 origProj, Vector2 jitter)
		{
			FrustumPlanes decomposeProjection = origProj.decomposeProjection;
			float num = Math.Abs(decomposeProjection.top) + Math.Abs(decomposeProjection.bottom);
			float num2 = Math.Abs(decomposeProjection.left) + Math.Abs(decomposeProjection.right);
			Vector2 vector = new Vector2(jitter.x * num2 / (float)context.screenWidth, jitter.y * num / (float)context.screenHeight);
			decomposeProjection.left += vector.x;
			decomposeProjection.right += vector.x;
			decomposeProjection.top += vector.y;
			decomposeProjection.bottom += vector.y;
			return Matrix4x4.Frustum(decomposeProjection);
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x00013D38 File Offset: 0x00011F38
		public static IEnumerable<Type> GetAllAssemblyTypes()
		{
			if (RuntimeUtilities.m_AssemblyTypes == null)
			{
				RuntimeUtilities.m_AssemblyTypes = AppDomain.CurrentDomain.GetAssemblies().SelectMany<Assembly, Type>(delegate(Assembly t)
				{
					Type[] array = new Type[0];
					try
					{
						array = t.GetTypes();
					}
					catch
					{
					}
					return array;
				});
			}
			return RuntimeUtilities.m_AssemblyTypes;
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x00013D84 File Offset: 0x00011F84
		public static T GetAttribute<T>(this Type type) where T : Attribute
		{
			return (T)((object)type.GetCustomAttributes(typeof(T), false)[0]);
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x00013DA0 File Offset: 0x00011FA0
		public static Attribute[] GetMemberAttributes<TType, TValue>(Expression<Func<TType, TValue>> expr)
		{
			Expression expression = expr;
			if (expression is LambdaExpression)
			{
				expression = ((LambdaExpression)expression).Body;
			}
			if (expression.NodeType == ExpressionType.MemberAccess)
			{
				return ((FieldInfo)((MemberExpression)expression).Member).GetCustomAttributes(false).Cast<Attribute>().ToArray<Attribute>();
			}
			throw new InvalidOperationException();
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x00013DF4 File Offset: 0x00011FF4
		public static string GetFieldPath<TType, TValue>(Expression<Func<TType, TValue>> expr)
		{
			if (expr.Body.NodeType == ExpressionType.MemberAccess)
			{
				MemberExpression memberExpression = expr.Body as MemberExpression;
				List<string> list = new List<string>();
				while (memberExpression != null)
				{
					list.Add(memberExpression.Member.Name);
					memberExpression = memberExpression.Expression as MemberExpression;
				}
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = list.Count - 1; i >= 0; i--)
				{
					stringBuilder.Append(list[i]);
					if (i > 0)
					{
						stringBuilder.Append('.');
					}
				}
				return stringBuilder.ToString();
			}
			throw new InvalidOperationException();
		}

		// Token: 0x060002FA RID: 762 RVA: 0x00013E88 File Offset: 0x00012088
		public static object GetParentObject(string path, object obj)
		{
			string[] array = path.Split('.', StringSplitOptions.None);
			if (array.Length == 1)
			{
				return obj;
			}
			obj = obj.GetType().GetField(array[0], BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).GetValue(obj);
			return RuntimeUtilities.GetParentObject(string.Join(".", array, 1, array.Length - 1), obj);
		}

		// Token: 0x0400021C RID: 540
		private static Texture2D m_WhiteTexture;

		// Token: 0x0400021D RID: 541
		private static Texture3D m_WhiteTexture3D;

		// Token: 0x0400021E RID: 542
		private static Texture2D m_BlackTexture;

		// Token: 0x0400021F RID: 543
		private static Texture3D m_BlackTexture3D;

		// Token: 0x04000220 RID: 544
		private static Texture2D m_TransparentTexture;

		// Token: 0x04000221 RID: 545
		private static Texture3D m_TransparentTexture3D;

		// Token: 0x04000222 RID: 546
		private static Dictionary<int, Texture2D> m_LutStrips = new Dictionary<int, Texture2D>();

		// Token: 0x04000223 RID: 547
		private static Mesh s_FullscreenTriangle;

		// Token: 0x04000224 RID: 548
		private static Material s_CopyStdMaterial;

		// Token: 0x04000225 RID: 549
		private static Material s_CopyMaterial;

		// Token: 0x04000226 RID: 550
		private static PropertySheet s_CopySheet;

		// Token: 0x04000227 RID: 551
		private static IEnumerable<Type> m_AssemblyTypes;
	}
}
