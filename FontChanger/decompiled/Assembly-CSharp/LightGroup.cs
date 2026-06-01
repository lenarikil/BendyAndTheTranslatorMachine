using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

// Token: 0x02000022 RID: 34
public class LightGroup : MonoBehaviour
{
	// Token: 0x06000132 RID: 306 RVA: 0x00007060 File Offset: 0x00005260
	private void Awake()
	{
		this.boundsList.Clear();
		this.boundsList.AddRange<BoundObject>(base.GetComponentsInChildren<BoundObject>());
		this.isOn = true;
	}

	// Token: 0x06000133 RID: 307 RVA: 0x00007085 File Offset: 0x00005285
	private IEnumerator Start()
	{
		int counter = 100;
		int num;
		do
		{
			yield return null;
			this.sc = Object.FindObjectOfType<SimpleCull>();
			if (this.sc)
			{
				break;
			}
			num = counter;
			counter = num - 1;
		}
		while (num > 0);
		if (counter <= 0)
		{
			Debug.LogError(this.Log("Unable to find instance of SimpleCull..."), this);
			yield break;
		}
		counter = 100;
		do
		{
			yield return null;
			if (this.sc.cullTransform)
			{
				break;
			}
			num = counter;
			counter = num - 1;
		}
		while (num > 0);
		if (counter <= 0)
		{
			Debug.LogError(this.Log("Unable to find sc.cullTransform"), this);
			yield break;
		}
		this.SetupLights(this.sc.GetLightList());
		this.SetupVideoPlayers();
		if (this.startOff)
		{
			this.ToggleLightGroup(false);
		}
		this._started = true;
		yield break;
	}

	// Token: 0x06000134 RID: 308 RVA: 0x00007094 File Offset: 0x00005294
	private void Update()
	{
		if (!this._started || !this.useBounds)
		{
			return;
		}
		this.ToggleLightGroup(this.Contains(this.sc.cullTransform.position));
	}

	// Token: 0x06000135 RID: 309 RVA: 0x000070C4 File Offset: 0x000052C4
	public void OnDrawGizmosSelected()
	{
		foreach (Light light in this.lights)
		{
			if (light && light.enabled)
			{
				Gizmos.color = (light.enabled ? Color.green : Color.red);
				Gizmos.DrawWireSphere(light.transform.position, 3f);
			}
		}
		if (!Application.isPlaying)
		{
			return;
		}
		if (this.useBounds)
		{
			Gizmos.color = (this.isOn ? Color.green : Color.red);
			foreach (BoundObject boundObject in this.boundsList)
			{
				if (boundObject)
				{
					Gizmos.DrawWireCube(boundObject.bounds.center, boundObject.bounds.size);
				}
			}
		}
	}

	// Token: 0x06000136 RID: 310 RVA: 0x000071D8 File Offset: 0x000053D8
	public bool Contains(Vector3 point)
	{
		using (HashSet<BoundObject>.Enumerator enumerator = this.boundsList.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.bounds.Contains(point))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06000137 RID: 311 RVA: 0x00007238 File Offset: 0x00005438
	public void ToggleLightGroup(bool turnOn)
	{
		if (turnOn && !this.isOn)
		{
			if (this.sc)
			{
				this.sc.AddLights(this.lights);
			}
			this.videoPlayerList.ForEach<VideoPlayer>(delegate(VideoPlayer x)
			{
				if (x && x.gameObject && !x.gameObject.activeSelf)
				{
					x.gameObject.SetActive(true);
				}
			});
		}
		else if (!turnOn && this.isOn)
		{
			if (this.sc)
			{
				this.sc.RemoveLights(this.lights);
			}
			this.lights.ForEach<Light>(delegate(Light x)
			{
				if (x && x.enabled)
				{
					x.enabled = false;
				}
			});
			this.videoPlayerList.ForEach<VideoPlayer>(delegate(VideoPlayer x)
			{
				if (x && x.gameObject && x.gameObject.activeSelf)
				{
					x.gameObject.SetActive(false);
				}
			});
		}
		this.isOn = turnOn;
	}

	// Token: 0x06000138 RID: 312 RVA: 0x00007320 File Offset: 0x00005520
	private void SetupLights(IEnumerable<Light> newLights)
	{
		this.lights.Clear();
		foreach (Light light in newLights)
		{
			if (light && !light.GetComponent<NoLightCullingMarker>())
			{
				foreach (BoundObject boundObject in this.boundsList)
				{
					if (boundObject.includeLightsInBounds && boundObject.bounds.Contains(light.transform.position))
					{
						this.lights.Add(light);
					}
				}
			}
		}
	}

	// Token: 0x06000139 RID: 313 RVA: 0x000073EC File Offset: 0x000055EC
	private void SetupVideoPlayers()
	{
		this.videoPlayerList.Clear();
		foreach (VideoPlayer videoPlayer in Object.FindObjectsOfType<VideoPlayer>())
		{
			if (videoPlayer && videoPlayer.gameObject.activeSelf && videoPlayer.playOnAwake)
			{
				foreach (BoundObject boundObject in this.boundsList)
				{
					if (boundObject.includeLightsInBounds && boundObject.bounds.Contains(videoPlayer.transform.position))
					{
						this.videoPlayerList.Add(videoPlayer);
					}
				}
			}
		}
	}

	// Token: 0x0600013A RID: 314 RVA: 0x000074B0 File Offset: 0x000056B0
	private string Log(string msg)
	{
		return "[LIGHT GROUP (" + base.gameObject.name + ")] " + msg;
	}

	// Token: 0x040000EF RID: 239
	[Header("General")]
	public bool startOff = true;

	// Token: 0x040000F0 RID: 240
	[Header("Bounds")]
	[Tooltip("When true, will use the bounds to turn on this volume if the player is contained by any of the child bounds. When false, you will have to manually turn on and off this Light Group, via the LightGroups public API.")]
	public bool useBounds = true;

	// Token: 0x040000F1 RID: 241
	[Header("Debugging")]
	[SerializeField]
	private SimpleCull sc;

	// Token: 0x040000F2 RID: 242
	[SerializeField]
	private bool isOn = true;

	// Token: 0x040000F3 RID: 243
	private HashSet<BoundObject> boundsList = new HashSet<BoundObject>();

	// Token: 0x040000F4 RID: 244
	private HashSet<Light> lights = new HashSet<Light>();

	// Token: 0x040000F5 RID: 245
	private HashSet<VideoPlayer> videoPlayerList = new HashSet<VideoPlayer>();

	// Token: 0x040000F6 RID: 246
	private bool _started;
}
