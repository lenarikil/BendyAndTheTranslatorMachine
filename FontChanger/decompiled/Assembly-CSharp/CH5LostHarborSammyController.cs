using System;
using System.Collections.Generic;
using Ai;
using DG.Tweening;
using UnityEngine;

// Token: 0x020000EC RID: 236
public class CH5LostHarborSammyController : BaseController
{
	// Token: 0x06000B15 RID: 2837 RVA: 0x00045C69 File Offset: 0x00043E69
	public override void Init()
	{
		base.Init();
		this.m_Tom.gameObject.SetActive(false);
		this.m_Allison.gameObject.SetActive(false);
	}

	// Token: 0x06000B16 RID: 2838 RVA: 0x00045C94 File Offset: 0x00043E94
	public override void InitOnComplete()
	{
		this.m_BrokenPlanksCount = this.m_Planks.Count;
		this.m_DeathTrigger.SetActive(false);
		this.m_ActivateSammyTrigger.SetActive(false);
		this.m_IntroClips = GameManager.Instance.GetAudioClips("Audio/DIA/CH5/Sammy/Intro");
		this.m_DeathClips = GameManager.Instance.GetAudioClips("Audio/DIA/CH5/Sammy/Death");
		this.m_JumpscareClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_SammyJumpscare");
		this.m_NoMaskClip = GameManager.Instance.GetAudioClip("Audio/DIA/CH5/Sammy/DIA_CH5_SAMMY_NO_MASK");
		this.m_NakedMusic = GameManager.Instance.GetAudioClip("Audio/MUS/CH5/MUS_NakedAndAfraid");
		this.m_SongwriterMusic = GameManager.Instance.GetAudioClip("Audio/MUS/CH5/MUS_ASongwriterScorned");
	}

	// Token: 0x06000B17 RID: 2839 RVA: 0x00045D48 File Offset: 0x00043F48
	public void ForceComplete()
	{
		GameManager.Instance.Player.GoToAndLookAt(this.m_HenryEndLocation);
		for (int i = 0; i < this.m_Planks.Count; i++)
		{
			this.m_Planks[i].Dispose();
		}
		this.m_SammyAi.Dispose();
		this.m_Tom.gameObject.SetActive(true);
		Transform transform = this.m_EndingWaypoints.Waypoints[this.m_EndingWaypoints.Waypoints.Count - 1].transform;
		this.m_Tom.transform.position = transform.position;
		this.m_Tom.transform.rotation = transform.rotation;
		this.m_TomAxe.SetActive(true);
		this.m_TomGent.SetActive(false);
		this.m_Tom.ForceStartIdle();
		this.m_Tom.EnterCombat();
		DOTween.Sequence().InsertCallback(0.1f, delegate
		{
			this.m_Tom.SetThought(AiThought.Idle);
		});
		this.m_Allison.gameObject.SetActive(true);
		this.m_Allison.EnterCombat();
		DOTween.Sequence().InsertCallback(0.1f, delegate
		{
			this.m_Allison.SetThought(AiThought.Idle);
		});
		if (GameManager.Instance.Player.WeaponGameObject)
		{
			GameManager.Instance.Player.InactiveWeapon = GameManager.Instance.Player.WeaponGameObject;
			GameManager.Instance.Player.WeaponGameObject.SetActive(false);
		}
		MeleeWeapon meleeWeapon = Object.Instantiate<MeleeWeapon>(this.m_Axe);
		GameManager.Instance.Player.WeaponGameObject = meleeWeapon.gameObject;
		GameManager.Instance.Player.EquipWeapon();
		if (meleeWeapon && meleeWeapon.Interaction != null)
		{
			meleeWeapon.Interaction.SetActive(false);
		}
		meleeWeapon.KillInteraction();
		meleeWeapon.Equip();
		meleeWeapon.transform.SetParent(GameManager.Instance.Player.WeaponParent);
		meleeWeapon.transform.localPosition = Vector3.zero;
		meleeWeapon.transform.localEulerAngles = Vector3.zero;
	}

	// Token: 0x06000B18 RID: 2840 RVA: 0x00045F64 File Offset: 0x00044164
	public override void Activate()
	{
		this.m_SammyAi.OnBreakPlank += this.HandleSammyOnBreakPlank;
		this.m_SammyAi.OnRemoveMask += this.HandleSammyOnRemoveMask;
		this.m_SammyAi.OnGetAxe += this.HandleOnGetAxe;
		this.m_ActivateSammyTrigger.OnEnter += this.ActivateSammy;
		this.m_ActivateSammyTrigger.SetActive(true);
	}

	// Token: 0x06000B19 RID: 2841 RVA: 0x00045FDC File Offset: 0x000441DC
	public void ActivateSammy(object sender, EventArgs e)
	{
		this.m_ActivateSammyTrigger.OnEnter -= this.ActivateSammy;
		GameManager.Instance.AudioManager.Play(this.m_JumpscareClip, AudioObjectType.SOUND_EFFECT, 0, false);
		this.m_SammyAi.SetVectorPoint(this.m_SammyMoveToPoint.position);
		this.m_SammyAi.SetThought(AiThought.Activate);
		DOTween.Sequence().InsertCallback(1f, delegate
		{
			for (int i = 0; i < this.m_IntroClips.Length; i++)
			{
				AudioObject audioObject = GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_IntroClips[i], SubtitleConstants.DIA_CH5_SAMMY_INTRO[i], true));
				if (i == this.m_IntroClips.Length - 1)
				{
					audioObject.OnComplete += delegate(object _sender, EventArgs _e)
					{
						this.m_SammyAi.EnableAttackAudio();
					};
				}
			}
		});
		this.m_MusicObject = GameManager.Instance.AudioManager.Play(this.m_SongwriterMusic, AudioObjectType.MUSIC, -1, false);
	}

	// Token: 0x06000B1A RID: 2842 RVA: 0x00046078 File Offset: 0x00044278
	private void HandleSammyOnBreakPlank(object sender, EventArgs e)
	{
		RaycastHit raycastHit = default(RaycastHit);
		raycastHit.point = this.m_SammyAi.transform.position;
		for (int i = 0; i < this.m_Planks.Count; i++)
		{
			this.m_Planks[0].Hit(raycastHit, this.m_BoardBreakWeaponInfo);
			this.m_Planks.RemoveAt(0);
			this.m_BrokenPlanksCount--;
		}
	}

	// Token: 0x06000B1B RID: 2843 RVA: 0x000460EC File Offset: 0x000442EC
	private void HandleSammyOnRemoveMask(object sender, EventArgs e)
	{
		this.m_SammyAi.OnRemoveMask -= this.HandleSammyOnRemoveMask;
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_NoMaskClip, "DIACH5/DIA_CH5_SAMMY_NO_MASK", true));
		this.m_SammyAi.OnWaypointComplete += this.HandleSammyOnWaypointComplete;
		this.m_SammyAi.UpdateWaypointList(this.m_EndingWaypoints.Waypoints);
	}

	// Token: 0x06000B1C RID: 2844 RVA: 0x0004615C File Offset: 0x0004435C
	private void HandleSammyOnWaypointComplete(object sender, EventArgs e)
	{
		this.m_SammyAi.OnWaypointComplete += this.HandleSammyOnWaypointComplete;
		this.m_SammyAi.transform.rotation = this.m_SammyNoMaskPosition.rotation;
		this.m_SammyAi.SetInactive();
		this.m_DeathTrigger.OnEnter += this.HandleDeathTriggerOnEnter;
		this.m_DeathTrigger.SetActive(true);
	}

	// Token: 0x06000B1D RID: 2845 RVA: 0x000461CC File Offset: 0x000443CC
	private void HandleDeathTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_DeathTrigger.OnEnter -= this.HandleDeathTriggerOnEnter;
		GameManager.Instance.HideCrosshair();
		if (GameManager.Instance.Player.WeaponGameObject)
		{
			Object.Destroy(GameManager.Instance.Player.WeaponGameObject);
		}
		GameManager.Instance.Player.UnEquipWeapon();
		this.m_Tom.transform.position = this.m_SammyAi.transform.position;
		this.m_Tom.transform.rotation = this.m_SammyAi.transform.rotation;
		this.m_Tom.gameObject.SetActive(true);
		this.m_SammyAi.TriggerDeath();
		GameManager.Instance.Player.GoToAndLookAt(this.m_HenryEndLocation);
		for (int i = 0; i < this.m_DeathClips.Length; i++)
		{
			GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_DeathClips[i], SubtitleConstants.DIA_CH5_SAMMY_DEATH[i], true));
		}
		if (this.m_MusicObject)
		{
			this.m_MusicObject.AudioSource.DOFade(0f, 1f).SetEase(Ease.Linear).OnComplete(delegate
			{
				if (this.m_MusicObject)
				{
					this.m_MusicObject.Clear();
					this.m_MusicObject = null;
				}
			});
		}
		GameManager.Instance.AudioManager.Play(this.m_NakedMusic, AudioObjectType.MUSIC, 0, false);
	}

	// Token: 0x06000B1E RID: 2846 RVA: 0x00046330 File Offset: 0x00044530
	private void HandleOnGetAxe(object sender, EventArgs e)
	{
		this.m_SammyAi.OnGetAxe += this.HandleOnGetAxe;
		Transform originalAxeParent = this.m_TomAxe.transform.parent;
		Vector3 originalAxePosition = this.m_TomAxe.transform.localPosition;
		Vector3 originalAxeEuler = this.m_TomAxe.transform.localEulerAngles;
		Transform axeParent = new GameObject().transform;
		axeParent.position = this.m_TomAxe.transform.position;
		axeParent.eulerAngles = new Vector3(170f, 200f, 65f);
		this.m_TomAxe.transform.SetParent(axeParent);
		Vector3 vector = GameManager.Instance.GameCamera.transform.position + Vector3.down * 3f;
		Sequence sequence = DOTween.Sequence();
		float num = 0f;
		sequence.Insert(num, axeParent.DOLocalMove(vector, 0.5f, false).SetEase(Ease.OutQuad));
		sequence.InsertCallback(num, delegate
		{
			this.m_Allison.gameObject.SetActive(true);
		});
		num += 1f;
		sequence.InsertCallback(num, delegate
		{
			axeParent.gameObject.SetActive(false);
		});
		sequence.Insert(num, GameManager.Instance.GameCamera.FreeRoamCam.DOMove(GameManager.Instance.Player.HeadContainer.position, 1f, false).SetEase(Ease.InOutQuad));
		sequence.Insert(num, GameManager.Instance.GameCamera.FreeRoamCam.DORotate(GameManager.Instance.Player.HeadContainer.eulerAngles, 1f, RotateMode.Fast).SetEase(Ease.InOutQuad));
		num += 1f;
		sequence.InsertCallback(num, delegate
		{
			GameManager.Instance.GameCamera.ExitFreeRoamCam();
			this.m_SammyAxe.SetActive(false);
			this.m_TomGent.SetActive(false);
			this.m_TomAxe.transform.SetParent(originalAxeParent);
			this.m_TomAxe.SetActive(true);
			this.m_TomAxe.transform.localPosition = originalAxePosition;
			this.m_TomAxe.transform.localEulerAngles = originalAxeEuler;
			MeleeWeapon meleeWeapon = Object.Instantiate<MeleeWeapon>(this.m_Axe);
			GameManager.Instance.Player.WeaponGameObject = meleeWeapon.gameObject;
			GameManager.Instance.Player.EquipWeapon();
			if (meleeWeapon && meleeWeapon.Interaction != null)
			{
				meleeWeapon.Interaction.SetActive(false);
			}
			meleeWeapon.KillInteraction();
			meleeWeapon.Equip();
			meleeWeapon.transform.SetParent(GameManager.Instance.Player.WeaponParent);
			meleeWeapon.transform.localPosition = Vector3.zero;
			meleeWeapon.transform.localPosition -= Vector3.up * 5f;
			meleeWeapon.transform.localEulerAngles = Vector3.zero;
			meleeWeapon.transform.DOLocalMove(Vector3.zero, 0.5f, false);
		});
		num += 0.5f;
		sequence.InsertCallback(num, new TweenCallback(this.CompleteController));
	}

	// Token: 0x06000B1F RID: 2847 RVA: 0x00046536 File Offset: 0x00044736
	private void CompleteController()
	{
		GameManager.Instance.ShowCrosshair();
		base.SendOnComplete();
	}

	// Token: 0x06000B20 RID: 2848 RVA: 0x00046548 File Offset: 0x00044748
	protected override void OnDisposed()
	{
		if (this.m_SammyAi)
		{
			this.m_SammyAi.OnBreakPlank -= this.HandleSammyOnBreakPlank;
			this.m_SammyAi.OnRemoveMask -= this.HandleSammyOnRemoveMask;
		}
		this.m_DeathClips = null;
		this.m_NoMaskClip = null;
		this.m_SongwriterMusic = null;
		if (this.m_MusicObject)
		{
			this.m_MusicObject.Clear();
			this.m_MusicObject = null;
		}
		base.OnDisposed();
	}

	// Token: 0x040009D7 RID: 2519
	[SerializeField]
	private SammyLawrence_Ai m_SammyAi;

	// Token: 0x040009D8 RID: 2520
	[SerializeField]
	private List<Breakable> m_Planks;

	// Token: 0x040009D9 RID: 2521
	[SerializeField]
	private WeaponInfo m_BoardBreakWeaponInfo;

	// Token: 0x040009DA RID: 2522
	[SerializeField]
	private Transform m_SammyMoveToPoint;

	// Token: 0x040009DB RID: 2523
	[SerializeField]
	private EventTrigger m_ActivateSammyTrigger;

	// Token: 0x040009DC RID: 2524
	[SerializeField]
	private EventTrigger m_DeathTrigger;

	// Token: 0x040009DD RID: 2525
	[SerializeField]
	private Transform m_SammyNoMaskPosition;

	// Token: 0x040009DE RID: 2526
	[SerializeField]
	private WaypointList m_EndingWaypoints;

	// Token: 0x040009DF RID: 2527
	[SerializeField]
	private AllyAiController m_Tom;

	// Token: 0x040009E0 RID: 2528
	[SerializeField]
	private GameObject m_TomAxe;

	// Token: 0x040009E1 RID: 2529
	[SerializeField]
	private GameObject m_TomGent;

	// Token: 0x040009E2 RID: 2530
	[SerializeField]
	private AllyAiController m_Allison;

	// Token: 0x040009E3 RID: 2531
	[SerializeField]
	private Transform m_HenryEndLocation;

	// Token: 0x040009E4 RID: 2532
	[SerializeField]
	private GameObject m_SammyAxe;

	// Token: 0x040009E5 RID: 2533
	[SerializeField]
	private MeleeWeapon m_Axe;

	// Token: 0x040009E6 RID: 2534
	private LayerMask m_AttackLayers;

	// Token: 0x040009E7 RID: 2535
	private AudioClip[] m_IntroClips;

	// Token: 0x040009E8 RID: 2536
	private AudioClip[] m_DeathClips;

	// Token: 0x040009E9 RID: 2537
	private AudioClip m_NoMaskClip;

	// Token: 0x040009EA RID: 2538
	private AudioClip m_JumpscareClip;

	// Token: 0x040009EB RID: 2539
	private AudioClip m_NakedMusic;

	// Token: 0x040009EC RID: 2540
	private AudioClip m_SongwriterMusic;

	// Token: 0x040009ED RID: 2541
	private AudioObject m_MusicObject;

	// Token: 0x040009EE RID: 2542
	private int m_BrokenPlanksCount;
}
