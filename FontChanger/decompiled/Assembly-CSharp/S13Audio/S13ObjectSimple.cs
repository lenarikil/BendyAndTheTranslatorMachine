using System;
using System.Collections;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x02000256 RID: 598
	public class S13ObjectSimple : S13AudioSource
	{
		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x060018C0 RID: 6336 RVA: 0x00081A30 File Offset: 0x0007FC30
		public override float Length
		{
			get
			{
				if (!this.loop)
				{
					return this._audioSources[0].clip.length;
				}
				return -1f;
			}
		}

		// Token: 0x060018C1 RID: 6337 RVA: 0x00081A54 File Offset: 0x0007FC54
		private void Awake()
		{
			this._audioSources = new AudioSource[this.voices];
			this._isVoicePaused = new bool[this.voices];
			for (int i = 0; i < this.voices; i++)
			{
				if (this.rolloffTemplate != null)
				{
					GameObject gameObject = base._addAudioSourceChild(string.Format("source{0}", i), this.rolloffTemplate.gameObject);
					this._audioSources[i] = gameObject.GetComponent<AudioSource>();
					this._audioSources[i].outputAudioMixerGroup = this.rolloffTemplate.outputAudioMixerGroup;
				}
				else
				{
					GameObject gameObject = base._addAudioSourceChild(string.Format("source{0}", i), null);
					this._audioSources[i] = gameObject.AddComponent<AudioSource>();
				}
				this._audioSources[i].playOnAwake = false;
				this._audioSources[i].clip = this.audioClip;
				this._audioSources[i].loop = this.loop;
				if (this.outputOverride != null)
				{
					this._audioSources[i].outputAudioMixerGroup = this.outputOverride;
				}
				this._isVoicePaused[i] = false;
			}
			this.UpdateParameters();
			if (this.audioClip != null)
			{
				this._offsetImpl = new S13OffsetImpl((int)(this.offsetTime * (float)this.audioClip.frequency));
			}
			this._voicesImpl = new S13VoicesImpl(this.voiceMode, this._audioSources, this.voices);
			this._soundIndex = 0;
		}

		// Token: 0x060018C2 RID: 6338 RVA: 0x00081BCD File Offset: 0x0007FDCD
		private void LateUpdate()
		{
			this._voicesImpl.Update();
		}

		// Token: 0x060018C3 RID: 6339 RVA: 0x00081BDC File Offset: 0x0007FDDC
		public override void Play()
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
			if (this._isPaused)
			{
				this._isPaused = false;
				for (int i = 0; i < this._audioSources.Length; i++)
				{
					this._isVoicePaused[i] = false;
				}
			}
			if (this.fadeInTime > 0f)
			{
				this._voicesImpl.Play(this._soundIndex, delegate(int voiceIndex)
				{
					AudioSource audioSource = this._audioSources[voiceIndex];
					if (this.enableRandomPitch)
					{
						audioSource.pitch = S13AudioUtil.SemitoneToPitch((float)Random.Range(this.pitchMin, this.pitchMax));
					}
					this._offsetImpl.SetPlayPosition(audioSource, this.startRandom);
					audioSource.Play();
					base.StartCoroutine(S13AudioUtil.FadeIn(audioSource, this.fadeInTime, S13AudioUtil.dB2Lin(this.volume), this.ignoreTimeScale, null));
				});
			}
			else
			{
				if (this._voicesImpl == null)
				{
					Debug.LogWarning("Missing Audio Reference.", base.gameObject);
					return;
				}
				this._voicesImpl.Play(this._soundIndex, delegate(int voiceIndex)
				{
					AudioSource audioSource2 = this._audioSources[voiceIndex];
					if (this.enableRandomPitch)
					{
						audioSource2.pitch = S13AudioUtil.SemitoneToPitch((float)Random.Range(this.pitchMin, this.pitchMax));
					}
					if (!this.usesExternalVolume)
					{
						audioSource2.volume = S13AudioUtil.dB2Lin(this.volume);
					}
					this._offsetImpl.SetPlayPosition(audioSource2, this.startRandom);
					if (this.timelineOffset == 0)
					{
						audioSource2.Play();
						return;
					}
					audioSource2.PlayScheduled(AudioSettings.dspTime + (double)((float)this.timelineOffset / 1000f));
				});
			}
			int num2 = this._soundIndex + 1;
			this._soundIndex = num2;
			this._soundIndex = ((num2 >= this.voices) ? 0 : this._soundIndex);
			if (this.retriggerTime > 0)
			{
				base.StartCoroutine(this.TriggerWait());
			}
			if (this.audioEndedHandler != null)
			{
				base.StartCoroutine(this.WaitForAudioEnd());
			}
		}

		// Token: 0x060018C4 RID: 6340 RVA: 0x00081CFC File Offset: 0x0007FEFC
		public override void Stop(bool ignoreFade)
		{
			base.Stop(ignoreFade);
			this._isPaused = false;
			for (int i = 0; i < this._audioSources.Length; i++)
			{
				AudioSource source = this._audioSources[i];
				if (source.isPlaying)
				{
					if (this.fadeOutTime > 0f && !ignoreFade)
					{
						base.StartCoroutine(S13AudioUtil.FadeOut(source, this.fadeOutTime, S13AudioUtil.dB2Lin(this.volume), this.ignoreTimeScale, delegate
						{
							source.Stop();
							source.volume = S13AudioUtil.dB2Lin(this.volume);
						}));
					}
					else
					{
						source.Stop();
					}
				}
				this._isVoicePaused[i] = false;
			}
		}

		// Token: 0x060018C5 RID: 6341 RVA: 0x00081DB4 File Offset: 0x0007FFB4
		public override void Pause(bool ignoreFade)
		{
			for (int i = 0; i < this._audioSources.Length; i++)
			{
				AudioSource source = this._audioSources[i];
				if (source.isPlaying)
				{
					if (this.fadeOutTime > 0f && !ignoreFade)
					{
						base.StartCoroutine(S13AudioUtil.FadeOut(source, this.fadeOutTime, S13AudioUtil.dB2Lin(this.volume), this.ignoreTimeScale, delegate
						{
							source.Pause();
							source.volume = S13AudioUtil.dB2Lin(this.volume);
						}));
					}
					else
					{
						source.Pause();
					}
					this._isVoicePaused[i] = true;
					this._isPaused = true;
				}
			}
		}

		// Token: 0x060018C6 RID: 6342 RVA: 0x00081E64 File Offset: 0x00080064
		public override void Resume()
		{
			if (!this._isPaused)
			{
				Debug.LogWarning(base.name + ": Sound is not paused; cannot resume.", base.gameObject);
				return;
			}
			base.StopAllCoroutines();
			for (int i = 0; i < this._audioSources.Length; i++)
			{
				AudioSource audioSource = this._audioSources[i];
				if (this._isVoicePaused[i])
				{
					audioSource.UnPause();
					if (this.fadeInTime > 0f)
					{
						base.StartCoroutine(S13AudioUtil.FadeIn(audioSource, this.fadeInTime, S13AudioUtil.dB2Lin(this.volume), this.ignoreTimeScale, null));
					}
					this._isPaused = false;
					this._isVoicePaused[i] = false;
				}
			}
			if (this.audioEndedHandler != null)
			{
				base.StartCoroutine(this.WaitForAudioEnd());
			}
		}

		// Token: 0x060018C7 RID: 6343 RVA: 0x00081F20 File Offset: 0x00080120
		public override void UpdateParameters()
		{
			base.UpdateParameters();
			AudioSource[] audioSources = this._audioSources;
			for (int i = 0; i < audioSources.Length; i++)
			{
				audioSources[i].velocityUpdateMode = this.velocityUpdateMode;
			}
		}

		// Token: 0x060018C8 RID: 6344 RVA: 0x00081F56 File Offset: 0x00080156
		public override void SetClip(AudioClip clip, int slotIndex = 0)
		{
			base.SetClip(clip, slotIndex);
			this.audioClip = clip;
		}

		// Token: 0x060018C9 RID: 6345 RVA: 0x00081F67 File Offset: 0x00080167
		public override void DrawGizmos()
		{
			if (this.rolloffTemplate != null)
			{
				Gizmos.color = S13AudioSource.DEFAULT_GIZMO_COLOR;
				Gizmos.DrawWireSphere(base.transform.position, this.rolloffTemplate.maxDistance);
			}
		}

		// Token: 0x060018CA RID: 6346 RVA: 0x00081F9C File Offset: 0x0008019C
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

		// Token: 0x060018CB RID: 6347 RVA: 0x00081FAB File Offset: 0x000801AB
		private IEnumerator WaitForAudioEnd()
		{
			if (this._audioSources.Length > 1)
			{
				Debug.LogError(base.name + ": Assigning callback to audio source with more than one voice has undefined behavior.");
			}
			AudioSource playingAudio = this._audioSources[0];
			if (playingAudio == null || playingAudio.clip == null)
			{
				yield return null;
			}
			do
			{
				yield return base.StartCoroutine(S13AudioUtil.RealTimeWaitForSeconds(S13AudioSource.WAIT_FOR_AUDIO_END_UPDATE_FREQUENCY));
			}
			while (playingAudio.timeSamples != 0 && playingAudio.timeSamples < playingAudio.clip.samples);
			if (this.audioEndedHandler != null)
			{
				this.audioEndedHandler(this);
			}
			yield break;
		}

		// Token: 0x04001649 RID: 5705
		public AudioClip audioClip;

		// Token: 0x0400164A RID: 5706
		[AudioField("Voice Max", 1, 50)]
		public int voices = 1;

		// Token: 0x0400164B RID: 5707
		public VoiceMode voiceMode;

		// Token: 0x0400164C RID: 5708
		public AudioSource rolloffTemplate;

		// Token: 0x0400164D RID: 5709
		public AudioVelocityUpdateMode velocityUpdateMode;

		// Token: 0x0400164E RID: 5710
		public bool usesExternalVolume;

		// Token: 0x0400164F RID: 5711
		[AudioSlider("Fade-in time (s)", 0f, 60f)]
		public float fadeInTime = 1f;

		// Token: 0x04001650 RID: 5712
		[AudioSlider("Fade-out time (s)", 0f, 60f)]
		public float fadeOutTime = 1f;

		// Token: 0x04001651 RID: 5713
		public bool enableRandomPitch = true;

		// Token: 0x04001652 RID: 5714
		[AudioSlider("Random Pitch Min (semi)", -12, 12)]
		public int pitchMin;

		// Token: 0x04001653 RID: 5715
		[AudioSlider("Random Pitch Max (semi)", -12, 12)]
		public int pitchMax;

		// Token: 0x04001654 RID: 5716
		[AudioSlider("Replay Gate Time (ms)", 0, 1000)]
		public int retriggerTime;

		// Token: 0x04001655 RID: 5717
		[AudioSlider("Chance To Play (%)", 0, 100)]
		public int chanceToPlay = 100;

		// Token: 0x04001656 RID: 5718
		private S13VoicesImpl _voicesImpl;

		// Token: 0x04001657 RID: 5719
		private int _soundIndex;

		// Token: 0x04001658 RID: 5720
		private bool _canPlay = true;

		// Token: 0x04001659 RID: 5721
		private bool[] _isVoicePaused;
	}
}
