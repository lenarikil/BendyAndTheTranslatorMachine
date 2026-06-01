using System;
using System.Collections.Generic;
using DG.Tweening;
using S13Audio;
using TMG.Controls;
using TMG.Core;
using UnityEngine;

// Token: 0x020000B8 RID: 184
public class CH4BertrumController : TMGMonoBehaviour
{
	// Token: 0x14000026 RID: 38
	// (add) Token: 0x060008AE RID: 2222 RVA: 0x00037DFC File Offset: 0x00035FFC
	// (remove) Token: 0x060008AF RID: 2223 RVA: 0x00037E34 File Offset: 0x00036034
	public event EventHandler OnBegin;

	// Token: 0x14000027 RID: 39
	// (add) Token: 0x060008B0 RID: 2224 RVA: 0x00037E6C File Offset: 0x0003606C
	// (remove) Token: 0x060008B1 RID: 2225 RVA: 0x00037EA4 File Offset: 0x000360A4
	public event EventHandler OnComplete;

	// Token: 0x060008B2 RID: 2226 RVA: 0x00037EDC File Offset: 0x000360DC
	public override void Init()
	{
		base.Init();
		this.m_CableBroken.SetActive(false);
		this.m_Arm1.OnDestroyed += this.HandleArmOnDestroyed;
		this.m_Arm2.OnDestroyed += this.HandleArmOnDestroyed;
		this.m_Arm3.OnDestroyed += this.HandleArmOnDestroyed;
		this.m_Arm4.OnDestroyed += this.HandleArmOnDestroyed;
		this.m_Arms.Add(this.m_Arm1);
		this.m_Arms.Add(this.m_Arm2);
		this.m_Arms.Add(this.m_Arm3);
		this.m_Arms.Add(this.m_Arm4);
		this.m_PhaseSequences.Add(new int[]
		{
			4, 0, 4, 5, 0, 1, 0, 3, 5, 0,
			2, 0, 1, 0
		});
		this.m_PhaseSequences.Add(new int[]
		{
			2, 0, 2, 0, 1, 5, 0, 4, 0, 4,
			0, 3, 0, 2, 0, 1, 5, 0
		});
		this.m_PhaseSequences.Add(new int[]
		{
			4, 0, 4, 5, 0, 1, 5, 0, 4, 0,
			1, 0, 5, 0, 1, 5, 0
		});
		this.m_PhaseSequences.Add(new int[]
		{
			1, 5, 0, 1, 5, 0, 2, 0, 2, 5,
			0, 3, 5, 0, 4, 0
		});
	}

	// Token: 0x060008B3 RID: 2227 RVA: 0x00038010 File Offset: 0x00036210
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_BertIntro = GameManager.Instance.GetAudioClips("Audio/DIA/CH4/Bert/Boss");
		this.m_OnClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Cassette_Player_Turn_On_01");
		this.m_IntroMusic = GameManager.Instance.GetAudioClip("Audio/MUS/CH4/MUS_HelloBertie");
		this.m_BattleMusic = GameManager.Instance.GetAudioClip("Audio/MUS/CH4/MUS_ColossalWonders");
		this.m_BattleFinishMusic = GameManager.Instance.GetAudioClip("Audio/MUS/CH4/MUS_ColossalWondersFinisher");
		for (int i = 0; i < this.m_BottomLights.Count; i++)
		{
			this.m_BottomLights[i].TurnOff();
		}
		for (int j = 0; j < this.m_TopLights.Count; j++)
		{
			this.m_TopLights[j].TurnOff();
		}
		this.m_DoorLights.SetActive(false);
		this.m_Axe.gameObject.SetActive(false);
		this.m_AudioLog.SetActive(false);
		this.m_AudioLog.SetSingleInteraction(true);
		this.m_SitInteraction.SetActive(false);
	}

	// Token: 0x060008B4 RID: 2228 RVA: 0x0003811C File Offset: 0x0003631C
	public void Activate()
	{
		for (int i = 0; i < this.m_Arms.Count; i++)
		{
			this.m_Arms[i].transform.localPosition = Vector3.zero;
		}
		if (GameManager.Instance.Player.WeaponGameObject)
		{
			this.m_Axe.GetComponent<MeleeWeapon>().OnEquipped += this.HandleAxeOnEquipped;
		}
		this.m_AudioLog.OnInteracted += this.HandleAudioLogOnInteracted;
		this.m_AudioLog.SetActive(true);
	}

	// Token: 0x060008B5 RID: 2229 RVA: 0x000381B0 File Offset: 0x000363B0
	private void HandleAxeOnEquipped(object sender, EventArgs e)
	{
		(sender as MeleeWeapon).OnEquipped -= this.HandleAxeOnEquipped;
		DOTween.Sequence().InsertCallback(0.4f, delegate
		{
			GameManager.Instance.AudioManager.Play(this.m_CanDropClip, AudioObjectType.SOUND_EFFECT, 0, false);
		});
		GameObject gameObject = Object.Instantiate<GameObject>(this.m_BaconSoupPhysicsPrefab);
		gameObject.transform.position = GameManager.Instance.Player.WeaponGameObject.transform.position;
		gameObject.transform.eulerAngles = GameManager.Instance.Player.WeaponGameObject.transform.eulerAngles;
		Object.Destroy(GameManager.Instance.Player.InactiveWeapon);
	}

	// Token: 0x060008B6 RID: 2230 RVA: 0x00038258 File Offset: 0x00036458
	private void HandleAudioLogOnInteracted(object sender, EventArgs e)
	{
		this.m_AudioLog.OnInteracted -= this.HandleAudioLogOnInteracted;
		this.m_AudioLog.SetActive(false);
		this.OnBegin.Send(this);
		GameManager.Instance.AudioManager.PlayAtPosition(this.m_OnClip, this.m_AudioLog.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		int num = this.m_BertIntro.Length;
		int num2 = 4;
		int num3 = 6;
		int num4 = num - 1;
		for (int i = 0; i < this.m_BertIntro.Length; i++)
		{
			AudioObject audioObject = GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_BertIntro[i], SubtitleConstants.DIA_CH4_BERT_REVEAL[i], true));
			if (i == num2)
			{
				audioObject.OnComplete += delegate(object _sender, EventArgs _e)
				{
					GameManager.Instance.AudioManager.Play(this.m_IntroMusic, AudioObjectType.MUSIC, 0, false);
				};
			}
			else if (i == num3)
			{
				audioObject.OnComplete += delegate(object _sender, EventArgs _e)
				{
					this.DOStartUp();
					S13AudioManager.Instance.InvokeEvent("evt_bert_boss_startup", 0f);
				};
			}
			else if (i == num4)
			{
				audioObject.OnComplete += delegate(object _sender, EventArgs _e)
				{
					this.DOReavealHead().OnComplete(new TweenCallback(this.PhaseSequence));
				};
			}
		}
	}

	// Token: 0x060008B7 RID: 2231 RVA: 0x0003834C File Offset: 0x0003654C
	private void HandleArmOnDestroyed(object sender, EventArgs e)
	{
		this.KillPhaseSequence();
		this.KillSpinSequence();
		this.m_HeadAnimator.SetTrigger("Hit");
		S13AudioManager.Instance.InvokeEvent("evt_bert_arm" + (5 - this.m_Arms.Count).ToString() + "_dead", 0f);
		CH4BertrumArm ch4BertrumArm = sender as CH4BertrumArm;
		ch4BertrumArm.OnDestroyed -= this.HandleArmOnDestroyed;
		this.m_Arms.Remove(ch4BertrumArm);
		if (this.m_ActiveArm >= this.m_Arms.Count)
		{
			this.m_ActiveArm = 0;
		}
		ch4BertrumArm.Dispose();
		this.GetNextPhase();
	}

	// Token: 0x060008B8 RID: 2232 RVA: 0x000383F4 File Offset: 0x000365F4
	private Sequence DOStartUp()
	{
		this.m_SitInteraction.OnInteracted += this.HandleSitInteractionOnInteracted;
		this.m_SitInteraction.SetActive(true);
		Sequence sequence = DOTween.Sequence();
		float num = 2f;
		for (int i = 0; i < this.m_BottomLights.Count; i++)
		{
			LightBulbController lightBulbController = this.m_BottomLights[i];
			sequence.InsertCallback(num, new TweenCallback(lightBulbController.TurnOn));
			num += 0.1f;
		}
		for (int j = 0; j < this.m_TopLights.Count; j++)
		{
			LightBulbController lightBulbController2 = this.m_TopLights[j];
			sequence.InsertCallback(num, new TweenCallback(lightBulbController2.TurnOn));
			num += 0.1f;
		}
		sequence.InsertCallback(num, new TweenCallback(this.m_Arm1.Activate));
		num += 3f;
		sequence.InsertCallback(num, new TweenCallback(this.m_Arm2.Activate));
		num += 0.5f;
		sequence.InsertCallback(num, new TweenCallback(this.m_Arm3.Activate));
		num += 1.5f;
		sequence.InsertCallback(num, new TweenCallback(this.m_Arm4.Activate));
		return sequence;
	}

	// Token: 0x060008B9 RID: 2233 RVA: 0x00038534 File Offset: 0x00036734
	private void HandleSitInteractionOnInteracted(object sender, EventArgs e)
	{
		this.m_SitInteraction.OnInteracted -= this.HandleSitInteractionOnInteracted;
		GameManager.Instance.Player.SetCollision(false);
		if (GameManager.Instance.Player.WeaponGameObject)
		{
			GameManager.Instance.Player.WeaponGameObject.SetActive(false);
		}
		Transform transform = GameManager.Instance.GameCamera.InitializeFreeRoamCam();
		transform.SetParent(this.m_SitLocation);
		transform.localPosition = Vector3.zero;
		transform.localEulerAngles = Vector3.zero;
		DOTween.Sequence().InsertCallback(2f, delegate
		{
			this.m_IsRidingBert = true;
		});
		GameManager.Instance.AchievementManager.SetAchievement(AchievementName.GOING_TO_BE_SICK);
	}

	// Token: 0x060008BA RID: 2234 RVA: 0x000385F0 File Offset: 0x000367F0
	private void Update()
	{
		if (!this.m_IsRidingBert)
		{
			return;
		}
		if (PlayerInput.InteractOnPressed())
		{
			this.m_IsRidingBert = false;
			GameManager.Instance.Player.SetCollision(true);
			GameManager.Instance.Player.GoToAndLookAt(GameManager.Instance.GameCamera.transform);
			GameManager.Instance.GameCamera.ExitFreeRoamCam();
			if (GameManager.Instance.Player.WeaponGameObject)
			{
				GameManager.Instance.Player.WeaponGameObject.SetActive(true);
			}
			Vector3 vector = GameManager.Instance.Player.transform.position - base.transform.position;
			GameManager.Instance.Player.AddForce(vector.normalized * 20f + Vector3.up * 1.5f);
		}
	}

	// Token: 0x060008BB RID: 2235 RVA: 0x000386D8 File Offset: 0x000368D8
	private void Go()
	{
		this.m_IsActive = true;
	}

	// Token: 0x060008BC RID: 2236 RVA: 0x000386E4 File Offset: 0x000368E4
	private void FixedUpdate()
	{
		if (!this.m_IsActive)
		{
			return;
		}
		this.m_Head.LookAt(GameManager.Instance.Player.transform);
		this.m_Head.eulerAngles = new Vector3(0f, this.m_Head.eulerAngles.y, 0f);
	}

	// Token: 0x060008BD RID: 2237 RVA: 0x00038740 File Offset: 0x00036940
	private void PhaseSequence()
	{
		switch (this.m_CurrentPhase)
		{
		case 0:
			this.SetAttackArm(0, true);
			this.SetAttackArm(1, false);
			this.SetAttackArm(2, true);
			this.SetAttackArm(3, false);
			break;
		case 1:
			this.SetAttackArm(0, true);
			this.SetAttackArm(1, false);
			this.SetAttackArm(2, true);
			break;
		case 2:
			this.SetAttackArm(0, true);
			this.SetAttackArm(1, false);
			break;
		case 3:
			this.SetAttackArm(0, true);
			break;
		}
		this.ResetPhaseSequence();
		int actionType = this.m_PhaseSequences[this.m_CurrentPhase][this.m_CurrentPhaseSequence];
		this.m_PhaseSequence.InsertCallback(0f, delegate
		{
			this.CheckActionType(actionType);
		});
		this.m_PhaseSequence.InsertCallback(this.GetNextActionTime(actionType, true), new TweenCallback(this.CheckPhaseSequence));
	}

	// Token: 0x060008BE RID: 2238 RVA: 0x00038835 File Offset: 0x00036A35
	private void SetAttackArm(int armIndex, bool active)
	{
		CH4BertrumArm ch4BertrumArm = this.m_Arms[armIndex];
		ch4BertrumArm.SetAttackArm(active);
		ch4BertrumArm.SetRandomSpeed();
	}

	// Token: 0x060008BF RID: 2239 RVA: 0x0003884F File Offset: 0x00036A4F
	private void CheckPhaseSequence()
	{
		this.m_CurrentPhaseSequence++;
		if (this.m_CurrentPhaseSequence >= this.m_PhaseSequences[this.m_CurrentPhase].Length)
		{
			this.m_CurrentPhaseSequence = 0;
		}
		this.PhaseSequence();
	}

	// Token: 0x060008C0 RID: 2240 RVA: 0x00038888 File Offset: 0x00036A88
	private void GetNextPhase()
	{
		this.m_CurrentPhase++;
		this.m_CurrentPhaseSequence = 0;
		if (this.m_CurrentPhase >= 4)
		{
			this.DODeath().OnComplete(new TweenCallback(this.HandleDeathOnComplete));
			return;
		}
		this.DONextPhase().OnComplete(new TweenCallback(this.PhaseSequence));
	}

	// Token: 0x060008C1 RID: 2241 RVA: 0x000388E4 File Offset: 0x00036AE4
	private void HandleDeathOnComplete()
	{
		this.m_BattleAudio.Stop();
		GameManager.Instance.AudioManager.Play(this.m_BattleFinishMusic, AudioObjectType.MUSIC, 0, false);
		DOTween.Sequence().InsertCallback(3f, delegate
		{
			for (int i = 0; i < this.m_Doors.Count; i++)
			{
				this.m_Doors[i].Close(6f, Ease.InOutQuad);
			}
		});
		GameManager.Instance.AchievementManager.SetAchievement(AchievementName.AROUND_AND_AROUND);
		this.SendOnComplete();
	}

	// Token: 0x060008C2 RID: 2242 RVA: 0x00038948 File Offset: 0x00036B48
	private Sequence DONextPhase()
	{
		Sequence sequence = DOTween.Sequence();
		for (int i = 0; i < this.m_Doors.Count; i++)
		{
			this.m_Doors[i].Close(0.5f, Ease.OutBounce);
		}
		float num = 2f;
		sequence.InsertCallback(num, delegate
		{
			this.DOSpinSequence(1080f, 5f);
			for (int j = 0; j < this.m_Arms.Count; j++)
			{
				this.m_Arms[j].PhaseAttack();
			}
		});
		num += 3f;
		sequence.InsertCallback(num, delegate
		{
			for (int k = 0; k < this.m_Arms.Count; k++)
			{
				this.m_Arms[k].PhaseAttack();
			}
		});
		num += 3f;
		sequence.InsertCallback(num, delegate
		{
			this.SwitchDirections();
			for (int l = 0; l < this.m_Arms.Count; l++)
			{
				this.m_Arms[l].MakeVulnerable();
			}
			for (int m = 0; m < this.m_Doors.Count; m++)
			{
				this.m_Doors[m].Open();
			}
		});
		return sequence;
	}

	// Token: 0x060008C3 RID: 2243 RVA: 0x000389DC File Offset: 0x00036BDC
	private void DOSpinSequence(float rotation = 360f, float speed = 4f)
	{
		this.ResetSpinSequence();
		S13AudioManager.Instance.InvokeEvent("evt_bert_hub_turn_start", 0f);
		this.m_SpinSequence.Insert(0f, this.m_Center.DOLocalRotate(new Vector3(0f, rotation * (float)this.m_TurnDirection, 0f), speed, RotateMode.LocalAxisAdd).SetEase(Ease.Linear));
		this.m_SpinSequence.Insert(0f, this.m_Top.DOLocalRotate(new Vector3(0f, rotation * (float)(-(float)this.m_TurnDirection), 0f), speed, RotateMode.LocalAxisAdd).SetEase(Ease.Linear));
		this.m_SpinSequence.Insert(0f, this.m_Bottom.DOLocalRotate(new Vector3(0f, (rotation + 60f) * (float)(-(float)this.m_TurnDirection), 0f), speed, RotateMode.LocalAxisAdd).SetEase(Ease.Linear));
		this.m_SpinSequence.OnComplete(delegate
		{
			this.DOSpinInteruption();
		});
	}

	// Token: 0x060008C4 RID: 2244 RVA: 0x00038AD8 File Offset: 0x00036CD8
	private Sequence DOSpinInteruption()
	{
		this.ResetSpinSequence();
		this.m_SpinSequence.Insert(0f, this.m_Center.DOLocalRotate(new Vector3(0f, 5f * (float)this.m_TurnDirection, 0f), 1f, RotateMode.LocalAxisAdd).SetEase(Ease.OutElastic));
		this.m_SpinSequence.Insert(0f, this.m_Top.DOLocalRotate(new Vector3(0f, 5f * (float)(-(float)this.m_TurnDirection), 0f), 1f, RotateMode.LocalAxisAdd).SetEase(Ease.OutElastic));
		this.m_SpinSequence.Insert(0f, this.m_Bottom.DOLocalRotate(new Vector3(0f, 5f * (float)(-(float)this.m_TurnDirection), 0f), 1f, RotateMode.LocalAxisAdd).SetEase(Ease.OutElastic));
		return this.m_SpinSequence;
	}

	// Token: 0x060008C5 RID: 2245 RVA: 0x00038BC4 File Offset: 0x00036DC4
	private Sequence DODeath()
	{
		if (GameManager.Instance.Player.WeaponGameObject && GameManager.Instance.Player.WeaponGameObject.GetComponent<MeleeWeapon>())
		{
			Object.Instantiate<BrokenWeapon>(this.m_BrokenAxe).Break(GameManager.Instance.Player.WeaponGameObject.transform, GameManager.Instance.Player.transform.position);
			Object.Destroy(GameManager.Instance.Player.WeaponGameObject);
			GameManager.Instance.Player.UnEquipWeapon();
		}
		if (this.m_Axe)
		{
			Object.Destroy(this.m_Axe.gameObject);
		}
		Sequence sequence = DOTween.Sequence();
		float num = 2f;
		S13AudioManager.Instance.InvokeEvent("evt_bert_boss_final_freakout", 0f);
		sequence.InsertCallback(num, delegate
		{
			this.DOSpinSequence(90f, 0.5f);
		});
		num += 1.5f;
		sequence.InsertCallback(num, delegate
		{
			this.DOSpinSequence(90f, 0.5f);
		});
		num += 1.5f;
		sequence.InsertCallback(num, delegate
		{
			this.DOSpinSequence(90f, 0.5f);
		});
		num += 1.5f;
		sequence.InsertCallback(num, delegate
		{
			this.DOSpinSequence(90f, 0.5f);
		});
		num += 1.5f;
		sequence.InsertCallback(num, delegate
		{
			this.SwitchDirections();
			this.DOSpinSequence(1080f, 3f);
			GameManager.Instance.GameCamera.transform.localPosition = Vector3.zero;
			GameManager.Instance.GameCamera.transform.DOKill(false);
			GameManager.Instance.GameCamera.transform.DOShakePosition(3f, 2f, 15, 90f, false, true).OnComplete(delegate
			{
				GameManager.Instance.GameCamera.transform.localPosition = Vector3.zero;
			});
		});
		num += 3.5f;
		sequence.InsertCallback(num, delegate
		{
			this.m_HeadAnimator.SetTrigger("Death");
			S13AudioManager.Instance.InvokeEvent("evt_bert_boss_defeated", 0f);
			ParticleRandomizedEmitController[] componentsInChildren = base.GetComponentsInChildren<ParticleRandomizedEmitController>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].SetActive(false);
			}
			ParticleSystem[] componentsInChildren2 = base.GetComponentsInChildren<ParticleSystem>();
			for (int j = 0; j < componentsInChildren2.Length; j++)
			{
				componentsInChildren2[j].Stop();
				componentsInChildren2[j].Emit(5);
			}
			this.m_IsActive = false;
		});
		return sequence;
	}

	// Token: 0x060008C6 RID: 2246 RVA: 0x00038D39 File Offset: 0x00036F39
	private void SendOnComplete()
	{
		this.OnComplete.Send(this);
	}

	// Token: 0x060008C7 RID: 2247 RVA: 0x00038D47 File Offset: 0x00036F47
	private void SwitchDirections()
	{
		this.m_TurnDirection *= -1;
	}

	// Token: 0x060008C8 RID: 2248 RVA: 0x00038D58 File Offset: 0x00036F58
	public void DestroyWorkbench()
	{
		this.m_AudioLog.gameObject.SetActive(false);
		this.m_CableFull.SetActive(false);
		this.m_CableBroken.SetActive(true);
		this.m_Axe.GetComponent<BaseWeapon>().Interaction.SetActive(false);
		this.m_Axe.gameObject.SetActive(true);
		this.m_Axe.position = this.m_AxeStartPoint.position;
		this.m_Axe.DOMove(this.m_AxeLandPoint.position, 0.5f, false).SetEase(Ease.OutBounce).OnComplete(delegate
		{
			this.m_Axe.GetComponent<BaseWeapon>().Interaction.SetActive(true);
		});
		this.m_Workbench.Destroy(this.m_WorkbenchHitPoint.position, 20f, 10f, 1f);
		S13AudioManager.Instance.PlayAudio("sfx_workbench_destroyed");
	}

	// Token: 0x060008C9 RID: 2249 RVA: 0x00038E34 File Offset: 0x00037034
	private Sequence DOReavealHead()
	{
		this.Go();
		this.OpenDoors();
		S13AudioManager.Instance.InvokeEvent("evt_bert_boss_head_reveal", 0f);
		this.m_DoorLights.SetActive(true);
		float num = 4f;
		Sequence sequence = DOTween.Sequence();
		sequence.InsertCallback(num, delegate
		{
			this.m_BattleAudio = GameManager.Instance.AudioManager.Play(this.m_BattleMusic, AudioObjectType.MUSIC, -1, false);
			this.DOSpinSequence(765f, 6.5f);
		});
		num += 7.5f;
		sequence.InsertCallback(num, new TweenCallback(this.m_Arm2.AttackWorkbench));
		num += 2f;
		sequence.InsertCallback(num, delegate
		{
			this.DOSpinSequence(35f, 0.5f);
		});
		num += 1.5f;
		sequence.InsertCallback(num, delegate
		{
			for (int i = 0; i < this.m_Arms.Count; i++)
			{
				this.m_Arms[i].MakeVulnerable();
			}
			this.SwitchDirections();
		});
		return sequence;
	}

	// Token: 0x060008CA RID: 2250 RVA: 0x00038EE8 File Offset: 0x000370E8
	private void OpenDoors()
	{
		for (int i = 0; i < this.m_Doors.Count; i++)
		{
			this.m_Doors[i].Open();
		}
	}

	// Token: 0x060008CB RID: 2251 RVA: 0x00038F1C File Offset: 0x0003711C
	private void CloseDoors()
	{
		for (int i = 0; i < this.m_Doors.Count; i++)
		{
			this.m_Doors[i].Close(0.5f, Ease.OutBounce);
		}
	}

	// Token: 0x060008CC RID: 2252 RVA: 0x00038F58 File Offset: 0x00037158
	private void DOAttack()
	{
		this.m_HeadAnimator.SetTrigger("Attack");
		int currentPhase = this.m_CurrentPhase;
		if (currentPhase <= 1)
		{
			this.ArmAttack(0);
			this.ArmAttack(2);
			return;
		}
		if (currentPhase - 2 > 1)
		{
			return;
		}
		this.ArmAttack(0);
	}

	// Token: 0x060008CD RID: 2253 RVA: 0x00038F9D File Offset: 0x0003719D
	private void ArmAttack(int armIndex)
	{
		this.m_Arms[armIndex].ResetSpeed();
		this.m_Arms[armIndex].Attack();
	}

	// Token: 0x060008CE RID: 2254 RVA: 0x00038FC1 File Offset: 0x000371C1
	private float GetPhaseSpeed()
	{
		return (float)this.m_CurrentPhase * 0.175f;
	}

	// Token: 0x060008CF RID: 2255 RVA: 0x00038FD0 File Offset: 0x000371D0
	private void CheckActionType(int actionType)
	{
		switch (actionType)
		{
		case 0:
			this.SwitchDirections();
			return;
		case 1:
			this.DOSpinSequence(90f, this.GetNextActionTime(actionType, false));
			return;
		case 2:
			this.DOSpinSequence(180f, this.GetNextActionTime(actionType, false));
			return;
		case 3:
			this.DOSpinSequence(270f, this.GetNextActionTime(actionType, false));
			return;
		case 4:
			this.DOSpinSequence(360f, this.GetNextActionTime(actionType, false));
			return;
		case 5:
			this.DOAttack();
			return;
		case 6:
			this.DOReavealHead();
			return;
		default:
			return;
		}
	}

	// Token: 0x060008D0 RID: 2256 RVA: 0x00039068 File Offset: 0x00037268
	private float GetNextActionTime(int actionType, bool isPostRotation = false)
	{
		switch (actionType)
		{
		case 0:
			return 0.01f;
		case 1:
			return 1f - this.GetPhaseSpeed() + (isPostRotation ? 1f : 0f);
		case 2:
			return 2f - this.GetPhaseSpeed() + (isPostRotation ? 1f : 0f);
		case 3:
			return 3f - this.GetPhaseSpeed() + (isPostRotation ? 1f : 0f);
		case 4:
			return 4f - this.GetPhaseSpeed() + (isPostRotation ? 1f : 0f);
		case 5:
			return 11f;
		case 6:
			return 4f;
		default:
			return 0f;
		}
	}

	// Token: 0x060008D1 RID: 2257 RVA: 0x00039128 File Offset: 0x00037328
	public void ForceComplete()
	{
		for (int i = 0; i < this.m_Arms.Count; i++)
		{
			Object.Destroy(this.m_Arms[i].gameObject);
		}
		this.m_AudioLog.gameObject.SetActive(false);
		this.m_CableFull.SetActive(false);
		this.m_CableBroken.SetActive(true);
		if (this.m_Axe)
		{
			Object.Destroy(this.m_Axe.gameObject);
		}
		this.m_Workbench.Dispose();
	}

	// Token: 0x060008D2 RID: 2258 RVA: 0x000391B2 File Offset: 0x000373B2
	private void KillPhaseSequence()
	{
		if (this.m_PhaseSequence != null)
		{
			this.m_PhaseSequence.Kill(false);
		}
	}

	// Token: 0x060008D3 RID: 2259 RVA: 0x000391C8 File Offset: 0x000373C8
	private void ResetPhaseSequence()
	{
		this.KillPhaseSequence();
		this.m_PhaseSequence = DOTween.Sequence();
	}

	// Token: 0x060008D4 RID: 2260 RVA: 0x000391DB File Offset: 0x000373DB
	private void KillSpinSequence()
	{
		if (this.m_SpinSequence != null)
		{
			this.m_SpinSequence.Kill(false);
			S13AudioManager.Instance.InvokeEvent("evt_bert_hub_turn_stop", 0f);
		}
	}

	// Token: 0x060008D5 RID: 2261 RVA: 0x00039205 File Offset: 0x00037405
	private void ResetSpinSequence()
	{
		this.KillSpinSequence();
		this.m_SpinSequence = DOTween.Sequence();
	}

	// Token: 0x060008D6 RID: 2262 RVA: 0x00039218 File Offset: 0x00037418
	protected override void OnDisposed()
	{
		this.KillPhaseSequence();
		this.KillSpinSequence();
		if (this.m_PhaseSequences != null)
		{
			this.m_PhaseSequences.Clear();
			this.m_PhaseSequences = null;
		}
		if (this.m_Arms != null)
		{
			this.m_Arms.Clear();
			this.m_Arms = null;
		}
		this.m_BertIntro = null;
		this.m_IntroMusic = null;
		this.m_BattleMusic = null;
		this.m_BattleFinishMusic = null;
		this.m_OnClip = null;
		this.m_BattleAudio = null;
		base.OnDisposed();
	}

	// Token: 0x040007B2 RID: 1970
	[SerializeField]
	private Animator m_HeadAnimator;

	// Token: 0x040007B3 RID: 1971
	[Header("Sit Location")]
	[SerializeField]
	private Transform m_SitLocation;

	// Token: 0x040007B4 RID: 1972
	[SerializeField]
	private Interactable m_SitInteraction;

	// Token: 0x040007B5 RID: 1973
	[Header("Rotations")]
	[SerializeField]
	private Transform m_Top;

	// Token: 0x040007B6 RID: 1974
	[SerializeField]
	private Transform m_Center;

	// Token: 0x040007B7 RID: 1975
	[SerializeField]
	private Transform m_Bottom;

	// Token: 0x040007B8 RID: 1976
	[SerializeField]
	private Transform m_Head;

	// Token: 0x040007B9 RID: 1977
	[Header("Arms")]
	[SerializeField]
	private CH4BertrumArm m_Arm1;

	// Token: 0x040007BA RID: 1978
	[SerializeField]
	private CH4BertrumArm m_Arm2;

	// Token: 0x040007BB RID: 1979
	[SerializeField]
	private CH4BertrumArm m_Arm3;

	// Token: 0x040007BC RID: 1980
	[SerializeField]
	private CH4BertrumArm m_Arm4;

	// Token: 0x040007BD RID: 1981
	[Header("Doors")]
	[SerializeField]
	private List<CH4BertrumDoor> m_Doors;

	// Token: 0x040007BE RID: 1982
	[Header("Lights")]
	[SerializeField]
	private List<LightBulbController> m_BottomLights;

	// Token: 0x040007BF RID: 1983
	[SerializeField]
	private List<LightBulbController> m_TopLights;

	// Token: 0x040007C0 RID: 1984
	[SerializeField]
	private GameObject m_DoorLights;

	// Token: 0x040007C1 RID: 1985
	[Header("SceneProps")]
	[SerializeField]
	private Transform m_WorkbenchHitPoint;

	// Token: 0x040007C2 RID: 1986
	[SerializeField]
	private DestructibleObject m_Workbench;

	// Token: 0x040007C3 RID: 1987
	[SerializeField]
	private Transform m_Axe;

	// Token: 0x040007C4 RID: 1988
	[SerializeField]
	private Transform m_AxeStartPoint;

	// Token: 0x040007C5 RID: 1989
	[SerializeField]
	private Transform m_AxeLandPoint;

	// Token: 0x040007C6 RID: 1990
	[SerializeField]
	private BrokenWeapon m_BrokenAxe;

	// Token: 0x040007C7 RID: 1991
	[Header("AudioLog")]
	[SerializeField]
	private AudioLog m_AudioLog;

	// Token: 0x040007C8 RID: 1992
	[SerializeField]
	private GameObject m_CableFull;

	// Token: 0x040007C9 RID: 1993
	[SerializeField]
	private GameObject m_CableBroken;

	// Token: 0x040007CA RID: 1994
	[Header("Prefabs")]
	[SerializeField]
	private GameObject m_BaconSoupPhysicsPrefab;

	// Token: 0x040007CB RID: 1995
	[SerializeField]
	private AudioClip m_CanDropClip;

	// Token: 0x040007CC RID: 1996
	private bool m_IsActive;

	// Token: 0x040007CD RID: 1997
	private int m_TurnDirection = 1;

	// Token: 0x040007CE RID: 1998
	private Sequence m_PhaseSequence;

	// Token: 0x040007CF RID: 1999
	private Sequence m_SpinSequence;

	// Token: 0x040007D0 RID: 2000
	private List<int[]> m_PhaseSequences = new List<int[]>();

	// Token: 0x040007D1 RID: 2001
	private List<CH4BertrumArm> m_Arms = new List<CH4BertrumArm>();

	// Token: 0x040007D2 RID: 2002
	private int m_ActiveArm;

	// Token: 0x040007D3 RID: 2003
	private int m_CurrentPhase;

	// Token: 0x040007D4 RID: 2004
	private int m_CurrentPhaseSequence;

	// Token: 0x040007D5 RID: 2005
	private AudioClip[] m_BertIntro;

	// Token: 0x040007D6 RID: 2006
	private AudioClip m_IntroMusic;

	// Token: 0x040007D7 RID: 2007
	private AudioClip m_BattleMusic;

	// Token: 0x040007D8 RID: 2008
	private AudioClip m_BattleFinishMusic;

	// Token: 0x040007D9 RID: 2009
	private AudioClip m_OnClip;

	// Token: 0x040007DA RID: 2010
	private AudioObject m_BattleAudio;

	// Token: 0x040007DB RID: 2011
	private bool m_IsRidingBert;

	// Token: 0x02000542 RID: 1346
	private enum ActionType
	{
		// Token: 0x04002159 RID: 8537
		SWITCH_DIRECTION,
		// Token: 0x0400215A RID: 8538
		QUARTER_SPIN,
		// Token: 0x0400215B RID: 8539
		HALF_SPIN,
		// Token: 0x0400215C RID: 8540
		THREE_QUARTER_SPIN,
		// Token: 0x0400215D RID: 8541
		FULL_SPIN,
		// Token: 0x0400215E RID: 8542
		ATTACK,
		// Token: 0x0400215F RID: 8543
		PAUSE
	}
}
