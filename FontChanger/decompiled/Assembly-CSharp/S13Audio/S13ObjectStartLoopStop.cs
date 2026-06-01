using System;
using System.Collections;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x02000257 RID: 599
	public class S13ObjectStartLoopStop : S13AudioSource
	{
		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x060018CF RID: 6351 RVA: 0x000820FF File Offset: 0x000802FF
		public override float Length
		{
			get
			{
				return -1f;
			}
		}

		// Token: 0x060018D0 RID: 6352 RVA: 0x00082108 File Offset: 0x00080308
		private void Awake()
		{
			this._audioSources = new AudioSource[3];
			AudioClip[] array = new AudioClip[] { this.startClip, this.loopClip, this.stopClip };
			int num = 0;
			foreach (AudioClip audioClip in array)
			{
				if (this.rolloffTemplate != null)
				{
					GameObject gameObject = base._addAudioSourceChild(string.Format("source{0}", num), this.rolloffTemplate.gameObject);
					this._audioSources[num] = gameObject.GetComponent<AudioSource>();
					this._audioSources[num].outputAudioMixerGroup = this.rolloffTemplate.outputAudioMixerGroup;
				}
				else
				{
					GameObject gameObject = base._addAudioSourceChild(string.Format("source{0}", num), null);
					this._audioSources[num] = gameObject.AddComponent<AudioSource>();
				}
				this._audioSources[num].clip = audioClip;
				this._audioSources[num].loop = false;
				if (this.outputOverride != null)
				{
					this._audioSources[num].outputAudioMixerGroup = this.outputOverride;
				}
				num++;
			}
			this._audioSources[1].loop = true;
			this.UpdateParameters();
		}

		// Token: 0x060018D1 RID: 6353 RVA: 0x00082234 File Offset: 0x00080434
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
			this._isPlaying = true;
			if (this.fadeInTime <= 0f)
			{
				this._audioSources[0].Play();
				double num2 = AudioSettings.dspTime + (double)this._audioSources[0].clip.length;
				this._audioSources[1].PlayScheduled(num2);
				this._audioSources[1].SetScheduledStartTime(num2);
			}
			if (this._isPaused)
			{
				this._isPaused = false;
			}
			if (this.audioEndedHandler != null)
			{
				base.StartCoroutine(this.WaitForAudioEnd());
			}
		}

		// Token: 0x060018D2 RID: 6354 RVA: 0x000822F0 File Offset: 0x000804F0
		public override void Stop(bool ignoreFade)
		{
			base.Stop(ignoreFade);
			this._isPlaying = false;
			if (this.fadeOutTime <= 0f || ignoreFade)
			{
				if (this._audioSources[0].isPlaying)
				{
					this._audioSources[1].Stop();
				}
				else if (this._audioSources[1].isPlaying)
				{
					this._audioSources[1].Stop();
					this._audioSources[2].Play();
				}
				else if (this._audioSources[2].isPlaying)
				{
					this._audioSources[2].Stop();
				}
			}
			if (this._isPaused)
			{
				this._isPaused = false;
			}
		}

		// Token: 0x060018D3 RID: 6355 RVA: 0x00082390 File Offset: 0x00080590
		public override void Pause(bool ignoreFade)
		{
			if (!this._isPlaying)
			{
				return;
			}
			this._isPaused = true;
			int num = 0;
			foreach (AudioSource audioSource in this._audioSources)
			{
				if (audioSource.isPlaying)
				{
					audioSource.Pause();
					this._pausedState = num;
					return;
				}
				num++;
			}
		}

		// Token: 0x060018D4 RID: 6356 RVA: 0x000823E4 File Offset: 0x000805E4
		public override void Resume()
		{
			if (!this._isPaused)
			{
				Debug.LogWarning(base.name + ": Sound is not paused; cannot resume.", base.gameObject);
				return;
			}
			this._isPaused = false;
			switch (this._pausedState)
			{
			case 0:
			{
				double num = AudioSettings.dspTime + (double)this._audioSources[0].clip.length - (double)this._audioSources[0].time;
				this._audioSources[0].UnPause();
				this._audioSources[1].PlayScheduled(num);
				this._audioSources[1].SetScheduledStartTime(num);
				return;
			}
			case 1:
				this._audioSources[1].UnPause();
				return;
			case 2:
				this._audioSources[2].UnPause();
				return;
			default:
				return;
			}
		}

		// Token: 0x060018D5 RID: 6357 RVA: 0x000824A4 File Offset: 0x000806A4
		public override void UpdateParameters()
		{
			base.UpdateParameters();
			AudioSource[] audioSources = this._audioSources;
			for (int i = 0; i < audioSources.Length; i++)
			{
				audioSources[i].velocityUpdateMode = this.velocityUpdateMode;
			}
		}

		// Token: 0x060018D6 RID: 6358 RVA: 0x000824DA File Offset: 0x000806DA
		public override void SetClip(AudioClip clip, int slotIndex = 0)
		{
			base.SetClip(clip, slotIndex);
			if (slotIndex == 0)
			{
				this.startClip = clip;
				return;
			}
			if (slotIndex == 1)
			{
				this.loopClip = clip;
				return;
			}
			if (slotIndex == 2)
			{
				this.stopClip = clip;
			}
		}

		// Token: 0x060018D7 RID: 6359 RVA: 0x00082506 File Offset: 0x00080706
		public override void DrawGizmos()
		{
			if (this.rolloffTemplate != null)
			{
				Gizmos.color = S13AudioSource.DEFAULT_GIZMO_COLOR;
				Gizmos.DrawWireSphere(base.transform.position, this.rolloffTemplate.maxDistance);
			}
		}

		// Token: 0x060018D8 RID: 6360 RVA: 0x0008253B File Offset: 0x0008073B
		private IEnumerator WaitForAudioEnd()
		{
			int clipIndex = 0;
			AudioSource playingAudio = this._audioSources[clipIndex];
			if (playingAudio == null || playingAudio.clip == null)
			{
				yield return null;
			}
			for (;;)
			{
				yield return base.StartCoroutine(S13AudioUtil.RealTimeWaitForSeconds(S13AudioSource.WAIT_FOR_AUDIO_END_UPDATE_FREQUENCY));
				if (playingAudio.timeSamples == 0 || playingAudio.timeSamples >= playingAudio.clip.samples)
				{
					if (clipIndex == this._audioSources.Length - 1)
					{
						break;
					}
					AudioSource[] audioSources = this._audioSources;
					int num = clipIndex + 1;
					clipIndex = num;
					playingAudio = audioSources[num];
				}
			}
			if (this.audioEndedHandler != null)
			{
				this.audioEndedHandler(this);
			}
			yield break;
		}

		// Token: 0x0400165A RID: 5722
		public AudioClip startClip;

		// Token: 0x0400165B RID: 5723
		public AudioClip loopClip;

		// Token: 0x0400165C RID: 5724
		public AudioClip stopClip;

		// Token: 0x0400165D RID: 5725
		public AudioSource rolloffTemplate;

		// Token: 0x0400165E RID: 5726
		public AudioVelocityUpdateMode velocityUpdateMode;

		// Token: 0x0400165F RID: 5727
		[AudioSlider("Fade-in time (s)", 0f, 60f)]
		public float fadeInTime;

		// Token: 0x04001660 RID: 5728
		[AudioSlider("Fade-out time (s)", 0f, 60f)]
		public float fadeOutTime;

		// Token: 0x04001661 RID: 5729
		[AudioSlider("Chance To Play (%)", 0, 100)]
		public int chanceToPlay = 100;

		// Token: 0x04001662 RID: 5730
		private bool _isPlaying;

		// Token: 0x04001663 RID: 5731
		private bool _canPlay = true;

		// Token: 0x04001664 RID: 5732
		private int _pausedState;
	}
}
