using System;
using System.Collections;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x02000252 RID: 594
	public class S13ObjectAmbient : S13AudioSource
	{
		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06001883 RID: 6275 RVA: 0x0007FEB4 File Offset: 0x0007E0B4
		public override float Length
		{
			get
			{
				return this._audioSource.clip.length;
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06001884 RID: 6276 RVA: 0x0007FEC6 File Offset: 0x0007E0C6
		public override int AudioSourceCount
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06001885 RID: 6277 RVA: 0x0007FEC9 File Offset: 0x0007E0C9
		public override bool IsPlaying
		{
			get
			{
				return (!(this._fadeControl != null) || !this._fadeControl.IsFadingOut) && !(this._audioSource == null) && this._audioSource.isPlaying;
			}
		}

		// Token: 0x06001886 RID: 6278 RVA: 0x0007FF04 File Offset: 0x0007E104
		private void Awake()
		{
			this._audioSource = new AudioSource();
			GameObject gameObject;
			if (this.rolloffTemplate != null)
			{
				gameObject = base._addAudioSourceChild("source " + base.gameObject.name + ", " + this.rolloffTemplate.name, this.rolloffTemplate.gameObject);
				this._audioSource = gameObject.GetComponent<AudioSource>();
				this._audioSource.outputAudioMixerGroup = this.rolloffTemplate.outputAudioMixerGroup;
			}
			else
			{
				gameObject = base._addAudioSourceChild("source " + base.gameObject.name + ", default", null);
				this._audioSource = gameObject.AddComponent<AudioSource>();
			}
			this._fadeControl = gameObject.AddComponent<S13FadeControl>();
			this._fadeControl.Curve = this.fadeCurve;
			this.UpdateParameters();
			if (this.outputOverride != null)
			{
				this._audioSource.outputAudioMixerGroup = this.outputOverride;
			}
			if (this.audioClip != null)
			{
				this._offsetImpl = new S13OffsetImpl((int)(this.offsetTime * (float)this.audioClip.frequency));
			}
		}

		// Token: 0x06001887 RID: 6279 RVA: 0x00080022 File Offset: 0x0007E222
		private void OnEnable()
		{
			this._audioSource.enabled = true;
			if (this.playOnAwake)
			{
				this.Play();
			}
		}

		// Token: 0x06001888 RID: 6280 RVA: 0x0008003E File Offset: 0x0007E23E
		private void OnDisable()
		{
			this._audioSource.enabled = false;
		}

		// Token: 0x06001889 RID: 6281 RVA: 0x0008004C File Offset: 0x0007E24C
		public override void Play()
		{
			if (this.IsPlaying)
			{
				return;
			}
			if (!this._audioSource)
			{
				Debug.LogWarning("[S13Audio] - Yo, your audio source is null, you're about to hit some serious errors.");
				return;
			}
			if (this.chanceToPlay < 100)
			{
				float num = (float)this.chanceToPlay / 100f;
				if (!this._canPlay || Random.value > num)
				{
					if (this.audioEndedHandler != null)
					{
						this.audioEndedHandler(this);
					}
					return;
				}
			}
			if (this._isPaused)
			{
				this._isPaused = false;
			}
			if (this.fadeInTime > 0f)
			{
				this._offsetImpl.SetPlayPosition(this._audioSource, this.startRandom);
				this._audioSource.Play();
				this._fadeControl.FadeIn(this._audioSource, this._audioSource.volume, S13AudioUtil.dB2Lin(this.volume), this.fadeInTime, this.ignoreTimeScale, null);
			}
			else
			{
				this._audioSource.volume = S13AudioUtil.dB2Lin(this.volume);
				this._offsetImpl.SetPlayPosition(this._audioSource, this.startRandom);
				if (this.timelineOffset == 0)
				{
					this._audioSource.Play();
				}
				else
				{
					this._audioSource.PlayScheduled(AudioSettings.dspTime + (double)((float)this.timelineOffset / 1000f));
				}
			}
			if (this.retriggerTime > 0)
			{
				base.StartCoroutine(this.TriggerWait());
			}
			if (this.audioEndedHandler != null)
			{
				base.StartCoroutine(this.WaitForAudioEnd());
			}
		}

		// Token: 0x0600188A RID: 6282 RVA: 0x000801B8 File Offset: 0x0007E3B8
		public override void Stop(bool ignoreFade)
		{
			if (!this.IsPlaying)
			{
				return;
			}
			this._isPaused = false;
			if (this._audioSource.isPlaying)
			{
				if (this.fadeOutTime > 0f && !ignoreFade)
				{
					this._fadeControl.FadeOut(this._audioSource, this._audioSource.volume, this.fadeOutTime, this.ignoreTimeScale, delegate
					{
						this._audioSource.Stop();
					});
				}
				else
				{
					this._audioSource.Stop();
					this._audioSource.volume = 0f;
				}
			}
			this._isPaused = false;
		}

		// Token: 0x0600188B RID: 6283 RVA: 0x0008024C File Offset: 0x0007E44C
		public override void Pause(bool ignoreFade)
		{
			if (this.IsPlaying)
			{
				if (this.fadeOutTime > 0f && !ignoreFade)
				{
					this._fadeControl.FadeOut(this._audioSource, this._audioSource.volume, this.fadeOutTime, this.ignoreTimeScale, delegate
					{
						this._audioSource.Pause();
					});
				}
				else
				{
					this._audioSource.Pause();
				}
				this._isPaused = true;
			}
		}

		// Token: 0x0600188C RID: 6284 RVA: 0x000802BC File Offset: 0x0007E4BC
		public override void Resume()
		{
			if (!this._isPaused)
			{
				Debug.LogWarning(base.name + ": Sound is not paused; cannot resume.", base.gameObject);
				return;
			}
			base.StopAllCoroutines();
			if (this._isPaused)
			{
				this._audioSource.UnPause();
				if (this.fadeInTime > 0f)
				{
					this._fadeControl.FadeIn(this._audioSource, 0f, S13AudioUtil.dB2Lin(this.volume), this.fadeInTime, this.ignoreTimeScale, null);
				}
				this._isPaused = false;
			}
			if (this.audioEndedHandler != null)
			{
				base.StartCoroutine(this.WaitForAudioEnd());
			}
		}

		// Token: 0x0600188D RID: 6285 RVA: 0x00080360 File Offset: 0x0007E560
		public override void SetClip(AudioClip clip, int slotIndex = 0)
		{
			if (this._audioSource.isPlaying)
			{
				this._audioSource.time = 0f;
			}
			this._audioSource.clip = clip;
			this._offsetImpl = new S13OffsetImpl((int)(this.offsetTime * (float)clip.frequency));
			this.audioClip = clip;
		}

		// Token: 0x0600188E RID: 6286 RVA: 0x000803B7 File Offset: 0x0007E5B7
		public override void SetMuting(bool muting)
		{
			if (muting == !this.mute)
			{
				return;
			}
			this.mute = !muting;
			this._audioSource.mute = this.mute;
		}

		// Token: 0x0600188F RID: 6287 RVA: 0x000803E4 File Offset: 0x0007E5E4
		public override void UpdateParameters()
		{
			this._audioSource.playOnAwake = false;
			this._audioSource.clip = this.audioClip;
			this._audioSource.loop = this.loop;
			this._audioSource.volume = 0f;
			this._audioSource.mute = this.mute;
			this._audioSource.panStereo = this.pan;
			this._audioSource.velocityUpdateMode = AudioVelocityUpdateMode.Auto;
			if (this.enableRandomPitch)
			{
				this._audioSource.pitch = S13AudioUtil.SemitoneToPitch((float)Random.Range(this.pitchMin, this.pitchMax));
				return;
			}
			this._audioSource.pitch = S13AudioUtil.SemitoneToPitch(this.pitch);
		}

		// Token: 0x06001890 RID: 6288 RVA: 0x0008049E File Offset: 0x0007E69E
		public override void DrawGizmos()
		{
			if (this.rolloffTemplate != null)
			{
				Gizmos.color = S13AudioSource.DEFAULT_GIZMO_COLOR;
				Gizmos.DrawWireSphere(base.transform.position, this.rolloffTemplate.maxDistance);
			}
		}

		// Token: 0x06001891 RID: 6289 RVA: 0x000804D3 File Offset: 0x0007E6D3
		private IEnumerator TriggerWait()
		{
			this._canPlay = false;
			if (this.ignoreTimeScale)
			{
				yield return base.StartCoroutine(S13AudioUtil.RealTimeWaitForSeconds((float)this.retriggerTime / 1000f));
			}
			else
			{
				yield return new WaitForSeconds((float)this.retriggerTime / 1000f);
			}
			this._canPlay = true;
			yield break;
		}

		// Token: 0x06001892 RID: 6290 RVA: 0x000804E2 File Offset: 0x0007E6E2
		private IEnumerator WaitForAudioEnd()
		{
			if (this._audioSource == null || this._audioSource.clip == null)
			{
				yield return null;
			}
			do
			{
				yield return base.StartCoroutine(S13AudioUtil.RealTimeWaitForSeconds(S13AudioSource.WAIT_FOR_AUDIO_END_UPDATE_FREQUENCY));
			}
			while (this._audioSource.timeSamples != 0 && this._audioSource.timeSamples < this._audioSource.clip.samples);
			if (this.audioEndedHandler != null)
			{
				this.audioEndedHandler(this);
			}
			yield break;
		}

		// Token: 0x04001610 RID: 5648
		public AudioClip audioClip;

		// Token: 0x04001611 RID: 5649
		public AudioSource rolloffTemplate;

		// Token: 0x04001612 RID: 5650
		[AudioSlider("Fade-in time (s)", 0f, 60f)]
		public float fadeInTime = 1f;

		// Token: 0x04001613 RID: 5651
		[AudioSlider("Fade-out time (s)", 0f, 60f)]
		public float fadeOutTime = 1f;

		// Token: 0x04001614 RID: 5652
		public AnimationCurve fadeCurve;

		// Token: 0x04001615 RID: 5653
		public bool enableRandomPitch = true;

		// Token: 0x04001616 RID: 5654
		[AudioSlider("Random Pitch Min (semi)", -12, 12)]
		public int pitchMin;

		// Token: 0x04001617 RID: 5655
		[AudioSlider("Random Pitch Max (semi)", -12, 12)]
		public int pitchMax;

		// Token: 0x04001618 RID: 5656
		[AudioSlider("Replay Gate Time (ms)", 0, 1000)]
		public int retriggerTime;

		// Token: 0x04001619 RID: 5657
		[AudioSlider("Chance To Play (%)", 0, 100)]
		public int chanceToPlay = 100;

		// Token: 0x0400161A RID: 5658
		private AudioSource _audioSource;

		// Token: 0x0400161B RID: 5659
		private S13FadeControl _fadeControl;

		// Token: 0x0400161C RID: 5660
		private bool _canPlay = true;
	}
}
