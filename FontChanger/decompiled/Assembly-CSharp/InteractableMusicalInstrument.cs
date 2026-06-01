using System;
using DG.Tweening;
using UnityEngine;

// Token: 0x020001A0 RID: 416
public class InteractableMusicalInstrument : Interactable
{
	// Token: 0x14000093 RID: 147
	// (add) Token: 0x06001224 RID: 4644 RVA: 0x00065D20 File Offset: 0x00063F20
	// (remove) Token: 0x06001225 RID: 4645 RVA: 0x00065D58 File Offset: 0x00063F58
	public event EventHandler OnNotePlayed;

	// Token: 0x1700015A RID: 346
	// (get) Token: 0x06001226 RID: 4646 RVA: 0x00065D8D File Offset: 0x00063F8D
	public InstrumentType InstrumentType
	{
		get
		{
			return this.m_InstrumentType;
		}
	}

	// Token: 0x06001227 RID: 4647 RVA: 0x00065D98 File Offset: 0x00063F98
	public override void Init()
	{
		base.Init();
		if (this.m_InstrumentType == InstrumentType.BANJO)
		{
			this.m_InstrumentNotes = this.GetAudioClips("Audio/SFX/Instruments/Banjo/");
			return;
		}
		if (this.m_InstrumentType == InstrumentType.PIANO)
		{
			this.m_InstrumentNotes = this.GetAudioClips("Audio/SFX/Instruments/Piano/");
			return;
		}
		if (this.m_InstrumentType == InstrumentType.BASS_FIDDLE)
		{
			this.m_InstrumentNotes = this.GetAudioClips("Audio/SFX/Instruments/BassFiddle/");
			return;
		}
		if (this.m_InstrumentType == InstrumentType.VIOLIN)
		{
			this.m_InstrumentNotes = this.GetAudioClips("Audio/SFX/Instruments/Violin/");
			return;
		}
		if (this.m_InstrumentType == InstrumentType.DRUM)
		{
			this.m_InstrumentNotes = this.GetAudioClips("Audio/SFX/Instruments/Drum/");
		}
	}

	// Token: 0x06001228 RID: 4648 RVA: 0x00065E30 File Offset: 0x00064030
	public override void OnInteract()
	{
		this.PlayMusicalNote();
		this.OnNotePlayed.Send(this);
	}

	// Token: 0x06001229 RID: 4649 RVA: 0x00065E44 File Offset: 0x00064044
	private void PlayMusicalNote()
	{
		this.m_Active = false;
		this.m_Instrument.DOKill(false);
		this.m_Instrument.localScale = Vector3.one;
		this.m_Instrument.DOScale(1.025f, 0.05f).SetLoops(2, LoopType.Yoyo).SetEase(Ease.InOutQuad)
			.OnComplete(new TweenCallback(this.HandleInstrumentAudioObjectOnComplete));
		if (this.m_InstrumentNotes == null || this.m_InstrumentNotes.Length == 0)
		{
			return;
		}
		int num = Random.Range(0, this.m_InstrumentNotes.Length);
		AudioClip audioClip = this.m_InstrumentNotes[num];
		this.m_InstrumentNotes[num] = this.m_InstrumentNotes[0];
		this.m_InstrumentNotes[0] = audioClip;
		GameManager.Instance.AudioManager.PlayAtPosition(audioClip, base.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
	}

	// Token: 0x0600122A RID: 4650 RVA: 0x00065F0C File Offset: 0x0006410C
	private void HandleInstrumentAudioObjectOnComplete()
	{
		this.m_Active = true;
	}

	// Token: 0x0600122B RID: 4651 RVA: 0x00065F15 File Offset: 0x00064115
	private AudioClip[] GetAudioClips(string assetKey)
	{
		return GameManager.Instance.AssetManager.GetAssets<AudioClip>(assetKey);
	}

	// Token: 0x0600122C RID: 4652 RVA: 0x00065F27 File Offset: 0x00064127
	protected override void OnDisposed()
	{
		this.m_Instrument.DOKill(false);
		this.m_InstrumentNotes = null;
		base.OnDisposed();
	}

	// Token: 0x0400118E RID: 4494
	[Header("Instrument")]
	[SerializeField]
	private Transform m_Instrument;

	// Token: 0x0400118F RID: 4495
	[SerializeField]
	private InstrumentType m_InstrumentType;

	// Token: 0x04001190 RID: 4496
	private AudioClip[] m_InstrumentNotes;
}
