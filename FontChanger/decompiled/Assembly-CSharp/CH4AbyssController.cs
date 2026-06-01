using System;
using System.Collections.Generic;
using DG.Tweening;
using S13Audio;
using UnityEngine;

// Token: 0x020000B4 RID: 180
public class CH4AbyssController : BaseController
{
	// Token: 0x0600085B RID: 2139 RVA: 0x00035117 File Offset: 0x00033317
	public override void Init()
	{
		base.Init();
		this.m_EntrancePortal = this.m_EntranceCurvedDoor.GetComponent<OcclusionPortal>();
		if (this.m_EntrancePortal)
		{
			this.m_EntrancePortal.open = true;
		}
	}

	// Token: 0x0600085C RID: 2140 RVA: 0x0003514C File Offset: 0x0003334C
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_LeverClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Mainr_Power_Lever_Turn_On_01");
		this.m_ValveClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Valve_Turn_01");
		this.m_SwollenSearcherIdleClip = GameManager.Instance.GetAudioClip("Audio/SFX/Characters/SwollenSearchers/CH3_SWOLLEN_SEARCHER_IDLE");
		this.m_SwollenSearcherPop = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_swollensearcherpop");
		this.m_SwollenSearcherDie = GameManager.Instance.GetAudioClip("Audio/SFX/Characters/SwollenSearchers/CH3_SWOLLEN_SEARCHER_DIE");
		this.m_ExitDoorClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_safehousedoor");
		this.m_EntranceCurvedDoor.SetActive(false);
		this.m_AbyssEntranceTrigger.SetActive(false);
		this.m_ExitDoor.SetActive(false);
		this.m_Pipe.localPosition = this.m_PipeStartPos.localPosition;
		for (int i = 0; i < this.m_PipeObjects.Count; i++)
		{
			this.m_PipeObjects[i].SetActive(false);
		}
		for (int j = 0; j < this.m_InkMaterials.Count; j++)
		{
			this.m_InkMaterials[j].material.SetFloat("_Cutout", 0f);
		}
	}

	// Token: 0x0600085D RID: 2141 RVA: 0x00035278 File Offset: 0x00033478
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH4Data.BridgeMachineObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH4Data.BridgeMachineObjective.IsStarted)
		{
			this.m_BridgeMachine.OnReady += this.HandleBridgeMachineOnReady;
			this.m_BridgeMachine.TurnOffInitialLever();
			return;
		}
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH4_OBJECTIVE_ENTER_THE_DARKNESS", string.Empty, 0f, false, 0f));
		this.m_AbyssEntranceTrigger.OnEnter += this.HandleAbyssEntranceTriggerOnEnter;
		this.m_AbyssEntranceTrigger.SetActive(true);
	}

	// Token: 0x0600085E RID: 2142 RVA: 0x0003533C File Offset: 0x0003353C
	private void ForceComplete()
	{
		S13AudioManager.Instance.InvokeEvent("evt_CH4_save_point_02", 0f);
		this.m_BridgeMachine.ForceComplete();
		this.m_PipeLeaver.transform.localEulerAngles += new Vector3(-80f, 0f, 0f);
		this.m_Pipe.transform.localPosition = this.m_PipeEndPos.localPosition;
		for (int i = 0; i < this.m_PipeObjects.Count; i++)
		{
			this.m_PipeObjects[i].SetActive(true);
		}
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH4_OBJECTIVE_RESCUE_BORIS", string.Empty, 0f, false, 0f));
		if (GameManager.Instance.GameData.CurrentSaveFile.CH4Data.LostOnesObjective.IsComplete)
		{
			base.SendOnComplete();
			return;
		}
		this.m_ExitDoor.OnInteracted += this.HandleExitDoorOnInteracted;
		this.m_ExitDoor.SetActive(true);
	}

	// Token: 0x0600085F RID: 2143 RVA: 0x0003544D File Offset: 0x0003364D
	private void HandleAbyssEntranceTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_AbyssEntranceTrigger.OnEnter -= this.HandleAbyssEntranceTriggerOnEnter;
		this.m_BridgeMachine.OnReady += this.HandleBridgeMachineOnReady;
		this.m_BridgeMachine.Activate();
	}

	// Token: 0x06000860 RID: 2144 RVA: 0x00035488 File Offset: 0x00033688
	private void HandleExitDoorOnInteracted(object sender, EventArgs e)
	{
		this.m_ExitDoor.OnInteracted -= this.HandleExitDoorOnInteracted;
		if (this.m_ExitDoor)
		{
			GameManager.Instance.AudioManager.PlayAtPosition(this.m_ExitDoorClip, this.m_ExitDoor.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		}
		this.m_ExitDoor.transform.DOKill(false);
		this.m_ExitDoor.transform.DOLocalRotate(new Vector3(0f, 100f, 0f), 2.5f, RotateMode.LocalAxisAdd).SetEase(Ease.InOutQuad);
		base.SendOnComplete();
	}

	// Token: 0x06000861 RID: 2145 RVA: 0x0003552C File Offset: 0x0003372C
	private void HandleBridgeMachineOnReady(object sender, EventArgs e)
	{
		this.m_BridgeMachine.OnReady -= this.HandleBridgeMachineOnReady;
		if (!GameManager.Instance.GameData.CurrentSaveFile.CH4Data.BridgeMachineObjective.IsStarted)
		{
			GameManager.Instance.GameData.CurrentSaveFile.CH4Data.BridgeMachineObjective.IsStarted = true;
			GameManager.Instance.GameDataManager.Save(false, true);
		}
		this.m_PipeLeaver.OnInteracted += this.HandlePipeLeverOnInteracted;
		this.m_PipeLeaver.AllowShimmer(true);
		this.m_PipeLeaver.SetActive(true);
	}

	// Token: 0x06000862 RID: 2146 RVA: 0x000355CF File Offset: 0x000337CF
	private void HandleCurvedDoorOnClose(object sender, EventArgs e)
	{
		this.m_CurvedDoor.OnClose -= this.HandleCurvedDoorOnClose;
		this.m_EntranceCurvedDoor.SetActive(true);
		if (this.m_EntrancePortal)
		{
			this.m_EntrancePortal.open = false;
		}
	}

	// Token: 0x06000863 RID: 2147 RVA: 0x00035610 File Offset: 0x00033810
	private void HandlePipeLeverOnInteracted(object sender, EventArgs e)
	{
		this.m_PipeLeaver.OnInteracted -= this.HandlePipeLeverOnInteracted;
		this.m_PipeLeaver.SetActive(false);
		GameManager.Instance.AudioManager.Play(this.m_LeverClip, AudioObjectType.SOUND_EFFECT, 0, false);
		this.m_PipeLeaver.transform.DOLocalRotate(new Vector3(-80f, 0f, 0f), 0.5f, RotateMode.LocalAxisAdd).SetEase(Ease.OutBack).OnComplete(new TweenCallback(this.PipeLeverOnComplete));
	}

	// Token: 0x06000864 RID: 2148 RVA: 0x0003569C File Offset: 0x0003389C
	private void PipeLeverOnComplete()
	{
		S13AudioManager.Instance.InvokeEvent("evt_ink_pipe_opens", 0f);
		this.m_Pipe.DOLocalMove(this.m_PipeEndPos.localPosition, 10f, false).SetEase(Ease.InOutQuad).OnComplete(new TweenCallback(this.PipeRiseOnComplete));
	}

	// Token: 0x06000865 RID: 2149 RVA: 0x000356F4 File Offset: 0x000338F4
	private void PipeRiseOnComplete()
	{
		for (int i = 0; i < this.m_PipeObjects.Count; i++)
		{
			this.m_PipeObjects[i].SetActive(true);
		}
		this.m_PipeValve.OnInteracted += this.HandlePipeValveOnInteracted;
		this.m_PipeValve.Activate();
	}

	// Token: 0x06000866 RID: 2150 RVA: 0x0003574C File Offset: 0x0003394C
	private void HandlePipeValveOnInteracted(object sender, EventArgs e)
	{
		this.m_PipeValve.OnInteracted -= this.HandlePipeValveOnInteracted;
		GameManager.Instance.AudioManager.PlayAtPosition(this.m_ValveClip, this.m_PipeValve.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		S13AudioManager.Instance.InvokeEvent("evt_swolen_searcher_appears", 0f);
		this.m_PipeValve.DORotate(2f).OnComplete(new TweenCallback(this.PipeValveRotateOnComplete));
	}

	// Token: 0x06000867 RID: 2151 RVA: 0x000357D0 File Offset: 0x000339D0
	private void PipeValveRotateOnComplete()
	{
		for (int i = 0; i < this.m_InkMaterials.Count; i++)
		{
			this.m_InkMaterials[i].material.DOFloat(0.3f, "_Cutout", 5f).SetEase(Ease.OutQuad);
		}
		DOTween.Sequence().InsertCallback(1f, delegate
		{
			this.m_ThickInk = Object.Instantiate<Holdable>(this.m_ThickInkPrefab);
			this.m_ThickInk.transform.SetParent(this.m_ThickInkParent);
			this.m_ThickInk.transform.localPosition = Vector3.zero;
			this.m_ThickInk.transform.localEulerAngles = Vector3.zero;
			this.m_ThickInk.transform.localScale = Vector3.one;
			this.m_SwollenSearcher.SetBool("IsHiding", false);
			this.m_SwollenSearcher.SetTrigger("IsActive");
			this.m_SwollenSearcherAudio = GameManager.Instance.AudioManager.PlayAtPosition(this.m_SwollenSearcherIdleClip, this.m_ThickInkParent.position, AudioObjectType.SOUND_EFFECT, -1, false, base.transform);
			this.m_ThickInk.OnInteracted += this.HandleThickInkOnInteracted;
			this.m_ThickInk.SetActive(true);
		});
	}

	// Token: 0x06000868 RID: 2152 RVA: 0x0003583C File Offset: 0x00033A3C
	private void HandleThickInkOnInteracted(object sender, EventArgs e)
	{
		this.m_ThickInk.OnInteracted -= this.HandleThickInkOnInteracted;
		GameManager.Instance.AudioManager.Play(this.m_SwollenSearcherPop, AudioObjectType.SOUND_EFFECT, 0, false);
		GameManager.Instance.AudioManager.PlayAtPosition(this.m_SwollenSearcherDie, this.m_ThickInkParent.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		if (this.m_SwollenSearcherAudio != null)
		{
			this.m_SwollenSearcherAudio.Stop();
			this.m_SwollenSearcherAudio = null;
		}
		this.m_SwollenSearcher.SetBool("IsHiding", true);
		for (int i = 0; i < this.m_InkMaterials.Count; i++)
		{
			this.m_InkMaterials[i].material.DOFloat(0f, "_Cutout", 5f).SetEase(Ease.OutQuad);
		}
		this.m_InkMaker.OnTrayInteracted += this.HandleInkMakerOnTrayInteracted;
		this.m_InkMaker.OnGearInteracted += this.HandleOnGearInteracted;
		this.m_InkMaker.OnComplete += this.HandleInkMakerOnComplete;
		this.m_InkMaker.Activate();
	}

	// Token: 0x06000869 RID: 2153 RVA: 0x00035966 File Offset: 0x00033B66
	private void HandleInkMakerOnTrayInteracted(object sender, EventArgs e)
	{
		this.m_InkMaker.OnTrayInteracted -= this.HandleInkMakerOnTrayInteracted;
		this.m_ThickInk.Remove();
		this.m_ThickInk.Dispose();
	}

	// Token: 0x0600086A RID: 2154 RVA: 0x00035998 File Offset: 0x00033B98
	private void HandleInkMakerOnComplete(object sender, EventArgs e)
	{
		this.m_InkMaker.OnComplete -= this.HandleInkMakerOnComplete;
		this.m_InkMaker.Deactivate();
		this.m_PipeValve.OnInteracted += this.HandlePipeValveOnInteracted;
		this.m_PipeValve.Activate();
	}

	// Token: 0x0600086B RID: 2155 RVA: 0x000359EC File Offset: 0x00033BEC
	private void HandleOnGearInteracted(object sender, EventArgs e)
	{
		this.m_InkMaker.OnGearInteracted -= this.HandleOnGearInteracted;
		GameManager.Instance.Player.PlayPickUpSound();
		this.m_BridgeMachine.OnEnter += this.HandleBridgeCartOnEnter;
		this.m_BridgeMachine.OnComplete += this.HandleBridgeMachineOnComplete;
		this.m_BridgeMachine.FinalActivate();
	}

	// Token: 0x0600086C RID: 2156 RVA: 0x00035A58 File Offset: 0x00033C58
	private void HandleBridgeCartOnEnter(object sender, EventArgs e)
	{
		this.m_BridgeMachine.OnEnter -= this.HandleBridgeCartOnEnter;
		if (this.m_ThickInk)
		{
			this.m_ThickInk.Remove();
			this.m_ThickInk.Dispose();
		}
		if (GameManager.Instance.Player.InactiveWeapon)
		{
			Object.Destroy(GameManager.Instance.Player.InactiveWeapon);
		}
		GameManager.Instance.Player.UnEquipWeapon();
	}

	// Token: 0x0600086D RID: 2157 RVA: 0x00035AD8 File Offset: 0x00033CD8
	private void HandleBridgeMachineOnComplete(object sender, EventArgs e)
	{
		this.m_BridgeMachine.OnComplete -= this.HandleBridgeMachineOnComplete;
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH4_OBJECTIVE_RESCUE_BORIS", string.Empty, 0f, false, 0f));
		GameManager.Instance.GameData.CurrentSaveFile.CH4Data.BridgeMachineObjective.IsComplete = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		this.m_ExitDoor.OnInteracted += this.HandleExitDoorOnInteracted;
		this.m_ExitDoor.SetActive(true);
	}

	// Token: 0x0600086E RID: 2158 RVA: 0x00035B78 File Offset: 0x00033D78
	protected override void OnDisposed()
	{
		this.m_SwollenSearcherAudio = null;
		this.m_LeverClip = null;
		this.m_ValveClip = null;
		this.m_SwollenSearcherIdleClip = null;
		this.m_SwollenSearcherPop = null;
		this.m_SwollenSearcherDie = null;
		this.m_ExitDoorClip = null;
		base.OnDisposed();
	}

	// Token: 0x04000754 RID: 1876
	[Header("Entrance")]
	[SerializeField]
	private GameObject m_EntranceCurvedDoor;

	// Token: 0x04000755 RID: 1877
	[SerializeField]
	private CH4CurvedDoor m_CurvedDoor;

	// Token: 0x04000756 RID: 1878
	[SerializeField]
	private EventTrigger m_AbyssEntranceTrigger;

	// Token: 0x04000757 RID: 1879
	[Header("Objective: Make A Gear")]
	[SerializeField]
	private Interactable m_PipeLeaver;

	// Token: 0x04000758 RID: 1880
	[SerializeField]
	private CH1PipeValve m_PipeValve;

	// Token: 0x04000759 RID: 1881
	[SerializeField]
	private Transform m_Pipe;

	// Token: 0x0400075A RID: 1882
	[SerializeField]
	private Transform m_PipeStartPos;

	// Token: 0x0400075B RID: 1883
	[SerializeField]
	private Transform m_PipeEndPos;

	// Token: 0x0400075C RID: 1884
	[SerializeField]
	private List<GameObject> m_PipeObjects;

	// Token: 0x0400075D RID: 1885
	[SerializeField]
	private List<MeshRenderer> m_InkMaterials;

	// Token: 0x0400075E RID: 1886
	[Header("Objective: Cross the Abyss")]
	[SerializeField]
	private Animator m_SwollenSearcher;

	// Token: 0x0400075F RID: 1887
	[SerializeField]
	private Transform m_ThickInkParent;

	// Token: 0x04000760 RID: 1888
	[SerializeField]
	private Holdable m_ThickInkPrefab;

	// Token: 0x04000761 RID: 1889
	[SerializeField]
	private InkMakerController m_InkMaker;

	// Token: 0x04000762 RID: 1890
	[SerializeField]
	private CH4BridgeMachine m_BridgeMachine;

	// Token: 0x04000763 RID: 1891
	[SerializeField]
	private Interactable m_ExitDoor;

	// Token: 0x04000764 RID: 1892
	private AudioObject m_SwollenSearcherAudio;

	// Token: 0x04000765 RID: 1893
	private AudioClip m_LeverClip;

	// Token: 0x04000766 RID: 1894
	private AudioClip m_ValveClip;

	// Token: 0x04000767 RID: 1895
	private AudioClip m_SwollenSearcherIdleClip;

	// Token: 0x04000768 RID: 1896
	private AudioClip m_SwollenSearcherPop;

	// Token: 0x04000769 RID: 1897
	private AudioClip m_SwollenSearcherDie;

	// Token: 0x0400076A RID: 1898
	private AudioClip m_ExitDoorClip;

	// Token: 0x0400076B RID: 1899
	private Holdable m_ThickInk;

	// Token: 0x0400076C RID: 1900
	private OcclusionPortal m_EntrancePortal;
}
