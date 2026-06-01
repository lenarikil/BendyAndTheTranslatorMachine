using System;
using TMG.Core;
using UnityEngine;

// Token: 0x02000122 RID: 290
public class AudioObject : TMGMonoBehaviour
{
	// Token: 0x1400005E RID: 94
	// (add) Token: 0x06000DBA RID: 3514 RVA: 0x000528BC File Offset: 0x00050ABC
	// (remove) Token: 0x06000DBB RID: 3515 RVA: 0x000528F4 File Offset: 0x00050AF4
	public event EventHandler OnComplete;

	// Token: 0x170000ED RID: 237
	// (get) Token: 0x06000DBC RID: 3516 RVA: 0x00052929 File Offset: 0x00050B29
	// (set) Token: 0x06000DBD RID: 3517 RVA: 0x00052931 File Offset: 0x00050B31
	public AudioSource AudioSource { get; private set; }

	// Token: 0x170000EE RID: 238
	// (get) Token: 0x06000DBE RID: 3518 RVA: 0x0005293A File Offset: 0x00050B3A
	// (set) Token: 0x06000DBF RID: 3519 RVA: 0x00052942 File Offset: 0x00050B42
	public bool Is2D { get; private set; }

	// Token: 0x170000EF RID: 239
	// (get) Token: 0x06000DC0 RID: 3520 RVA: 0x0005294B File Offset: 0x00050B4B
	// (set) Token: 0x06000DC1 RID: 3521 RVA: 0x00052958 File Offset: 0x00050B58
	public Vector3 WorldPosition
	{
		get
		{
			return base.transform.position;
		}
		set
		{
			base.transform.position = value;
		}
	}

	// Token: 0x170000F0 RID: 240
	// (get) Token: 0x06000DC2 RID: 3522 RVA: 0x00052966 File Offset: 0x00050B66
	// (set) Token: 0x06000DC3 RID: 3523 RVA: 0x00052973 File Offset: 0x00050B73
	public Vector3 LocalPosition
	{
		get
		{
			return base.transform.localPosition;
		}
		set
		{
			base.transform.localPosition = value;
		}
	}

	// Token: 0x170000F1 RID: 241
	// (get) Token: 0x06000DC4 RID: 3524 RVA: 0x00052981 File Offset: 0x00050B81
	// (set) Token: 0x06000DC5 RID: 3525 RVA: 0x0005298E File Offset: 0x00050B8E
	public Transform Parent
	{
		get
		{
			return base.transform.parent;
		}
		set
		{
			base.transform.SetParent(value);
		}
	}

	// Token: 0x170000F2 RID: 242
	// (get) Token: 0x06000DC6 RID: 3526 RVA: 0x0005299C File Offset: 0x00050B9C
	private AudioManager m_AudioManager
	{
		get
		{
			return GameManager.Instance.AudioManager;
		}
	}

	// Token: 0x06000DC7 RID: 3527 RVA: 0x000529A8 File Offset: 0x00050BA8
	public static AudioObject Create(string objectType, bool is2D = false)
	{
		AudioObject audioObject = GameManager.Instance.AssetManager.CreateAsset<AudioObject>(objectType);
		Object.DontDestroyOnLoad(audioObject.gameObject);
		audioObject.Is2D = is2D;
		audioObject.AudioSource = audioObject.GetComponent<AudioSource>();
		audioObject.AudioSource.playOnAwake = false;
		audioObject.AudioSource.mute = false;
		return audioObject;
	}

	// Token: 0x06000DC8 RID: 3528 RVA: 0x000529FC File Offset: 0x00050BFC
	private void FixedUpdate()
	{
		if (this.AudioSource.isPlaying || this.IsQueued || this.m_Stopped)
		{
			return;
		}
		this.m_TimesPlayed++;
		if (this.Loops == -1 || (this.Loops > 0 && this.m_TimesPlayed < this.Loops))
		{
			this.m_Stopped = false;
			this.AudioSource.time = 0f;
			this.AudioSource.Play();
			return;
		}
		this.Stop();
	}

	// Token: 0x06000DC9 RID: 3529 RVA: 0x00052A7E File Offset: 0x00050C7E
	public void Play()
	{
		this.m_Stopped = false;
		this.AudioSource.clip = this.AudioClip;
		this.m_TimesPlayed = 0;
		this.AudioSource.time = 0f;
		this.AudioSource.Play();
	}

	// Token: 0x06000DCA RID: 3530 RVA: 0x00052ABA File Offset: 0x00050CBA
	public void Pause()
	{
		this.m_PauseTime = this.AudioSource.time;
		this.AudioSource.Pause();
	}

	// Token: 0x06000DCB RID: 3531 RVA: 0x00052AD8 File Offset: 0x00050CD8
	public void Resume()
	{
		this.AudioSource.time = this.m_PauseTime;
		this.AudioSource.Play();
	}

	// Token: 0x06000DCC RID: 3532 RVA: 0x00052AF6 File Offset: 0x00050CF6
	public void Stop()
	{
		this.m_Stopped = true;
		if (this.AudioSource != null)
		{
			this.AudioSource.Stop();
			this.OnComplete.Send(this);
		}
	}

	// Token: 0x06000DCD RID: 3533 RVA: 0x00052B24 File Offset: 0x00050D24
	public void Clear()
	{
		this.OnComplete = null;
		if (this.AudioSource)
		{
			this.AudioSource.clip = null;
			this.AudioSource.volume = 1f;
		}
		this.AudioClip = null;
		this.Parent = null;
	}

	// Token: 0x06000DCE RID: 3534 RVA: 0x00052B64 File Offset: 0x00050D64
	protected override void OnDisposed()
	{
		this.OnComplete = null;
		this.AudioClip = null;
		if (this.AudioSource != null)
		{
			this.AudioSource.Stop();
			this.AudioSource.clip = null;
			this.AudioSource = null;
		}
		base.OnDisposed();
	}

	// Token: 0x04000BDF RID: 3039
	public const string DEFAULT_NAME = "[POOLED AUDIO OBJECT]";

	// Token: 0x04000BE1 RID: 3041
	public AudioClip AudioClip;

	// Token: 0x04000BE2 RID: 3042
	public int Loops;

	// Token: 0x04000BE3 RID: 3043
	public bool IsQueued;

	// Token: 0x04000BE5 RID: 3045
	private int m_TimesPlayed;

	// Token: 0x04000BE6 RID: 3046
	private float m_PauseTime;

	// Token: 0x04000BE7 RID: 3047
	private bool m_Stopped;
}
