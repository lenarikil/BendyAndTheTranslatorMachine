using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

namespace S13Audio
{
	// Token: 0x02000254 RID: 596
	public class S13ObjectLoopSwitch : S13AudioSource
	{
		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x060018AB RID: 6315 RVA: 0x00080FB8 File Offset: 0x0007F1B8
		public override float Length
		{
			get
			{
				if (!this.loop)
				{
					return this._audioSources[this._currentSegment].clip.length;
				}
				return -1f;
			}
		}

		// Token: 0x060018AC RID: 6316 RVA: 0x00080FE0 File Offset: 0x0007F1E0
		private void Awake()
		{
			this._audioSources = new AudioSource[this.audioSegments.Length];
			int num = 0;
			foreach (AudioClip audioClip in this.audioSegments)
			{
				GameObject gameObject = base._addAudioSourceChild(string.Format("source{0}", num), null);
				this._audioSources[num] = gameObject.AddComponent<AudioSource>();
				this._audioSources[num].clip = audioClip;
				this._audioSources[num].loop = this.loop;
				this._audioSources[num].outputAudioMixerGroup = this.mixerOutput;
				num++;
			}
			this.UpdateParameters();
			this._resumeOnPlay = new S13ResumeImpl(this.audioSegments.Length);
			if (this.audioSegments[0] != null)
			{
				this._offsetImpl = new S13OffsetImpl((int)(this.offsetTime * (float)this.audioSegments[0].frequency));
			}
			this._currentSegment = 0;
		}

		// Token: 0x060018AD RID: 6317 RVA: 0x000810CC File Offset: 0x0007F2CC
		public override void Play()
		{
			if (this.resumeOnPlay)
			{
				this._resumeOnPlay.ResumePosition(this._audioSources[this._currentSegment], this._currentSegment);
			}
			else if (this._offsetImpl != null)
			{
				this._offsetImpl.SetPlayPosition(this._audioSources[this._currentSegment], this.startRandom);
			}
			if (this.fadeInTime > 0f)
			{
				this._audioSources[this._currentSegment].Play();
				base.StartCoroutine(S13AudioUtil.FadeIn(this._audioSources[this._currentSegment], this.fadeInTime, S13AudioUtil.dB2Lin(this.volume), this.ignoreTimeScale, null));
			}
			else if (this.timelineOffset == 0)
			{
				this._audioSources[this._currentSegment].Play();
			}
			else
			{
				this._audioSources[this._currentSegment].PlayScheduled(AudioSettings.dspTime + (double)((float)this.timelineOffset / 1000f));
			}
			if (this.audioEndedHandler != null)
			{
				base.StartCoroutine(this.WaitForAudioEnd());
			}
		}

		// Token: 0x060018AE RID: 6318 RVA: 0x000811D0 File Offset: 0x0007F3D0
		public override void Stop(bool ignoreFade)
		{
			base.Stop(ignoreFade);
			if (this.resumeOnPlay)
			{
				this._resumeOnPlay.SavePosition(this._audioSources[this._currentSegment], this._currentSegment);
			}
			AudioSource[] audioSources = this._audioSources;
			for (int i = 0; i < audioSources.Length; i++)
			{
				AudioSource source = audioSources[i];
				if (source.isPlaying)
				{
					if (this.fadeOutTime > 0f && !ignoreFade)
					{
						base.StartCoroutine(S13AudioUtil.FadeOut(source, this.fadeOutTime, S13AudioUtil.dB2Lin(this.volume), this.ignoreTimeScale, delegate
						{
							if (this.resumeOnPlay)
							{
								source.Pause();
							}
							else
							{
								source.Stop();
							}
							source.volume = S13AudioUtil.dB2Lin(this.volume);
						}));
					}
					else if (this.resumeOnPlay)
					{
						source.Pause();
					}
					else
					{
						source.Stop();
					}
				}
			}
		}

		// Token: 0x060018AF RID: 6319 RVA: 0x000812B0 File Offset: 0x0007F4B0
		public override void Pause(bool ignoreFadeOut)
		{
			AudioSource source = this._audioSources[this._currentSegment];
			if (source.isPlaying)
			{
				if (this.fadeOutTime > 0f && !ignoreFadeOut)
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
			}
			this._isPaused = true;
		}

		// Token: 0x060018B0 RID: 6320 RVA: 0x00081344 File Offset: 0x0007F544
		public override void Resume()
		{
			if (!this._isPaused)
			{
				Debug.LogWarning(base.name + ": Sound is not paused; cannot resume.", base.gameObject);
				return;
			}
			base.StopAllCoroutines();
			AudioSource audioSource = this._audioSources[this._currentSegment];
			audioSource.UnPause();
			if (this.fadeInTime > 0f)
			{
				base.StartCoroutine(S13AudioUtil.FadeIn(audioSource, this.fadeInTime, S13AudioUtil.dB2Lin(this.volume), this.ignoreTimeScale, null));
			}
			this._isPaused = false;
			if (this.audioEndedHandler != null)
			{
				base.StartCoroutine(this.WaitForAudioEnd());
			}
		}

		// Token: 0x060018B1 RID: 6321 RVA: 0x000813DD File Offset: 0x0007F5DD
		public override void SetClip(AudioClip clip, int slotIndex = 0)
		{
			base.SetClip(clip, slotIndex);
			this.audioSegments[slotIndex] = clip;
		}

		// Token: 0x060018B2 RID: 6322 RVA: 0x000813F0 File Offset: 0x0007F5F0
		public void TransitionToSegment(int toSegment)
		{
			if (this._audioSources[this._currentSegment].isPlaying && this._currentSegment != toSegment)
			{
				if (this.resumeOnPlay)
				{
					this._resumeOnPlay.ResumePosition(this._audioSources[toSegment], toSegment);
					this._resumeOnPlay.SavePosition(this._audioSources[this._currentSegment], this._currentSegment);
				}
				base.StartCoroutine(S13AudioUtil.FadeIn(this._audioSources[toSegment], this.transitionTime, S13AudioUtil.dB2Lin(this.volume), this.ignoreTimeScale, null));
				base.StartCoroutine(S13AudioUtil.FadeOut(this._audioSources[this._currentSegment], this.transitionTime, S13AudioUtil.dB2Lin(this.volume), this.ignoreTimeScale, delegate
				{
					this._currentSegment = toSegment;
				}));
			}
		}

		// Token: 0x060018B3 RID: 6323 RVA: 0x000814EA File Offset: 0x0007F6EA
		private IEnumerator WaitForAudioEnd()
		{
			AudioSource playingAudio = this._audioSources[this._currentSegment];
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

		// Token: 0x04001636 RID: 5686
		public AudioMixerGroup mixerOutput;

		// Token: 0x04001637 RID: 5687
		public AudioClip[] audioSegments;

		// Token: 0x04001638 RID: 5688
		[AudioSlider("Fade-in time (s)", 0f, 60f)]
		public float fadeInTime = 1f;

		// Token: 0x04001639 RID: 5689
		[AudioSlider("Fade-out time (s)", 0f, 60f)]
		public float fadeOutTime = 1f;

		// Token: 0x0400163A RID: 5690
		[AudioSlider("Transition time (s)", 0f, 60f)]
		public float transitionTime = 1f;

		// Token: 0x0400163B RID: 5691
		public bool resumeOnPlay;

		// Token: 0x0400163C RID: 5692
		private int _currentSegment;
	}
}
