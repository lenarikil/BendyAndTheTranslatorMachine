using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000003 RID: 3
internal class CameraData
{
	// Token: 0x06000042 RID: 66 RVA: 0x00004135 File Offset: 0x00002335
	public CameraData(Camera Camera)
	{
		this.sceneCamera = Camera.name == "SceneCamera";
		this.previewCamera = Camera.name == "Preview Camera";
	}

	// Token: 0x06000043 RID: 67 RVA: 0x0000416C File Offset: 0x0000236C
	public void Initialize(Camera Camera, DynamicDecals System)
	{
		this.maskBuffer = new CommandBuffer();
		this.maskBuffer.name = "Dynamic Decals - Masking";
		this.projectionBuffer = new CommandBuffer();
		this.projectionBuffer.name = "Dynamic Decals - Projection";
		this.maskCulling = new CullingGroup();
		this.projectionCulling = new CullingGroup();
		this.maskCulling.targetCamera = Camera;
		this.projectionCulling.targetCamera = Camera;
		this.enabled = true;
		this.InitializeRenderingMethod(Camera);
	}

	// Token: 0x06000044 RID: 68 RVA: 0x000041EC File Offset: 0x000023EC
	public void Terminate(Camera Camera)
	{
		this.RestoreDepthTextureMode(Camera);
		this.TerminateRenderingMethod(Camera);
		if (this.maskCulling != null)
		{
			this.maskCulling.Dispose();
			this.maskCulling = null;
		}
		if (this.projectionCulling != null)
		{
			this.projectionCulling.Dispose();
			this.maskCulling = null;
		}
		this.enabled = false;
	}

	// Token: 0x06000045 RID: 69 RVA: 0x00004244 File Offset: 0x00002444
	public void InitializeRenderingMethod(Camera Camera)
	{
		if (this.method == RenderingMethod.ForwardLow && (this.sceneCamera || this.previewCamera))
		{
			this.method = RenderingMethod.ForwardHigh;
		}
		switch (this.method)
		{
		case RenderingMethod.ForwardLow:
			Camera.AddCommandBuffer(CameraEvent.AfterDepthNormalsTexture, this.maskBuffer);
			this.customDTM = CustomDepthTextureMode.None;
			this.desiredDTM = new DepthTextureMode?(DepthTextureMode.DepthNormals);
			this.SetDepthTextureMode(Camera);
			return;
		case RenderingMethod.ForwardHigh:
			Camera.AddCommandBuffer(CameraEvent.AfterDepthTexture, this.maskBuffer);
			this.customDTM = CustomDepthTextureMode.Normal;
			this.desiredDTM = new DepthTextureMode?(DepthTextureMode.Depth);
			this.SetDepthTextureMode(Camera);
			return;
		case RenderingMethod.ForwardForced:
			Camera.AddCommandBuffer(CameraEvent.BeforeForwardOpaque, this.maskBuffer);
			this.customDTM = CustomDepthTextureMode.Normal;
			this.desiredDTM = new DepthTextureMode?(DepthTextureMode.Depth);
			this.SetDepthTextureMode(Camera);
			return;
		case RenderingMethod.Deferred:
			Camera.AddCommandBuffer(CameraEvent.BeforeReflections, this.maskBuffer);
			Camera.AddCommandBuffer(CameraEvent.BeforeReflections, this.projectionBuffer);
			this.customDTM = CustomDepthTextureMode.None;
			this.RestoreDepthTextureMode(Camera);
			return;
		default:
			return;
		}
	}

	// Token: 0x06000046 RID: 70 RVA: 0x00004334 File Offset: 0x00002534
	public void TerminateRenderingMethod(Camera Camera)
	{
		if (Camera != null)
		{
			switch (this.method)
			{
			case RenderingMethod.ForwardLow:
				if (this.maskBuffer != null)
				{
					Camera.RemoveCommandBuffer(CameraEvent.AfterDepthNormalsTexture, this.maskBuffer);
					return;
				}
				break;
			case RenderingMethod.ForwardHigh:
				if (this.maskBuffer != null)
				{
					Camera.RemoveCommandBuffer(CameraEvent.AfterDepthTexture, this.maskBuffer);
					return;
				}
				break;
			case RenderingMethod.ForwardForced:
				if (this.maskBuffer != null)
				{
					Camera.RemoveCommandBuffer(CameraEvent.BeforeForwardOpaque, this.maskBuffer);
					return;
				}
				break;
			case RenderingMethod.Deferred:
				if (this.maskBuffer != null)
				{
					Camera.RemoveCommandBuffer(CameraEvent.BeforeReflections, this.maskBuffer);
				}
				if (this.projectionBuffer != null)
				{
					Camera.RemoveCommandBuffer(CameraEvent.BeforeReflections, this.projectionBuffer);
				}
				break;
			default:
				return;
			}
		}
	}

	// Token: 0x06000047 RID: 71 RVA: 0x000043DC File Offset: 0x000025DC
	public void UpdateRenderingMethod(Camera Camera, DynamicDecals System)
	{
		RenderingMethod renderingMethod;
		if (System.renderingPath == SystemPath.Deferred)
		{
			if (System.Settings.forceForward)
			{
				renderingMethod = RenderingMethod.ForwardForced;
			}
			else
			{
				renderingMethod = RenderingMethod.Deferred;
			}
		}
		else if (System.Settings.highPrecision)
		{
			renderingMethod = RenderingMethod.ForwardHigh;
		}
		else
		{
			renderingMethod = RenderingMethod.ForwardLow;
		}
		if (this.method != renderingMethod)
		{
			this.TerminateRenderingMethod(Camera);
			this.method = renderingMethod;
			this.InitializeRenderingMethod(Camera);
		}
	}

	// Token: 0x06000048 RID: 72 RVA: 0x00004438 File Offset: 0x00002638
	public void SetDepthTextureMode(Camera Camera)
	{
		if (this.desiredDTM != null)
		{
			DepthTextureMode depthTextureMode = Camera.depthTextureMode;
			DepthTextureMode? depthTextureMode2 = this.desiredDTM;
			if (!((depthTextureMode == depthTextureMode2.GetValueOrDefault()) & (depthTextureMode2 != null)))
			{
				if (this.originalDTM == null)
				{
					this.originalDTM = new DepthTextureMode?(Camera.depthTextureMode);
				}
				else
				{
					Camera.depthTextureMode = this.originalDTM.Value;
				}
				Camera.depthTextureMode |= this.desiredDTM.Value;
				return;
			}
		}
		else
		{
			this.RestoreDepthTextureMode(Camera);
		}
	}

	// Token: 0x06000049 RID: 73 RVA: 0x000044C3 File Offset: 0x000026C3
	public void RestoreDepthTextureMode(Camera Camera)
	{
		if (this.originalDTM != null && Camera != null)
		{
			Camera.depthTextureMode = this.originalDTM.Value;
		}
	}

	// Token: 0x0400002D RID: 45
	public RenderingMethod method;

	// Token: 0x0400002E RID: 46
	public CommandBuffer maskBuffer;

	// Token: 0x0400002F RID: 47
	public CommandBuffer projectionBuffer;

	// Token: 0x04000030 RID: 48
	public CullingGroup maskCulling;

	// Token: 0x04000031 RID: 49
	public CullingGroup projectionCulling;

	// Token: 0x04000032 RID: 50
	public bool enabled;

	// Token: 0x04000033 RID: 51
	public bool sceneCamera;

	// Token: 0x04000034 RID: 52
	public bool previewCamera;

	// Token: 0x04000035 RID: 53
	public CustomDepthTextureMode customDTM;

	// Token: 0x04000036 RID: 54
	public DepthTextureMode? originalDTM;

	// Token: 0x04000037 RID: 55
	public DepthTextureMode? desiredDTM;
}
