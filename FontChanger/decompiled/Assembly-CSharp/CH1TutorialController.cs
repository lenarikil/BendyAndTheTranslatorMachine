using System;
using TMG.Controls;
using UnityEngine;

// Token: 0x02000054 RID: 84
public class CH1TutorialController : BaseController
{
	// Token: 0x0600035F RID: 863 RVA: 0x000141E3 File Offset: 0x000123E3
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_JumpTutorialTrigger.SetActive(false);
		if (!GameManager.Instance.GameData.CurrentSaveFile.CH1Data.InkMachineRevealObjective.IsComplete)
		{
			this.Activate();
		}
	}

	// Token: 0x06000360 RID: 864 RVA: 0x00014220 File Offset: 0x00012420
	public override void Activate()
	{
		this.m_JumpTutorialTrigger.OnEnter += this.HandleJumpTutorialTriggerOnEnter;
		this.m_JumpTutorialTrigger.OnExit += this.HandleJumpTutorialTriggerOnExit;
		this.m_JumpTutorialTrigger.SetActive(true);
		this.m_InteractTutorialTrigger.OnEnter += this.HandleInteractTutorialTriggerOnEnter;
		this.m_InteractTutorialTrigger.OnExit += this.HandleInteractTutorialTriggerOnExit;
		this.m_InteractTutorialTrigger.SetActive(true);
	}

	// Token: 0x06000361 RID: 865 RVA: 0x000142A4 File Offset: 0x000124A4
	private void Update()
	{
		if (this.m_IsShowingJump && PlayerInput.Jump())
		{
			this.m_JumpTutorialTrigger.OnExit -= this.HandleJumpTutorialTriggerOnExit;
			this.m_JumpTutorialTrigger.OnEnter -= this.HandleJumpTutorialTriggerOnEnter;
			this.m_JumpTutorialTrigger.Dispose();
			GameManager.Instance.HideTutorial();
		}
		if (this.m_IsShowingInteract && PlayerInput.InteractOnPressed())
		{
			this.m_InteractTutorialTrigger.OnExit -= this.HandleInteractTutorialTriggerOnExit;
			this.m_InteractTutorialTrigger.OnEnter -= this.HandleInteractTutorialTriggerOnEnter;
			this.m_InteractTutorialTrigger.Dispose();
			GameManager.Instance.HideTutorial();
		}
	}

	// Token: 0x06000362 RID: 866 RVA: 0x00014355 File Offset: 0x00012555
	private void HandleJumpTutorialTriggerOnExit(object sender, EventArgs e)
	{
		this.m_IsShowingJump = false;
		GameManager.Instance.HideTutorial();
	}

	// Token: 0x06000363 RID: 867 RVA: 0x00014368 File Offset: 0x00012568
	private void HandleJumpTutorialTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_IsShowingJump = true;
		GameManager.Instance.ShowTutorial(new TutorialDataVO("Tutorial/TUTORIAL_JUMP"));
	}

	// Token: 0x06000364 RID: 868 RVA: 0x00014385 File Offset: 0x00012585
	private void HandleInteractTutorialTriggerOnExit(object sender, EventArgs e)
	{
		this.m_IsShowingInteract = false;
		GameManager.Instance.HideTutorial();
	}

	// Token: 0x06000365 RID: 869 RVA: 0x00014398 File Offset: 0x00012598
	private void HandleInteractTutorialTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_IsShowingInteract = true;
		GameManager.Instance.ShowTutorial(new TutorialDataVO("Tutorial/TUTORIAL_INTERACT"));
	}

	// Token: 0x06000366 RID: 870 RVA: 0x000143B8 File Offset: 0x000125B8
	protected override void OnDisposed()
	{
		if (this.m_JumpTutorialTrigger)
		{
			this.m_JumpTutorialTrigger.OnExit -= this.HandleJumpTutorialTriggerOnExit;
			this.m_JumpTutorialTrigger.OnEnter -= this.HandleJumpTutorialTriggerOnEnter;
		}
		if (this.m_InteractTutorialTrigger)
		{
			this.m_InteractTutorialTrigger.OnExit -= this.HandleInteractTutorialTriggerOnExit;
			this.m_InteractTutorialTrigger.OnEnter -= this.HandleInteractTutorialTriggerOnEnter;
		}
		base.OnDisposed();
	}

	// Token: 0x040002BC RID: 700
	[SerializeField]
	private EventTrigger m_JumpTutorialTrigger;

	// Token: 0x040002BD RID: 701
	[SerializeField]
	private EventTrigger m_InteractTutorialTrigger;

	// Token: 0x040002BE RID: 702
	private bool m_IsShowingJump;

	// Token: 0x040002BF RID: 703
	private bool m_IsShowingInteract;
}
