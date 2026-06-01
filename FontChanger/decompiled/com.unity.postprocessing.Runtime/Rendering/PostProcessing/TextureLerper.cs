using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000094 RID: 148
	internal class TextureLerper
	{
		// Token: 0x17000070 RID: 112
		// (get) Token: 0x0600030B RID: 779 RVA: 0x00014C04 File Offset: 0x00012E04
		internal static TextureLerper instance
		{
			get
			{
				if (TextureLerper.m_Instance == null)
				{
					TextureLerper.m_Instance = new TextureLerper();
				}
				return TextureLerper.m_Instance;
			}
		}

		// Token: 0x0600030C RID: 780 RVA: 0x00014C1C File Offset: 0x00012E1C
		private TextureLerper()
		{
			this.m_Recycled = new List<RenderTexture>();
			this.m_Actives = new List<RenderTexture>();
		}

		// Token: 0x0600030D RID: 781 RVA: 0x00014C3A File Offset: 0x00012E3A
		internal void BeginFrame(PostProcessRenderContext context)
		{
			this.m_Command = context.command;
			this.m_PropertySheets = context.propertySheets;
			this.m_Resources = context.resources;
		}

		// Token: 0x0600030E RID: 782 RVA: 0x00014C60 File Offset: 0x00012E60
		internal void EndFrame()
		{
			if (this.m_Recycled.Count > 0)
			{
				foreach (RenderTexture renderTexture in this.m_Recycled)
				{
					RuntimeUtilities.Destroy(renderTexture);
				}
				this.m_Recycled.Clear();
			}
			if (this.m_Actives.Count > 0)
			{
				foreach (RenderTexture renderTexture2 in this.m_Actives)
				{
					this.m_Recycled.Add(renderTexture2);
				}
				this.m_Actives.Clear();
			}
		}

		// Token: 0x0600030F RID: 783 RVA: 0x00014D2C File Offset: 0x00012F2C
		private RenderTexture Get(RenderTextureFormat format, int w, int h, int d = 1, bool enableRandomWrite = false)
		{
			RenderTexture renderTexture = null;
			int count = this.m_Recycled.Count;
			int i;
			for (i = 0; i < count; i++)
			{
				RenderTexture renderTexture2 = this.m_Recycled[i];
				if (renderTexture2.width == w && renderTexture2.height == h && renderTexture2.volumeDepth == d && renderTexture2.format == format && renderTexture2.enableRandomWrite == enableRandomWrite)
				{
					renderTexture = renderTexture2;
					break;
				}
			}
			if (renderTexture == null)
			{
				TextureDimension textureDimension = ((d > 1) ? TextureDimension.Tex3D : TextureDimension.Tex2D);
				renderTexture = new RenderTexture(w, h, 0, format)
				{
					dimension = textureDimension,
					filterMode = FilterMode.Bilinear,
					wrapMode = TextureWrapMode.Clamp,
					anisoLevel = 0,
					volumeDepth = d,
					enableRandomWrite = enableRandomWrite
				};
				renderTexture.Create();
			}
			else
			{
				this.m_Recycled.RemoveAt(i);
			}
			this.m_Actives.Add(renderTexture);
			return renderTexture;
		}

		// Token: 0x06000310 RID: 784 RVA: 0x00014E00 File Offset: 0x00013000
		internal Texture Lerp(Texture from, Texture to, float t)
		{
			if (from == to)
			{
				return from;
			}
			RenderTexture renderTexture;
			if (to is Texture3D || (to is RenderTexture && ((RenderTexture)to).volumeDepth > 1))
			{
				int width = to.width;
				renderTexture = this.Get(RenderTextureFormat.ARGBHalf, width, width, width, true);
				ComputeShader texture3dLerp = this.m_Resources.computeShaders.texture3dLerp;
				int num = texture3dLerp.FindKernel("KTexture3DLerp");
				this.m_Command.SetComputeVectorParam(texture3dLerp, "_Params", new Vector4(t, (float)width, 0f, 0f));
				this.m_Command.SetComputeTextureParam(texture3dLerp, num, "_Output", renderTexture);
				this.m_Command.SetComputeTextureParam(texture3dLerp, num, "_From", from);
				this.m_Command.SetComputeTextureParam(texture3dLerp, num, "_To", to);
				int num2 = Mathf.CeilToInt((float)width / 8f);
				int num3 = Mathf.CeilToInt((float)width / (RuntimeUtilities.isAndroidOpenGL ? 2f : 8f));
				this.m_Command.DispatchCompute(texture3dLerp, num, num2, num2, num3);
				return renderTexture;
			}
			RenderTextureFormat uncompressedRenderTextureFormat = TextureFormatUtilities.GetUncompressedRenderTextureFormat(to);
			renderTexture = this.Get(uncompressedRenderTextureFormat, to.width, to.height, 1, false);
			PropertySheet propertySheet = this.m_PropertySheets.Get(this.m_Resources.shaders.texture2dLerp);
			propertySheet.properties.SetTexture(ShaderIDs.To, to);
			propertySheet.properties.SetFloat(ShaderIDs.Interp, t);
			this.m_Command.BlitFullscreenTriangle(from, renderTexture, propertySheet, 0, false);
			return renderTexture;
		}

		// Token: 0x06000311 RID: 785 RVA: 0x00014FA0 File Offset: 0x000131A0
		internal void Clear()
		{
			foreach (RenderTexture renderTexture in this.m_Actives)
			{
				RuntimeUtilities.Destroy(renderTexture);
			}
			foreach (RenderTexture renderTexture2 in this.m_Recycled)
			{
				RuntimeUtilities.Destroy(renderTexture2);
			}
			this.m_Actives.Clear();
			this.m_Recycled.Clear();
		}

		// Token: 0x040002B3 RID: 691
		private static TextureLerper m_Instance;

		// Token: 0x040002B4 RID: 692
		private CommandBuffer m_Command;

		// Token: 0x040002B5 RID: 693
		private PropertySheetFactory m_PropertySheets;

		// Token: 0x040002B6 RID: 694
		private PostProcessResources m_Resources;

		// Token: 0x040002B7 RID: 695
		private List<RenderTexture> m_Recycled;

		// Token: 0x040002B8 RID: 696
		private List<RenderTexture> m_Actives;
	}
}
