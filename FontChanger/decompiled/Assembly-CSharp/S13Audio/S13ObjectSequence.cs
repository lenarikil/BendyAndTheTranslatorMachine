using System;
using System.Collections;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x02000255 RID: 597
	public class S13ObjectSequence : S13AudioSource
	{
		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x060018B5 RID: 6325 RVA: 0x00081524 File Offset: 0x0007F724
		public override float Length
		{
			get
			{
				float num = 0f;
				for (int i = 0; i < this._audioSources.Length; i++)
				{
					num += this._audioSources[i].clip.length + ((i < this.gapTimes.Length) ? this.gapTimes[i] : 0f);
				}
				return num;
			}
		}

		// Token: 0x060018B6 RID: 6326 RVA: 0x0008157C File Offset: 0x0007F77C
		private void Awake()
		{
			this._audioSources = new AudioSource[this.audioClips.Length];
			int num = 0;
			foreach (AudioClip audioClip in this.audioClips)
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
			this.UpdateParameters();
			this._offsetImpl = new S13OffsetImpl((int)(this.offsetTime * (float)this.audioClips[0].frequency));
			this._isSequenceClipPaused = new bool[this.audioClips.Length];
		}

		// Token: 0x060018B7 RID: 6327 RVA: 0x000816BC File Offset: 0x0007F8BC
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
			if (!this.loop && this.fadeInTime <= 0f)
			{
				this._startTime = AudioSettings.dspTime;
				double num2 = this._startTime;
				this._audioSources[0].Play();
				for (int i = 1; i < this._audioSources.Length; i++)
				{
					num2 += (double)this._audioSources[i - 1].clip.length;
					if (i <= this.gapTimes.Length)
					{
						num2 += (double)this.gapTimes[i - 1];
					}
					this._audioSources[i].PlayScheduled(num2);
				}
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

		// Token: 0x060018B8 RID: 6328 RVA: 0x000817B0 File Offset: 0x0007F9B0
		public override void Stop(bool ignoreFade)
		{
			base.Stop(ignoreFade);
			this._isPlaying = false;
			if (!this.loop && (this.fadeOutTime <= 0f || ignoreFade))
			{
				AudioSource[] audioSources = this._audioSources;
				for (int i = 0; i < audioSources.Length; i++)
				{
					audioSources[i].Stop();
				}
			}
			if (this._isPaused)
			{
				this._isPaused = false;
			}
		}

		// Token: 0x060018B9 RID: 6329 RVA: 0x00081810 File Offset: 0x0007FA10
		public override void Pause(bool ignoreFade)
		{
			if (!this._isPlaying)
			{
				return;
			}
			this._isPaused = true;
			if (this.loop)
			{
				if (this.fadeOutTime <= 0f || ignoreFade)
				{
					return;
				}
			}
			else
			{
				this._pausedTime = AudioSettings.dspTime - this._startTime;
				int num = 0;
				foreach (AudioSource audioSource in this._audioSources)
				{
					if (audioSource.isPlaying)
					{
						audioSource.Pause();
						this._isSequenceClipPaused[num] = true;
					}
					else
					{
						this._isSequenceClipPaused[num] = false;
					}
					num++;
				}
			}
		}

		// Token: 0x060018BA RID: 6330 RVA: 0x0008189C File Offset: 0x0007FA9C
		public override void Resume()
		{
			if (!this._isPaused)
			{
				Debug.LogWarning(base.name + ": Sound is not paused; cannot resume.", base.gameObject);
				return;
			}
			this._isPaused = false;
			this._startTime = AudioSettings.dspTime;
			int num = 0;
			double num2 = 0.0;
			double dspTime = AudioSettings.dspTime;
			foreach (AudioSource audioSource in this._audioSources)
			{
				if (this._isSequenceClipPaused[num])
				{
					if (this._pausedTime < num2)
					{
						audioSource.Stop();
						audioSource.PlayScheduled(dspTime + num2 - this._pausedTime);
					}
					else
					{
						audioSource.UnPause();
					}
					float num3 = ((num < this.gapTimes.Length) ? this.gapTimes[num] : 0f);
					num2 += (double)(audioSource.clip.length + num3);
					this._isSequenceClipPaused[num] = false;
				}
				num++;
			}
		}

		// Token: 0x060018BB RID: 6331 RVA: 0x0008198C File Offset: 0x0007FB8C
		public override void UpdateParameters()
		{
			base.UpdateParameters();
			AudioSource[] audioSources = this._audioSources;
			for (int i = 0; i < audioSources.Length; i++)
			{
				audioSources[i].velocityUpdateMode = this.velocityUpdateMode;
			}
		}

		// Token: 0x060018BC RID: 6332 RVA: 0x000819C2 File Offset: 0x0007FBC2
		public override void SetClip(AudioClip clip, int slotIndex = 0)
		{
			base.SetClip(clip, slotIndex);
			this.audioClips[slotIndex] = clip;
		}

		// Token: 0x060018BD RID: 6333 RVA: 0x000819D5 File Offset: 0x0007FBD5
		public override void DrawGizmos()
		{
			if (this.rolloffTemplate != null)
			{
				Gizmos.color = S13AudioSource.DEFAULT_GIZMO_COLOR;
				Gizmos.DrawWireSphere(base.transform.position, this.rolloffTemplate.maxDistance);
			}
		}

		// Token: 0x060018BE RID: 6334 RVA: 0x00081A0A File Offset: 0x0007FC0A
		private IEnumerator WaitForAudioEnd()
		{
			int sequenceIndex = 0;
			AudioSource playingAudio = this._audioSources[sequenceIndex];
			if (playingAudio == null || playingAudio.clip == null)
			{
				yield return null;
			}
			for (;;)
			{
				yield return base.StartCoroutine(S13AudioUtil.RealTimeWaitForSeconds(S13AudioSource.WAIT_FOR_AUDIO_END_UPDATE_FREQUENCY));
				if (playingAudio.timeSamples == 0 || playingAudio.timeSamples >= playingAudio.clip.samples)
				{
					if (sequenceIndex == this._audioSources.Length - 1)
					{
						break;
					}
					AudioSource[] audioSources = this._audioSources;
					int num = sequenceIndex + 1;
					sequenceIndex = num;
					playingAudio = audioSources[num];
				}
			}
			if (this.audioEndedHandler != null)
			{
				this.audioEndedHandler(this);
			}
			yield break;
		}

		// Token: 0x0400163D RID: 5693
		public AudioClip[] audioClips;

		// Token: 0x0400163E RID: 5694
		public float[] gapTimes;

		// Token: 0x0400163F RID: 5695
		public AudioSource rolloffTemplate;

		// Token: 0x04001640 RID: 5696
		public AudioVelocityUpdateMode velocityUpdateMode;

		// Token: 0x04001641 RID: 5697
		[AudioSlider("Fade-in time (s)", 0f, 60f)]
		public float fadeInTime;

		// Token: 0x04001642 RID: 5698
		[AudioSlider("Fade-out time (s)", 0f, 60f)]
		public float fadeOutTime;

		// Token: 0x04001643 RID: 5699
		[AudioSlider("Chance To Play (%)", 0, 100)]
		public int chanceToPlay = 100;

		// Token: 0x04001644 RID: 5700
		private bool _isPlaying;

		// Token: 0x04001645 RID: 5701
		private bool _canPlay = true;

		// Token: 0x04001646 RID: 5702
		private double _startTime;

		// Token: 0x04001647 RID: 5703
		private double _pausedTime;

		// Token: 0x04001648 RID: 5704
		private bool[] _isSequenceClipPaused;
	}
}
