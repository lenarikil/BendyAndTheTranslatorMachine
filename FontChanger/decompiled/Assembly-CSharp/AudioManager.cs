using System;
using System.Collections.Generic;
using TMG.Core;
using UnityEngine;
using UnityEngine.Audio;

// Token: 0x020001AB RID: 427
public class AudioManager : TMGMonoBehaviour
{
	// Token: 0x1700015E RID: 350
	// (get) Token: 0x06001283 RID: 4739 RVA: 0x00066E2F File Offset: 0x0006502F
	// (set) Token: 0x06001284 RID: 4740 RVA: 0x00066E37 File Offset: 0x00065037
	public Transform AudioManagerParent { get; private set; }

	// Token: 0x1700015F RID: 351
	// (get) Token: 0x06001285 RID: 4741 RVA: 0x00066E40 File Offset: 0x00065040
	// (set) Token: 0x06001286 RID: 4742 RVA: 0x00066E48 File Offset: 0x00065048
	public Transform PooledAudioObjectsParent { get; private set; }

	// Token: 0x17000160 RID: 352
	// (get) Token: 0x06001287 RID: 4743 RVA: 0x00066E51 File Offset: 0x00065051
	// (set) Token: 0x06001288 RID: 4744 RVA: 0x00066E59 File Offset: 0x00065059
	public Transform Ambience { get; private set; }

	// Token: 0x17000161 RID: 353
	// (get) Token: 0x06001289 RID: 4745 RVA: 0x00066E62 File Offset: 0x00065062
	// (set) Token: 0x0600128A RID: 4746 RVA: 0x00066E6A File Offset: 0x0006506A
	public Transform SoundEffects { get; private set; }

	// Token: 0x17000162 RID: 354
	// (get) Token: 0x0600128B RID: 4747 RVA: 0x00066E73 File Offset: 0x00065073
	// (set) Token: 0x0600128C RID: 4748 RVA: 0x00066E7B File Offset: 0x0006507B
	public Transform Music { get; private set; }

	// Token: 0x17000163 RID: 355
	// (get) Token: 0x0600128D RID: 4749 RVA: 0x00066E84 File Offset: 0x00065084
	// (set) Token: 0x0600128E RID: 4750 RVA: 0x00066E8C File Offset: 0x0006508C
	public Transform Dialogue { get; private set; }

	// Token: 0x17000164 RID: 356
	// (get) Token: 0x0600128F RID: 4751 RVA: 0x00066E95 File Offset: 0x00065095
	// (set) Token: 0x06001290 RID: 4752 RVA: 0x00066E9D File Offset: 0x0006509D
	public AudioListener AudioListener { get; private set; }

	// Token: 0x17000165 RID: 357
	// (get) Token: 0x06001291 RID: 4753 RVA: 0x00066EA6 File Offset: 0x000650A6
	// (set) Token: 0x06001292 RID: 4754 RVA: 0x00066EAE File Offset: 0x000650AE
	public AudioMixer AudioMixer { get; private set; }

	// Token: 0x06001293 RID: 4755 RVA: 0x00066EB8 File Offset: 0x000650B8
	public static AudioManager Create()
	{
		AudioManager audioManager = new GameObject("[Audio Manager]").AddComponent<AudioManager>();
		audioManager.AudioManagerParent = audioManager.transform;
		Object.DontDestroyOnLoad(audioManager.gameObject);
		audioManager.AudioListener = audioManager.gameObject.AddComponent<AudioListener>();
		audioManager.AudioMixer = GameManager.Instance.AssetManager.GetAsset<AudioMixer>("GamePlay/Audio/TMGAudioMixer");
		audioManager.PooledAudioObjectsParent = new GameObject("[Pooled Audio Objects]").transform;
		audioManager.PooledAudioObjectsParent.SetParent(audioManager.AudioManagerParent);
		audioManager.Ambience = new GameObject("[Ambience]").transform;
		audioManager.Ambience.SetParent(audioManager.AudioManagerParent);
		audioManager.SoundEffects = new GameObject("[Sound Effects]").transform;
		audioManager.SoundEffects.SetParent(audioManager.AudioManagerParent);
		audioManager.Music = new GameObject("[Music]").transform;
		audioManager.Music.SetParent(audioManager.AudioManagerParent);
		audioManager.Dialogue = new GameObject("[Dialogue]").transform;
		audioManager.Dialogue.SetParent(audioManager.AudioManagerParent);
		return audioManager;
	}

	// Token: 0x06001294 RID: 4756 RVA: 0x00066FD6 File Offset: 0x000651D6
	private void FixedUpdate()
	{
		this.CheckDialogueQueue();
		this.CheckSoundEffectQueue();
		this.CheckForPooling();
	}

	// Token: 0x06001295 RID: 4757 RVA: 0x00066FEA File Offset: 0x000651EA
	public void ListenerSetActive(bool active)
	{
		this.AudioListener.enabled = active;
	}

	// Token: 0x06001296 RID: 4758 RVA: 0x00066FF8 File Offset: 0x000651F8
	private void CheckForPooling()
	{
		if (this.m_UsedAudioObjects.Count > 0)
		{
			for (int i = 0; i < this.m_UsedAudioObjects.Count; i++)
			{
				this.SendToPool(this.m_UsedAudioObjects[i]);
			}
			this.m_UsedAudioObjects.Clear();
		}
		if (this.m_UsedAudioObjects2D.Count > 0)
		{
			for (int j = 0; j < this.m_UsedAudioObjects2D.Count; j++)
			{
				this.SendToPool2D(this.m_UsedAudioObjects2D[j]);
			}
			this.m_UsedAudioObjects2D.Clear();
		}
	}

	// Token: 0x06001297 RID: 4759 RVA: 0x00067088 File Offset: 0x00065288
	private void CheckDialogueQueue()
	{
		if (this.m_DialogueQueue.Count <= 0)
		{
			return;
		}
		this.m_DialogueTimer += Time.deltaTime;
		if (this.m_DialogueTimer >= this.m_DialogueLength)
		{
			this.m_DialogueLength = 0f;
			this.m_DialogueTimer = 0f;
			this.m_ActiveDialogue = this.m_DialogueQueue[0];
			this.m_DialogueLength = this.m_ActiveDialogue.AudioClip.length - Time.fixedDeltaTime;
			this.m_DialogueQueue.RemoveAt(0);
			this.m_ActiveDialogue.IsQueued = false;
			this.m_ActiveDialogue.Play();
			this.m_ActiveDialogue.OnComplete += this.HandleActiveDialogueOnComplete;
		}
	}

	// Token: 0x06001298 RID: 4760 RVA: 0x00067144 File Offset: 0x00065344
	private void HandleActiveDialogueOnComplete(object sender, EventArgs e)
	{
		AudioObject audioObject = (AudioObject)sender;
		if (audioObject == null)
		{
			return;
		}
		audioObject.OnComplete -= this.HandleActiveDialogueOnComplete;
		if (this.m_DialogueQueue.Count <= 0)
		{
			this.m_ActiveDialogue = null;
			this.m_DialogueLength = 0f;
		}
	}

	// Token: 0x06001299 RID: 4761 RVA: 0x00067194 File Offset: 0x00065394
	private void CheckSoundEffectQueue()
	{
		if (this.m_SoundEffectsQueue.Count <= 0)
		{
			return;
		}
		this.m_SoundEffectTimer += Time.deltaTime;
		if (this.m_SoundEffectTimer >= this.m_SoundEffectLength)
		{
			this.m_SoundEffectLength = 0f;
			this.m_SoundEffectTimer = 0f;
			AudioObject audioObject = this.m_SoundEffectsQueue[0];
			this.m_SoundEffectLength = ((this.m_SoundEffectsQueue.Count <= 0) ? 0f : audioObject.AudioClip.length);
			this.m_SoundEffectsQueue.RemoveAt(0);
			audioObject.IsQueued = false;
			audioObject.Play();
		}
	}

	// Token: 0x0600129A RID: 4762 RVA: 0x00067234 File Offset: 0x00065434
	public AudioObject PlayAtPosition(string _clipKey, Vector3 position, AudioObjectType audioType = AudioObjectType.SOUND_EFFECT, int _loops = 0, bool isQueued = false, Transform parent = null)
	{
		AudioClip asset = GameManager.Instance.AssetManager.GetAsset<AudioClip>(_clipKey);
		return this.PlayAtPosition(asset, position, audioType, _loops, isQueued, parent);
	}

	// Token: 0x0600129B RID: 4763 RVA: 0x00067264 File Offset: 0x00065464
	public AudioObject PlayAtPosition(AudioClip _clip, Vector3 position, AudioObjectType audioType = AudioObjectType.SOUND_EFFECT, int _loops = 0, bool isQueued = false, Transform parent = null)
	{
		AudioObject fromPool = this.GetFromPool();
		if (!fromPool.AudioSource)
		{
			fromPool.Dispose();
			return this.PlayAtPosition(_clip, position, audioType, _loops, isQueued, parent);
		}
		fromPool.AudioClip = _clip;
		fromPool.Loops = _loops;
		fromPool.AudioSource.loop = _loops == -1;
		fromPool.WorldPosition = position;
		fromPool.IsQueued = isQueued;
		fromPool.Parent = parent;
		fromPool.OnComplete += this.HandleAudioOnComplete;
		if (parent == null)
		{
			this.SetEditorParent(fromPool, audioType);
		}
		this.CheckMixerGroup(fromPool, audioType);
		if (isQueued)
		{
			if (audioType == AudioObjectType.SOUND_EFFECT)
			{
				this.m_SoundEffectsQueue.Add(fromPool);
			}
			else if (audioType == AudioObjectType.DIALOGUE)
			{
				this.m_DialogueQueue.Add(fromPool);
			}
		}
		else
		{
			fromPool.Play();
		}
		return fromPool;
	}

	// Token: 0x0600129C RID: 4764 RVA: 0x00067330 File Offset: 0x00065530
	public AudioObject Play(string _clipKey, AudioObjectType audioType = AudioObjectType.SOUND_EFFECT, int _loops = 0, bool isQueued = false)
	{
		AudioClip asset = GameManager.Instance.AssetManager.GetAsset<AudioClip>(_clipKey);
		return this.Play(asset, audioType, _loops, isQueued);
	}

	// Token: 0x0600129D RID: 4765 RVA: 0x0006735C File Offset: 0x0006555C
	public AudioObject Play(AudioClip _clip, AudioObjectType audioType = AudioObjectType.SOUND_EFFECT, int _loops = 0, bool isQueued = false)
	{
		AudioObject fromPool2D = this.GetFromPool2D();
		fromPool2D.AudioClip = _clip;
		fromPool2D.Loops = _loops;
		fromPool2D.AudioSource.loop = _loops == -1;
		fromPool2D.IsQueued = isQueued;
		if (audioType == AudioObjectType.SOUND_EFFECT)
		{
			fromPool2D.AudioSource.outputAudioMixerGroup = this.AudioMixer.FindMatchingGroups("SFX")[0];
		}
		fromPool2D.OnComplete += this.HandleAudioOnComplete;
		this.SetEditorParent(fromPool2D, audioType);
		this.CheckMixerGroup(fromPool2D, audioType);
		if (isQueued)
		{
			if (audioType == AudioObjectType.SOUND_EFFECT)
			{
				this.m_SoundEffectsQueue.Add(fromPool2D);
			}
			else if (audioType == AudioObjectType.DIALOGUE)
			{
				this.m_DialogueQueue.Add(fromPool2D);
			}
		}
		else
		{
			fromPool2D.Play();
		}
		return fromPool2D;
	}

	// Token: 0x0600129E RID: 4766 RVA: 0x0006740C File Offset: 0x0006560C
	private void CheckMixerGroup(AudioObject audioObject, AudioObjectType audioType)
	{
		if (audioType == AudioObjectType.SOUND_EFFECT)
		{
			audioObject.AudioSource.outputAudioMixerGroup = this.AudioMixer.FindMatchingGroups("SFX")[0];
			return;
		}
		if (audioType == AudioObjectType.DIALOGUE)
		{
			audioObject.AudioSource.outputAudioMixerGroup = this.AudioMixer.FindMatchingGroups("Dialogue")[0];
			return;
		}
		if (audioType == AudioObjectType.MUSIC)
		{
			audioObject.AudioSource.outputAudioMixerGroup = this.AudioMixer.FindMatchingGroups("Music")[0];
		}
	}

	// Token: 0x0600129F RID: 4767 RVA: 0x00067480 File Offset: 0x00065680
	public void PauseAll()
	{
		AudioSource[] array = Resources.FindObjectsOfTypeAll<AudioSource>();
		this.m_PausedAudioSources = new List<AudioSource>();
		foreach (AudioSource audioSource in array)
		{
			if (audioSource.isPlaying)
			{
				audioSource.Pause();
				this.m_PausedAudioSources.Add(audioSource);
			}
		}
	}

	// Token: 0x060012A0 RID: 4768 RVA: 0x000674CC File Offset: 0x000656CC
	public void ResumeAll()
	{
		if (this.m_PausedAudioSources != null)
		{
			for (int i = 0; i < this.m_PausedAudioSources.Count; i++)
			{
				this.m_PausedAudioSources[i].UnPause();
			}
			this.m_PausedAudioSources.Clear();
		}
		this.m_PausedAudioSources = null;
	}

	// Token: 0x060012A1 RID: 4769 RVA: 0x0006751A File Offset: 0x0006571A
	private void SetEditorParent(AudioObject audioObject, AudioObjectType audioType)
	{
	}

	// Token: 0x060012A2 RID: 4770 RVA: 0x0006751C File Offset: 0x0006571C
	private AudioObject GetFromPool()
	{
		if (this.m_AudioObjectPool.Count <= 0)
		{
			this.m_AudioObjectPool.Add(this.CreateAudioObject3D());
		}
		AudioObject audioObject = this.m_AudioObjectPool[0];
		this.m_AudioObjectPool.Remove(audioObject);
		return audioObject;
	}

	// Token: 0x060012A3 RID: 4771 RVA: 0x00067564 File Offset: 0x00065764
	private AudioObject GetFromPool2D()
	{
		if (this.m_AudioObject2DPool.Count <= 0)
		{
			this.m_AudioObject2DPool.Add(this.CreateAudioObject2D());
		}
		AudioObject audioObject = this.m_AudioObject2DPool[0];
		this.m_AudioObject2DPool.Remove(audioObject);
		return audioObject;
	}

	// Token: 0x060012A4 RID: 4772 RVA: 0x000675AB File Offset: 0x000657AB
	private void SendToPool(AudioObject audioObject)
	{
		if (audioObject != null)
		{
			audioObject.Clear();
			this.m_AudioObjectPool.Add(audioObject);
		}
	}

	// Token: 0x060012A5 RID: 4773 RVA: 0x000675C8 File Offset: 0x000657C8
	private void SendToPool2D(AudioObject audioObject)
	{
		if (audioObject != null)
		{
			audioObject.Clear();
			this.m_AudioObject2DPool.Add(audioObject);
		}
	}

	// Token: 0x060012A6 RID: 4774 RVA: 0x000675E8 File Offset: 0x000657E8
	private void HandleAudioOnComplete(object sender, EventArgs e)
	{
		AudioObject audioObject = (AudioObject)sender;
		audioObject.OnComplete -= this.HandleAudioOnComplete;
		if (base.IsDisposed)
		{
			return;
		}
		if (this.m_UsedAudioObjects != null && !audioObject.Is2D)
		{
			this.m_UsedAudioObjects.Add(audioObject);
			return;
		}
		if (this.m_UsedAudioObjects2D != null && audioObject.Is2D)
		{
			this.m_UsedAudioObjects2D.Add(audioObject);
		}
	}

	// Token: 0x060012A7 RID: 4775 RVA: 0x00067650 File Offset: 0x00065850
	private AudioObject CreateAudioObject2D()
	{
		return AudioObject.Create("GamePlay/Audio/AudioObject_2D", true);
	}

	// Token: 0x060012A8 RID: 4776 RVA: 0x0006765D File Offset: 0x0006585D
	private AudioObject CreateAudioObject3D()
	{
		return AudioObject.Create("GamePlay/Audio/AudioObject_3D", false);
	}

	// Token: 0x060012A9 RID: 4777 RVA: 0x0006766C File Offset: 0x0006586C
	public AudioClip Combine(List<AudioClip> clips)
	{
		int num = 48000;
		if (clips == null || clips.Count == 0)
		{
			return null;
		}
		int num2 = 0;
		for (int i = 0; i < clips.Count; i++)
		{
			if (!(clips[i] == null))
			{
				num2 += clips[i].samples;
				num = clips[i].frequency;
			}
		}
		float[] array = new float[num2];
		num2 = 0;
		for (int j = 0; j < clips.Count; j++)
		{
			if (!(clips[j] == null))
			{
				float[] array2 = new float[clips[j].samples];
				clips[j].GetData(array2, 0);
				array2.CopyTo(array, num2);
				num2 += array2.Length;
			}
		}
		if (num2 == 0)
		{
			return null;
		}
		AudioClip audioClip = AudioClip.Create("Combine", num2, 1, num, false);
		audioClip.SetData(array, 0);
		return audioClip;
	}

	// Token: 0x060012AA RID: 4778 RVA: 0x0006774C File Offset: 0x0006594C
	public void ClearAll()
	{
		for (int i = 0; i < this.m_UsedAudioObjects.Count; i++)
		{
			this.SendToPool(this.m_UsedAudioObjects[i]);
		}
		this.m_UsedAudioObjects.Clear();
		for (int j = 0; j < this.m_SoundEffectsQueue.Count; j++)
		{
			this.SendToPool(this.m_SoundEffectsQueue[j]);
		}
		this.m_SoundEffectsQueue.Clear();
		for (int k = 0; k < this.m_DialogueQueue.Count; k++)
		{
			this.SendToPool(this.m_DialogueQueue[k]);
		}
		this.m_DialogueQueue.Clear();
	}

	// Token: 0x060012AB RID: 4779 RVA: 0x000677F4 File Offset: 0x000659F4
	public void ClearCurrentDialogueQueue()
	{
		this.m_DialogueLength = 0f;
		this.m_DialogueTimer = 0f;
		if (this.m_ActiveDialogue != null)
		{
			this.m_ActiveDialogue.IsQueued = false;
			this.m_ActiveDialogue.Clear();
			this.m_ActiveDialogue = null;
		}
		for (int i = 0; i < this.m_DialogueQueue.Count; i++)
		{
			this.SendToPool(this.m_DialogueQueue[i]);
		}
		this.m_DialogueQueue.Clear();
	}

	// Token: 0x060012AC RID: 4780 RVA: 0x00067878 File Offset: 0x00065A78
	private void DisposeAll()
	{
		if (this.m_AudioObjectPool != null)
		{
			for (int i = this.m_AudioObjectPool.Count - 1; i >= 0; i--)
			{
				this.m_AudioObjectPool[i].Dispose();
			}
			this.m_AudioObjectPool.Clear();
		}
		if (this.m_AudioObject2DPool != null)
		{
			for (int j = this.m_AudioObject2DPool.Count - 1; j >= 0; j--)
			{
				this.m_AudioObject2DPool[j].Dispose();
			}
			this.m_AudioObject2DPool.Clear();
		}
		if (this.m_UsedAudioObjects != null)
		{
			for (int k = this.m_UsedAudioObjects.Count - 1; k >= 0; k--)
			{
				this.m_UsedAudioObjects[k].Dispose();
			}
			this.m_UsedAudioObjects.Clear();
		}
		if (this.m_SoundEffectsQueue != null)
		{
			for (int l = this.m_SoundEffectsQueue.Count - 1; l >= 0; l--)
			{
				this.m_SoundEffectsQueue[l].Dispose();
			}
			this.m_SoundEffectsQueue.Clear();
		}
		if (this.m_DialogueQueue != null)
		{
			for (int m = this.m_DialogueQueue.Count - 1; m >= 0; m--)
			{
				this.m_DialogueQueue[m].Dispose();
			}
			this.m_DialogueQueue.Clear();
		}
		AudioObject[] array = Object.FindObjectsOfType<AudioObject>();
		for (int n = array.Length - 1; n >= 0; n--)
		{
			array[n].Dispose();
		}
	}

	// Token: 0x060012AD RID: 4781 RVA: 0x000679DE File Offset: 0x00065BDE
	protected override void OnDisposed()
	{
		this.DisposeAll();
		this.m_AudioObjectPool = null;
		this.m_AudioObject2DPool = null;
		this.m_UsedAudioObjects = null;
		this.m_SoundEffectsQueue = null;
		this.m_DialogueQueue = null;
		this.m_ActiveDialogue = null;
		base.OnDisposed();
	}

	// Token: 0x040011BA RID: 4538
	private const string MASTER_MIXER_GROUP = "Master";

	// Token: 0x040011BB RID: 4539
	private const string SFX_MIXER_GROUP = "SFX";

	// Token: 0x040011BC RID: 4540
	private const string MUSIC_MIXER_GROUP = "Music";

	// Token: 0x040011BD RID: 4541
	private const string DIALOGUE_MIXER_GROUP = "Dialogue";

	// Token: 0x040011C6 RID: 4550
	private List<AudioObject> m_AudioObjectPool = new List<AudioObject>();

	// Token: 0x040011C7 RID: 4551
	private List<AudioObject> m_UsedAudioObjects = new List<AudioObject>();

	// Token: 0x040011C8 RID: 4552
	private List<AudioObject> m_AudioObject2DPool = new List<AudioObject>();

	// Token: 0x040011C9 RID: 4553
	private List<AudioObject> m_UsedAudioObjects2D = new List<AudioObject>();

	// Token: 0x040011CA RID: 4554
	private List<AudioObject> m_SoundEffectsQueue = new List<AudioObject>();

	// Token: 0x040011CB RID: 4555
	private List<AudioObject> m_DialogueQueue = new List<AudioObject>();

	// Token: 0x040011CC RID: 4556
	private AudioObject m_ActiveDialogue;

	// Token: 0x040011CD RID: 4557
	private float m_DialogueTimer;

	// Token: 0x040011CE RID: 4558
	private float m_DialogueLength;

	// Token: 0x040011CF RID: 4559
	private float m_SoundEffectTimer;

	// Token: 0x040011D0 RID: 4560
	private float m_SoundEffectLength;

	// Token: 0x040011D1 RID: 4561
	private List<AudioSource> m_PausedAudioSources;
}
