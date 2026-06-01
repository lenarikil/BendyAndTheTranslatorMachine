using System;
using System.Collections.Generic;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x020001D0 RID: 464
public class ProjectorController : TMGMonoBehaviour
{
	// Token: 0x1700016E RID: 366
	// (get) Token: 0x060013E7 RID: 5095 RVA: 0x0006D003 File Offset: 0x0006B203
	public Transform AudioPosition
	{
		get
		{
			return this.m_AudioPosition;
		}
	}

	// Token: 0x1700016F RID: 367
	// (get) Token: 0x060013E8 RID: 5096 RVA: 0x0006D00B File Offset: 0x0006B20B
	public Transform MusicPosition
	{
		get
		{
			return this.m_MusicPosition;
		}
	}

	// Token: 0x060013E9 RID: 5097 RVA: 0x0006D013 File Offset: 0x0006B213
	public override void Init()
	{
		base.Init();
		this.SetEnableGameObjectsActive(false);
	}

	// Token: 0x060013EA RID: 5098 RVA: 0x0006D022 File Offset: 0x0006B222
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_ProjectorInteract = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Projector_Switch_Turn_On_01");
	}

	// Token: 0x060013EB RID: 5099 RVA: 0x0006D040 File Offset: 0x0006B240
	public void InitTurnOn()
	{
		int count = this.m_ProjectorWheels.Count;
		for (int i = 0; i < count; i++)
		{
			this.m_ProjectorWheels[i].DOLocalRotate(new Vector3(0f, 0f, 360f), 1.8f, RotateMode.LocalAxisAdd).SetEase(Ease.Linear).SetLoops(-1, LoopType.Restart);
		}
		this.SetEnableGameObjectsActive(true);
	}

	// Token: 0x060013EC RID: 5100 RVA: 0x0006D0A8 File Offset: 0x0006B2A8
	public void InitTurnOff()
	{
		int count = this.m_ProjectorWheels.Count;
		for (int i = 0; i < count; i++)
		{
			this.m_ProjectorWheels[i].DOKill(false);
		}
		this.SetEnableGameObjectsActive(false);
	}

	// Token: 0x060013ED RID: 5101 RVA: 0x0006D0E8 File Offset: 0x0006B2E8
	public void TurnOn(bool isSilent = false)
	{
		int count = this.m_ProjectorWheels.Count;
		for (int i = 0; i < count; i++)
		{
			this.m_ProjectorWheels[i].DOLocalRotate(new Vector3(0f, 0f, 360f), 1.8f, RotateMode.LocalAxisAdd).SetEase(Ease.Linear).SetLoops(-1, LoopType.Restart);
		}
		if (!isSilent)
		{
			GameManager.Instance.AudioManager.PlayAtPosition(this.m_ProjectorInteract, this.m_AudioPosition.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		}
		this.SetEnableGameObjectsActive(true);
	}

	// Token: 0x060013EE RID: 5102 RVA: 0x0006D178 File Offset: 0x0006B378
	public void TurnOffSilent()
	{
		int count = this.m_ProjectorWheels.Count;
		for (int i = 0; i < count; i++)
		{
			this.m_ProjectorWheels[i].DOKill(false);
		}
		if (this.MusicAudioObject != null)
		{
			this.MusicAudioObject.Clear();
			this.MusicAudioObject = null;
		}
		if (this.FilmAudioObject != null)
		{
			this.FilmAudioObject.Clear();
			this.FilmAudioObject = null;
		}
		this.SetEnableGameObjectsActive(false);
	}

	// Token: 0x060013EF RID: 5103 RVA: 0x0006D1F8 File Offset: 0x0006B3F8
	public void TurnOff()
	{
		int count = this.m_ProjectorWheels.Count;
		for (int i = 0; i < count; i++)
		{
			this.m_ProjectorWheels[i].DOKill(false);
		}
		GameManager.Instance.AudioManager.PlayAtPosition(this.m_ProjectorInteract, this.m_AudioPosition.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		if (this.MusicAudioObject != null)
		{
			this.MusicAudioObject.Clear();
			this.MusicAudioObject = null;
		}
		if (this.FilmAudioObject != null)
		{
			this.FilmAudioObject.Clear();
			this.FilmAudioObject = null;
		}
		this.SetEnableGameObjectsActive(false);
	}

	// Token: 0x060013F0 RID: 5104 RVA: 0x0006D29C File Offset: 0x0006B49C
	private void SetEnableGameObjectsActive(bool active)
	{
		int count = this.m_EnableGameObjects.Count;
		for (int i = 0; i < count; i++)
		{
			this.m_EnableGameObjects[i].SetActive(active);
		}
	}

	// Token: 0x060013F1 RID: 5105 RVA: 0x0006D2D4 File Offset: 0x0006B4D4
	protected override void OnDisposed()
	{
		int count = this.m_ProjectorWheels.Count;
		for (int i = 0; i < count; i++)
		{
			this.m_ProjectorWheels[i].DOKill(false);
		}
		if (this.FilmAudioObject != null)
		{
			this.FilmAudioObject.Clear();
			this.FilmAudioObject = null;
		}
		base.OnDisposed();
	}

	// Token: 0x040012BB RID: 4795
	[Header("Transforms")]
	[SerializeField]
	private Transform m_AudioPosition;

	// Token: 0x040012BC RID: 4796
	[SerializeField]
	private Transform m_MusicPosition;

	// Token: 0x040012BD RID: 4797
	[Header("Projector Wheels")]
	[SerializeField]
	private List<Transform> m_ProjectorWheels;

	// Token: 0x040012BE RID: 4798
	[Header("Enable GameObjects")]
	[SerializeField]
	private List<GameObject> m_EnableGameObjects;

	// Token: 0x040012BF RID: 4799
	[HideInInspector]
	public AudioObject MusicAudioObject;

	// Token: 0x040012C0 RID: 4800
	[HideInInspector]
	public AudioObject FilmAudioObject;

	// Token: 0x040012C1 RID: 4801
	private AudioClip m_ProjectorInteract;
}
