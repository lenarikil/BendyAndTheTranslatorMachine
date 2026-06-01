using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x0200002E RID: 46
public class SimpleCull : MonoBehaviour
{
	// Token: 0x17000066 RID: 102
	// (get) Token: 0x06000166 RID: 358 RVA: 0x00007DF8 File Offset: 0x00005FF8
	public Transform cullTransform
	{
		get
		{
			return this._cullTransform;
		}
	}

	// Token: 0x17000067 RID: 103
	// (get) Token: 0x06000167 RID: 359 RVA: 0x00007E00 File Offset: 0x00006000
	// (set) Token: 0x06000168 RID: 360 RVA: 0x00007E08 File Offset: 0x00006008
	public int totalAudioSources { get; protected set; }

	// Token: 0x17000068 RID: 104
	// (get) Token: 0x06000169 RID: 361 RVA: 0x00007E11 File Offset: 0x00006011
	// (set) Token: 0x0600016A RID: 362 RVA: 0x00007E19 File Offset: 0x00006019
	public int activeAudioSources { get; protected set; }

	// Token: 0x0600016B RID: 363 RVA: 0x00007E22 File Offset: 0x00006022
	private void Awake()
	{
		this.SetupLights();
		this.SetupParticleSystems();
		this.SetupDynamicDecals();
		this.SetupProjectionMasks();
	}

	// Token: 0x0600016C RID: 364 RVA: 0x00007E3C File Offset: 0x0000603C
	private IEnumerator Start()
	{
		int counter = 100;
		this.playerCamera = null;
		int num;
		do
		{
			this.playerCamera = GameManager.Instance.GameCamera.Camera;
			yield return null;
			if (!(this.playerCamera == null))
			{
				break;
			}
			num = counter;
			counter = num - 1;
		}
		while (num > 0);
		if (counter <= 0)
		{
			Debug.LogError(this.Log("Could not find GameManager.Instance.GameCamera...."), this);
			yield break;
		}
		this._cullTransform = this.playerCamera.transform;
		float farClipPlane = this.playerCamera.farClipPlane;
		if (!this.overrideCullingDistance)
		{
			this.cullingDistance = farClipPlane;
		}
		yield break;
	}

	// Token: 0x0600016D RID: 365 RVA: 0x00007E4B File Offset: 0x0000604B
	private void Update()
	{
		if (!this._cullTransform)
		{
			return;
		}
		this.CullLights();
		this.CullParticleSystems();
		this.CullDecals();
		this.CullProjectionMasks();
	}

	// Token: 0x0600016E RID: 366 RVA: 0x00007E74 File Offset: 0x00006074
	private void OnDrawGizmosSelected()
	{
		foreach (Light light in this._lightSet)
		{
			if (light)
			{
				Gizmos.color = (light.enabled ? Color.green : Color.red);
				Gizmos.DrawWireSphere(light.transform.position, 3f);
			}
		}
		foreach (ParticleSystem particleSystem in this.particleSystems)
		{
			if (particleSystem)
			{
				Gizmos.color = (particleSystem.isPaused ? Color.red : Color.green);
				Gizmos.DrawWireCube(particleSystem.transform.position, Vector3.one * 3f);
			}
		}
	}

	// Token: 0x0600016F RID: 367 RVA: 0x00007F74 File Offset: 0x00006174
	public IEnumerable<Light> GetLightList()
	{
		return this._lightSet.ToList<Light>();
	}

	// Token: 0x06000170 RID: 368 RVA: 0x00007F81 File Offset: 0x00006181
	public void AddLights(IEnumerable<Light> list)
	{
		this._lightSet.AddRange<Light>(list);
	}

	// Token: 0x06000171 RID: 369 RVA: 0x00007F8F File Offset: 0x0000618F
	public void RemoveLights(IEnumerable<Light> list)
	{
		this._lightSet.RemoveRange<Light>(list);
	}

	// Token: 0x06000172 RID: 370 RVA: 0x00007FA0 File Offset: 0x000061A0
	private void CullLights()
	{
		Vector3 forward = this._cullTransform.forward;
		foreach (Light light in this._lightSet)
		{
			if (light)
			{
				this.itemPosition = light.transform.position;
				this.lightVector = this.itemPosition - this._cullTransform.position;
				float num = this.cullingDistance + light.range;
				if (this.lightVector.sqrMagnitude > num * num)
				{
					if (light.enabled)
					{
						light.enabled = false;
					}
				}
				else if (Vector3.Dot(this.lightVector, forward) < 0f && Vector3.Project(this.lightVector, forward).sqrMagnitude > light.range * light.range)
				{
					if (light.enabled)
					{
						light.enabled = false;
					}
				}
				else if (!light.enabled)
				{
					light.enabled = true;
				}
			}
		}
	}

	// Token: 0x06000173 RID: 371 RVA: 0x000080BC File Offset: 0x000062BC
	private void SetupLights()
	{
		this._lightSet.Clear();
		this._lightSet.AddRange<Light>(Object.FindObjectsOfType<Light>());
		List<Light> list = new List<Light>();
		foreach (Light light in this._lightSet)
		{
			if (!light.isActiveAndEnabled || !light.gameObject.activeInHierarchy)
			{
				list.Add(light);
			}
			else if (light.gameObject.GetComponentInParent<NoLightCullingMarker>())
			{
				list.Add(light);
			}
		}
		this._lightSet.RemoveRange<Light>(list);
	}

	// Token: 0x06000174 RID: 372 RVA: 0x0000816C File Offset: 0x0000636C
	private void CullParticleSystems()
	{
		float num = this.cullingDistance * this.cullingDistance;
		foreach (ParticleSystem particleSystem in this.particleSystems)
		{
			if (particleSystem)
			{
				if ((this._cullTransform.position - particleSystem.transform.position).sqrMagnitude > num)
				{
					if (!particleSystem.isPaused)
					{
						particleSystem.Pause();
					}
				}
				else if (!particleSystem.isPlaying)
				{
					particleSystem.Play();
				}
			}
		}
	}

	// Token: 0x06000175 RID: 373 RVA: 0x00008214 File Offset: 0x00006414
	private void SetupParticleSystems()
	{
		this.particleSystems.Clear();
		foreach (ParticleSystem particleSystem in Object.FindObjectsOfType<ParticleSystem>())
		{
			if (particleSystem.main.loop && particleSystem.gameObject.activeInHierarchy && particleSystem.isPlaying && !particleSystem.GetComponent<ParticleSystemPause>())
			{
				this.particleSystems.Add(particleSystem);
			}
		}
	}

	// Token: 0x06000176 RID: 374 RVA: 0x00008284 File Offset: 0x00006484
	private void CullDecals()
	{
		float num = this.cullingDistance * this.cullingDistance;
		foreach (Projection projection in this.decalList)
		{
			if (projection)
			{
				if ((this._cullTransform.position - projection.transform.position).sqrMagnitude > num)
				{
					if (projection.enabled)
					{
						projection.enabled = false;
					}
				}
				else if (!projection.enabled)
				{
					projection.enabled = true;
				}
			}
		}
	}

	// Token: 0x06000177 RID: 375 RVA: 0x0000832C File Offset: 0x0000652C
	private void SetupDynamicDecals()
	{
		this.decalList.Clear();
		foreach (Projection projection in Object.FindObjectsOfType<Projection>())
		{
			if (projection.gameObject.activeSelf)
			{
				this.decalList.Add(projection);
			}
		}
	}

	// Token: 0x06000178 RID: 376 RVA: 0x00008378 File Offset: 0x00006578
	private void CullAudioSources()
	{
		float num = this.cullingDistance * this.cullingDistance;
		foreach (AudioSource audioSource in this.audioSourceList)
		{
			if (audioSource)
			{
				if ((this._cullTransform.position - audioSource.transform.position).sqrMagnitude > num)
				{
					if (audioSource.gameObject.activeSelf)
					{
						audioSource.gameObject.SetActive(false);
					}
				}
				else if (!audioSource.gameObject.activeSelf)
				{
					audioSource.gameObject.SetActive(true);
				}
			}
		}
	}

	// Token: 0x06000179 RID: 377 RVA: 0x00008434 File Offset: 0x00006634
	private void SetupAudioSources()
	{
		this.audioSourceList.Clear();
		foreach (AudioSource audioSource in Object.FindObjectsOfType<AudioSource>())
		{
			if (audioSource.gameObject.activeInHierarchy && !audioSource.GetComponent<NoAudioSourceCullingMarker>())
			{
				this.audioSourceList.Add(audioSource);
			}
		}
	}

	// Token: 0x0600017A RID: 378 RVA: 0x0000848C File Offset: 0x0000668C
	private void CullProjectionMasks()
	{
		float num = this.cullingDistance * this.cullingDistance;
		foreach (ProjectionMask projectionMask in this.maskList)
		{
			if (projectionMask)
			{
				if ((this._cullTransform.position - projectionMask.transform.position).sqrMagnitude > num)
				{
					if (projectionMask.enabled)
					{
						projectionMask.enabled = false;
					}
				}
				else if (!projectionMask.enabled)
				{
					projectionMask.enabled = true;
				}
			}
		}
	}

	// Token: 0x0600017B RID: 379 RVA: 0x00008534 File Offset: 0x00006734
	private void SetupProjectionMasks()
	{
		this.maskList.Clear();
		foreach (ProjectionMask projectionMask in Object.FindObjectsOfType<ProjectionMask>())
		{
			if (projectionMask.gameObject.activeInHierarchy)
			{
				this.maskList.Add(projectionMask);
			}
		}
	}

	// Token: 0x0600017C RID: 380 RVA: 0x0000857E File Offset: 0x0000677E
	private string Log(string msg)
	{
		return "[SIMPLE CULL] " + msg;
	}

	// Token: 0x04000102 RID: 258
	[FormerlySerializedAs("overrideMaxDist")]
	public bool overrideCullingDistance;

	// Token: 0x04000103 RID: 259
	[FormerlySerializedAs("lightCullingDistance")]
	[Tooltip("When 'override culling distance' is false, this is set to the far clipping plane of the player camera.")]
	public float cullingDistance = 100f;

	// Token: 0x04000104 RID: 260
	[Header("Debugging")]
	[SerializeField]
	private Transform _cullTransform;

	// Token: 0x04000105 RID: 261
	[SerializeField]
	private Camera playerCamera;

	// Token: 0x04000106 RID: 262
	private HashSet<ParticleSystem> particleSystems = new HashSet<ParticleSystem>();

	// Token: 0x04000107 RID: 263
	private HashSet<Light> _lightSet = new HashSet<Light>();

	// Token: 0x04000108 RID: 264
	private HashSet<Projection> decalList = new HashSet<Projection>();

	// Token: 0x04000109 RID: 265
	private HashSet<ProjectionMask> maskList = new HashSet<ProjectionMask>();

	// Token: 0x0400010A RID: 266
	private HashSet<AudioSource> audioSourceList = new HashSet<AudioSource>();

	// Token: 0x0400010D RID: 269
	private Vector3 lightVector;

	// Token: 0x0400010E RID: 270
	private Vector3 itemPosition;
}
