using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000040 RID: 64
[RequireComponent(typeof(Light))]
public class VolumetricLight : MonoBehaviour
{
	// Token: 0x14000003 RID: 3
	// (add) Token: 0x06000269 RID: 617 RVA: 0x0000C684 File Offset: 0x0000A884
	// (remove) Token: 0x0600026A RID: 618 RVA: 0x0000C6BC File Offset: 0x0000A8BC
	public event Action<VolumetricLightRenderer, VolumetricLight, CommandBuffer, Matrix4x4> CustomRenderEvent;

	// Token: 0x170000A1 RID: 161
	// (get) Token: 0x0600026B RID: 619 RVA: 0x0000C6F1 File Offset: 0x0000A8F1
	public Light Light
	{
		get
		{
			return this._light;
		}
	}

	// Token: 0x170000A2 RID: 162
	// (get) Token: 0x0600026C RID: 620 RVA: 0x0000C6F9 File Offset: 0x0000A8F9
	public Material VolumetricMaterial
	{
		get
		{
			return this._material;
		}
	}

	// Token: 0x0600026D RID: 621 RVA: 0x0000C704 File Offset: 0x0000A904
	private void Start()
	{
		if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Direct3D11 || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Direct3D12 || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Metal || SystemInfo.graphicsDeviceType == GraphicsDeviceType.PlayStation4 || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Vulkan || SystemInfo.graphicsDeviceType == GraphicsDeviceType.XboxOne)
		{
			this._reversedZ = true;
		}
		this._commandBuffer = new CommandBuffer();
		this._commandBuffer.name = "Light Command Buffer";
		this._cascadeShadowCommandBuffer = new CommandBuffer();
		this._cascadeShadowCommandBuffer.name = "Dir Light Command Buffer";
		this._cascadeShadowCommandBuffer.SetGlobalTexture("_CascadeShadowMapTexture", new RenderTargetIdentifier(BuiltinRenderTextureType.CurrentActive));
		this._light = base.GetComponent<Light>();
		if (this._light.type == LightType.Directional)
		{
			this._light.AddCommandBuffer(LightEvent.BeforeScreenspaceMask, this._commandBuffer);
			this._light.AddCommandBuffer(LightEvent.AfterShadowMap, this._cascadeShadowCommandBuffer);
		}
		else
		{
			this._light.AddCommandBuffer(LightEvent.AfterShadowMap, this._commandBuffer);
		}
		Shader shader = Shader.Find("Sandbox/VolumetricLight");
		if (shader == null)
		{
			throw new Exception("Critical Error: \"Sandbox/VolumetricLight\" shader is missing. Make sure it is included in \"Always Included Shaders\" in ProjectSettings/Graphics.");
		}
		this._material = new Material(shader);
	}

	// Token: 0x0600026E RID: 622 RVA: 0x0000C816 File Offset: 0x0000AA16
	private void OnEnable()
	{
		VolumetricLightRenderer.PreRenderEvent += this.VolumetricLightRenderer_PreRenderEvent;
	}

	// Token: 0x0600026F RID: 623 RVA: 0x0000C829 File Offset: 0x0000AA29
	private void OnDisable()
	{
		VolumetricLightRenderer.PreRenderEvent -= this.VolumetricLightRenderer_PreRenderEvent;
	}

	// Token: 0x06000270 RID: 624 RVA: 0x0000C83C File Offset: 0x0000AA3C
	public void OnDestroy()
	{
		Object.Destroy(this._material);
	}

	// Token: 0x06000271 RID: 625 RVA: 0x0000C84C File Offset: 0x0000AA4C
	private void VolumetricLightRenderer_PreRenderEvent(VolumetricLightRenderer renderer, Matrix4x4 viewProj)
	{
		if (this._light == null || this._light.gameObject == null)
		{
			VolumetricLightRenderer.PreRenderEvent -= this.VolumetricLightRenderer_PreRenderEvent;
		}
		if (!this._light.gameObject.activeInHierarchy || !this._light.enabled)
		{
			return;
		}
		this._material.SetVector("_CameraForward", Camera.current.transform.forward);
		this._material.SetInt("_SampleCount", this.SampleCount);
		this._material.SetVector("_NoiseVelocity", new Vector4(this.NoiseVelocity.x, this.NoiseVelocity.y) * this.NoiseScale);
		this._material.SetVector("_NoiseData", new Vector4(this.NoiseScale, this.NoiseIntensity, this.NoiseIntensityOffset));
		this._material.SetVector("_MieG", new Vector4(1f - this.MieG * this.MieG, 1f + this.MieG * this.MieG, 2f * this.MieG, 0.07957747f));
		this._material.SetVector("_VolumetricLight", new Vector4(this.ScatteringCoef, this.ExtinctionCoef, this._light.range, 1f - this.SkyboxExtinctionCoef));
		this._material.SetTexture("_CameraDepthTexture", renderer.GetVolumeLightDepthBuffer());
		this._material.SetFloat("_ZTest", 8f);
		if (this.HeightFog)
		{
			this._material.EnableKeyword("HEIGHT_FOG");
			this._material.SetVector("_HeightFog", new Vector4(this.GroundLevel, this.HeightScale));
		}
		else
		{
			this._material.DisableKeyword("HEIGHT_FOG");
		}
		if (this._light.type == LightType.Point)
		{
			this.SetupPointLight(renderer, viewProj);
			return;
		}
		if (this._light.type == LightType.Spot)
		{
			this.SetupSpotLight(renderer, viewProj);
			return;
		}
		if (this._light.type == LightType.Directional)
		{
			this.SetupDirectionalLight(renderer, viewProj);
		}
	}

	// Token: 0x06000272 RID: 626 RVA: 0x0000CA7F File Offset: 0x0000AC7F
	private void Update()
	{
		this._commandBuffer.Clear();
	}

	// Token: 0x06000273 RID: 627 RVA: 0x0000CA8C File Offset: 0x0000AC8C
	private void SetupPointLight(VolumetricLightRenderer renderer, Matrix4x4 viewProj)
	{
		int num = 0;
		if (!this.IsCameraInPointLightBounds())
		{
			num = 2;
		}
		this._material.SetPass(num);
		Mesh pointLightMesh = VolumetricLightRenderer.GetPointLightMesh();
		float num2 = this._light.range * 2f;
		Matrix4x4 matrix4x = Matrix4x4.TRS(base.transform.position, this._light.transform.rotation, new Vector3(num2, num2, num2));
		this._material.SetMatrix("_WorldViewProj", viewProj * matrix4x);
		this._material.SetMatrix("_WorldView", Camera.current.worldToCameraMatrix * matrix4x);
		if (this.Noise)
		{
			this._material.EnableKeyword("NOISE");
		}
		else
		{
			this._material.DisableKeyword("NOISE");
		}
		this._material.SetVector("_LightPos", new Vector4(this._light.transform.position.x, this._light.transform.position.y, this._light.transform.position.z, 1f / (this._light.range * this._light.range)));
		this._material.SetColor("_LightColor", this._light.color * this._light.intensity);
		if (this._light.cookie == null)
		{
			this._material.EnableKeyword("POINT");
			this._material.DisableKeyword("POINT_COOKIE");
		}
		else
		{
			Matrix4x4 inverse = Matrix4x4.TRS(this._light.transform.position, this._light.transform.rotation, Vector3.one).inverse;
			this._material.SetMatrix("_MyLightMatrix0", inverse);
			this._material.EnableKeyword("POINT_COOKIE");
			this._material.DisableKeyword("POINT");
			this._material.SetTexture("_LightTexture0", this._light.cookie);
		}
		bool flag = false;
		if ((this._light.transform.position - Camera.current.transform.position).magnitude >= QualitySettings.shadowDistance)
		{
			flag = true;
		}
		if (this._light.shadows != LightShadows.None && !flag)
		{
			this._material.EnableKeyword("SHADOWS_CUBE");
			this._commandBuffer.SetGlobalTexture("_ShadowMapTexture", BuiltinRenderTextureType.CurrentActive);
			this._commandBuffer.SetRenderTarget(renderer.GetVolumeLightBuffer());
			this._commandBuffer.DrawMesh(pointLightMesh, matrix4x, this._material, 0, num);
			if (this.CustomRenderEvent != null)
			{
				this.CustomRenderEvent(renderer, this, this._commandBuffer, viewProj);
				return;
			}
		}
		else
		{
			this._material.DisableKeyword("SHADOWS_CUBE");
			renderer.GlobalCommandBuffer.DrawMesh(pointLightMesh, matrix4x, this._material, 0, num);
			if (this.CustomRenderEvent != null)
			{
				this.CustomRenderEvent(renderer, this, renderer.GlobalCommandBuffer, viewProj);
			}
		}
	}

	// Token: 0x06000274 RID: 628 RVA: 0x0000CDA4 File Offset: 0x0000AFA4
	private void SetupSpotLight(VolumetricLightRenderer renderer, Matrix4x4 viewProj)
	{
		int num = 1;
		if (!this.IsCameraInSpotLightBounds())
		{
			num = 3;
		}
		Mesh spotLightMesh = VolumetricLightRenderer.GetSpotLightMesh();
		float range = this._light.range;
		float num2 = Mathf.Tan((this._light.spotAngle + 1f) * 0.5f * 0.017453292f) * this._light.range;
		Matrix4x4 matrix4x = Matrix4x4.TRS(base.transform.position, base.transform.rotation, new Vector3(num2, num2, range));
		Matrix4x4 inverse = Matrix4x4.TRS(this._light.transform.position, this._light.transform.rotation, Vector3.one).inverse;
		Matrix4x4 matrix4x2 = Matrix4x4.TRS(new Vector3(0.5f, 0.5f, 0f), Quaternion.identity, new Vector3(-0.5f, -0.5f, 1f));
		Matrix4x4 matrix4x3 = Matrix4x4.Perspective(this._light.spotAngle, 1f, 0f, 1f);
		this._material.SetMatrix("_MyLightMatrix0", matrix4x2 * matrix4x3 * inverse);
		this._material.SetMatrix("_WorldViewProj", viewProj * matrix4x);
		this._material.SetVector("_LightPos", new Vector4(this._light.transform.position.x, this._light.transform.position.y, this._light.transform.position.z, 1f / (this._light.range * this._light.range)));
		this._material.SetVector("_LightColor", this._light.color * this._light.intensity);
		Vector3 position = base.transform.position;
		Vector3 forward = base.transform.forward;
		float num3 = -Vector3.Dot(position + forward * this._light.range, forward);
		this._material.SetFloat("_PlaneD", num3);
		this._material.SetFloat("_CosAngle", Mathf.Cos((this._light.spotAngle + 1f) * 0.5f * 0.017453292f));
		this._material.SetVector("_ConeApex", new Vector4(position.x, position.y, position.z));
		this._material.SetVector("_ConeAxis", new Vector4(forward.x, forward.y, forward.z));
		this._material.EnableKeyword("SPOT");
		if (this.Noise)
		{
			this._material.EnableKeyword("NOISE");
		}
		else
		{
			this._material.DisableKeyword("NOISE");
		}
		if (this._light.cookie == null)
		{
			this._material.SetTexture("_LightTexture0", VolumetricLightRenderer.GetDefaultSpotCookie());
		}
		else
		{
			this._material.SetTexture("_LightTexture0", this._light.cookie);
		}
		bool flag = false;
		if ((this._light.transform.position - Camera.current.transform.position).magnitude >= QualitySettings.shadowDistance)
		{
			flag = true;
		}
		if (this._light.shadows != LightShadows.None && !flag)
		{
			matrix4x2 = Matrix4x4.TRS(new Vector3(0.5f, 0.5f, 0.5f), Quaternion.identity, new Vector3(0.5f, 0.5f, 0.5f));
			if (this._reversedZ)
			{
				matrix4x3 = Matrix4x4.Perspective(this._light.spotAngle, 1f, this._light.range, this._light.shadowNearPlane);
			}
			else
			{
				matrix4x3 = Matrix4x4.Perspective(this._light.spotAngle, 1f, this._light.shadowNearPlane, this._light.range);
			}
			Matrix4x4 matrix4x4 = matrix4x2 * matrix4x3;
			ref Matrix4x4 ptr = ref matrix4x4;
			ptr[0, 2] = ptr[0, 2] * -1f;
			ptr = ref matrix4x4;
			ptr[1, 2] = ptr[1, 2] * -1f;
			ptr = ref matrix4x4;
			ptr[2, 2] = ptr[2, 2] * -1f;
			ptr = ref matrix4x4;
			ptr[3, 2] = ptr[3, 2] * -1f;
			this._material.SetMatrix("_MyWorld2Shadow", matrix4x4 * inverse);
			this._material.SetMatrix("_WorldView", matrix4x4 * inverse);
			this._material.EnableKeyword("SHADOWS_DEPTH");
			this._commandBuffer.SetGlobalTexture("_ShadowMapTexture", BuiltinRenderTextureType.CurrentActive);
			this._commandBuffer.SetRenderTarget(renderer.GetVolumeLightBuffer());
			this._commandBuffer.DrawMesh(spotLightMesh, matrix4x, this._material, 0, num);
			if (this.CustomRenderEvent != null)
			{
				this.CustomRenderEvent(renderer, this, this._commandBuffer, viewProj);
				return;
			}
		}
		else
		{
			this._material.DisableKeyword("SHADOWS_DEPTH");
			renderer.GlobalCommandBuffer.DrawMesh(spotLightMesh, matrix4x, this._material, 0, num);
			if (this.CustomRenderEvent != null)
			{
				this.CustomRenderEvent(renderer, this, renderer.GlobalCommandBuffer, viewProj);
			}
		}
	}

	// Token: 0x06000275 RID: 629 RVA: 0x0000D324 File Offset: 0x0000B524
	private void SetupDirectionalLight(VolumetricLightRenderer renderer, Matrix4x4 viewProj)
	{
		int num = 4;
		this._material.SetPass(num);
		if (this.Noise)
		{
			this._material.EnableKeyword("NOISE");
		}
		else
		{
			this._material.DisableKeyword("NOISE");
		}
		this._material.SetVector("_LightDir", new Vector4(this._light.transform.forward.x, this._light.transform.forward.y, this._light.transform.forward.z, 1f / (this._light.range * this._light.range)));
		this._material.SetVector("_LightColor", this._light.color * this._light.intensity);
		this._material.SetFloat("_MaxRayLength", this.MaxRayLength);
		if (this._light.cookie == null)
		{
			this._material.EnableKeyword("DIRECTIONAL");
			this._material.DisableKeyword("DIRECTIONAL_COOKIE");
		}
		else
		{
			this._material.EnableKeyword("DIRECTIONAL_COOKIE");
			this._material.DisableKeyword("DIRECTIONAL");
			this._material.SetTexture("_LightTexture0", this._light.cookie);
		}
		this._frustumCorners[0] = Camera.current.ViewportToWorldPoint(new Vector3(0f, 0f, Camera.current.farClipPlane));
		this._frustumCorners[2] = Camera.current.ViewportToWorldPoint(new Vector3(0f, 1f, Camera.current.farClipPlane));
		this._frustumCorners[3] = Camera.current.ViewportToWorldPoint(new Vector3(1f, 1f, Camera.current.farClipPlane));
		this._frustumCorners[1] = Camera.current.ViewportToWorldPoint(new Vector3(1f, 0f, Camera.current.farClipPlane));
		this._material.SetVectorArray("_FrustumCorners", this._frustumCorners);
		Texture texture = null;
		if (this._light.shadows != LightShadows.None)
		{
			this._material.EnableKeyword("SHADOWS_DEPTH");
			this._commandBuffer.Blit(texture, renderer.GetVolumeLightBuffer(), this._material, num);
			if (this.CustomRenderEvent != null)
			{
				this.CustomRenderEvent(renderer, this, this._commandBuffer, viewProj);
				return;
			}
		}
		else
		{
			this._material.DisableKeyword("SHADOWS_DEPTH");
			renderer.GlobalCommandBuffer.Blit(texture, renderer.GetVolumeLightBuffer(), this._material, num);
			if (this.CustomRenderEvent != null)
			{
				this.CustomRenderEvent(renderer, this, renderer.GlobalCommandBuffer, viewProj);
			}
		}
	}

	// Token: 0x06000276 RID: 630 RVA: 0x0000D61C File Offset: 0x0000B81C
	private bool IsCameraInPointLightBounds()
	{
		float sqrMagnitude = (this._light.transform.position - Camera.current.transform.position).sqrMagnitude;
		float num = this._light.range + 1f;
		return sqrMagnitude < num * num;
	}

	// Token: 0x06000277 RID: 631 RVA: 0x0000D670 File Offset: 0x0000B870
	private bool IsCameraInSpotLightBounds()
	{
		float num = Vector3.Dot(this._light.transform.forward, Camera.current.transform.position - this._light.transform.position);
		float num2 = this._light.range + 1f;
		return num <= num2 && Mathf.Acos(Vector3.Dot(base.transform.forward, (Camera.current.transform.position - this._light.transform.position).normalized)) * 57.29578f <= (this._light.spotAngle + 3f) * 0.5f;
	}

	// Token: 0x040001B3 RID: 435
	private Light _light;

	// Token: 0x040001B4 RID: 436
	private Material _material;

	// Token: 0x040001B5 RID: 437
	private CommandBuffer _commandBuffer;

	// Token: 0x040001B6 RID: 438
	private CommandBuffer _cascadeShadowCommandBuffer;

	// Token: 0x040001B7 RID: 439
	[Range(1f, 64f)]
	public int SampleCount = 8;

	// Token: 0x040001B8 RID: 440
	[Range(0f, 1f)]
	public float ScatteringCoef = 0.5f;

	// Token: 0x040001B9 RID: 441
	[Range(0f, 0.1f)]
	public float ExtinctionCoef = 0.01f;

	// Token: 0x040001BA RID: 442
	[Range(0f, 1f)]
	public float SkyboxExtinctionCoef = 0.9f;

	// Token: 0x040001BB RID: 443
	[Range(0f, 0.999f)]
	public float MieG = 0.1f;

	// Token: 0x040001BC RID: 444
	public bool HeightFog;

	// Token: 0x040001BD RID: 445
	[Range(0f, 0.5f)]
	public float HeightScale = 0.1f;

	// Token: 0x040001BE RID: 446
	public float GroundLevel;

	// Token: 0x040001BF RID: 447
	public bool Noise;

	// Token: 0x040001C0 RID: 448
	public float NoiseScale = 0.015f;

	// Token: 0x040001C1 RID: 449
	public float NoiseIntensity = 1f;

	// Token: 0x040001C2 RID: 450
	public float NoiseIntensityOffset = 0.3f;

	// Token: 0x040001C3 RID: 451
	public Vector2 NoiseVelocity = new Vector2(3f, 3f);

	// Token: 0x040001C4 RID: 452
	[Tooltip("")]
	public float MaxRayLength = 400f;

	// Token: 0x040001C5 RID: 453
	private Vector4[] _frustumCorners = new Vector4[4];

	// Token: 0x040001C6 RID: 454
	private bool _reversedZ;
}
