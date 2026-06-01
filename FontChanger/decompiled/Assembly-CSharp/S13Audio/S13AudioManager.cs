using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

namespace S13Audio
{
	// Token: 0x0200025B RID: 603
	public class S13AudioManager : MonoBehaviour
	{
		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06001A30 RID: 6704 RVA: 0x0008695D File Offset: 0x00084B5D
		public static S13AudioManager Instance
		{
			get
			{
				return S13AudioManager._instance;
			}
		}

		// Token: 0x06001A31 RID: 6705 RVA: 0x00086964 File Offset: 0x00084B64
		private void Awake()
		{
			if (S13AudioManager._instance != null)
			{
				Debug.LogWarning(base.name + ": Another singleton instance found in scene. Destroying...");
				Object.Destroy(base.gameObject);
				Object.Destroy(this);
				base.enabled = false;
				base.gameObject.SetActive(false);
				return;
			}
			S13AudioManager._instance = this;
			Object.DontDestroyOnLoad(base.gameObject);
			this.LoadSoundBanksInScene();
			this.audioEvents = base.GetComponent<S13AudioEvents>();
			if (this.audioEvents == null)
			{
				Debug.LogWarning(base.name + ": Reference to AudioEvents not found.");
			}
			if (this.mixerAssets.Length < 1)
			{
				Debug.LogWarning("S13AudioManager missing explicit references to mixer assets, resource load methods will increase load times significantly");
				this.mixerAssets = Resources.LoadAll("", typeof(AudioMixer)) as AudioMixer[];
			}
			string text = "";
			foreach (AudioMixer audioMixer in this.mixerAssets)
			{
				if (audioMixer != null)
				{
					this._mixers.Add(audioMixer.name, audioMixer);
					text = text + audioMixer.name + ", ";
				}
			}
			Debug.Log(string.Concat(new string[]
			{
				base.name,
				": Loaded ",
				this._mixers.Count.ToString(),
				" mixers: ",
				text
			}));
		}

		// Token: 0x06001A32 RID: 6706 RVA: 0x00086AC1 File Offset: 0x00084CC1
		private void OnEnable()
		{
			SceneManager.sceneLoaded += this.OnLevelFinishedLoading;
		}

		// Token: 0x06001A33 RID: 6707 RVA: 0x00086AD4 File Offset: 0x00084CD4
		private void OnDisable()
		{
			SceneManager.sceneLoaded -= this.OnLevelFinishedLoading;
		}

		// Token: 0x06001A34 RID: 6708 RVA: 0x00086AE7 File Offset: 0x00084CE7
		private void Start()
		{
			if (this.debugMode && this.debugScreenMode)
			{
				GameObject gameObject = new GameObject("debug");
				gameObject.AddComponent<S13AudioManagerDebug>();
				gameObject.transform.parent = base.transform;
			}
		}

		// Token: 0x06001A35 RID: 6709 RVA: 0x00086B1A File Offset: 0x00084D1A
		public void OnLevelFinishedLoading(Scene scene, LoadSceneMode mode)
		{
			this.LoadSoundBanksInScene();
		}

		// Token: 0x06001A36 RID: 6710 RVA: 0x00086B22 File Offset: 0x00084D22
		public void SetSoundBank(string bankName)
		{
		}

		// Token: 0x06001A37 RID: 6711 RVA: 0x00086B24 File Offset: 0x00084D24
		public void LoadSoundBank(string bankName)
		{
			if (this._loadedSoundBanks.ContainsKey(bankName))
			{
				Debug.LogError(base.name + ": Cannot load sound bank '" + bankName + "' because it is already loaded.");
				return;
			}
			GameObject gameObject = Resources.Load<GameObject>(bankName);
			if (gameObject != null)
			{
				GameObject gameObject2 = Object.Instantiate<GameObject>(gameObject);
				gameObject2.name = bankName;
				this._loadedSoundBanks.Add(bankName, gameObject2.GetComponent<S13SoundBank>());
				return;
			}
			Debug.LogError(base.name + ": Error loading sound bank '" + bankName + "'. Could not locate in Resources.");
		}

		// Token: 0x06001A38 RID: 6712 RVA: 0x00086BA8 File Offset: 0x00084DA8
		public void UnloadSoundBank(string bankName)
		{
			if (!this._loadedSoundBanks.ContainsKey(bankName))
			{
				Debug.LogWarning(base.name + ": Cannot unload sound bank '" + bankName + "' because it is not loaded.");
				return;
			}
			GameObject gameObject = GameObject.Find(bankName);
			if (gameObject != null)
			{
				this._loadedSoundBanks.Remove(bankName);
				Object.Destroy(gameObject);
				Resources.UnloadUnusedAssets();
				return;
			}
			this._loadedSoundBanks.Remove(bankName);
			Debug.Log(base.name + ": Removed sound bank '" + bankName + "' from loaded sound banks, but its GameObject has already been destroyed.");
		}

		// Token: 0x06001A39 RID: 6713 RVA: 0x00086C34 File Offset: 0x00084E34
		public void UnloadAllSoundBanks()
		{
			if (this._loadedSoundBanks.Count < 1)
			{
				Debug.Log("UnloadAllSoundBanks() cancelled. There are no sound banks to unload", base.gameObject);
				return;
			}
			foreach (string text in new List<string>(this._loadedSoundBanks.Keys))
			{
				if (this._loadedSoundBanks.ContainsKey(text))
				{
					this.UnloadSoundBank(text);
				}
			}
		}

		// Token: 0x06001A3A RID: 6714 RVA: 0x00086CC0 File Offset: 0x00084EC0
		public void PruneIDFromSoundBank(string soundIdToRemove)
		{
			foreach (KeyValuePair<string, S13SoundBank> keyValuePair in this._loadedSoundBanks)
			{
				this.m_keysList.Clear();
				this.m_keysList.AddRange(keyValuePair.Value.SoundIDs);
				using (List<string>.Enumerator enumerator2 = this.m_keysList.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (enumerator2.Current == soundIdToRemove)
						{
							keyValuePair.Value.RemoveSoundFromBank(soundIdToRemove);
						}
					}
				}
			}
		}

		// Token: 0x06001A3B RID: 6715 RVA: 0x00086D80 File Offset: 0x00084F80
		public void PlayAudio(string soundId)
		{
			S13AudioSource audioInSoundBanks = this.GetAudioInSoundBanks(soundId);
			if (audioInSoundBanks != null)
			{
				audioInSoundBanks.Play();
			}
		}

		// Token: 0x06001A3C RID: 6716 RVA: 0x00086DA4 File Offset: 0x00084FA4
		public void PlayAudio(string soundId, float duration)
		{
			S13AudioSource audioInSoundBanks = this.GetAudioInSoundBanks(soundId);
			if (audioInSoundBanks != null)
			{
				audioInSoundBanks.Play(duration);
			}
		}

		// Token: 0x06001A3D RID: 6717 RVA: 0x00086DCC File Offset: 0x00084FCC
		public void PlayAudioDelayed(string soundId, float delayTime)
		{
			S13AudioSource audioInSoundBanks = this.GetAudioInSoundBanks(soundId);
			if (audioInSoundBanks != null)
			{
				audioInSoundBanks.PlayDelayed(delayTime);
			}
		}

		// Token: 0x06001A3E RID: 6718 RVA: 0x00086DF4 File Offset: 0x00084FF4
		public void StopAudio(string soundId, bool ignoreFade = false)
		{
			S13AudioSource audioInSoundBanks = this.GetAudioInSoundBanks(soundId);
			if (audioInSoundBanks != null)
			{
				audioInSoundBanks.Stop(ignoreFade);
			}
		}

		// Token: 0x06001A3F RID: 6719 RVA: 0x00086E1C File Offset: 0x0008501C
		public void StopAudioDelayed(string soundId, float delayTime, bool ignoreFade = false)
		{
			S13AudioSource audioInSoundBanks = this.GetAudioInSoundBanks(soundId);
			if (audioInSoundBanks != null)
			{
				audioInSoundBanks.StopDelayed(delayTime, ignoreFade);
			}
		}

		// Token: 0x06001A40 RID: 6720 RVA: 0x00086E44 File Offset: 0x00085044
		public void StopAllAudio(bool ignoreFade = false)
		{
			foreach (string text in this.masterSoundBank.SoundIDs)
			{
				try
				{
					this.masterSoundBank[text].Stop(ignoreFade);
				}
				catch (Exception ex)
				{
					Debug.Log("Trying to stop " + text + " threw an error: " + ex.ToString());
				}
			}
			foreach (KeyValuePair<string, S13SoundBank> keyValuePair in this._loadedSoundBanks)
			{
				foreach (string text2 in keyValuePair.Value.SoundIDs)
				{
					try
					{
						keyValuePair.Value[text2].Stop(ignoreFade);
					}
					catch (Exception ex2)
					{
						Debug.Log("Trying to stop " + text2 + " threw an error: " + ex2.ToString());
					}
				}
			}
		}

		// Token: 0x06001A41 RID: 6721 RVA: 0x00086F94 File Offset: 0x00085194
		public void PauseAudio(string soundId, bool ignoreFade = false)
		{
			S13AudioSource audioInSoundBanks = this.GetAudioInSoundBanks(soundId);
			if (audioInSoundBanks != null && audioInSoundBanks.gamePauseEnabled)
			{
				audioInSoundBanks.Pause(ignoreFade);
			}
		}

		// Token: 0x06001A42 RID: 6722 RVA: 0x00086FC4 File Offset: 0x000851C4
		public void ResumeAudio(string soundId)
		{
			S13AudioSource audioInSoundBanks = this.GetAudioInSoundBanks(soundId);
			if (audioInSoundBanks != null && audioInSoundBanks.gamePauseEnabled)
			{
				audioInSoundBanks.Resume();
			}
		}

		// Token: 0x06001A43 RID: 6723 RVA: 0x00086FF0 File Offset: 0x000851F0
		public bool IsAudioPlaying(string soundId)
		{
			return this.GetAudioInSoundBanks(soundId).IsPlaying;
		}

		// Token: 0x06001A44 RID: 6724 RVA: 0x00087000 File Offset: 0x00085200
		public void InvokeEvent(string eventName, float delayTime = 0f)
		{
			if (this.audioEvents != null)
			{
				this.audioEvents.Invoke(eventName, delayTime);
				if (this.debugMode)
				{
					Debug.Log(string.Concat(new string[]
					{
						base.name,
						": InvokeEvent '",
						eventName,
						"' with delay ",
						delayTime.ToString()
					}));
					return;
				}
			}
			else
			{
				Debug.LogError(base.name + ": No reference to AudioEvents; could not invoke event '" + eventName + "'.");
			}
		}

		// Token: 0x06001A45 RID: 6725 RVA: 0x00087084 File Offset: 0x00085284
		public void SetMutingForAudioGroup(bool muting, S13AudioGroup group)
		{
			foreach (string text in this.masterSoundBank.SoundIDs)
			{
				S13AudioSource s13AudioSource = this.masterSoundBank[text];
				if (s13AudioSource.group == group)
				{
					s13AudioSource.SetMuting(muting);
				}
			}
			foreach (KeyValuePair<string, S13SoundBank> keyValuePair in this._loadedSoundBanks)
			{
				foreach (string text2 in keyValuePair.Value.SoundIDs)
				{
					S13AudioSource s13AudioSource2 = keyValuePair.Value[text2];
					if (s13AudioSource2.group == group)
					{
						s13AudioSource2.SetMuting(muting);
					}
				}
			}
		}

		// Token: 0x06001A46 RID: 6726 RVA: 0x00087194 File Offset: 0x00085394
		public void ToSnapshot(string mixerName, string snapshotName, float time)
		{
			AudioMixer audioMixer = this._mixers[mixerName];
			if (!(audioMixer != null))
			{
				Debug.LogError(string.Concat(new string[] { base.name, ": Error transitioning to snapshot '", snapshotName, "' because the mixer '", mixerName, "' was not found." }));
				return;
			}
			AudioMixerSnapshot audioMixerSnapshot = audioMixer.FindSnapshot(snapshotName);
			if (audioMixerSnapshot != null)
			{
				if (time > 0f && Time.timeScale == 0f)
				{
					Debug.LogWarning(base.name + ": Transition time to snapshot " + snapshotName + " is > 0 with a time scale of 0.");
				}
				audioMixerSnapshot.TransitionTo(time);
				return;
			}
			Debug.LogError(base.name + ": Cannot transition to snapshot. No snapshot named '" + snapshotName + "' in master mixer.");
		}

		// Token: 0x06001A47 RID: 6727 RVA: 0x00087254 File Offset: 0x00085454
		public void BlendSnapshots(string mixerName, string[] snapshotNames, float[] weights, float time)
		{
			if (snapshotNames.Length != weights.Length)
			{
				Debug.LogError(base.name + ": Each snapshot in blending must have a corresponding weight value. Length of arrays not equal.");
				return;
			}
			AudioMixer audioMixer = this._mixers[mixerName];
			if (audioMixer != null)
			{
				AudioMixerSnapshot[] array = new AudioMixerSnapshot[snapshotNames.Length];
				int num = 0;
				foreach (string text in snapshotNames)
				{
					AudioMixerSnapshot audioMixerSnapshot = audioMixer.FindSnapshot(text);
					if (audioMixerSnapshot != null)
					{
						array[num++] = audioMixerSnapshot;
					}
					else
					{
						Debug.LogError(string.Concat(new string[] { text, ": Snapshot named '", text, "' not found in mixer '", mixerName, "'." }));
					}
				}
				audioMixer.TransitionToSnapshots(array, weights, time);
				return;
			}
			Debug.LogError(base.name + ": Mixer '" + mixerName + "' was not found.");
		}

		// Token: 0x06001A48 RID: 6728 RVA: 0x00087338 File Offset: 0x00085538
		public void SetMixerProperty(string mixerName, string propName, float value)
		{
			AudioMixer audioMixer = this._mixers[mixerName];
			if (audioMixer != null)
			{
				if (!audioMixer.SetFloat(propName, value))
				{
					Debug.LogError(base.name + ": Failed to set mixer property '" + propName + "' because it is either not exposed, or snapshots are editing.");
					return;
				}
				if (!this._modifiedMixerProperties.Contains(propName))
				{
					this._modifiedMixerProperties.Add(propName);
					return;
				}
			}
			else
			{
				Debug.LogError(string.Concat(new string[] { base.name, ": Error setting mixer property '", propName, "' because the mixer '", mixerName, "' was not found." }));
			}
		}

		// Token: 0x06001A49 RID: 6729 RVA: 0x000873D8 File Offset: 0x000855D8
		public void LerpMixerProperty(string mixerName, string propName, float targetValue, float time, bool ignoreTimeScale = false)
		{
			AudioMixer mixer = this._mixers[mixerName];
			if (mixer != null)
			{
				float num;
				if (!mixer.GetFloat(propName, out num))
				{
					Debug.LogError(base.name + ": Failed to lerp mixer property '" + propName + "' because it is either not exposed, or snapshots are editing.");
					return;
				}
				base.StartCoroutine(this.LerpMixerValue(mixer, propName, num, targetValue, time, ignoreTimeScale, delegate
				{
					mixer.SetFloat(propName, targetValue);
				}));
				if (!this._modifiedMixerProperties.Contains(propName))
				{
					this._modifiedMixerProperties.Add(propName);
					return;
				}
			}
			else
			{
				Debug.LogError(string.Concat(new string[] { base.name, ": Error lerping mixer property '", propName, "' because the mixer '", mixerName, "' was not found." }));
			}
		}

		// Token: 0x06001A4A RID: 6730 RVA: 0x000874E8 File Offset: 0x000856E8
		public void ClearMixerProperty(string mixerName, string propName)
		{
			AudioMixer audioMixer = this._mixers[mixerName];
			if (audioMixer != null)
			{
				if (!audioMixer.ClearFloat(propName))
				{
					Debug.LogError(base.name + ": Failed to clear mixer property '" + propName + "' because it is either not exposed, or snapshots are editing.");
					return;
				}
				if (this._modifiedMixerProperties.Contains(propName))
				{
					this._modifiedMixerProperties.Remove(propName);
					return;
				}
			}
			else
			{
				Debug.LogError(string.Concat(new string[] { base.name, ": Error clearing mixer property '", propName, "' because the mixer '", mixerName, "' was not found." }));
			}
		}

		// Token: 0x06001A4B RID: 6731 RVA: 0x00087588 File Offset: 0x00085788
		public void ClearAllMixerProperties(string mixerName)
		{
			AudioMixer audioMixer = this._mixers[mixerName];
			if (audioMixer != null)
			{
				foreach (string text in this._modifiedMixerProperties)
				{
					if (!audioMixer.ClearFloat(text))
					{
						Debug.LogError(base.name + ": Failed to clear mixer property '" + text + "' because it is either not exposed, or snapshots are editing.");
					}
				}
				this._modifiedMixerProperties.Clear();
				return;
			}
			Debug.LogError(base.name + ": Error clearing all mixer properties because the mixer '" + mixerName + "' was not found.");
		}

		// Token: 0x06001A4C RID: 6732 RVA: 0x00087638 File Offset: 0x00085838
		public static void VOPlay(AudioClip clip, S13AudioSource.AudioEndedHandler handler = null)
		{
		}

		// Token: 0x06001A4D RID: 6733 RVA: 0x0008763A File Offset: 0x0008583A
		public static void VOStop()
		{
		}

		// Token: 0x06001A4E RID: 6734 RVA: 0x0008763C File Offset: 0x0008583C
		public static void VOStopAll()
		{
		}

		// Token: 0x06001A4F RID: 6735 RVA: 0x00087640 File Offset: 0x00085840
		private void LoadSoundBanksInScene()
		{
			S13SoundBank[] array = Object.FindObjectsOfType<S13SoundBank>();
			int num = 0;
			foreach (S13SoundBank s13SoundBank in array)
			{
				if (s13SoundBank != this.masterSoundBank)
				{
					if (this._loadedSoundBanks.ContainsKey(s13SoundBank.gameObject.name))
					{
						this._loadedSoundBanks[s13SoundBank.gameObject.name] = s13SoundBank;
					}
					else
					{
						this._loadedSoundBanks.Add(s13SoundBank.gameObject.name, s13SoundBank);
					}
					num++;
					Debug.Log(base.name + ": Loaded sound bank '" + s13SoundBank.gameObject.name + "'.");
				}
			}
			Debug.Log(string.Concat(new string[]
			{
				base.name,
				": Loaded ",
				num.ToString(),
				" sound banks. Total sound banks loaded: ",
				this._loadedSoundBanks.Count.ToString()
			}));
		}

		// Token: 0x06001A50 RID: 6736 RVA: 0x00087738 File Offset: 0x00085938
		private S13AudioSource GetAudioInSoundBanks(string soundId)
		{
			S13AudioSource s13AudioSource = null;
			foreach (KeyValuePair<string, S13SoundBank> keyValuePair in this._loadedSoundBanks)
			{
				s13AudioSource = keyValuePair.Value[soundId];
				if (s13AudioSource)
				{
					break;
				}
			}
			if (s13AudioSource == null)
			{
				s13AudioSource = this.masterSoundBank[soundId];
			}
			if (s13AudioSource == null)
			{
				Debug.LogError(base.name + ": Could not find audio with name '" + soundId + "' in either the current sound bank or the master sound bank.", base.gameObject);
			}
			return s13AudioSource;
		}

		// Token: 0x06001A51 RID: 6737 RVA: 0x000877E0 File Offset: 0x000859E0
		private IEnumerator LerpMixerValue(AudioMixer mixer, string propName, float fromValue, float toValue, float time, bool ignoreTimeScale, S13AudioUtil.FadeInOutDelegate completionHandler = null)
		{
			float timeElapsed = 0f;
			float lastTime = Time.realtimeSinceStartup;
			while (timeElapsed < time)
			{
				float num = timeElapsed / time;
				mixer.SetFloat(propName, Mathf.Lerp(fromValue, toValue, num));
				if (ignoreTimeScale)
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
			if (completionHandler != null)
			{
				completionHandler();
			}
			yield break;
		}

		// Token: 0x06001A52 RID: 6738 RVA: 0x0008781D File Offset: 0x00085A1D
		private static void OnVOAudioComplete(S13AudioSource audioSource)
		{
		}

		// Token: 0x0400166D RID: 5741
		private static S13AudioManager _instance;

		// Token: 0x0400166E RID: 5742
		public S13SoundBank masterSoundBank;

		// Token: 0x0400166F RID: 5743
		public S13AudioEvents audioEvents;

		// Token: 0x04001670 RID: 5744
		public bool debugMode;

		// Token: 0x04001671 RID: 5745
		public AudioMixer[] mixerAssets;

		// Token: 0x04001672 RID: 5746
		public bool debugScreenMode;

		// Token: 0x04001673 RID: 5747
		private Dictionary<string, S13SoundBank> _loadedSoundBanks = new Dictionary<string, S13SoundBank>();

		// Token: 0x04001674 RID: 5748
		private Dictionary<string, AudioMixer> _mixers = new Dictionary<string, AudioMixer>();

		// Token: 0x04001675 RID: 5749
		private List<string> _modifiedMixerProperties = new List<string>();

		// Token: 0x04001676 RID: 5750
		private List<string> m_keysList = new List<string>();
	}
}
