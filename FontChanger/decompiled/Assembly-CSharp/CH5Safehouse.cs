using System;
using DG.Tweening;
using S13Audio;
using UnityEngine;

// Token: 0x020000F0 RID: 240
public class CH5Safehouse : BaseController
{
	// Token: 0x06000B80 RID: 2944 RVA: 0x00049164 File Offset: 0x00047364
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_GentPipe.Interaction.SetActive(false);
		this.m_GentPipe.gameObject.SetActive(false);
		this.m_ExitTrigger.SetActive(false);
		this.m_Spoon.SetActive(false);
		this.m_SeeingToolMusic = GameManager.Instance.GetAudioClip("Audio/MUS/CH5/MUS_AnotherWorldRevealed");
	}

	// Token: 0x06000B81 RID: 2945 RVA: 0x000491C6 File Offset: 0x000473C6
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH5Data.SafehouseObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		this.InternalActivate();
	}

	// Token: 0x06000B82 RID: 2946 RVA: 0x000491F8 File Offset: 0x000473F8
	private void InternalActivate()
	{
		GameManager.Instance.ShowTutorial(new TutorialDataVO("Tutorial/TUTORIAL_SEEING_TOOL"));
		GameManager.Instance.Player.OnSeeingToolActive += this.HandleSeeingToolOnActive;
		GameManager.Instance.Player.EnableSeeingTool(true);
		GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH5_OBJECTIVE_ESCAPE_YOUR_PRISON", "OBJECTIVES/CH5_OBJECTIVE_ESCAPE_YOUR_PRISON_TIP", 4f, false, 0f));
		GameManager.Instance.GameData.CurrentSaveFile.CH5Data.SafehouseObjective.IsStarted = true;
		GameManager.Instance.GameDataManager.Save(false, true);
	}

	// Token: 0x06000B83 RID: 2947 RVA: 0x000492A0 File Offset: 0x000474A0
	private void ForceComplete()
	{
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/CURRENT_OBJECTIVE_HEADER", "OBJECTIVES/CH5_OBJECTIVE_ESCAPE_YOUR_PRISON", "OBJECTIVES/CH5_OBJECTIVE_ESCAPE_YOUR_PRISON_TIP", 0f, false, 0f));
		this.m_SecretDoor.ForceOpen();
		this.m_Toilet.ForceComplete();
		this.m_BreakablePlanks.SetActive(false);
		GameManager.Instance.Player.WeaponGameObject = this.m_GentPipe.gameObject;
		GameManager.Instance.Player.EquipWeapon();
		if (this.m_GentPipe && this.m_GentPipe.Interaction != null)
		{
			this.m_GentPipe.gameObject.SetActive(true);
			this.m_GentPipe.Interaction.SetActive(false);
		}
		this.m_GentPipe.KillInteraction();
		this.m_GentPipe.Equip();
		this.m_GentPipe.transform.SetParent(GameManager.Instance.Player.WeaponParent);
		this.m_GentPipe.transform.localPosition = Vector3.zero;
		this.m_GentPipe.transform.localEulerAngles = Vector3.zero;
		GameManager.Instance.Player.EnableSeeingTool(true);
		base.SendOnComplete();
	}

	// Token: 0x06000B84 RID: 2948 RVA: 0x000493D8 File Offset: 0x000475D8
	private void HandleSeeingToolOnActive(object sender, EventArgs e)
	{
		GameManager.Instance.Player.OnSeeingToolActive -= this.HandleSeeingToolOnActive;
		GameManager.Instance.HideTutorial();
		GameManager.Instance.AudioManager.Play(this.m_SeeingToolMusic, AudioObjectType.MUSIC, 0, false);
		S13AudioManager.Instance.InvokeEvent("evt_ch5_seeing_tool_active", 0f);
		this.m_Spoon.OnInteracted += this.HandleSpoonOnInteracted;
		this.m_Spoon.SetActive(true);
	}

	// Token: 0x06000B85 RID: 2949 RVA: 0x0004945C File Offset: 0x0004765C
	private void HandleSpoonOnInteracted(object sender, EventArgs e)
	{
		this.m_Spoon.OnInteracted -= this.HandleSpoonOnInteracted;
		this.m_Spoon.transform.DOMoveY(-0.05f, 0.5f, false).SetEase(Ease.OutQuad).SetRelative<Tweener>();
		S13AudioManager.Instance.PlayAudio("sfx_spoon_lever");
		this.m_Spoon.ForceRemoveEffects();
		this.m_SecretDoor.Open();
		S13AudioManager.Instance.PlayAudio("sfx_hidden_door_slide");
		this.m_Toilet.OnInteracted += this.HandleToiletOnInteracted;
		this.m_Toilet.OnComplete += this.HandleToiletOnComplete;
		this.m_Toilet.Activate();
	}

	// Token: 0x06000B86 RID: 2950 RVA: 0x00049514 File Offset: 0x00047714
	private void HandleToiletOnInteracted(object sender, EventArgs e)
	{
		this.m_Toilet.OnInteracted -= this.HandleToiletOnInteracted;
		S13AudioManager.Instance.PlayAudio("sfx_toilet_lid");
		this.m_GentPipe.gameObject.SetActive(true);
	}

	// Token: 0x06000B87 RID: 2951 RVA: 0x00049550 File Offset: 0x00047750
	private void HandleToiletOnComplete(object sender, EventArgs e)
	{
		this.m_Toilet.OnComplete -= this.HandleToiletOnComplete;
		this.m_GentPipe.OnInteract += this.HandleGentPipeOnInteracted;
		this.m_GentPipe.Interaction.SetActive(true);
	}

	// Token: 0x06000B88 RID: 2952 RVA: 0x0004959C File Offset: 0x0004779C
	private void HandleGentPipeOnInteracted(object sender, EventArgs e)
	{
		this.m_GentPipe.OnInteract -= this.HandleGentPipeOnInteracted;
		this.m_ExitTrigger.OnEnter += this.HandleExitTriggerOnEnter;
		this.m_ExitTrigger.SetActive(true);
	}

	// Token: 0x06000B89 RID: 2953 RVA: 0x000495D8 File Offset: 0x000477D8
	private void HandleExitTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_ExitTrigger.OnEnter -= this.HandleExitTriggerOnEnter;
		GameManager.Instance.GameData.CurrentSaveFile.CH5Data.SafehouseObjective.IsComplete = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		base.SendOnComplete();
	}

	// Token: 0x06000B8A RID: 2954 RVA: 0x00049634 File Offset: 0x00047834
	protected override void OnDisposed()
	{
		if (this.m_Toilet)
		{
			this.m_Toilet.OnInteracted -= this.HandleToiletOnInteracted;
			this.m_Toilet.OnComplete -= this.HandleToiletOnComplete;
		}
		if (this.m_GentPipe)
		{
			this.m_GentPipe.OnInteract -= this.HandleGentPipeOnInteracted;
		}
		if (this.m_ExitTrigger)
		{
			this.m_ExitTrigger.OnEnter -= this.HandleExitTriggerOnEnter;
		}
		base.OnDisposed();
	}

	// Token: 0x04000A46 RID: 2630
	[SerializeField]
	private CH5Toilet m_Toilet;

	// Token: 0x04000A47 RID: 2631
	[SerializeField]
	private MeleeWeapon m_GentPipe;

	// Token: 0x04000A48 RID: 2632
	[SerializeField]
	private GameObject m_BreakablePlanks;

	// Token: 0x04000A49 RID: 2633
	[SerializeField]
	private EventTrigger m_ExitTrigger;

	// Token: 0x04000A4A RID: 2634
	[Header("Bathroom!")]
	[SerializeField]
	private Interactable m_Spoon;

	// Token: 0x04000A4B RID: 2635
	[SerializeField]
	private CH5SecretDoor m_SecretDoor;

	// Token: 0x04000A4C RID: 2636
	private AudioClip m_SeeingToolMusic;
}
