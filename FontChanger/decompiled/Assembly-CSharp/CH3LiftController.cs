using System;
using System.Collections.Generic;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x02000085 RID: 133
public class CH3LiftController : TMGMonoBehaviour
{
	// Token: 0x1400000B RID: 11
	// (add) Token: 0x060005CE RID: 1486 RVA: 0x000258E8 File Offset: 0x00023AE8
	// (remove) Token: 0x060005CF RID: 1487 RVA: 0x00025920 File Offset: 0x00023B20
	public event EventHandler OnAliceDoorClosed;

	// Token: 0x170000B7 RID: 183
	// (get) Token: 0x060005D0 RID: 1488 RVA: 0x00025955 File Offset: 0x00023B55
	private BorisAi m_Boris
	{
		get
		{
			return GameManager.Instance.CharacterManager.Boris;
		}
	}

	// Token: 0x170000B8 RID: 184
	// (get) Token: 0x060005D1 RID: 1489 RVA: 0x00025966 File Offset: 0x00023B66
	// (set) Token: 0x060005D2 RID: 1490 RVA: 0x0002596E File Offset: 0x00023B6E
	public bool IsInCart { get; private set; }

	// Token: 0x170000B9 RID: 185
	// (get) Token: 0x060005D3 RID: 1491 RVA: 0x00025977 File Offset: 0x00023B77
	public CH3LiftContainer CurrentFloor
	{
		get
		{
			return this.m_CurrentFloor;
		}
	}

	// Token: 0x170000BA RID: 186
	// (get) Token: 0x060005D4 RID: 1492 RVA: 0x0002597F File Offset: 0x00023B7F
	public Transform Lift
	{
		get
		{
			return this.m_Lift;
		}
	}

	// Token: 0x060005D5 RID: 1493 RVA: 0x00025988 File Offset: 0x00023B88
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_AliceLiftEntranceClips = GameManager.Instance.GetAudioClips("Audio/DIA/CH3/Alice/MonologueLift/");
		this.m_AliceLiftExitClips = GameManager.Instance.GetAudioClips("Audio/DIA/CH3/Alice/MonologueLiftExit/");
		this.m_ButtonClips = GameManager.Instance.GetAudioClips("Audio/SFX/GenericButtons/");
		this.m_LiftDepartClip = GameManager.Instance.GetAudioClip("Audio/SFX/Lift/SFX_Lift_Depart");
		this.m_LiftLoop = GameManager.Instance.GetAudioClip("Audio/SFX/Lift/SFX_Lift_Loop");
		this.m_LiftAriveClip = GameManager.Instance.GetAudioClip("Audio/SFX/Lift/SFX_Lift_Arrive");
		for (int i = 0; i < this.m_Buttons.Count; i++)
		{
			CH3LiftContainer floor = this.m_Buttons[i].Floor;
			floor.SetID(i);
			floor.OnCalled += this.HandleLiftOnCalled;
		}
		this.m_ActivateButtonTrigger.SetActive(true);
		this.m_ActivateButtonTrigger.OnEnter += this.HandleLiftOnEnter;
		this.m_ActivateButtonTrigger.OnExit += this.HandleLiftOnExit;
		this.m_LiftSpeed = 12f;
		this.m_CurrentFloor = this.m_Buttons[1].Floor;
		this.m_Lift.position = this.m_CurrentFloor.CarPosition;
		this.m_ExteriorCollision.SetActive(false);
		this.m_ButtonOpen.SetActive(false);
		this.HasDialogie = false;
	}

	// Token: 0x060005D6 RID: 1494 RVA: 0x00025AE9 File Offset: 0x00023CE9
	private void HandleLiftOnExit(object sender, EventArgs e)
	{
		this.IsInCart = false;
	}

	// Token: 0x060005D7 RID: 1495 RVA: 0x00025AF2 File Offset: 0x00023CF2
	private void HandleLiftOnEnter(object sender, EventArgs e)
	{
		this.IsInCart = true;
	}

	// Token: 0x060005D8 RID: 1496 RVA: 0x00025AFC File Offset: 0x00023CFC
	private void Update()
	{
		if (GameManager.Instance.isPaused || !GameManager.Instance.Player)
		{
			return;
		}
		if (this.m_HasTimer && this.m_CurrentFloor != null && !this.m_CurrentFloor.IsClosed)
		{
			this.m_Timer += Time.deltaTime;
			if (this.m_Timer > this.m_TimerLimit && !this.IsInCart)
			{
				this.m_HasTimer = false;
				this.m_Timer = 0f;
				this.m_ExteriorCollision.SetActive(true);
				this.m_CurrentFloor.OnClosed += this.HandleLiftGateAutoOnClosed;
				for (int i = 0; i < this.m_Buttons.Count; i++)
				{
					this.m_Buttons[i].Floor.Close(false);
				}
			}
		}
		if (this.m_LiftMoveAudio != null && this.m_LiftMoveAudio.AudioSource.isPlaying)
		{
			Vector3 vector = GameManager.Instance.Player.transform.position + GameManager.Instance.Player.transform.forward * 2f + Vector3.down * 2f - this.m_Lift.position;
			this.m_LiftAudio.position = this.m_Lift.position + Vector3.ClampMagnitude(vector, 8f);
		}
	}

	// Token: 0x060005D9 RID: 1497 RVA: 0x00025C88 File Offset: 0x00023E88
	public void InitialArrival()
	{
		this.m_CurrentFloor = this.m_Buttons[0].Floor;
		this.m_WasCalled = true;
		this.m_IsInitialArrival = true;
		this.DOLiftMove(this.m_CurrentFloor).OnComplete(new TweenCallback(this.HandleMoveOnComplete));
	}

	// Token: 0x060005DA RID: 1498 RVA: 0x00025CD8 File Offset: 0x00023ED8
	public void GoToAlice(float speedOffset = 0f, bool hasDialogue = true)
	{
		this.RemoveListeners();
		this.DisableLift();
		this.m_IsInitialArrival = true;
		this.HasDialogie = hasDialogue;
		this.m_LiftSpeedMultiplier = 33f - speedOffset;
		this.m_CurrentFloor.OnClosed += this.HandleLiftGateOnClosed;
		this.m_CurrentFloor = this.m_AliceFloor;
		if (this.HasDialogie)
		{
			for (int i = 0; i < this.m_AliceLiftEntranceClips.Length; i++)
			{
				AudioObject audioObject = GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_AliceLiftEntranceClips[i], SubtitleConstants.DIALOGUE_CH3_ALICE_LIFT_01[i], true));
				if (i == this.m_AliceLiftEntranceClips.Length - 1)
				{
					audioObject.OnComplete += delegate(object _sender, EventArgs _e)
					{
						GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_16", "OBJECTIVES/CH3_OBJECTIVE_16_TIP", 4f, false, 0f));
					};
				}
			}
		}
		if (this.HasDialogie)
		{
			this.EnterLift();
		}
		for (int j = 0; j < this.m_Buttons.Count; j++)
		{
			this.m_Buttons[j].Floor.Close(false);
		}
	}

	// Token: 0x060005DB RID: 1499 RVA: 0x00025DD8 File Offset: 0x00023FD8
	public void ForceCloseLift()
	{
		for (int i = 0; i < this.m_Buttons.Count; i++)
		{
			this.m_Buttons[i].Floor.ForceClose();
		}
	}

	// Token: 0x060005DC RID: 1500 RVA: 0x00025E14 File Offset: 0x00024014
	public void GoToFloor(int floor, bool isInitialArrival = false, bool wasCalled = false)
	{
		this.RemoveListeners();
		this.DisableLift();
		this.m_WasCalled = wasCalled;
		this.m_IsInitialArrival = isInitialArrival;
		this.m_LiftSpeedMultiplier = 0f - this.m_LiftSpeed;
		this.m_CurrentFloor = this.m_Buttons[floor].Floor;
		for (int i = 0; i < this.m_Buttons.Count; i++)
		{
			bool flag = this.m_Buttons[i].Floor == this.m_CurrentFloor;
			this.m_Buttons[i].Floor.Close(flag);
		}
		this.DOLiftMove(this.m_CurrentFloor).OnComplete(new TweenCallback(this.HandleGoToFloorOnComplete));
	}

	// Token: 0x060005DD RID: 1501 RVA: 0x00025ECC File Offset: 0x000240CC
	private void HandleGoToFloorOnComplete()
	{
		base.DebugLog("[LIFT] - GoToFloorOnComplete");
		for (int i = 0; i < this.m_Buttons.Count; i++)
		{
			this.m_Buttons[i].Floor.CanCall = true;
		}
		this.m_LiftMoveAudio.Clear();
		this.m_ExteriorCollision.SetActive(false);
		this.m_CurrentFloor.OnClosing += this.HandleLiftGateOnClosing;
		this.m_CurrentFloor.OnOpened += this.HandleLiftGateOnOpened;
		this.m_CurrentFloor.ForceOpen(this.m_WasCalled);
	}

	// Token: 0x060005DE RID: 1502 RVA: 0x00025F68 File Offset: 0x00024168
	public void GoToRandomFloor()
	{
		base.DebugLog("[LIFT] - Going to random floor!");
		CH3LiftContainer floor = this.m_Buttons[Random.Range(0, this.m_Buttons.Count - 1)].Floor;
		if (floor == this.m_CurrentFloor)
		{
			return;
		}
		this.RemoveListeners();
		this.m_LiftSpeedMultiplier = 0f;
		this.m_CurrentFloor.OnClosed += this.HandleLiftGateOnClosed;
		this.m_CurrentFloor = floor;
		this.m_WasCalled = true;
		for (int i = 0; i < this.m_Buttons.Count; i++)
		{
			this.m_Buttons[i].Floor.Close(false);
		}
	}

	// Token: 0x060005DF RID: 1503 RVA: 0x00026018 File Offset: 0x00024218
	public void EnableBoris()
	{
		this.m_Boris.StopWaypointPathing();
		this.m_Boris.transform.position = this.m_BorisIdlePosition.position;
		this.m_Boris.transform.eulerAngles = this.m_BorisIdlePosition.eulerAngles;
		this.m_Boris.transform.SetParent(this.m_Lift);
		this.m_Boris.LookAtPlayer();
	}

	// Token: 0x060005E0 RID: 1504 RVA: 0x00026088 File Offset: 0x00024288
	public void CloseLift()
	{
		base.DebugLog("[LIFT] - CloseLift - Collision Enabled");
		this.m_ExteriorCollision.SetActive(true);
		for (int i = 0; i < this.m_Buttons.Count; i++)
		{
			this.m_Buttons[i].Floor.Close(false);
		}
	}

	// Token: 0x060005E1 RID: 1505 RVA: 0x000260D9 File Offset: 0x000242D9
	private void HandleLiftGateAutoOnClosed(object sender, EventArgs e)
	{
		base.DebugLog("[LIFT] - Auto Closing");
		(sender as CH3LiftContainer).OnClosed -= this.HandleLiftGateAutoOnClosed;
		if (this.IsInCart)
		{
			this.RemoveListeners();
			this.AddListeners();
		}
		this.EnableLift();
	}

	// Token: 0x060005E2 RID: 1506 RVA: 0x00026118 File Offset: 0x00024318
	private void HandleLiftOnCalled(object sender, EventArgs e)
	{
		CH3LiftContainer ch3LiftContainer = (CH3LiftContainer)sender;
		base.DebugLog("[LIFT] - Calling Lift From Floor: " + ch3LiftContainer.gameObject.name);
		this.m_WasCalled = true;
		this.m_LiftSpeedMultiplier = 8f;
		this.DisableLift();
		if (ch3LiftContainer.ID == this.m_CurrentFloor.ID)
		{
			this.m_HasTimer = true;
			this.m_Timer = 0f;
			this.m_ExteriorCollision.SetActive(false);
			ch3LiftContainer.OnOpened += this.HandleLiftGateOnOpened;
			for (int i = 0; i < this.m_Buttons.Count; i++)
			{
				if (!this.m_Buttons[i].Floor.Equals(ch3LiftContainer))
				{
					this.m_Buttons[i].Floor.Close(false);
				}
			}
			ch3LiftContainer.Open(this.m_WasCalled, false);
			return;
		}
		this.m_CurrentFloor = ch3LiftContainer;
		for (int j = 0; j < this.m_Buttons.Count; j++)
		{
			this.m_Buttons[j].Floor.Close(false);
		}
		this.DOLiftMove(ch3LiftContainer).OnComplete(new TweenCallback(this.HandleMoveOnComplete));
	}

	// Token: 0x060005E3 RID: 1507 RVA: 0x00026248 File Offset: 0x00024448
	private void HandleButtonOnInteracted(object sender, EventArgs e)
	{
		if (this.m_CurrentFloor.IsAnimating)
		{
			base.DebugLog("[LIFT] - (" + this.m_CurrentFloor.gameObject.name + ") - Wait for doors to stop animating, then press a floor");
			return;
		}
		CH3LiftButton ch3LiftButton = (CH3LiftButton)sender;
		base.DebugLog("[LIFT] - Floor (" + ch3LiftButton.gameObject.name + ") Pressed.");
		this.PlayAudio(ref this.m_ButtonClips);
		this.RemoveListeners();
		this.m_LiftSpeedMultiplier = 0f;
		this.m_CurrentFloor.OnClosed += this.HandleLiftGateOnClosed;
		this.m_CurrentFloor = ch3LiftButton.Floor;
		this.m_WasCalled = false;
		this.EnterLift();
		for (int i = 0; i < this.m_Buttons.Count; i++)
		{
			this.m_Buttons[i].Floor.Close(false);
		}
	}

	// Token: 0x060005E4 RID: 1508 RVA: 0x0002632C File Offset: 0x0002452C
	private void HandleLiftGateOnClosed(object sender, EventArgs e)
	{
		base.DebugLog("[LIFT] - Floor (" + (sender as CH3LiftContainer).gameObject.name + ") Doors Closing");
		for (int i = 0; i < this.m_Buttons.Count; i++)
		{
			this.m_Buttons[i].Floor.OnClosed -= this.HandleLiftGateOnClosed;
			if (!this.m_IsInitialArrival)
			{
				this.m_Buttons[i].Floor.EnableCalling();
			}
		}
		this.DOLiftMove(this.m_CurrentFloor).OnComplete(new TweenCallback(this.HandleMoveOnComplete));
	}

	// Token: 0x060005E5 RID: 1509 RVA: 0x000263D2 File Offset: 0x000245D2
	private void EnterLift()
	{
		base.DebugLog("[LIFT] - EnterLift - Collision Enabled");
		this.m_ExteriorCollision.SetActive(true);
		GameManager.Instance.Player.transform.SetParent(this.m_Lift);
	}

	// Token: 0x060005E6 RID: 1510 RVA: 0x00026408 File Offset: 0x00024608
	private Sequence DOLiftMove(CH3LiftContainer floor)
	{
		base.DebugLog("[LIFT] - Moving Lift To Floor: " + floor.gameObject.name);
		for (int i = 0; i < this.m_Buttons.Count; i++)
		{
			this.m_Buttons[i].Floor.CanCall = false;
		}
		float num = (float)floor.ID * 0.75f;
		if (num < 1f)
		{
			num = 1f;
		}
		this.m_LiftMoveAudio = GameManager.Instance.AudioManager.PlayAtPosition(this.m_LiftDepartClip, this.m_LiftAudio.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		this.m_LiftMoveAudio.OnComplete += delegate(object sender, EventArgs e)
		{
			this.m_LiftMoveAudio.Clear();
			this.m_LiftMoveAudio = GameManager.Instance.AudioManager.PlayAtPosition(this.m_LiftLoop, this.m_LiftAudio.position, AudioObjectType.SOUND_EFFECT, -1, false, this.m_LiftAudio);
		};
		this.ResetSequence();
		this.m_LiftSequence.Insert(0f, this.m_Cables.DOScaleY(num, this.m_LiftSpeed + this.m_LiftSpeedMultiplier).SetEase(this.m_AnimationCure));
		this.m_LiftSequence.Insert(0f, this.m_Lift.DOMove(floor.CarPosition, this.m_LiftSpeed + this.m_LiftSpeedMultiplier, false).SetEase(this.m_AnimationCure));
		return this.m_LiftSequence;
	}

	// Token: 0x060005E7 RID: 1511 RVA: 0x00026538 File Offset: 0x00024738
	private void HandleMoveOnComplete()
	{
		base.DebugLog("[LIFT] - Lift Arrived");
		for (int i = 0; i < this.m_Buttons.Count; i++)
		{
			this.m_Buttons[i].Floor.CanCall = true;
		}
		this.m_LiftMoveAudio.Clear();
		this.m_LiftMoveAudio = GameManager.Instance.AudioManager.PlayAtPosition(this.m_LiftAriveClip, this.m_LiftAudio.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		this.m_ExteriorCollision.SetActive(false);
		if (GameManager.Instance.Player.transform.parent != null)
		{
			GameManager.Instance.Player.transform.SetParent(null);
		}
		this.m_CurrentFloor.OnClosing += this.HandleLiftGateOnClosing;
		this.m_CurrentFloor.OnOpened += this.HandleLiftGateOnOpened;
		if (this.HasDialogie)
		{
			this.HasDialogie = false;
			this.m_WasCalled = false;
			for (int j = 0; j < this.m_AliceLiftExitClips.Length; j++)
			{
				GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_AliceLiftExitClips[j], SubtitleConstants.DIALOGUE_CH3_ALICE_LIFT_02[j], true));
			}
			this.m_CurrentFloor.Open(true, false);
			return;
		}
		this.m_CurrentFloor.Open(this.m_WasCalled, this.m_IsInitialArrival);
	}

	// Token: 0x060005E8 RID: 1512 RVA: 0x0002668B File Offset: 0x0002488B
	private void HandleLiftGateOnOpened(object sender, EventArgs e)
	{
		if (this.m_IsInitialArrival)
		{
			this.m_IsInitialArrival = false;
			return;
		}
		this.RemoveListeners();
		this.AddListeners();
		this.EnableLift();
		(sender as CH3LiftContainer).DisableCalling();
	}

	// Token: 0x060005E9 RID: 1513 RVA: 0x000266BC File Offset: 0x000248BC
	private void HandleLiftGateOnClosing(object sender, EventArgs e)
	{
		base.DebugLog("[LIFT] - Closing Door on Floor: " + (sender as CH3LiftContainer).gameObject.name);
		(sender as CH3LiftContainer).OnClosing -= this.HandleLiftGateOnClosing;
		this.m_ExteriorCollision.SetActive(true);
	}

	// Token: 0x060005EA RID: 1514 RVA: 0x0002670C File Offset: 0x0002490C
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

	// Token: 0x060005EB RID: 1515 RVA: 0x00026754 File Offset: 0x00024954
	public void EnableLift()
	{
		for (int i = 0; i < this.m_Buttons.Count; i++)
		{
			this.m_Buttons[i].Floor.DisableCalling();
			this.m_Buttons[i].Floor.EnableCalling();
		}
	}

	// Token: 0x060005EC RID: 1516 RVA: 0x000267A4 File Offset: 0x000249A4
	public void DisableLift()
	{
		base.DebugLog("[LIFT] - Disable All Calling");
		for (int i = 0; i < this.m_Buttons.Count; i++)
		{
			this.m_Buttons[i].Floor.DisableCalling();
		}
	}

	// Token: 0x060005ED RID: 1517 RVA: 0x000267E8 File Offset: 0x000249E8
	public void ActivateFinale()
	{
		this.RemoveListeners();
		this.DisableLift();
		this.m_WasCalled = true;
		this.m_IsInitialArrival = true;
		this.m_HasTimer = false;
		if (this.m_CurrentFloor == this.m_AliceFloor)
		{
			this.HandleGoToAliceFinaleFloorOnComplete();
			return;
		}
		this.m_CurrentFloor = this.m_AliceFloor;
		this.m_LiftSpeedMultiplier = 8f;
		for (int i = 0; i < this.m_Buttons.Count; i++)
		{
			this.m_Buttons[i].Floor.Close(false);
		}
		this.DOLiftMove(this.m_CurrentFloor).OnComplete(new TweenCallback(this.HandleGoToAliceFinaleFloorOnComplete));
	}

	// Token: 0x060005EE RID: 1518 RVA: 0x00026894 File Offset: 0x00024A94
	private void HandleGoToAliceFinaleFloorOnComplete()
	{
		for (int i = 0; i < this.m_Buttons.Count; i++)
		{
			CH3LiftContainer floor = this.m_Buttons[i].Floor;
			floor.ClearAllEventHandlers();
			floor.DisableCalling();
			floor.CanCall = false;
		}
		this.m_ExteriorCollision.SetActive(false);
		this.m_CurrentFloor.Open(this.m_WasCalled, false);
		this.DisableLift();
		this.RemoveListeners();
	}

	// Token: 0x060005EF RID: 1519 RVA: 0x00026904 File Offset: 0x00024B04
	public void FinaleCloseAliceFloor()
	{
		this.m_AliceFloor.OnClosed += this.HandleFinalAliceDoorOnClosed;
		this.DisableLift();
		this.RemoveListeners();
		this.m_AliceFloor.Close(false);
		this.m_HasTimer = false;
	}

	// Token: 0x060005F0 RID: 1520 RVA: 0x0002693C File Offset: 0x00024B3C
	private void HandleFinalAliceDoorOnClosed(object sender, EventArgs e)
	{
		this.m_AliceFloor.OnClosed -= this.HandleFinalAliceDoorOnClosed;
		this.DisableLift();
		this.RemoveListeners();
		this.m_HasTimer = false;
		this.OnAliceDoorClosed.Send(this);
	}

	// Token: 0x060005F1 RID: 1521 RVA: 0x00026974 File Offset: 0x00024B74
	public void UnlockBasement()
	{
		this.m_CanGoToBasement = true;
		this.RemoveListeners();
		this.AddListeners();
		this.EnableLift();
	}

	// Token: 0x060005F2 RID: 1522 RVA: 0x0002698F File Offset: 0x00024B8F
	private void ResetSequence()
	{
		this.KillSequence();
		this.m_LiftSequence = DOTween.Sequence();
	}

	// Token: 0x060005F3 RID: 1523 RVA: 0x000269A2 File Offset: 0x00024BA2
	private void KillSequence()
	{
		if (this.m_LiftSequence != null)
		{
			this.m_LiftSequence.Kill(false);
			this.m_LiftSequence = null;
		}
	}

	// Token: 0x060005F4 RID: 1524 RVA: 0x000269C0 File Offset: 0x00024BC0
	private void HandleButtonOpenOnInteracted(object sender, EventArgs e)
	{
		base.DebugLog("[LIFT BUTTON] - Door Button Pressed");
		this.PlayAudio(ref this.m_ButtonClips);
		if (this.m_CurrentFloor.IsAnimating)
		{
			base.DebugLog("[LIFT BUTTON] - Canceled, door is currently animating.");
			return;
		}
		if (this.m_CurrentFloor.IsClosed)
		{
			this.m_ExteriorCollision.SetActive(false);
			this.m_CurrentFloor.Open(false, false);
			return;
		}
		this.m_ExteriorCollision.SetActive(true);
		this.m_CurrentFloor.Close(false);
	}

	// Token: 0x060005F5 RID: 1525 RVA: 0x00026A40 File Offset: 0x00024C40
	private void AddListeners()
	{
		base.DebugLog("[LIFT] - Enable All Buttons");
		for (int i = 0; i < this.m_Buttons.Count; i++)
		{
			CH3LiftButton ch3LiftButton = this.m_Buttons[i];
			if (this.m_CurrentFloor.ID == i)
			{
				base.DebugLog("[LIFT] - (" + this.m_CurrentFloor.gameObject.name + ") - Disabling Current Floor");
				ch3LiftButton.Disable();
				ch3LiftButton.OnPressed -= this.HandleButtonOnInteracted;
			}
			else if (i == this.m_Buttons.Count - 1 && !this.m_CanGoToBasement)
			{
				base.DebugLog(string.Concat(new string[]
				{
					"[LIFT] - (",
					this.m_CurrentFloor.gameObject.name,
					") - Disabling Bottom Floor (m_CanGoToBasement =",
					this.m_CanGoToBasement.ToString(),
					")"
				}));
				ch3LiftButton.Disable();
				ch3LiftButton.OnPressed -= this.HandleButtonOnInteracted;
			}
			else
			{
				ch3LiftButton.Enable();
				ch3LiftButton.OnPressed += this.HandleButtonOnInteracted;
			}
		}
		this.m_ButtonOpen.SetActive(true);
		this.m_ButtonOpen.OnInteracted += this.HandleButtonOpenOnInteracted;
	}

	// Token: 0x060005F6 RID: 1526 RVA: 0x00026B88 File Offset: 0x00024D88
	private void RemoveListeners()
	{
		base.DebugLog("[LIFT] - Disaable All Buttons");
		for (int i = 0; i < this.m_Buttons.Count; i++)
		{
			CH3LiftButton ch3LiftButton = this.m_Buttons[i];
			ch3LiftButton.Disable();
			ch3LiftButton.OnPressed -= this.HandleButtonOnInteracted;
		}
		this.m_ButtonOpen.SetActive(false);
		this.m_ButtonOpen.OnInteracted -= this.HandleButtonOpenOnInteracted;
	}

	// Token: 0x060005F7 RID: 1527 RVA: 0x00026BFC File Offset: 0x00024DFC
	protected override void OnDisposed()
	{
		this.RemoveListeners();
		this.m_ActivateButtonTrigger.OnEnter -= this.HandleLiftOnEnter;
		this.m_ActivateButtonTrigger.OnExit -= this.HandleLiftOnExit;
		if (this.m_LiftSequence != null)
		{
			this.m_LiftSequence.Kill(false);
			this.m_LiftSequence = null;
		}
		this.m_LiftMoveAudio = null;
		this.m_AliceLiftEntranceClips = null;
		this.m_AliceLiftExitClips = null;
		this.m_ButtonClips = null;
		this.m_LiftDepartClip = null;
		this.m_LiftLoop = null;
		this.m_LiftAriveClip = null;
		base.OnDisposed();
	}

	// Token: 0x04000564 RID: 1380
	private const float LIFT_SPEED_ORIGIN = 12f;

	// Token: 0x04000565 RID: 1381
	[Header("EventTriggers")]
	[SerializeField]
	private EventTrigger m_ActivateButtonTrigger;

	// Token: 0x04000566 RID: 1382
	[Header("GameObjects")]
	[SerializeField]
	private GameObject m_ExteriorCollision;

	// Token: 0x04000567 RID: 1383
	[Header("Transforms")]
	[SerializeField]
	private Transform m_Lift;

	// Token: 0x04000568 RID: 1384
	[SerializeField]
	private Transform m_Cables;

	// Token: 0x04000569 RID: 1385
	[SerializeField]
	private Transform m_LiftAudio;

	// Token: 0x0400056A RID: 1386
	[Header("Buttons")]
	[SerializeField]
	private List<CH3LiftButton> m_Buttons;

	// Token: 0x0400056B RID: 1387
	[SerializeField]
	private Interactable m_ButtonOpen;

	// Token: 0x0400056C RID: 1388
	[Header("Lift Containers")]
	[SerializeField]
	private CH3LiftContainer m_AliceFloor;

	// Token: 0x0400056D RID: 1389
	[Header("Animations")]
	[SerializeField]
	private AnimationCurve m_AnimationCure;

	// Token: 0x0400056E RID: 1390
	[Header("Boris")]
	[SerializeField]
	private Transform m_BorisIdlePosition;

	// Token: 0x0400056F RID: 1391
	private CH3LiftContainer m_CurrentFloor;

	// Token: 0x04000570 RID: 1392
	private Sequence m_LiftSequence;

	// Token: 0x04000571 RID: 1393
	private AudioClip[] m_AliceLiftEntranceClips;

	// Token: 0x04000572 RID: 1394
	private AudioClip[] m_AliceLiftExitClips;

	// Token: 0x04000573 RID: 1395
	private AudioClip[] m_ButtonClips;

	// Token: 0x04000574 RID: 1396
	private AudioClip m_LiftDepartClip;

	// Token: 0x04000575 RID: 1397
	private AudioClip m_LiftLoop;

	// Token: 0x04000576 RID: 1398
	private AudioClip m_LiftAriveClip;

	// Token: 0x04000577 RID: 1399
	private float m_LiftSpeed;

	// Token: 0x04000578 RID: 1400
	private float m_LiftSpeedMultiplier;

	// Token: 0x04000579 RID: 1401
	private bool m_WasCalled;

	// Token: 0x0400057A RID: 1402
	private bool m_IsInitialArrival;

	// Token: 0x0400057B RID: 1403
	private bool m_CanGoToBasement;

	// Token: 0x0400057C RID: 1404
	private bool m_HasTimer;

	// Token: 0x0400057D RID: 1405
	private float m_Timer;

	// Token: 0x0400057E RID: 1406
	private float m_TimerLimit = 7f;

	// Token: 0x0400057F RID: 1407
	private AudioObject m_LiftMoveAudio;

	// Token: 0x04000581 RID: 1409
	[HideInInspector]
	public bool HasDialogie;
}
