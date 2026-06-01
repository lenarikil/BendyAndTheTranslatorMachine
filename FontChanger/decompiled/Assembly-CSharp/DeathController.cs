using System;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x0200014F RID: 335
public class DeathController : TMGMonoBehaviour
{
	// Token: 0x14000076 RID: 118
	// (add) Token: 0x06001050 RID: 4176 RVA: 0x0005DA1C File Offset: 0x0005BC1C
	// (remove) Token: 0x06001051 RID: 4177 RVA: 0x0005DA54 File Offset: 0x0005BC54
	public event EventHandler OnDeath;

	// Token: 0x14000077 RID: 119
	// (add) Token: 0x06001052 RID: 4178 RVA: 0x0005DA8C File Offset: 0x0005BC8C
	// (remove) Token: 0x06001053 RID: 4179 RVA: 0x0005DAC4 File Offset: 0x0005BCC4
	public event EventHandler OnSpawned;

	// Token: 0x06001054 RID: 4180 RVA: 0x0005DAFC File Offset: 0x0005BCFC
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		base.transform.position = new Vector3(0f, 1500f, 0f);
		base.transform.eulerAngles = Vector3.zero;
		this.m_SpawnPoints = Resources.FindObjectsOfTypeAll<PlayerSpawnNode>();
	}

	// Token: 0x06001055 RID: 4181 RVA: 0x0005DB49 File Offset: 0x0005BD49
	public void Activate()
	{
		GameManager.Instance.Player.OnDeath += this.HandlePlayerOnDeath;
	}

	// Token: 0x06001056 RID: 4182 RVA: 0x0005DB68 File Offset: 0x0005BD68
	private void HandlePlayerOnDeath(object sender, EventArgs e)
	{
		this.OnDeath.Send(this);
		this.m_DeathPosition = GameManager.Instance.Player.transform.position;
		PlayerController player = GameManager.Instance.Player;
		Sequence sequence = DOTween.Sequence();
		float num = 0f;
		sequence.InsertCallback(num, delegate
		{
			if (player.isSeeingToolActive)
			{
				player.ForceHideSeeingTool(false);
			}
			player.AllowSeeingTool(false);
			player.EnableSeeingTool(false);
			if (player.WeaponGameObject)
			{
				player.WeaponGameObject.SetActive(false);
			}
			if (player.InactiveWeapon)
			{
				player.InactiveWeapon.SetActive(false);
			}
			player.SetCombatStatus(CombatStatus.Hiding);
			player.GoToAndLookAt(this.m_StartLocation);
			player.SetJump(false);
			player.SetLock(true, false);
		});
		num += 2f;
		sequence.InsertCallback(num, delegate
		{
			player.SetLock(false, false);
			player.GoToAndLookAt(this.m_StartLocation);
			player.SetSlowed(true);
			player.SetBackMovement(false);
			player.LockRotation(10f, 10f);
			GameManager.Instance.GameCamera.VisionEffect.BeginEffect(true);
			GameManager.Instance.HideCrosshair();
			GameManager.Instance.HideScreenBlocker(0.5f, 0f, null);
		});
		this.m_ExitTrigger.ResetTrigger();
		this.m_ExitTrigger.OnEnter += this.HandleExitTriggerOnEnter;
		this.m_ExitTrigger.SetActive(true);
	}

	// Token: 0x06001057 RID: 4183 RVA: 0x0005DC20 File Offset: 0x0005BE20
	private void HandleExitTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_ExitTrigger.OnEnter -= this.HandleExitTriggerOnEnter;
		GameManager.Instance.GameCamera.VisionEffect.OnStop += this.HandleVisionEffectOnStop;
		GameManager.Instance.GameCamera.VisionEffect.EndEffect(true);
	}

	// Token: 0x06001058 RID: 4184 RVA: 0x0005DC7C File Offset: 0x0005BE7C
	private void HandleVisionEffectOnStop(object sender, EventArgs e)
	{
		GameManager.Instance.GameCamera.VisionEffect.OnStop -= this.HandleVisionEffectOnStop;
		PlayerController player = GameManager.Instance.Player;
		if (player.WeaponGameObject)
		{
			player.WeaponGameObject.SetActive(true);
		}
		PlayerSpawnNode closestSpawnPoint = this.GetClosestSpawnPoint();
		if (closestSpawnPoint)
		{
			player.GoToAndLookAt(closestSpawnPoint.transform);
			player.PlayRespawnEffects();
			player.SetBackMovement(true);
			player.SetSlowed(false);
			player.UnlockRotation();
			player.SetCombatStatus(CombatStatus.Idle);
			player.SetJump(true);
			GameManager.Instance.ShowCrosshair();
			if (GameManager.Instance.GameData.CurrentSaveFile.IsNewGamePlus || GameManager.Instance.CurrentChapter.Chapter == Chapters.FIVE)
			{
				player.AllowSeeingTool(true);
				player.EnableSeeingTool(true);
			}
			this.OnSpawned.Send(this);
			return;
		}
		Debug.Log("[DeathController] - There's no spawn points enabled!");
	}

	// Token: 0x06001059 RID: 4185 RVA: 0x0005DD6C File Offset: 0x0005BF6C
	private PlayerSpawnNode GetClosestSpawnPoint()
	{
		PlayerSpawnNode playerSpawnNode = null;
		float num = float.PositiveInfinity;
		if (this.m_SpawnPoints != null)
		{
			foreach (PlayerSpawnNode playerSpawnNode2 in this.m_SpawnPoints)
			{
				if (playerSpawnNode2.gameObject.activeSelf)
				{
					Vector3 position = playerSpawnNode2.transform.position;
					float num2 = Vector3.Distance(this.m_DeathPosition, position) + Mathf.Abs(this.m_DeathPosition.y - position.y);
					if (num2 < num)
					{
						num = num2;
						playerSpawnNode = playerSpawnNode2;
					}
				}
			}
		}
		return playerSpawnNode;
	}

	// Token: 0x0600105A RID: 4186 RVA: 0x0005DDF3 File Offset: 0x0005BFF3
	protected override void OnDisposed()
	{
		this.OnSpawned = null;
		this.m_SpawnPoints = null;
		base.OnDisposed();
	}

	// Token: 0x04000DB2 RID: 3506
	[SerializeField]
	private Transform m_StartLocation;

	// Token: 0x04000DB3 RID: 3507
	[SerializeField]
	private EventTrigger m_ExitTrigger;

	// Token: 0x04000DB4 RID: 3508
	private PlayerSpawnNode[] m_SpawnPoints;

	// Token: 0x04000DB5 RID: 3509
	private Vector3 m_DeathPosition;
}
