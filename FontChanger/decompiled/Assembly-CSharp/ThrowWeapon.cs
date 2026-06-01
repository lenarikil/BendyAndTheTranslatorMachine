using System;
using System.Collections.Generic;
using DG.Tweening;
using S13Audio;
using UnityEngine;

// Token: 0x0200021A RID: 538
public class ThrowWeapon : BaseWeapon
{
	// Token: 0x140000B0 RID: 176
	// (add) Token: 0x0600167F RID: 5759 RVA: 0x000790C0 File Offset: 0x000772C0
	// (remove) Token: 0x06001680 RID: 5760 RVA: 0x000790F8 File Offset: 0x000772F8
	public event EventHandler OnThrow;

	// Token: 0x17000182 RID: 386
	// (get) Token: 0x06001681 RID: 5761 RVA: 0x0007912D File Offset: 0x0007732D
	// (set) Token: 0x06001682 RID: 5762 RVA: 0x00079135 File Offset: 0x00077335
	public ThrowableObject ThrowableObject { get; private set; }

	// Token: 0x17000183 RID: 387
	// (get) Token: 0x06001683 RID: 5763 RVA: 0x0007913E File Offset: 0x0007733E
	public int CurrentAmmo
	{
		get
		{
			return this.m_ThrowWeaponRespawners.Count;
		}
	}

	// Token: 0x06001684 RID: 5764 RVA: 0x0007914B File Offset: 0x0007734B
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_AudioSwitch = base.GetComponentInChildren<S13Switch>();
	}

	// Token: 0x06001685 RID: 5765 RVA: 0x0007915F File Offset: 0x0007735F
	public void AddAmmo(ThrowWeaponRespawner respawner)
	{
		if (!this.m_ThrowWeaponRespawners.Contains(respawner))
		{
			this.m_ThrowWeaponRespawners.Add(respawner);
		}
		this.m_AudioSwitch.Play("pickup");
	}

	// Token: 0x06001686 RID: 5766 RVA: 0x0007918C File Offset: 0x0007738C
	protected override void OnEquip()
	{
		base.SendOnEquipped();
		if (this.m_HeldPosition != null && this.m_WeaponModel != null)
		{
			this.m_WeaponModel.transform.SetParent(this.m_HeldPosition);
			this.m_WeaponModel.transform.localPosition = Vector3.zero;
			this.m_WeaponModel.transform.localEulerAngles = Vector3.zero;
		}
	}

	// Token: 0x06001687 RID: 5767 RVA: 0x000791FC File Offset: 0x000773FC
	public override void OnAttack()
	{
		this.m_CanAttack = true;
		if (this.m_IsReloading)
		{
			return;
		}
		if (this.CurrentAmmo > 0)
		{
			this.m_AudioSwitch.Play("toss");
			this.ThrowableObject = Object.Instantiate<ThrowableObject>(this.m_ThrowObject, base.transform.position, base.transform.rotation);
			WeaponInfo weaponInfo = this.ThrowableObject.WeaponInfo;
			weaponInfo.Attacker = base.GetWeaponInfo().Attacker;
			this.ThrowableObject.SetRespawner(this.m_ThrowWeaponRespawners[0]);
			this.m_ThrowWeaponRespawners.RemoveAt(0);
			this.ThrowableObject.OnHit += this.HandleThrowableObjectOnHit;
			this.ThrowableObject.Initialize(weaponInfo, GameManager.Instance.Player.CharacterController.velocity + this.ThrowableObject.transform.forward * this.ThrowableObject.Force + this.ThrowableObject.transform.up * 7f - this.ThrowableObject.transform.right, false);
			this.ThrowableObject.Throw();
			this.OnThrow.Send(this);
		}
		this.Reload();
	}

	// Token: 0x06001688 RID: 5768 RVA: 0x0007934A File Offset: 0x0007754A
	private void HandleThrowableObjectOnHit(object sender, EventArgs e)
	{
		ThrowableObject throwableObject = sender as ThrowableObject;
		throwableObject.OnHit -= this.HandleThrowableObjectOnHit;
		throwableObject.HitPlaySound("land");
	}

	// Token: 0x06001689 RID: 5769 RVA: 0x00079370 File Offset: 0x00077570
	private void Reload()
	{
		this.m_IsReloading = true;
		if (this.CurrentAmmo > 0)
		{
			Sequence sequence = DOTween.Sequence();
			sequence.Insert(0f, base.transform.DOLocalMoveY(-0.6f, 0f, false));
			sequence.Insert(0f, base.transform.DOLocalMoveZ(-0.6f, 0f, false));
			sequence.Insert(0f, base.transform.DOLocalRotate(new Vector3(30f, 0f, 0f), 0f, RotateMode.Fast));
			sequence.Insert(0.75f, base.transform.DOLocalMoveY(0f, 0.5f, false).SetEase(Ease.OutQuad));
			sequence.Insert(0.75f, base.transform.DOLocalMoveZ(0f, 0.5f, false).SetEase(Ease.OutQuad));
			sequence.Insert(0.75f, base.transform.DOLocalRotate(Vector3.zero, 0.4f, RotateMode.Fast).SetEase(Ease.OutQuad));
			sequence.OnComplete(new TweenCallback(this.ReloadOnComplete));
			return;
		}
		GameManager.Instance.Player.UnEquipWeapon();
		if (GameManager.Instance.Player.InactiveWeapon)
		{
			GameManager.Instance.Player.WeaponGameObject = GameManager.Instance.Player.InactiveWeapon;
			GameManager.Instance.Player.InactiveWeapon = null;
		}
		else
		{
			GameManager.Instance.Player.WeaponGameObject = null;
		}
		Sequence sequence2 = DOTween.Sequence();
		sequence2.Insert(0f, base.transform.DOLocalMoveY(-0.6f, 0f, false));
		sequence2.Insert(0f, base.transform.DOLocalMoveZ(-0.6f, 0f, false));
		sequence2.Insert(0f, base.transform.DOLocalRotate(new Vector3(30f, 0f, 0f), 0f, RotateMode.Fast));
		sequence2.InsertCallback(0.2f, new TweenCallback(this.Dispose));
	}

	// Token: 0x0600168A RID: 5770 RVA: 0x0007958C File Offset: 0x0007778C
	private void ReloadOnComplete()
	{
		this.m_IsReloading = false;
	}

	// Token: 0x0600168B RID: 5771 RVA: 0x00079595 File Offset: 0x00077795
	protected override void OnDisposed()
	{
		this.m_AudioSwitch = null;
		base.OnDisposed();
	}

	// Token: 0x040014C2 RID: 5314
	[Header("Gun Options")]
	[SerializeField]
	private ThrowableObject m_ThrowObject;

	// Token: 0x040014C3 RID: 5315
	[SerializeField]
	private Transform m_HeldPosition;

	// Token: 0x040014C4 RID: 5316
	private List<ThrowWeaponRespawner> m_ThrowWeaponRespawners = new List<ThrowWeaponRespawner>();

	// Token: 0x040014C5 RID: 5317
	private S13Switch m_AudioSwitch;

	// Token: 0x040014C6 RID: 5318
	private ThrowWeaponRespawner m_Respawner;

	// Token: 0x040014C8 RID: 5320
	private bool m_IsReloading;
}
