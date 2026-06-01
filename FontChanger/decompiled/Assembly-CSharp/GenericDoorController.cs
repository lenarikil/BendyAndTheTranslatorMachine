using System;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x02000199 RID: 409
public class GenericDoorController : TMGMonoBehaviour
{
	// Token: 0x1400008D RID: 141
	// (add) Token: 0x060011D3 RID: 4563 RVA: 0x000642C0 File Offset: 0x000624C0
	// (remove) Token: 0x060011D4 RID: 4564 RVA: 0x000642F8 File Offset: 0x000624F8
	public event EventHandler OnOpen;

	// Token: 0x1400008E RID: 142
	// (add) Token: 0x060011D5 RID: 4565 RVA: 0x00064330 File Offset: 0x00062530
	// (remove) Token: 0x060011D6 RID: 4566 RVA: 0x00064368 File Offset: 0x00062568
	public event EventHandler OnOpened;

	// Token: 0x1400008F RID: 143
	// (add) Token: 0x060011D7 RID: 4567 RVA: 0x000643A0 File Offset: 0x000625A0
	// (remove) Token: 0x060011D8 RID: 4568 RVA: 0x000643D8 File Offset: 0x000625D8
	public event EventHandler OnClose;

	// Token: 0x14000090 RID: 144
	// (add) Token: 0x060011D9 RID: 4569 RVA: 0x00064410 File Offset: 0x00062610
	// (remove) Token: 0x060011DA RID: 4570 RVA: 0x00064448 File Offset: 0x00062648
	public event EventHandler OnClosed;

	// Token: 0x17000153 RID: 339
	// (get) Token: 0x060011DB RID: 4571 RVA: 0x0006447D File Offset: 0x0006267D
	// (set) Token: 0x060011DC RID: 4572 RVA: 0x00064485 File Offset: 0x00062685
	public bool IsOpen { get; private set; }

	// Token: 0x060011DD RID: 4573 RVA: 0x00064490 File Offset: 0x00062690
	public override void Init()
	{
		base.Init();
		this.m_EnableDoubleDoor = !this.m_EnableSingleDoor;
		this.m_EnableSingleDoor = !this.m_EnableDoubleDoor;
		if (this.m_EnableSingleDoor)
		{
			this.m_SingleDoor.InitialPosition = this.m_SingleDoor.Door.localPosition;
			this.m_SingleDoor.InitialRotation = this.m_SingleDoor.Door.localEulerAngles;
		}
		else
		{
			this.m_LeftDoor.InitialPosition = this.m_LeftDoor.Door.localPosition;
			this.m_LeftDoor.InitialRotation = this.m_LeftDoor.Door.localEulerAngles;
			this.m_RightDoor.InitialPosition = this.m_RightDoor.Door.localPosition;
			this.m_RightDoor.InitialRotation = this.m_RightDoor.Door.localEulerAngles;
		}
		this.m_OcclusionPortal = base.GetComponentInChildren<OcclusionPortal>();
		this.IsOpen = false;
	}

	// Token: 0x060011DE RID: 4574 RVA: 0x00064580 File Offset: 0x00062780
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_MechanicalOpenClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_metaldoorsopening");
		this.m_GateOpenClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Gate_Open_Slow_01");
		this.m_GateCloseClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Gate_Close_01");
		this.m_BigDoorClip = GameManager.Instance.GetAudioClip("Audio/SFX/sfx_big_door_open");
	}

	// Token: 0x060011DF RID: 4575 RVA: 0x000645E8 File Offset: 0x000627E8
	public void ForceOpen()
	{
		this.KillSequence();
		if (this.m_OcclusionPortal)
		{
			this.m_OcclusionPortal.open = true;
		}
		if (!this.m_EnableSingleDoor)
		{
			if (this.m_EnableDoubleDoor)
			{
				if (this.m_LeftDoor.IsOpen)
				{
					this.m_LeftDoor.Door.localEulerAngles = this.m_LeftDoor.Open.localEulerAngles;
				}
				else
				{
					this.m_LeftDoor.Door.localPosition = this.m_LeftDoor.Slide.localPosition;
				}
				if (this.m_RightDoor.IsOpen)
				{
					this.m_RightDoor.Door.localEulerAngles = this.m_RightDoor.Open.localEulerAngles;
					return;
				}
				this.m_RightDoor.Door.localPosition = this.m_RightDoor.Slide.localPosition;
			}
			return;
		}
		if (this.m_SingleDoor.IsOpen)
		{
			this.m_SingleDoor.Door.localEulerAngles = this.m_SingleDoor.Open.localEulerAngles;
			return;
		}
		this.m_SingleDoor.Door.localPosition = this.m_SingleDoor.Slide.localPosition;
	}

	// Token: 0x060011E0 RID: 4576 RVA: 0x00064714 File Offset: 0x00062914
	public void Open()
	{
		this.OnOpen.Send(this);
		this.ResetSequence();
		if (this.m_OcclusionPortal)
		{
			this.m_OcclusionPortal.open = true;
		}
		if (this.m_DoorType == GenericDoorController.DOOR_TYPE.METAL)
		{
			this.m_OpeningAudioObject = GameManager.Instance.AudioManager.PlayAtPosition(this.m_MechanicalOpenClip, base.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		}
		else if (this.m_DoorType == GenericDoorController.DOOR_TYPE.GATE)
		{
			this.m_OpeningAudioObject = GameManager.Instance.AudioManager.PlayAtPosition(this.m_GateOpenClip, base.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		}
		else if (this.m_DoorType == GenericDoorController.DOOR_TYPE.BIG_DOOR)
		{
			this.m_OpeningAudioObject = GameManager.Instance.AudioManager.PlayAtPosition(this.m_BigDoorClip, base.transform.position + Vector3.down * 6f, AudioObjectType.SOUND_EFFECT, 0, false, null);
		}
		if (this.m_EnableSingleDoor)
		{
			if (this.m_SingleDoor.IsOpen)
			{
				this.m_Sequence.Insert(this.m_OpenDelay, this.m_SingleDoor.Door.DOLocalRotate(this.m_SingleDoor.Open.localEulerAngles, this.m_OpenSpeed, RotateMode.Fast).SetEase(this.m_OpenEase));
			}
			else
			{
				this.m_Sequence.Insert(this.m_OpenDelay, this.m_SingleDoor.Door.DOLocalMove(this.m_SingleDoor.Slide.localPosition, this.m_OpenSpeed, false).SetEase(this.m_OpenEase));
			}
		}
		else if (this.m_EnableDoubleDoor)
		{
			if (this.m_LeftDoor.IsOpen)
			{
				this.m_Sequence.Insert(this.m_OpenDelay, this.m_LeftDoor.Door.DOLocalRotate(this.m_LeftDoor.Open.localEulerAngles, this.m_OpenSpeed, RotateMode.Fast).SetEase(this.m_OpenEase));
			}
			else
			{
				this.m_Sequence.Insert(this.m_OpenDelay, this.m_LeftDoor.Door.DOLocalMove(this.m_LeftDoor.Slide.localPosition, this.m_OpenSpeed, false).SetEase(this.m_OpenEase));
			}
			if (this.m_RightDoor.IsOpen)
			{
				this.m_Sequence.Insert(this.m_OpenDelay, this.m_RightDoor.Door.DOLocalRotate(this.m_RightDoor.Open.localEulerAngles, this.m_OpenSpeed, RotateMode.Fast).SetEase(this.m_OpenEase));
			}
			else
			{
				this.m_Sequence.Insert(this.m_OpenDelay, this.m_RightDoor.Door.DOLocalMove(this.m_RightDoor.Slide.localPosition, this.m_OpenSpeed, false).SetEase(this.m_OpenEase));
			}
		}
		this.m_Sequence.OnComplete(new TweenCallback(this.OpenOnComplete));
	}

	// Token: 0x060011E1 RID: 4577 RVA: 0x000649F7 File Offset: 0x00062BF7
	private void OpenOnComplete()
	{
		this.IsOpen = true;
		this.OnOpened.Send(this);
	}

	// Token: 0x060011E2 RID: 4578 RVA: 0x00064A0C File Offset: 0x00062C0C
	public void ForceClose()
	{
		this.KillSequence();
		if (this.m_OcclusionPortal)
		{
			this.m_OcclusionPortal.open = false;
		}
		if (!this.m_EnableSingleDoor)
		{
			if (this.m_EnableDoubleDoor)
			{
				if (this.m_LeftDoor.IsOpen)
				{
					this.m_LeftDoor.Door.localEulerAngles = this.m_LeftDoor.InitialRotation;
				}
				else
				{
					this.m_LeftDoor.Door.localPosition = this.m_LeftDoor.InitialPosition;
				}
				if (this.m_RightDoor.IsOpen)
				{
					this.m_RightDoor.Door.localEulerAngles = this.m_RightDoor.InitialRotation;
					return;
				}
				this.m_RightDoor.Door.localPosition = this.m_RightDoor.InitialPosition;
			}
			return;
		}
		if (this.m_SingleDoor.IsOpen)
		{
			this.m_SingleDoor.Door.localEulerAngles = this.m_SingleDoor.InitialRotation;
			return;
		}
		this.m_SingleDoor.Door.localPosition = this.m_SingleDoor.InitialPosition;
	}

	// Token: 0x060011E3 RID: 4579 RVA: 0x00064B1C File Offset: 0x00062D1C
	public void Close()
	{
		this.OnClose.Send(this);
		this.ResetSequence();
		if (this.m_OpeningAudioObject != null && this.m_OpeningAudioObject.AudioSource.isPlaying)
		{
			this.m_OpeningAudioObject.Stop();
			this.m_OpeningAudioObject = null;
		}
		if (this.m_DoorType == GenericDoorController.DOOR_TYPE.METAL || this.m_DoorType == GenericDoorController.DOOR_TYPE.BIG_DOOR)
		{
			GameManager.Instance.AudioManager.PlayAtPosition(this.m_GateCloseClip, base.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		}
		if (this.m_EnableSingleDoor)
		{
			if (this.m_SingleDoor.IsOpen)
			{
				this.m_Sequence.Insert(this.m_CloseDelay, this.m_SingleDoor.Door.DOLocalRotate(this.m_SingleDoor.InitialRotation, this.m_CloseSpeed, RotateMode.Fast).SetEase(this.m_CloseEase));
			}
			else
			{
				this.m_Sequence.Insert(this.m_CloseDelay, this.m_SingleDoor.Door.DOLocalMove(this.m_SingleDoor.InitialPosition, this.m_CloseSpeed, false).SetEase(this.m_CloseEase));
			}
		}
		else if (this.m_EnableDoubleDoor)
		{
			if (this.m_LeftDoor.IsOpen)
			{
				this.m_Sequence.Insert(this.m_CloseDelay, this.m_LeftDoor.Door.DOLocalRotate(this.m_LeftDoor.InitialRotation, this.m_CloseSpeed, RotateMode.Fast).SetEase(this.m_CloseEase));
			}
			else
			{
				this.m_Sequence.Insert(this.m_CloseDelay, this.m_LeftDoor.Door.DOLocalMove(this.m_LeftDoor.InitialPosition, this.m_CloseSpeed, false).SetEase(this.m_CloseEase));
			}
			if (this.m_RightDoor.IsOpen)
			{
				this.m_Sequence.Insert(this.m_CloseDelay, this.m_RightDoor.Door.DOLocalRotate(this.m_RightDoor.InitialRotation, this.m_CloseSpeed, RotateMode.Fast).SetEase(this.m_CloseEase));
			}
			else
			{
				this.m_Sequence.Insert(this.m_CloseDelay, this.m_RightDoor.Door.DOLocalMove(this.m_RightDoor.InitialPosition, this.m_CloseSpeed, false).SetEase(this.m_CloseEase));
			}
		}
		this.m_Sequence.OnComplete(new TweenCallback(this.CloseOnComplete));
	}

	// Token: 0x060011E4 RID: 4580 RVA: 0x00064D80 File Offset: 0x00062F80
	private void CloseOnComplete()
	{
		if (this.m_OcclusionPortal)
		{
			this.m_OcclusionPortal.open = false;
		}
		this.IsOpen = false;
		this.OnClosed.Send(this);
	}

	// Token: 0x060011E5 RID: 4581 RVA: 0x00064DAE File Offset: 0x00062FAE
	private void ResetSequence()
	{
		this.KillSequence();
		this.m_Sequence = DOTween.Sequence();
	}

	// Token: 0x060011E6 RID: 4582 RVA: 0x00064DC1 File Offset: 0x00062FC1
	private void KillSequence()
	{
		if (this.m_Sequence != null)
		{
			this.m_Sequence.Kill(false);
			this.m_Sequence = null;
		}
	}

	// Token: 0x060011E7 RID: 4583 RVA: 0x00064DE0 File Offset: 0x00062FE0
	protected override void OnDisposed()
	{
		this.KillSequence();
		this.OnClose = null;
		this.OnClosed = null;
		this.OnOpen = null;
		this.OnOpened = null;
		this.m_GateOpenClip = null;
		this.m_GateCloseClip = null;
		this.m_MechanicalOpenClip = null;
		this.m_BigDoorClip = null;
		base.OnDisposed();
	}

	// Token: 0x04001155 RID: 4437
	[Header("[Single Door Options]")]
	[SerializeField]
	private bool m_EnableSingleDoor = true;

	// Token: 0x04001156 RID: 4438
	[SerializeField]
	private GenericDoorController.DoorInfo m_SingleDoor;

	// Token: 0x04001157 RID: 4439
	[Header("[Double Door Options]")]
	[SerializeField]
	private bool m_EnableDoubleDoor;

	// Token: 0x04001158 RID: 4440
	[SerializeField]
	private GenericDoorController.DoorInfo m_LeftDoor;

	// Token: 0x04001159 RID: 4441
	[SerializeField]
	private GenericDoorController.DoorInfo m_RightDoor;

	// Token: 0x0400115A RID: 4442
	[Header("Open Options")]
	[SerializeField]
	private float m_OpenDelay;

	// Token: 0x0400115B RID: 4443
	[SerializeField]
	private float m_OpenSpeed = 2f;

	// Token: 0x0400115C RID: 4444
	[SerializeField]
	private Ease m_OpenEase = Ease.InOutQuad;

	// Token: 0x0400115D RID: 4445
	[Header("Close Options")]
	[SerializeField]
	private float m_CloseDelay;

	// Token: 0x0400115E RID: 4446
	[SerializeField]
	private float m_CloseSpeed = 2f;

	// Token: 0x0400115F RID: 4447
	[SerializeField]
	private Ease m_CloseEase = Ease.InOutQuad;

	// Token: 0x04001160 RID: 4448
	[Header("Audio Options")]
	[SerializeField]
	private GenericDoorController.DOOR_TYPE m_DoorType;

	// Token: 0x04001161 RID: 4449
	private Sequence m_Sequence;

	// Token: 0x04001162 RID: 4450
	private OcclusionPortal m_OcclusionPortal;

	// Token: 0x04001163 RID: 4451
	private AudioObject m_OpeningAudioObject;

	// Token: 0x04001164 RID: 4452
	private AudioClip m_MechanicalOpenClip;

	// Token: 0x04001165 RID: 4453
	private AudioClip m_GateOpenClip;

	// Token: 0x04001166 RID: 4454
	private AudioClip m_GateCloseClip;

	// Token: 0x04001167 RID: 4455
	private AudioClip m_BigDoorClip;

	// Token: 0x02000581 RID: 1409
	public enum DOOR_TYPE
	{
		// Token: 0x0400220D RID: 8717
		METAL,
		// Token: 0x0400220E RID: 8718
		GATE,
		// Token: 0x0400220F RID: 8719
		SKULL_DOORS,
		// Token: 0x04002210 RID: 8720
		HATCH,
		// Token: 0x04002211 RID: 8721
		BIG_DOOR
	}

	// Token: 0x02000582 RID: 1410
	[Serializable]
	public class DoorInfo
	{
		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x06002AF5 RID: 10997 RVA: 0x001054B0 File Offset: 0x001036B0
		// (set) Token: 0x06002AF6 RID: 10998 RVA: 0x001054B8 File Offset: 0x001036B8
		public Vector3 InitialPosition { get; set; }

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x06002AF7 RID: 10999 RVA: 0x001054C1 File Offset: 0x001036C1
		// (set) Token: 0x06002AF8 RID: 11000 RVA: 0x001054C9 File Offset: 0x001036C9
		public Vector3 InitialRotation { get; set; }

		// Token: 0x04002212 RID: 8722
		public bool IsOpen;

		// Token: 0x04002213 RID: 8723
		public Transform Door;

		// Token: 0x04002214 RID: 8724
		public Transform Open;

		// Token: 0x04002215 RID: 8725
		public Transform Slide;
	}
}
