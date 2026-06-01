using System;
using System.Collections.Generic;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x020000AB RID: 171
public class CH3LiftContainer : TMGMonoBehaviour
{
	// Token: 0x1400001B RID: 27
	// (add) Token: 0x060007D7 RID: 2007 RVA: 0x0003278C File Offset: 0x0003098C
	// (remove) Token: 0x060007D8 RID: 2008 RVA: 0x000327C4 File Offset: 0x000309C4
	public event EventHandler OnClosing;

	// Token: 0x1400001C RID: 28
	// (add) Token: 0x060007D9 RID: 2009 RVA: 0x000327FC File Offset: 0x000309FC
	// (remove) Token: 0x060007DA RID: 2010 RVA: 0x00032834 File Offset: 0x00030A34
	public event EventHandler OnClosed;

	// Token: 0x1400001D RID: 29
	// (add) Token: 0x060007DB RID: 2011 RVA: 0x0003286C File Offset: 0x00030A6C
	// (remove) Token: 0x060007DC RID: 2012 RVA: 0x000328A4 File Offset: 0x00030AA4
	public event EventHandler OnOpening;

	// Token: 0x1400001E RID: 30
	// (add) Token: 0x060007DD RID: 2013 RVA: 0x000328DC File Offset: 0x00030ADC
	// (remove) Token: 0x060007DE RID: 2014 RVA: 0x00032914 File Offset: 0x00030B14
	public event EventHandler OnOpened;

	// Token: 0x1400001F RID: 31
	// (add) Token: 0x060007DF RID: 2015 RVA: 0x0003294C File Offset: 0x00030B4C
	// (remove) Token: 0x060007E0 RID: 2016 RVA: 0x00032984 File Offset: 0x00030B84
	public event EventHandler OnCalled;

	// Token: 0x170000C7 RID: 199
	// (get) Token: 0x060007E1 RID: 2017 RVA: 0x000329B9 File Offset: 0x00030BB9
	// (set) Token: 0x060007E2 RID: 2018 RVA: 0x000329C1 File Offset: 0x00030BC1
	public int ID { get; private set; }

	// Token: 0x170000C8 RID: 200
	// (get) Token: 0x060007E3 RID: 2019 RVA: 0x000329CA File Offset: 0x00030BCA
	// (set) Token: 0x060007E4 RID: 2020 RVA: 0x000329D2 File Offset: 0x00030BD2
	public bool IsClosed { get; private set; }

	// Token: 0x170000C9 RID: 201
	// (get) Token: 0x060007E5 RID: 2021 RVA: 0x000329DB File Offset: 0x00030BDB
	// (set) Token: 0x060007E6 RID: 2022 RVA: 0x000329E3 File Offset: 0x00030BE3
	public bool IsAnimating { get; private set; }

	// Token: 0x170000CA RID: 202
	// (get) Token: 0x060007E7 RID: 2023 RVA: 0x000329EC File Offset: 0x00030BEC
	public Vector3 CarPosition
	{
		get
		{
			return this.m_CarPosition.position;
		}
	}

	// Token: 0x060007E8 RID: 2024 RVA: 0x000329FC File Offset: 0x00030BFC
	public override void Init()
	{
		base.Init();
		this.m_LeftGateOriginPos_01 = this.m_LeftGate.Gate_01.localPosition.z;
		this.m_LeftGateOriginPos_02 = this.m_LeftGate.Gate_02.localPosition.z;
		this.m_LeftGateOriginPos_03 = this.m_LeftGate.Gate_03.localPosition.z;
		this.m_RightGateOriginPos_01 = this.m_RightGate.Gate_01.localPosition.x;
		this.m_RightGateOriginPos_02 = this.m_RightGate.Gate_02.localPosition.x;
		this.m_RightGateOriginPos_03 = this.m_RightGate.Gate_03.localPosition.x;
		this.m_ScaleOrigin = this.m_LeftGate.Gate_01.localScale.x;
	}

	// Token: 0x060007E9 RID: 2025 RVA: 0x00032ACC File Offset: 0x00030CCC
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_LiftDoorOpenClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_elevatordooropen");
		this.m_LiftDoorCloseClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_elevatordoorclose");
		this.m_DingClip = GameManager.Instance.GetAudioClip("Audio/SFX/Lift/SFX_Lift_Ding");
		this.m_ButtonClips = GameManager.Instance.GetAudioClips("Audio/SFX/GenericButtons/");
		this.m_DoorAudioPosition = Vector3.Lerp(this.m_LeftGate.Gate_02.position, this.m_RightGate.Gate_02.position, 0.5f);
		this.IsClosed = true;
		this.m_Light.enabled = false;
		this.m_CallButton.SetActive(false);
		for (int i = 0; i < this.m_CloseEvents.Count; i++)
		{
			this.m_CloseEvents[i].SetActive(false);
		}
	}

	// Token: 0x060007EA RID: 2026 RVA: 0x00032BAA File Offset: 0x00030DAA
	public void SetID(int id)
	{
		this.ID = id;
	}

	// Token: 0x060007EB RID: 2027 RVA: 0x00032BB4 File Offset: 0x00030DB4
	private void HandleCallButtonOnInteracted(object sender, EventArgs e)
	{
		if (!this.CanCall)
		{
			return;
		}
		GameManager.Instance.AudioManager.Play(this.m_DingClip, AudioObjectType.SOUND_EFFECT, 0, false);
		this.PlayAudio(ref this.m_ButtonClips);
		this.m_Light.enabled = true;
		this.OnCalled.Send(this);
	}

	// Token: 0x060007EC RID: 2028 RVA: 0x00032C08 File Offset: 0x00030E08
	public void DisableCalling()
	{
		this.m_CallButton.OnInteracted -= this.HandleCallButtonOnInteracted;
		this.m_CallButton.SetActive(false);
	}

	// Token: 0x060007ED RID: 2029 RVA: 0x00032C2D File Offset: 0x00030E2D
	public void EnableCalling()
	{
		this.m_CallButton.OnInteracted -= this.HandleCallButtonOnInteracted;
		this.m_CallButton.OnInteracted += this.HandleCallButtonOnInteracted;
		this.m_CallButton.SetActive(true);
	}

	// Token: 0x060007EE RID: 2030 RVA: 0x00032C6C File Offset: 0x00030E6C
	public void Open(bool wasCalled = false, bool isInitialArrival = false)
	{
		if (this.m_DoorSequence != null && this.m_DoorSequence.IsActive() && this.m_DoorSequence.IsPlaying())
		{
			base.DebugLog("[LIFT] - (" + base.gameObject.name + ") Can't Open, door's are currently animating");
			return;
		}
		if (!isInitialArrival)
		{
			GameManager.Instance.AudioManager.PlayAtPosition(this.m_LiftDoorOpenClip, this.m_DoorAudioPosition, AudioObjectType.SOUND_EFFECT, 0, false, null);
		}
		float num = this.m_LeftGateOriginPos_01 + 1.5f;
		float num2 = this.m_LeftGateOriginPos_02 + 5f;
		float num3 = this.m_LeftGateOriginPos_03 + 9f;
		float num4 = this.m_RightGateOriginPos_01 - 1.5f;
		float num5 = this.m_RightGateOriginPos_02 - 5f;
		float num6 = this.m_RightGateOriginPos_03 - 9f;
		if (!wasCalled)
		{
			this.RemoveCloseListeners();
			this.AddCloseListeners();
		}
		this.OnOpening.Send(this);
		this.Animate(this.OnOpened, false, this.m_ScaleOrigin * 0.6f, num, num2, num3, num4, num5, num6, 2.5f);
	}

	// Token: 0x060007EF RID: 2031 RVA: 0x00032D70 File Offset: 0x00030F70
	public void ForceOpen(bool wasCalled = false)
	{
		float num = this.m_LeftGateOriginPos_01 + 1.5f;
		float num2 = this.m_LeftGateOriginPos_02 + 5f;
		float num3 = this.m_LeftGateOriginPos_03 + 9f;
		float num4 = this.m_RightGateOriginPos_01 - 1.5f;
		float num5 = this.m_RightGateOriginPos_02 - 5f;
		float num6 = this.m_RightGateOriginPos_03 - 9f;
		if (!wasCalled)
		{
			this.RemoveCloseListeners();
			this.AddCloseListeners();
		}
		this.Animate(null, false, this.m_ScaleOrigin * 0.6f, num, num2, num3, num4, num5, num6, 0f);
	}

	// Token: 0x060007F0 RID: 2032 RVA: 0x00032E00 File Offset: 0x00031000
	public void ForceClose()
	{
		this.RemoveCloseListeners();
		this.Animate(null, true, this.m_ScaleOrigin, this.m_LeftGateOriginPos_01, this.m_LeftGateOriginPos_02, this.m_LeftGateOriginPos_03, this.m_RightGateOriginPos_01, this.m_RightGateOriginPos_02, this.m_RightGateOriginPos_03, 0f);
	}

	// Token: 0x060007F1 RID: 2033 RVA: 0x00032E4C File Offset: 0x0003104C
	public void Close(bool isInitialArrival = false)
	{
		if (this.m_DoorSequence != null && this.m_DoorSequence.IsActive() && this.m_DoorSequence.IsPlaying())
		{
			base.DebugLog("[LIFT] - (" + base.gameObject.name + ") Can't Close, door's are currently animating");
			return;
		}
		if (!isInitialArrival)
		{
			GameManager.Instance.AudioManager.PlayAtPosition(this.m_LiftDoorCloseClip, this.m_DoorAudioPosition, AudioObjectType.SOUND_EFFECT, 0, false, null);
		}
		this.RemoveCloseListeners();
		this.m_Light.enabled = false;
		this.OnClosing.Send(this);
		this.Animate(this.OnClosed, true, this.m_ScaleOrigin, this.m_LeftGateOriginPos_01, this.m_LeftGateOriginPos_02, this.m_LeftGateOriginPos_03, this.m_RightGateOriginPos_01, this.m_RightGateOriginPos_02, this.m_RightGateOriginPos_03, 2.5f);
	}

	// Token: 0x060007F2 RID: 2034 RVA: 0x00032F1C File Offset: 0x0003111C
	private void Animate(EventHandler _event, bool closedStatus, float _scale, float left_01, float left_02, float left_03, float right_01, float right_02, float right_03, float duration = 2.5f)
	{
		this.IsAnimating = true;
		this.ResetDoorSequence();
		Ease ease = Ease.InOutQuad;
		this.m_DoorSequence.Insert(0f, this.DOLocalMoveZ(this.m_LeftGate.Gate_01, left_01, duration, ease));
		this.m_DoorSequence.Insert(0f, this.DOLocalMoveZ(this.m_LeftGate.Gate_02, left_02, duration, ease));
		this.m_DoorSequence.Insert(0f, this.DOLocalMoveZ(this.m_LeftGate.Gate_03, left_03, duration, ease));
		this.m_DoorSequence.Insert(0f, this.DOLocalMoveX(this.m_RightGate.Gate_01, right_01, duration, ease));
		this.m_DoorSequence.Insert(0f, this.DOLocalMoveX(this.m_RightGate.Gate_02, right_02, duration, ease));
		this.m_DoorSequence.Insert(0f, this.DOLocalMoveX(this.m_RightGate.Gate_03, right_03, duration, ease));
		this.m_DoorSequence.Insert(0f, this.DOScaleX(this.m_LeftGate.Gate_01, _scale, duration, ease));
		this.m_DoorSequence.Insert(0f, this.DOScaleX(this.m_LeftGate.Gate_02, _scale, duration, ease));
		this.m_DoorSequence.Insert(0f, this.DOScaleX(this.m_LeftGate.Gate_03, _scale, duration, ease));
		this.m_DoorSequence.Insert(0f, this.DOScaleX(this.m_RightGate.Gate_01, _scale, duration, ease));
		this.m_DoorSequence.Insert(0f, this.DOScaleX(this.m_RightGate.Gate_02, _scale, duration, ease));
		this.m_DoorSequence.Insert(0f, this.DOScaleX(this.m_RightGate.Gate_03, _scale, duration, ease));
		this.m_DoorSequence.OnComplete(delegate
		{
			this.IsAnimating = false;
			this.IsClosed = closedStatus;
			this.DebugLog("[LIFT] - (" + this.gameObject.name + ") - [Animation Complete] IsClosed = " + this.IsClosed.ToString());
			if (this.IsClosed)
			{
				this.EnableCalling();
			}
			_event.Send(this);
		});
	}

	// Token: 0x060007F3 RID: 2035 RVA: 0x00033139 File Offset: 0x00031339
	private void HandleCloseEventsOnEnter(object sender, EventArgs e)
	{
		this.Close(false);
	}

	// Token: 0x060007F4 RID: 2036 RVA: 0x00033142 File Offset: 0x00031342
	private Tweener DOLocalMoveZ(Transform _trans, float endPosition, float duration, Ease ease)
	{
		return _trans.DOLocalMoveZ(endPosition, duration, false).SetEase(ease);
	}

	// Token: 0x060007F5 RID: 2037 RVA: 0x00033154 File Offset: 0x00031354
	private Tweener DOLocalMoveX(Transform _trans, float endPosition, float duration, Ease ease)
	{
		return _trans.DOLocalMoveX(endPosition, duration, false).SetEase(ease);
	}

	// Token: 0x060007F6 RID: 2038 RVA: 0x00033166 File Offset: 0x00031366
	private Tweener DOScaleX(Transform _trans, float endScale, float duration, Ease ease)
	{
		return _trans.DOScaleX(endScale, duration).SetEase(ease);
	}

	// Token: 0x060007F7 RID: 2039 RVA: 0x00033178 File Offset: 0x00031378
	private AudioObject PlayAudio(ref AudioClip[] audioClips)
	{
		if (audioClips == null || audioClips.Length == 0)
		{
			return null;
		}
		int num = Random.Range(0, audioClips.Length);
		AudioClip audioClip = audioClips[num];
		AudioObject audioObject = GameManager.Instance.AudioManager.Play(audioClip, AudioObjectType.SOUND_EFFECT, 0, false);
		audioClips[num] = audioClips[0];
		audioClips[0] = audioClip;
		return audioObject;
	}

	// Token: 0x060007F8 RID: 2040 RVA: 0x000331C0 File Offset: 0x000313C0
	private void AddCloseListeners()
	{
		for (int i = 0; i < this.m_CloseEvents.Count; i++)
		{
			EventTrigger eventTrigger = this.m_CloseEvents[i];
			eventTrigger.OnEnter -= this.HandleCloseEventsOnEnter;
			eventTrigger.OnEnter += this.HandleCloseEventsOnEnter;
			eventTrigger.SetActive(true);
		}
	}

	// Token: 0x060007F9 RID: 2041 RVA: 0x0003321C File Offset: 0x0003141C
	private void RemoveCloseListeners()
	{
		for (int i = 0; i < this.m_CloseEvents.Count; i++)
		{
			EventTrigger eventTrigger = this.m_CloseEvents[i];
			eventTrigger.OnEnter -= this.HandleCloseEventsOnEnter;
			eventTrigger.SetActive(false);
		}
	}

	// Token: 0x060007FA RID: 2042 RVA: 0x00033263 File Offset: 0x00031463
	private void ResetDoorSequence()
	{
		this.KillDoorSequence();
		this.m_DoorSequence = DOTween.Sequence();
	}

	// Token: 0x060007FB RID: 2043 RVA: 0x00033276 File Offset: 0x00031476
	private void KillDoorSequence()
	{
		if (this.m_DoorSequence != null)
		{
			this.m_DoorSequence.Kill(false);
			this.m_DoorSequence = null;
		}
	}

	// Token: 0x060007FC RID: 2044 RVA: 0x00033293 File Offset: 0x00031493
	public void ClearAllEventHandlers()
	{
		this.OnOpened = null;
		this.OnClosed = null;
		this.OnCalled = null;
		this.OnClosing = null;
		this.OnOpening = null;
	}

	// Token: 0x060007FD RID: 2045 RVA: 0x000332B8 File Offset: 0x000314B8
	protected override void OnDisposed()
	{
		this.ClearAllEventHandlers();
		base.OnDisposed();
	}

	// Token: 0x040006FD RID: 1789
	[Header("Transforms")]
	[SerializeField]
	private Transform m_CarPosition;

	// Token: 0x040006FE RID: 1790
	[Header("Interactables")]
	[SerializeField]
	private Interactable m_CallButton;

	// Token: 0x040006FF RID: 1791
	[Header("Lights")]
	[SerializeField]
	private Light m_Light;

	// Token: 0x04000700 RID: 1792
	[Header("Gates")]
	[SerializeField]
	private CH3LiftContainer.Gates m_LeftGate;

	// Token: 0x04000701 RID: 1793
	[SerializeField]
	private CH3LiftContainer.Gates m_RightGate;

	// Token: 0x04000702 RID: 1794
	[Header("Triggers")]
	[SerializeField]
	private List<EventTrigger> m_CloseEvents;

	// Token: 0x04000706 RID: 1798
	private float m_LeftGateOriginPos_01;

	// Token: 0x04000707 RID: 1799
	private float m_LeftGateOriginPos_02;

	// Token: 0x04000708 RID: 1800
	private float m_LeftGateOriginPos_03;

	// Token: 0x04000709 RID: 1801
	private float m_RightGateOriginPos_01;

	// Token: 0x0400070A RID: 1802
	private float m_RightGateOriginPos_02;

	// Token: 0x0400070B RID: 1803
	private float m_RightGateOriginPos_03;

	// Token: 0x0400070C RID: 1804
	private float m_ScaleOrigin;

	// Token: 0x0400070D RID: 1805
	private Vector3 m_DoorAudioPosition;

	// Token: 0x0400070E RID: 1806
	private AudioClip[] m_ButtonClips;

	// Token: 0x0400070F RID: 1807
	private Sequence m_DoorSequence;

	// Token: 0x04000710 RID: 1808
	private AudioClip m_LiftDoorOpenClip;

	// Token: 0x04000711 RID: 1809
	private AudioClip m_LiftDoorCloseClip;

	// Token: 0x04000712 RID: 1810
	private AudioClip m_DingClip;

	// Token: 0x04000713 RID: 1811
	public bool CanCall;

	// Token: 0x0200053A RID: 1338
	[Serializable]
	public class Gates
	{
		// Token: 0x04002141 RID: 8513
		public Transform Gate_01;

		// Token: 0x04002142 RID: 8514
		public Transform Gate_02;

		// Token: 0x04002143 RID: 8515
		public Transform Gate_03;
	}
}
