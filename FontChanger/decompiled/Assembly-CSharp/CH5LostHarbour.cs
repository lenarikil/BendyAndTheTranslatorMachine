using System;
using Ai;
using DG.Tweening;
using S13Audio;
using UnityEngine;

// Token: 0x020000ED RID: 237
public class CH5LostHarbour : BaseController
{
	// Token: 0x06000B27 RID: 2855 RVA: 0x00046680 File Offset: 0x00044880
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_Spawner.SetActive(false);
		this.m_BoatBackBlocker.SetActive(false);
		this.m_BoatBlocker.SetActive(false);
		this.m_PlankBlocker.SetActive(false);
		this.m_RumbleClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Rumble_Loop_01");
		this.m_PlankBreakClip = GameManager.Instance.GetAudioClip("Audio/SFX/Weapons/Axe/SFX_Axe_Wood_Hit_Crack_06");
		this.m_HenryBClip = GameManager.Instance.GetAudioClip("Audio/DIA/CH1/Henry/DIA_CH1_HENRY_LAND");
		this.m_BodyFallClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Tumble_Down_Shaft_Body_Fall_01");
		this.m_SplashClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Splash_01");
		this.m_AllisonHenryClip = GameManager.Instance.GetAudioClip("Audio/DIA/CH5/AliceA/DIA_CH5_ALICEA_HENRY");
		this.m_FallingAgainMusic = GameManager.Instance.GetAudioClip("Audio/MUS/CH5/MUS_FallingAgain");
		this.m_AllisonBattleIntro = GameManager.Instance.GetAudioClips("Audio/DIA/CH5/AliceA/BattleIntro");
		this.m_AllisonBattleEnding = GameManager.Instance.GetAudioClips("Audio/DIA/CH5/AliceA/BattleEnding");
	}

	// Token: 0x06000B28 RID: 2856 RVA: 0x00046780 File Offset: 0x00044980
	public override void Activate()
	{
		this.m_Spawner.SetActive(true);
		this.m_BoatBackBlocker.SetActive(true);
		if (GameManager.Instance.GameData.CurrentSaveFile.CH5Data.LostHarbourObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH5Data.LostHarbourObjective.IsStarted)
		{
			this.ForceStart();
			return;
		}
		this.InternalActivate();
	}

	// Token: 0x06000B29 RID: 2857 RVA: 0x000467FC File Offset: 0x000449FC
	private void InternalActivate()
	{
		this.m_BoatExitTrigger.OnEnter += this.HandleBoatExitTriggerOnEnter;
		this.m_BoatExitTrigger.SetActive(true);
		this.m_SammyController.OnComplete += this.HandleSammyControllerOnComplete;
		this.m_SammyController.Activate();
	}

	// Token: 0x06000B2A RID: 2858 RVA: 0x00046850 File Offset: 0x00044A50
	private void ForceStart()
	{
		this.m_WeakPlank.Dispose();
		this.m_Allison.transform.position = this.m_AllisonWaypoints.Waypoints[0].transform.position;
		this.m_Allison.transform.eulerAngles = this.m_AllisonWaypoints.Waypoints[0].transform.eulerAngles;
		this.m_SammyController.ForceComplete();
		DOTween.Sequence().InsertCallback(1.5f, delegate
		{
			int num = this.m_AllisonBattleIntro.Length - 1;
			this.m_Allison.DoSpeak(this.m_AllisonBattleIntro[num].length);
			GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_AllisonBattleIntro[num], SubtitleConstants.DIA_CH5_ALISONA_BATTLE_INTRO[num], false));
			this.m_BattleController.EnableMusic();
			this.m_BattleController.OnComplete += this.HandleBattleControllerOnComplete;
			this.m_BattleController.Activate();
		});
	}

	// Token: 0x06000B2B RID: 2859 RVA: 0x000468E8 File Offset: 0x00044AE8
	private void ForceComplete()
	{
		this.m_WeakPlank.Dispose();
		if (GameManager.Instance.Player.WeaponGameObject)
		{
			Object.Destroy(GameManager.Instance.Player.WeaponGameObject);
		}
		if (GameManager.Instance.Player.InactiveWeapon)
		{
			Object.Destroy(GameManager.Instance.Player.InactiveWeapon);
		}
		GameManager.Instance.Player.UnEquipWeapon();
		base.SendOnComplete();
	}

	// Token: 0x06000B2C RID: 2860 RVA: 0x0004696C File Offset: 0x00044B6C
	private void HandleBoatExitTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_BoatExitTrigger.OnEnter -= this.HandleBoatExitTriggerOnEnter;
		this.m_BoatBlocker.SetActive(true);
		this.m_PlankBreakTrigger.OnEnter += this.HandlePlankBreakTriggerOnEnter;
		this.m_PlankBreakTrigger.SetActive(true);
	}

	// Token: 0x06000B2D RID: 2861 RVA: 0x000469C0 File Offset: 0x00044BC0
	private void HandlePlankBreakTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_PlankBreakTrigger.OnEnter -= this.HandlePlankBreakTriggerOnEnter;
		GameManager.Instance.AudioManager.PlayAtPosition(this.m_PlankBreakClip, this.m_BreakablePlank.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		this.m_BreakablePlank.Destroy(this.m_BreakablePlank.transform.position + Vector3.up * 2f);
		this.m_PlankBlocker.SetActive(true);
	}

	// Token: 0x06000B2E RID: 2862 RVA: 0x00046A4C File Offset: 0x00044C4C
	private void HandleSammyControllerOnComplete(object sender, EventArgs e)
	{
		this.m_SammyController.OnComplete -= this.HandleSammyControllerOnComplete;
		this.m_Tom.SetThought(AiThought.Idle);
		this.m_Allison.UpdateWaypointList(this.m_AllisonWaypoints.Waypoints);
		this.m_Allison.DoSpeak(this.m_AllisonBattleIntro[0].length + this.m_AllisonBattleIntro[1].length);
		for (int i = 0; i < 2; i++)
		{
			AudioObject audioObject = GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_AllisonBattleIntro[i], SubtitleConstants.DIA_CH5_ALISONA_BATTLE_INTRO[i], true));
			if (i == 1)
			{
				audioObject.OnComplete += delegate(object _sender, EventArgs _e)
				{
					this.m_Allison.SetTrigger("LookAround");
					this.m_SammyBody.materials[0].DOFloat(1f, "_Dissolve", 4f).SetDelay(1f).SetEase(Ease.Linear)
						.OnComplete(delegate
						{
							this.m_SammyBodyColliders.SetActive(false);
						});
					GameManager.Instance.GameCamera.transform.localPosition = Vector3.zero;
					GameManager.Instance.GameCamera.transform.DOKill(false);
					GameManager.Instance.GameCamera.transform.DOShakePosition(3f, 0.25f, 15, 90f, false, false);
					AudioObject rumble = GameManager.Instance.AudioManager.Play(this.m_RumbleClip, AudioObjectType.SOUND_EFFECT, 0, false);
					rumble.AudioSource.DOFade(0f, 1f).SetDelay(3f).OnComplete(delegate
					{
						if (rumble)
						{
							rumble.Clear();
						}
						this.RumbleOnComplete();
					});
				};
			}
		}
	}

	// Token: 0x06000B2F RID: 2863 RVA: 0x00046AFC File Offset: 0x00044CFC
	private void RumbleOnComplete()
	{
		for (int i = 2; i < this.m_AllisonBattleIntro.Length; i++)
		{
			AudioObject audioObject = GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_AllisonBattleIntro[i], SubtitleConstants.DIA_CH5_ALISONA_BATTLE_INTRO[i], true));
			if (i == this.m_AllisonBattleIntro.Length - 3)
			{
				audioObject.OnComplete += delegate(object _sender, EventArgs _e)
				{
					this.m_BattleController.EnableMusic();
				};
			}
			else if (i == this.m_AllisonBattleIntro.Length - 2)
			{
				audioObject.OnComplete += delegate(object _sender, EventArgs _e)
				{
					this.m_BattleController.OnComplete += this.HandleBattleControllerOnComplete;
					this.m_BattleController.Activate();
				};
			}
			else if (i == 3)
			{
				audioObject.OnComplete += delegate(object _sender, EventArgs _e)
				{
					this.m_Allison.DoSpeak(this.m_AllisonBattleIntro[3].length + this.m_AllisonBattleIntro[4].length + this.m_AllisonBattleIntro[5].length + this.m_AllisonBattleIntro[6].length);
				};
			}
		}
	}

	// Token: 0x06000B30 RID: 2864 RVA: 0x00046B98 File Offset: 0x00044D98
	private void HandleBattleControllerOnComplete(object sender, EventArgs e)
	{
		this.m_BattleController.OnComplete -= this.HandleBattleControllerOnComplete;
		this.m_Allison.SetTarget(this.m_FenceDoor.AttackLocation);
		float num = 0f;
		for (int i = 0; i < this.m_AllisonBattleEnding.Length; i++)
		{
			num += this.m_AllisonBattleEnding[i].length;
			AudioObject audioObject = GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_AllisonBattleEnding[i], SubtitleConstants.DIA_CH5_ALISONA_BATTLE_ENDING[i], true));
			if (i == this.m_AllisonBattleEnding.Length - 1)
			{
				audioObject.OnComplete += delegate(object _sender, EventArgs _e)
				{
					this.m_Tom.ExitCombat();
					this.m_Tom.SetThought(AiThought.Idle);
					this.m_Tom.SetTarget(GameManager.Instance.Player.transform);
					this.m_Allison.ExitCombat();
					this.m_Allison.SetThought(AiThought.Idle);
					this.m_Allison.SetTarget(GameManager.Instance.Player.transform);
				};
			}
		}
		this.m_FallTrigger.OnEnter += this.HandleFallTriggerOnEnter;
		this.m_FallTrigger.SetActive(true);
		this.m_Allison.DoSpeak(num);
	}

	// Token: 0x06000B31 RID: 2865 RVA: 0x00046C6C File Offset: 0x00044E6C
	private void HandleFallTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_FallTrigger.OnEnter -= this.HandleFallTriggerOnEnter;
		if (this.m_WeakPlank)
		{
			this.m_WeakPlank.Destroy(this.m_WeakPlank.transform.position + Vector3.up * 0.5f);
		}
		this.DOFall().OnComplete(new TweenCallback(this.Complete));
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_AllisonHenryClip, "DIACH5/DIA_CH5_ALLISON_HENRY", false));
		GameManager.Instance.AudioManager.Play(this.m_FallingAgainMusic, AudioObjectType.MUSIC, 0, false);
		S13AudioManager.Instance.InvokeEvent("evt_ch5_abyss_fall", 0f);
	}

	// Token: 0x06000B32 RID: 2866 RVA: 0x00046D30 File Offset: 0x00044F30
	private Sequence DOFall()
	{
		Sequence sequence = DOTween.Sequence();
		this.m_FreeRoamCam = GameManager.Instance.GameCamera.InitializeFreeRoamCam();
		GameManager.Instance.Player.GoToAndLookAt(this.m_LandLocation);
		Vector3 vector = GameManager.Instance.Player.HeadContainer.position - Vector3.up * 0.25f;
		sequence.Insert(0f, this.m_FreeRoamCam.DOMove(vector, 2f, false).SetEase(Ease.Linear));
		sequence.Insert(0f, this.m_FreeRoamCam.DORotate(new Vector3(-90f, 0f, 90f), 1f, RotateMode.Fast).SetEase(Ease.InBack));
		sequence.InsertCallback(0.5f, new TweenCallback(this.OnFalling));
		sequence.Insert(1f, this.m_FreeRoamCam.DORotate(new Vector3(-90f, 0f, 180f), 1f, RotateMode.Fast).SetEase(Ease.OutQuad));
		sequence.InsertCallback(2f, new TweenCallback(this.OnLanding));
		sequence.Insert(2f, this.m_FreeRoamCam.DORotate(this.m_LandLocation.eulerAngles, 0.5f, RotateMode.Fast).SetEase(Ease.OutElastic));
		sequence.Insert(2f, this.m_FreeRoamCam.DOShakePosition(0.5f, 5f, 15, 90f, false, true).SetEase(Ease.Linear));
		sequence.Insert(2f, this.m_FreeRoamCam.DOMoveY(GameManager.Instance.Player.HeadContainer.position.y, 0.5f, false).SetEase(Ease.OutQuad));
		return sequence;
	}

	// Token: 0x06000B33 RID: 2867 RVA: 0x00046EF4 File Offset: 0x000450F4
	private void OnFalling()
	{
		if (GameManager.Instance.Player.WeaponGameObject)
		{
			Object.Destroy(GameManager.Instance.Player.WeaponGameObject);
		}
		if (GameManager.Instance.Player.InactiveWeapon)
		{
			Object.Destroy(GameManager.Instance.Player.InactiveWeapon);
		}
		GameManager.Instance.Player.UnEquipWeapon();
	}

	// Token: 0x06000B34 RID: 2868 RVA: 0x00046F64 File Offset: 0x00045164
	private void OnLanding()
	{
		for (int i = 0; i < 3; i++)
		{
			GameManager.Instance.ShowHurtBorder(true);
		}
		GameManager.Instance.AudioManager.Play(this.m_HenryBClip, AudioObjectType.SOUND_EFFECT, 0, false);
		GameManager.Instance.AudioManager.Play(this.m_BodyFallClip, AudioObjectType.SOUND_EFFECT, 0, false);
		GameManager.Instance.AudioManager.Play(this.m_SplashClip, AudioObjectType.SOUND_EFFECT, 0, false);
	}

	// Token: 0x06000B35 RID: 2869 RVA: 0x00046FD4 File Offset: 0x000451D4
	private void Complete()
	{
		GameManager.Instance.GameCamera.ExitFreeRoamCam();
		GameManager.Instance.GameData.CurrentSaveFile.CH5Data.LostHarbourObjective.IsComplete = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		base.SendOnComplete();
	}

	// Token: 0x06000B36 RID: 2870 RVA: 0x00047026 File Offset: 0x00045226
	protected override void OnDisposed()
	{
		this.m_RumbleClip = null;
		this.m_PlankBreakClip = null;
		this.m_HenryBClip = null;
		this.m_BodyFallClip = null;
		this.m_SplashClip = null;
		this.m_AllisonHenryClip = null;
		this.m_FallingAgainMusic = null;
		base.OnDisposed();
	}

	// Token: 0x040009EF RID: 2543
	[Header("Exit Boat")]
	[SerializeField]
	private GameObject m_Spawner;

	// Token: 0x040009F0 RID: 2544
	[SerializeField]
	private GameObject m_BoatBackBlocker;

	// Token: 0x040009F1 RID: 2545
	[SerializeField]
	private EventTrigger m_BoatExitTrigger;

	// Token: 0x040009F2 RID: 2546
	[SerializeField]
	private GameObject m_BoatBlocker;

	// Token: 0x040009F3 RID: 2547
	[SerializeField]
	private EventTrigger m_PlankBreakTrigger;

	// Token: 0x040009F4 RID: 2548
	[SerializeField]
	private GameObject m_PlankBlocker;

	// Token: 0x040009F5 RID: 2549
	[SerializeField]
	private Breakable m_BreakablePlank;

	// Token: 0x040009F6 RID: 2550
	[Header("Objective: Sammy!")]
	[SerializeField]
	private CH5LostHarborSammyController m_SammyController;

	// Token: 0x040009F7 RID: 2551
	[SerializeField]
	private Renderer m_SammyBody;

	// Token: 0x040009F8 RID: 2552
	[SerializeField]
	private GameObject m_SammyBodyColliders;

	// Token: 0x040009F9 RID: 2553
	[Header("Objective: Battle!")]
	[SerializeField]
	private CH5LostHarbourBattleController m_BattleController;

	// Token: 0x040009FA RID: 2554
	[SerializeField]
	private AllyAiController m_Tom;

	// Token: 0x040009FB RID: 2555
	[SerializeField]
	private AllyAiController m_Allison;

	// Token: 0x040009FC RID: 2556
	[SerializeField]
	private WaypointList m_AllisonWaypoints;

	// Token: 0x040009FD RID: 2557
	[SerializeField]
	private CH5FenceDoor m_FenceDoor;

	// Token: 0x040009FE RID: 2558
	[Header("Objective: Fall Down!")]
	[SerializeField]
	private EventTrigger m_FallTrigger;

	// Token: 0x040009FF RID: 2559
	[SerializeField]
	private Breakable m_WeakPlank;

	// Token: 0x04000A00 RID: 2560
	[SerializeField]
	private Transform m_LandLocation;

	// Token: 0x04000A01 RID: 2561
	private Transform m_FreeRoamCam;

	// Token: 0x04000A02 RID: 2562
	private AudioClip m_RumbleClip;

	// Token: 0x04000A03 RID: 2563
	private AudioClip m_PlankBreakClip;

	// Token: 0x04000A04 RID: 2564
	private AudioClip m_HenryBClip;

	// Token: 0x04000A05 RID: 2565
	private AudioClip m_BodyFallClip;

	// Token: 0x04000A06 RID: 2566
	private AudioClip m_SplashClip;

	// Token: 0x04000A07 RID: 2567
	private AudioClip m_AllisonHenryClip;

	// Token: 0x04000A08 RID: 2568
	private AudioClip m_FallingAgainMusic;

	// Token: 0x04000A09 RID: 2569
	private AudioClip[] m_AllisonBattleIntro;

	// Token: 0x04000A0A RID: 2570
	private AudioClip[] m_AllisonBattleEnding;
}
