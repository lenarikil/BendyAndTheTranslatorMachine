using System;
using DG.Tweening;
using S13Audio;
using UnityEngine;

// Token: 0x020000B9 RID: 185
public class CH4FairGameController : BaseController
{
	// Token: 0x060008EC RID: 2284 RVA: 0x0003964C File Offset: 0x0003784C
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_HasWonShootingGallery = false;
		this.m_HasWonBallToss = false;
		this.m_InactiveBooth.localEulerAngles = new Vector3(90f, 0f, 0f);
		this.m_FairGameLever.Disable();
		this.m_AudioSimple = this.m_InactiveBooth.GetComponentInChildren<S13ObjectSimple>();
		this.m_Henry04Clip = GameManager.Instance.GetAudioClip("Audio/DIA/CH4/Henry/DIA_CH4_HENRY_04");
	}

	// Token: 0x060008ED RID: 2285 RVA: 0x000396C0 File Offset: 0x000378C0
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH4Data.FairGamesObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH4Data.FairGamesObjective.IsStarted)
		{
			this.ForceOpenFairGames();
			this.m_FairGameDoor.ForceOpen();
			this.m_FairGameLever.ForceComplete();
			this.m_PowerStation.OnPowerActivated += this.HandlePowerStationOnPowerActivated;
			this.m_PowerStation.ActivatePower();
			return;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH4Data.WarehouseObjective.IsComplete)
		{
			this.m_ShootingGallery.OnWin += this.HandleShootingGalleryOnWin;
			this.m_BallToss.OnWin += this.HandleBallTossOnWin;
			this.ForceOpenFairGames();
			return;
		}
		this.IniializeFairGames();
	}

	// Token: 0x060008EE RID: 2286 RVA: 0x000397AE File Offset: 0x000379AE
	private void ForceComplete()
	{
		this.ForceOpenFairGames();
		this.m_FairGameDoor.ForceOpen();
		this.m_FairGameLever.ForceComplete();
		this.m_PowerStation.ForceActivatePower();
		base.SendOnComplete();
	}

	// Token: 0x060008EF RID: 2287 RVA: 0x000397E0 File Offset: 0x000379E0
	private void IniializeFairGames()
	{
		this.m_ShootingGallery.OnWin += this.HandleShootingGalleryOnWin;
		this.m_ShootingGallery.Activate();
		this.m_BallToss.OnWin += this.HandleBallTossOnWin;
		this.m_BallToss.Activate();
		this.m_AudioSimple.Play();
		this.m_InactiveBooth.DOLocalRotate(new Vector3(-90f, 0f, 0f), 3f, RotateMode.LocalAxisAdd).SetEase(Ease.InOutQuad);
		GameManager.Instance.GameData.CurrentSaveFile.CH4Data.WarehouseObjective.IsComplete = true;
		GameManager.Instance.GameDataManager.Save(false, true);
	}

	// Token: 0x060008F0 RID: 2288 RVA: 0x00039898 File Offset: 0x00037A98
	private void ForceOpenFairGames()
	{
		this.m_ShootingGallery.ForceOpen();
		this.m_BallToss.ForceOpen();
		this.m_InactiveBooth.localEulerAngles = Vector3.zero;
	}

	// Token: 0x060008F1 RID: 2289 RVA: 0x000398C0 File Offset: 0x00037AC0
	private void HandleShootingGalleryOnWin(object sender, EventArgs e)
	{
		this.m_ShootingGallery.OnWin -= this.HandleShootingGalleryOnWin;
		this.m_HasWonShootingGallery = true;
		this.CheckWinStatus();
	}

	// Token: 0x060008F2 RID: 2290 RVA: 0x000398E6 File Offset: 0x00037AE6
	private void HandleBallTossOnWin(object sender, EventArgs e)
	{
		this.m_BallToss.OnWin -= this.HandleBallTossOnWin;
		this.m_HasWonBallToss = true;
		this.CheckWinStatus();
	}

	// Token: 0x060008F3 RID: 2291 RVA: 0x0003990C File Offset: 0x00037B0C
	private void CheckWinStatus()
	{
		if (this.m_HasWonShootingGallery && this.m_HasWonBallToss)
		{
			this.m_FairGameDoor.Open();
			this.m_FairGameLever.OnComplete += this.HandleFairGameLeverOnComplete;
			this.m_FairGameLever.Activate(false);
		}
	}

	// Token: 0x060008F4 RID: 2292 RVA: 0x0003994C File Offset: 0x00037B4C
	private void HandleFairGameLeverOnComplete(object sender, EventArgs e)
	{
		this.m_FairGameLever.OnComplete -= this.HandleFairGameLeverOnComplete;
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_Henry04Clip, SubtitleConstants.DIA_CH4_HENRY_04, false));
		GameManager.Instance.GameData.CurrentSaveFile.CH4Data.FairGamesObjective.IsStarted = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		this.m_PowerStation.OnPowerActivated += this.HandlePowerStationOnPowerActivated;
		this.m_PowerStation.ActivatePower();
	}

	// Token: 0x060008F5 RID: 2293 RVA: 0x000399E0 File Offset: 0x00037BE0
	private void HandlePowerStationOnPowerActivated(object sender, EventArgs e)
	{
		this.m_PowerStation.OnPowerActivated -= this.HandlePowerStationOnPowerActivated;
		GameManager.Instance.GameData.CurrentSaveFile.CH4Data.FairGamesObjective.IsComplete = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		base.SendOnComplete();
	}

	// Token: 0x060008F6 RID: 2294 RVA: 0x00039A3A File Offset: 0x00037C3A
	protected override void OnDisposed()
	{
		this.m_AudioSimple = null;
		this.m_Henry04Clip = null;
		base.OnDisposed();
	}

	// Token: 0x040007DC RID: 2012
	[Header("[Power Station]")]
	[SerializeField]
	private CH4WarehousePowerStation m_PowerStation;

	// Token: 0x040007DD RID: 2013
	[Header("Games")]
	[SerializeField]
	private Minigame_ShootingGallery m_ShootingGallery;

	// Token: 0x040007DE RID: 2014
	[SerializeField]
	private Minigame_BallToss m_BallToss;

	// Token: 0x040007DF RID: 2015
	[SerializeField]
	private Transform m_InactiveBooth;

	// Token: 0x040007E0 RID: 2016
	[Header("Door")]
	[SerializeField]
	private GenericDoorController m_FairGameDoor;

	// Token: 0x040007E1 RID: 2017
	[Header("Lever")]
	[SerializeField]
	private CH3LeverLight m_FairGameLever;

	// Token: 0x040007E2 RID: 2018
	[Header("<DEV CHEAT POSITIONS>")]
	[SerializeField]
	private Transform m_CheatPoint;

	// Token: 0x040007E3 RID: 2019
	private bool m_HasWonShootingGallery;

	// Token: 0x040007E4 RID: 2020
	private bool m_HasWonBallToss;

	// Token: 0x040007E5 RID: 2021
	private S13ObjectSimple m_AudioSimple;

	// Token: 0x040007E6 RID: 2022
	private AudioClip m_Henry04Clip;
}
