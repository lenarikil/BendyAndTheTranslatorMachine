using System;
using System.Collections;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x02000253 RID: 595
	public class S13ObjectComplex : S13AudioSource
	{
		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06001896 RID: 6294 RVA: 0x0008053F File Offset: 0x0007E73F
		public override float Length
		{
			get
			{
				return -1f;
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06001897 RID: 6295 RVA: 0x00080546 File Offset: 0x0007E746
		public override bool IsPlaying
		{
			get
			{
				return base.IsPlaying || (this._isPlaying && this._isLooping) || this._isFadingOut;
			}
		}

		// Token: 0x06001898 RID: 6296 RVA: 0x00080568 File Offset: 0x0007E768
		private void Awake()
		{
			int num = this.voices / this.audioClips.Length + 1;
			this._audioSources = new AudioSource[this.audioClips.Length * num];
			this._isVoicePaused = new bool[this._audioSources.Length];
			int num2 = 0;
			foreach (AudioClip audioClip in this.audioClips)
			{
				for (int j = 0; j < num; j++)
				{
					int num3 = num2 * num + j;
					if (this.rolloffTemplate != null)
					{
						GameObject gameObject = base._addAudioSourceChild(string.Format("source{0}-{1}", num2, j), this.rolloffTemplate.gameObject);
						this._audioSources[num3] = gameObject.GetComponent<AudioSource>();
						this._audioSources[num3].outputAudioMixerGroup = this.rolloffTemplate.outputAudioMixerGroup;
					}
					else
					{
						GameObject gameObject = base._addAudioSourceChild(string.Format("source{0}-{1}", num2, j), null);
						this._audioSources[num3] = gameObject.AddComponent<AudioSource>();
					}
					this._audioSources[num3].clip = audioClip;
					this._audioSources[num3].loop = false;
					if (this.outputOverride != null)
					{
						this._audioSources[num3].outputAudioMixerGroup = this.outputOverride;
					}
					this._isVoicePaused[num3] = false;
				}
				num2++;
			}
			this.UpdateParameters();
			if (this.audioClips[0] != null)
			{
				this._offsetImpl = new S13OffsetImpl((int)(this.offsetTime * (float)this.audioClips[0].frequency));
			}
			this._voicesImpl = new S13VoicesImpl(this.voiceMode, this._audioSources, this.voices);
			this._shuffleImpl = new S13ShuffleImpl(new S13Range(0, this.audioClips.Length - 1), true, true);
		}

		// Token: 0x06001899 RID: 6297 RVA: 0x00080742 File Offset: 0x0007E942
		private void LateUpdate()
		{
			this._voicesImpl.Update();
		}

		// Token: 0x0600189A RID: 6298 RVA: 0x00080750 File Offset: 0x0007E950
		public override void Play()
		{
			if (!this._canPlay)
			{
				if (this.audioEndedHandler != null)
				{
					this.audioEndedHandler(this);
				}
				return;
			}
			this._isPlaying = true;
			if (this.loop)
			{
				if (this._isFadingOut)
				{
					base.StopAllCoroutines();
				}
				if (base.transform.parent.gameObject && !base.transform.parent.gameObject.activeSelf)
				{
					base.transform.parent.gameObject.SetActive(true);
				}
				base.StartCoroutine(this.RandomLoop());
				if (this.fadeInTime > 0f)
				{
					base.StartCoroutine(this.FadeAudioSources(this.fadeInTime, 0f, S13AudioUtil.dB2Lin(this.volume), null));
				}
			}
			else
			{
				float num = (float)this.chanceToPlay / 100f;
				if (Random.value > num)
				{
					if (this.audioEndedHandler != null)
					{
						this.audioEndedHandler(this);
					}
					return;
				}
				int num2 = this._shuffleImpl.Next(true);
				if (this.fadeInTime > 0f)
				{
					this._voicesImpl.Play(num2, delegate(int voiceIndex)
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
					this._voicesImpl.Play(num2, delegate(int voiceIndex)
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
						this._offsetImpl.SetPlayPosition(this._audioSources[voiceIndex], this.startRandom);
						if (this.timelineOffset == 0)
						{
							audioSource2.Play();
							return;
						}
						audioSource2.PlayScheduled(AudioSettings.dspTime + (double)((float)this.timelineOffset / 1000f));
					});
				}
			}
			if (this.retriggerTime > 0)
			{
				base.StartCoroutine(this.TriggerWait());
			}
			if (this.audioEndedHandler != null && !this._waitForAudioEndLock)
			{
				base.StartCoroutine(this.WaitForAudioEnd());
			}
			if (this._isPaused)
			{
				this._isPaused = false;
				for (int i = 0; i < this._audioSources.Length; i++)
				{
					this._isVoicePaused[i] = false;
				}
			}
		}

		// Token: 0x0600189B RID: 6299 RVA: 0x000808F8 File Offset: 0x0007EAF8
		public override void Stop(bool ignoreFade)
		{
			base.Stop(ignoreFade);
			this._isPlaying = false;
			if (this.loop)
			{
				if (this.fadeOutTime > 0f && !ignoreFade)
				{
					this._isFadingOut = true;
					base.StartCoroutine(this.FadeAudioSources(this.fadeOutTime, S13AudioUtil.dB2Lin(this.volume), 0f, delegate
					{
						this._isFadingOut = false;
						AudioSource[] audioSources = this._audioSources;
						for (int k = 0; k < audioSources.Length; k++)
						{
							audioSources[k].volume = S13AudioUtil.dB2Lin(this.volume);
						}
					}));
				}
				else
				{
					base.StopCoroutine(this.RandomLoop());
					this._isLooping = false;
					if (ignoreFade)
					{
						AudioSource[] array = this._audioSources;
						for (int i = 0; i < array.Length; i++)
						{
							array[i].Stop();
						}
					}
				}
			}
			else if (this.fadeOutTime > 0f && !ignoreFade)
			{
				AudioSource[] array = this._audioSources;
				for (int i = 0; i < array.Length; i++)
				{
					AudioSource source = array[i];
					if (source.isPlaying)
					{
						base.StartCoroutine(S13AudioUtil.FadeOut(source, this.fadeOutTime, S13AudioUtil.dB2Lin(this.volume), this.ignoreTimeScale, delegate
						{
							source.Stop();
							source.volume = S13AudioUtil.dB2Lin(this.volume);
						}));
					}
				}
			}
			else
			{
				AudioSource[] array = this._audioSources;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Stop();
				}
			}
			if (this._isPaused)
			{
				this._isPaused = false;
				for (int j = 0; j < this._audioSources.Length; j++)
				{
					this._isVoicePaused[j] = false;
				}
			}
		}

		// Token: 0x0600189C RID: 6300 RVA: 0x00080A6C File Offset: 0x0007EC6C
		public override void Pause(bool ignoreFade)
		{
			if (!this._isPlaying)
			{
				return;
			}
			this._isPaused = true;
			this._waitForAudioEndLock = false;
			if (this.loop)
			{
				if (this.fadeOutTime > 0f && !ignoreFade)
				{
					this._isFadingOut = true;
					base.StartCoroutine(this.FadeAudioSources(this.fadeOutTime, S13AudioUtil.dB2Lin(this.volume), 0f, delegate
					{
						this._isFadingOut = false;
						AudioSource[] audioSources = this._audioSources;
						for (int k = 0; k < audioSources.Length; k++)
						{
							audioSources[k].volume = S13AudioUtil.dB2Lin(this.volume);
						}
					}));
					return;
				}
				if (ignoreFade)
				{
					for (int i = 0; i < this._audioSources.Length; i++)
					{
						AudioSource audioSource = this._audioSources[i];
						if (audioSource.isPlaying)
						{
							audioSource.Pause();
							this._isVoicePaused[i] = true;
						}
					}
					return;
				}
			}
			else
			{
				for (int j = 0; j < this._audioSources.Length; j++)
				{
					AudioSource source = this._audioSources[j];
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
						this._isVoicePaused[j] = true;
					}
				}
			}
		}

		// Token: 0x0600189D RID: 6301 RVA: 0x00080BB8 File Offset: 0x0007EDB8
		public override void Resume()
		{
			if (!this._isPaused)
			{
				Debug.LogWarning(base.name + ": Sound is not paused; cannot resume.", base.gameObject);
				return;
			}
			this._isPaused = false;
			if (this.loop)
			{
				if (this._isFadingOut)
				{
					base.StopAllCoroutines();
					base.StartCoroutine(this.RandomLoop());
				}
				if (this.fadeInTime > 0f)
				{
					base.StartCoroutine(this.FadeAudioSources(this.fadeInTime, 0f, S13AudioUtil.dB2Lin(this.volume), null));
				}
			}
			for (int i = 0; i < this._audioSources.Length; i++)
			{
				AudioSource audioSource = this._audioSources[i];
				if (this._isVoicePaused[i])
				{
					audioSource.UnPause();
					if (this.fadeInTime > 0f && !this.loop)
					{
						base.StartCoroutine(S13AudioUtil.FadeIn(audioSource, this.fadeInTime, S13AudioUtil.dB2Lin(this.volume), this.ignoreTimeScale, null));
					}
					this._isVoicePaused[i] = false;
				}
			}
			if (this.audioEndedHandler != null && !this._waitForAudioEndLock)
			{
				base.StartCoroutine(this.WaitForAudioEnd());
			}
		}

		// Token: 0x0600189E RID: 6302 RVA: 0x00080CD0 File Offset: 0x0007EED0
		public override void UpdateParameters()
		{
			base.UpdateParameters();
			AudioSource[] audioSources = this._audioSources;
			for (int i = 0; i < audioSources.Length; i++)
			{
				audioSources[i].velocityUpdateMode = this.velocityUpdateMode;
			}
		}

		// Token: 0x0600189F RID: 6303 RVA: 0x00080D06 File Offset: 0x0007EF06
		public override void SetClip(AudioClip clip, int slotIndex = 0)
		{
			base.SetClip(clip, slotIndex);
			this.audioClips[slotIndex] = clip;
		}

		// Token: 0x060018A0 RID: 6304 RVA: 0x00080D19 File Offset: 0x0007EF19
		private IEnumerator RandomLoop()
		{
			float timer = 0f;
			float lastTime = Time.realtimeSinceStartup;
			float timeDelay = Random.Range(this.delayMin, this.delayMax);
			float chance = (float)this.chanceToPlay / 100f;
			this._isLooping = true;
			Vector3 soundPos = Vector3.zero;
			while (this._isPlaying || this._isFadingOut)
			{
				if (timer >= timeDelay && !this._isPaused)
				{
					timer = 0f;
					timeDelay = Random.Range(this.delayMin, this.delayMax);
					if (Random.value < chance)
					{
						soundPos.x = Random.Range(-this.distanceVariance, this.distanceVariance);
						soundPos.y = Random.Range(-this.distanceVariance, this.distanceVariance);
						soundPos.z = Random.Range(-this.distanceVariance, this.distanceVariance);
						int num = this._shuffleImpl.Next(true);
						this._voicesImpl.Play(num, delegate(int voiceIndex)
						{
							this._audioSources[voiceIndex].transform.localPosition = Vector3.ClampMagnitude(soundPos, this.distanceVariance);
							this._audioSources[voiceIndex].pitch = S13AudioUtil.SemitoneToPitch((float)Random.Range(this.pitchMin, this.pitchMax));
							this._audioSources[voiceIndex].Play();
						});
					}
				}
				if (this.ignoreTimeScale)
				{
					timer += Time.realtimeSinceStartup - lastTime;
					lastTime = Time.realtimeSinceStartup;
				}
				else
				{
					timer += Time.deltaTime;
				}
				yield return null;
			}
			this._isLooping = false;
			yield break;
		}

		// Token: 0x060018A1 RID: 6305 RVA: 0x00080D28 File Offset: 0x0007EF28
		private IEnumerator FadeAudioSources(float fadeTime, float from, float to, S13ObjectComplex.FadeCompletionHandler handler)
		{
			float timeElapsed = 0f;
			float lastTime = Time.realtimeSinceStartup;
			while (timeElapsed < fadeTime)
			{
				float num = timeElapsed / fadeTime;
				AudioSource[] audioSources = this._audioSources;
				for (int i = 0; i < audioSources.Length; i++)
				{
					audioSources[i].volume = Mathf.Lerp(from, to, num);
				}
				if (this.ignoreTimeScale)
				{
					timeElapsed += Time.realtimeSinceStartup - lastTime;
					lastTime = Time.realtimeSinceStartup;
				}
				else
				{
					timeElapsed += Time.deltaTime;
				}
				yield return null;
			}
			if (handler != null)
			{
				handler();
			}
			yield break;
		}

		// Token: 0x060018A2 RID: 6306 RVA: 0x00080D54 File Offset: 0x0007EF54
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

		// Token: 0x060018A3 RID: 6307 RVA: 0x00080D63 File Offset: 0x0007EF63
		private IEnumerator WaitForAudioEnd()
		{
			this._waitForAudioEndLock = true;
			bool flag;
			do
			{
				yield return base.StartCoroutine(S13AudioUtil.RealTimeWaitForSeconds(S13AudioSource.WAIT_FOR_AUDIO_END_UPDATE_FREQUENCY));
				flag = true;
				foreach (AudioSource audioSource in this._audioSources)
				{
					if (audioSource.timeSamples > 0 && audioSource.timeSamples < audioSource.clip.samples)
					{
						flag = false;
						break;
					}
				}
			}
			while (!flag || this._isLooping);
			this._waitForAudioEndLock = false;
			if (this.audioEndedHandler != null)
			{
				this.audioEndedHandler(this);
			}
			yield break;
		}

		// Token: 0x060018A4 RID: 6308 RVA: 0x00080D74 File Offset: 0x0007EF74
		public override void DrawGizmos()
		{
			if (this.rolloffTemplate != null)
			{
				Gizmos.color = S13AudioSource.DEFAULT_GIZMO_COLOR;
				Gizmos.DrawWireSphere(base.transform.position, this.rolloffTemplate.maxDistance);
			}
			Gizmos.color = S13ObjectComplex.DISTANCE_VARIANCE_GIZMO_COLOR;
			Gizmos.DrawWireSphere(base.transform.position, this.distanceVariance);
		}

		// Token: 0x0400161D RID: 5661
		public AudioClip[] audioClips;

		// Token: 0x0400161E RID: 5662
		[AudioField("Voice Max", 1, 50)]
		public int voices = 1;

		// Token: 0x0400161F RID: 5663
		public VoiceMode voiceMode;

		// Token: 0x04001620 RID: 5664
		public AudioSource rolloffTemplate;

		// Token: 0x04001621 RID: 5665
		public AudioVelocityUpdateMode velocityUpdateMode;

		// Token: 0x04001622 RID: 5666
		public bool usesExternalVolume;

		// Token: 0x04001623 RID: 5667
		[AudioSlider("Spawn Time Min (s)", 0f, 30f)]
		public float delayMin;

		// Token: 0x04001624 RID: 5668
		[AudioSlider("Spawn Time Max (s)", 0f, 30f)]
		public float delayMax = 1f;

		// Token: 0x04001625 RID: 5669
		public bool enableRandomPitch = true;

		// Token: 0x04001626 RID: 5670
		[AudioSlider("Random Pitch Min (semi)", -12, 12)]
		public int pitchMin;

		// Token: 0x04001627 RID: 5671
		[AudioSlider("Random Pitch Max (semi)", -12, 12)]
		public int pitchMax;

		// Token: 0x04001628 RID: 5672
		[AudioSlider("Random 3D Position (units)", 0f, 100f)]
		public float distanceVariance = 1f;

		// Token: 0x04001629 RID: 5673
		[AudioSlider("Fade-in time (s)", 0f, 60f)]
		public float fadeInTime;

		// Token: 0x0400162A RID: 5674
		[AudioSlider("Fade-out time (s)", 0f, 60f)]
		public float fadeOutTime;

		// Token: 0x0400162B RID: 5675
		[AudioSlider("Replay Gate Time (ms)", 0, 1000)]
		public int retriggerTime;

		// Token: 0x0400162C RID: 5676
		[AudioSlider("Chance To Play (%)", 0, 100)]
		public int chanceToPlay = 100;

		// Token: 0x0400162D RID: 5677
		private bool _isPlaying;

		// Token: 0x0400162E RID: 5678
		private bool _isFadingOut;

		// Token: 0x0400162F RID: 5679
		private bool _isLooping;

		// Token: 0x04001630 RID: 5680
		private bool _canPlay = true;

		// Token: 0x04001631 RID: 5681
		private bool _waitForAudioEndLock;

		// Token: 0x04001632 RID: 5682
		private bool[] _isVoicePaused;

		// Token: 0x04001633 RID: 5683
		private S13VoicesImpl _voicesImpl;

		// Token: 0x04001634 RID: 5684
		private S13ShuffleImpl _shuffleImpl;

		// Token: 0x04001635 RID: 5685
		private static Color DISTANCE_VARIANCE_GIZMO_COLOR = new Color(0.98039216f, 0.99607843f, 0.49803922f, 0.62f);

		// Token: 0x020005C7 RID: 1479
		// (Invoke) Token: 0x06002BCE RID: 11214
		private delegate void FadeCompletionHandler();
	}
}
