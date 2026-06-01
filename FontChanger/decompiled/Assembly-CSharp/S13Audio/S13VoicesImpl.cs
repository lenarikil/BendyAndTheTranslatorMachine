using System;
using System.Collections.Generic;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x02000251 RID: 593
	public class S13VoicesImpl
	{
		// Token: 0x170001AC RID: 428
		// (get) Token: 0x0600187D RID: 6269 RVA: 0x0007FCAC File Offset: 0x0007DEAC
		// (set) Token: 0x0600187E RID: 6270 RVA: 0x0007FCB4 File Offset: 0x0007DEB4
		public VoiceMode VoiceMode { get; set; }

		// Token: 0x0600187F RID: 6271 RVA: 0x0007FCBD File Offset: 0x0007DEBD
		public S13VoicesImpl(VoiceMode voiceMode, AudioSource[] audioSources, int maxVoices)
		{
			this._audioSources = audioSources;
			this.VoiceMode = voiceMode;
			this._maxVoices = maxVoices;
			this._clipVoices = Mathf.CeilToInt((float)maxVoices / (float)audioSources.Length);
			this._activeSounds = new List<AudioSource>(maxVoices);
		}

		// Token: 0x06001880 RID: 6272 RVA: 0x0007FCF8 File Offset: 0x0007DEF8
		public void Play(int soundIndex, S13VoicesImpl.PlayDelegate play)
		{
			if (this._audioSources == null || this._audioSources.Length == 0)
			{
				Debug.LogWarning("VoicesImpl: Reference to audio sources is null or empty; cannot play.");
				return;
			}
			VoiceMode voiceMode = this.VoiceMode;
			if (voiceMode == VoiceMode.KillOld)
			{
				if (this._activeSounds.Count >= this._maxVoices)
				{
					AudioSource audioSource = this._activeSounds[0];
					this._activeSounds.RemoveAt(0);
					audioSource.Stop();
				}
				int num = soundIndex * this._clipVoices + Mathf.FloorToInt((float)(this._activeSounds.Count / this._audioSources.Length));
				play(num);
				this._activeSounds.Add(this._audioSources[num]);
				return;
			}
			if (voiceMode != VoiceMode.IgnoreNew)
			{
				return;
			}
			if (this._activeSounds.Count < this._maxVoices)
			{
				int num = soundIndex * this._clipVoices + Mathf.FloorToInt((float)(this._activeSounds.Count / this._audioSources.Length));
				play(num);
				this._activeSounds.Add(this._audioSources[num]);
			}
		}

		// Token: 0x06001881 RID: 6273 RVA: 0x0007FDF0 File Offset: 0x0007DFF0
		public void Update()
		{
			for (int i = 0; i < this._activeSounds.Count; i++)
			{
				if (!this._activeSounds[i].isPlaying)
				{
					this._activeSounds.RemoveAt(i);
				}
			}
		}

		// Token: 0x06001882 RID: 6274 RVA: 0x0007FE34 File Offset: 0x0007E034
		private void LogActiveSounds()
		{
			Debug.Log("** Active sounds list:");
			foreach (AudioSource audioSource in this._activeSounds)
			{
				Debug.Log(audioSource.name + " at index " + this._activeSounds.IndexOf(audioSource).ToString());
			}
		}

		// Token: 0x0400160C RID: 5644
		private AudioSource[] _audioSources;

		// Token: 0x0400160D RID: 5645
		private List<AudioSource> _activeSounds;

		// Token: 0x0400160E RID: 5646
		private int _maxVoices;

		// Token: 0x0400160F RID: 5647
		private int _clipVoices;

		// Token: 0x020005C4 RID: 1476
		// (Invoke) Token: 0x06002BBE RID: 11198
		public delegate void PlayDelegate(int voiceIndex);
	}
}
