using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

namespace S13Audio
{
	// Token: 0x0200025C RID: 604
	public abstract class S13AudioSource : MonoBehaviour, IAudioSource
	{
		// Token: 0x06001A54 RID: 6740 RVA: 0x00087854 File Offset: 0x00085A54
		private void OnEnable()
		{
			AudioSource[] audioSources = this._audioSources;
			for (int i = 0; i < audioSources.Length; i++)
			{
				audioSources[i].enabled = true;
			}
			if (this.playOnAwake)
			{
				this.Play();
			}
		}

		// Token: 0x06001A55 RID: 6741 RVA: 0x00087890 File Offset: 0x00085A90
		private void OnDisable()
		{
			AudioSource[] audioSources = this._audioSources;
			for (int i = 0; i < audioSources.Length; i++)
			{
				audioSources[i].enabled = false;
			}
		}

		// Token: 0x06001A56 RID: 6742 RVA: 0x000878BB File Offset: 0x00085ABB
		private void OnDrawGizmosSelected()
		{
			this.DrawGizmos();
		}

		// Token: 0x06001A57 RID: 6743
		public abstract void Play();

		// Token: 0x06001A58 RID: 6744
		public abstract void Pause(bool ignoreFade = false);

		// Token: 0x06001A59 RID: 6745
		public abstract void Resume();

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06001A5A RID: 6746
		public abstract float Length { get; }

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06001A5B RID: 6747 RVA: 0x000878C3 File Offset: 0x00085AC3
		public virtual int AudioSourceCount
		{
			get
			{
				return this._audioSources.Length;
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06001A5C RID: 6748 RVA: 0x000878D0 File Offset: 0x00085AD0
		public virtual bool IsPlaying
		{
			get
			{
				AudioSource[] audioSources = this._audioSources;
				for (int i = 0; i < audioSources.Length; i++)
				{
					if (audioSources[i].isPlaying)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x06001A5D RID: 6749 RVA: 0x00087900 File Offset: 0x00085B00
		public virtual void UpdateParameters()
		{
			foreach (AudioSource audioSource in this._audioSources)
			{
				audioSource.mute = this.mute;
				audioSource.volume = S13AudioUtil.dB2Lin(this.volume);
				audioSource.pitch = S13AudioUtil.SemitoneToPitch(this.pitch);
				audioSource.panStereo = this.pan;
			}
		}

		// Token: 0x06001A5E RID: 6750 RVA: 0x0008795E File Offset: 0x00085B5E
		public virtual void Play(float duration)
		{
			this.Play();
			base.StartCoroutine(S13AudioUtil.WaitForDuration(duration, this.ignoreTimeScale, delegate
			{
				this.Stop(false);
			}));
		}

		// Token: 0x06001A5F RID: 6751 RVA: 0x00087985 File Offset: 0x00085B85
		public virtual void PlayDelayed(float delayTime)
		{
			this._delayCoroutine = S13AudioUtil.WaitForDuration(delayTime, this.ignoreTimeScale, delegate
			{
				this.Play();
			});
			base.StartCoroutine(this._delayCoroutine);
		}

		// Token: 0x06001A60 RID: 6752 RVA: 0x000879B2 File Offset: 0x00085BB2
		public virtual void Stop(bool ignoreFade = false)
		{
			if (this._delayCoroutine != null)
			{
				base.StopCoroutine(this._delayCoroutine);
				this._delayCoroutine = null;
			}
		}

		// Token: 0x06001A61 RID: 6753 RVA: 0x000879D0 File Offset: 0x00085BD0
		public virtual void StopDelayed(float delayTime, bool ignoreFade = false)
		{
			base.StartCoroutine(S13AudioUtil.WaitForDuration(delayTime, this.ignoreTimeScale, delegate
			{
				this.Stop(ignoreFade);
			}));
		}

		// Token: 0x06001A62 RID: 6754 RVA: 0x00087A10 File Offset: 0x00085C10
		public virtual void SetMuting(bool muting)
		{
			if (muting == !this.mute)
			{
				return;
			}
			this.mute = !muting;
			AudioSource[] audioSources = this._audioSources;
			for (int i = 0; i < audioSources.Length; i++)
			{
				audioSources[i].mute = this.mute;
			}
		}

		// Token: 0x06001A63 RID: 6755 RVA: 0x00087A58 File Offset: 0x00085C58
		public virtual void SetClip(AudioClip clip, int slotIndex = 0)
		{
			if (slotIndex >= this._audioSources.Length)
			{
				Debug.LogError(base.name + ": Slot index exceeds the number of AudioSources.");
				return;
			}
			if (this._audioSources[slotIndex].isPlaying)
			{
				this._audioSources[slotIndex].time = 0f;
			}
			this._audioSources[slotIndex].clip = clip;
			this._offsetImpl = new S13OffsetImpl((int)(this.offsetTime * (float)clip.frequency));
		}

		// Token: 0x06001A64 RID: 6756 RVA: 0x00087ACF File Offset: 0x00085CCF
		public AudioSource UnitySource(int index)
		{
			if (index >= 0 && index < this._audioSources.Length)
			{
				return this._audioSources[index];
			}
			return null;
		}

		// Token: 0x06001A65 RID: 6757 RVA: 0x00087AEA File Offset: 0x00085CEA
		public virtual void DrawGizmos()
		{
		}

		// Token: 0x06001A66 RID: 6758 RVA: 0x00087AEC File Offset: 0x00085CEC
		protected GameObject _addAudioSourceChild(string name, GameObject template = null)
		{
			GameObject gameObject;
			if (template != null)
			{
				gameObject = Object.Instantiate<GameObject>(template);
				gameObject.name = name;
			}
			else
			{
				gameObject = new GameObject(name);
			}
			gameObject.transform.parent = base.transform;
			gameObject.transform.position = base.transform.position;
			gameObject.transform.rotation = base.transform.rotation;
			return gameObject;
		}

		// Token: 0x04001677 RID: 5751
		public S13AudioGroup group;

		// Token: 0x04001678 RID: 5752
		public AudioMixerGroup outputOverride;

		// Token: 0x04001679 RID: 5753
		public bool mute;

		// Token: 0x0400167A RID: 5754
		public bool loop;

		// Token: 0x0400167B RID: 5755
		public bool playOnAwake;

		// Token: 0x0400167C RID: 5756
		public bool gamePauseEnabled = true;

		// Token: 0x0400167D RID: 5757
		public bool ignoreTimeScale = true;

		// Token: 0x0400167E RID: 5758
		[AudioSlider("Volume (dB)", -60f, 0f)]
		public float volume;

		// Token: 0x0400167F RID: 5759
		[AudioSlider("Pitch (semitones)", -12f, 12f)]
		public float pitch;

		// Token: 0x04001680 RID: 5760
		[AudioSlider("Stereo Pan", -1f, 1f)]
		public float pan;

		// Token: 0x04001681 RID: 5761
		[AudioField("Start Position (s)", 0f, 3600f)]
		public float offsetTime;

		// Token: 0x04001682 RID: 5762
		public bool startRandom;

		// Token: 0x04001683 RID: 5763
		[AudioSlider("Start Delay Time (ms)", 0, 5000)]
		public int timelineOffset;

		// Token: 0x04001684 RID: 5764
		protected AudioSource[] _audioSources;

		// Token: 0x04001685 RID: 5765
		protected S13OffsetImpl _offsetImpl;

		// Token: 0x04001686 RID: 5766
		protected S13ResumeImpl _resumeOnPlay;

		// Token: 0x04001687 RID: 5767
		protected bool _isPaused;

		// Token: 0x04001688 RID: 5768
		private IEnumerator _delayCoroutine;

		// Token: 0x04001689 RID: 5769
		public S13AudioSource.AudioEndedHandler audioEndedHandler;

		// Token: 0x0400168A RID: 5770
		protected static float WAIT_FOR_AUDIO_END_UPDATE_FREQUENCY = 0.25f;

		// Token: 0x0400168B RID: 5771
		protected static Color DEFAULT_GIZMO_COLOR = new Color(0.49803922f, 0.69803923f, 0.99607843f, 0.62f);

		// Token: 0x020005DB RID: 1499
		// (Invoke) Token: 0x06002C20 RID: 11296
		public delegate void AudioEndedHandler(S13AudioSource audioSource);
	}
}
