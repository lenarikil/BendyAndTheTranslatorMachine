using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMG.Controls;
using TMG.Core;
using UnityEngine;

// Token: 0x02000213 RID: 531
public class BaseWeapon : TMGMonoBehaviour
{
	// Token: 0x140000AD RID: 173
	// (add) Token: 0x06001638 RID: 5688 RVA: 0x000780F4 File Offset: 0x000762F4
	// (remove) Token: 0x06001639 RID: 5689 RVA: 0x0007812C File Offset: 0x0007632C
	public event EventHandler OnInteract;

	// Token: 0x140000AE RID: 174
	// (add) Token: 0x0600163A RID: 5690 RVA: 0x00078164 File Offset: 0x00076364
	// (remove) Token: 0x0600163B RID: 5691 RVA: 0x0007819C File Offset: 0x0007639C
	public event EventHandler OnEquipped;

	// Token: 0x1700017F RID: 383
	// (get) Token: 0x0600163C RID: 5692 RVA: 0x000781D1 File Offset: 0x000763D1
	public Interactable Interaction
	{
		get
		{
			return this.m_Interaction;
		}
	}

	// Token: 0x0600163D RID: 5693 RVA: 0x000781D9 File Offset: 0x000763D9
	public WeaponInfo GetWeaponInfo()
	{
		return this.m_WeaponInfo;
	}

	// Token: 0x0600163E RID: 5694 RVA: 0x000781E1 File Offset: 0x000763E1
	public override void Init()
	{
		base.Init();
		this.m_Interaction.OnInteracted += this.HandleOnInteracted;
	}

	// Token: 0x0600163F RID: 5695 RVA: 0x00078200 File Offset: 0x00076400
	public virtual void Update()
	{
		this.Attack();
	}

	// Token: 0x06001640 RID: 5696 RVA: 0x00078208 File Offset: 0x00076408
	private void Attack()
	{
		if (!this.m_CanAttack || !this.m_IsEquipped || GameManager.Instance.Player.isLocked || GameManager.Instance.isPaused)
		{
			return;
		}
		if (this.m_IsHoldToAttack ? PlayerInput.AttackHold() : PlayerInput.Attack())
		{
			this.m_CanAttack = false;
			this.OnAttack();
		}
	}

	// Token: 0x06001641 RID: 5697 RVA: 0x00078266 File Offset: 0x00076466
	public virtual void OnAttack()
	{
	}

	// Token: 0x06001642 RID: 5698 RVA: 0x00078268 File Offset: 0x00076468
	public void Equip()
	{
		GameManager.Instance.ShowCrosshair();
		GameManager.Instance.Player.EquipWeapon();
		this.m_WeaponInfo.Attacker = GameManager.Instance.Player.gameObject;
		this.CleanEquip();
		this.OnEquip();
	}

	// Token: 0x06001643 RID: 5699 RVA: 0x000782B4 File Offset: 0x000764B4
	protected virtual void OnEquip()
	{
	}

	// Token: 0x06001644 RID: 5700 RVA: 0x000782B6 File Offset: 0x000764B6
	private IEnumerator DelayEquip()
	{
		if (base.IsDisposed)
		{
			yield return null;
		}
		yield return new WaitForEndOfFrame();
		if (!base.IsDisposed)
		{
			this.Equip();
		}
		yield break;
	}

	// Token: 0x06001645 RID: 5701 RVA: 0x000782C5 File Offset: 0x000764C5
	public void UnEquip()
	{
		this.m_IsEquipped = false;
		this.m_CanAttack = false;
		this.UpdateLayer("Default");
	}

	// Token: 0x06001646 RID: 5702 RVA: 0x000782E0 File Offset: 0x000764E0
	public void CleanEquip()
	{
		this.m_IsEquipped = true;
		this.m_CanAttack = true;
		this.UpdateLayer("Weapon");
	}

	// Token: 0x06001647 RID: 5703 RVA: 0x000782FB File Offset: 0x000764FB
	public void KillInteraction()
	{
		this.m_Interaction.TurnOfAllEFfects();
		this.m_Interaction.Dispose();
	}

	// Token: 0x06001648 RID: 5704 RVA: 0x00078314 File Offset: 0x00076514
	private void HandleOnInteracted(object sender, EventArgs e)
	{
		if (GameManager.Instance.Player.WeaponGameObject && GameManager.Instance.Player.InactiveWeapon)
		{
			this.Interaction.ResetInteraction();
			return;
		}
		this.m_Interaction.OnInteracted -= this.HandleOnInteracted;
		Interactable interactable = sender as Interactable;
		if (!interactable)
		{
			return;
		}
		this.OnInteracted();
		this.OnInteract.Send(this);
		if (base.IsDisposed)
		{
			return;
		}
		Object.Destroy(interactable.gameObject);
		this.m_Interaction = null;
		if (this.m_EquipSound != null)
		{
			GameManager.Instance.AudioManager.Play(this.m_EquipSound, AudioObjectType.SOUND_EFFECT, 0, false);
		}
		if (GameManager.Instance.Player.WeaponGameObject)
		{
			GameManager.Instance.Player.InactiveWeapon = GameManager.Instance.Player.WeaponGameObject;
			GameManager.Instance.Player.WeaponGameObject = null;
			GameManager.Instance.Player.InactiveWeapon.SetActive(false);
		}
		GameManager.Instance.Player.WeaponGameObject = base.gameObject;
		base.transform.SetParent(GameManager.Instance.Player.WeaponParent);
		base.transform.localEulerAngles = Vector3.zero;
		base.transform.localPosition = Vector3.zero;
		base.StartCoroutine(this.DelayEquip());
	}

	// Token: 0x06001649 RID: 5705 RVA: 0x00078489 File Offset: 0x00076689
	protected virtual void OnInteracted()
	{
	}

	// Token: 0x0600164A RID: 5706 RVA: 0x0007848C File Offset: 0x0007668C
	protected virtual void HandleSwingBegin()
	{
		if (this.m_AttackClips == null || this.m_AttackClips.Count <= 0)
		{
			return;
		}
		int num = Random.Range(0, this.m_AttackClips.Count);
		AudioClip audioClip = this.m_AttackClips[num];
		GameManager.Instance.AudioManager.Play(audioClip, AudioObjectType.SOUND_EFFECT, 0, false);
		this.m_AttackClips[num] = this.m_AttackClips[0];
		this.m_AttackClips[0] = audioClip;
		this.m_HasAttackedThisSwing = false;
	}

	// Token: 0x0600164B RID: 5707 RVA: 0x0007850F File Offset: 0x0007670F
	protected virtual void HandleSwingHit()
	{
		if (!this.m_HasAttackedThisSwing)
		{
			this.CheckHitRaycast();
			this.m_HasAttackedThisSwing = true;
		}
	}

	// Token: 0x0600164C RID: 5708 RVA: 0x00078526 File Offset: 0x00076726
	protected virtual void HandleSwingEnd()
	{
	}

	// Token: 0x0600164D RID: 5709 RVA: 0x00078528 File Offset: 0x00076728
	protected virtual void HandleSwingComplete()
	{
		this.m_CanAttack = true;
	}

	// Token: 0x0600164E RID: 5710 RVA: 0x00078534 File Offset: 0x00076734
	public void CheckHitRaycast()
	{
		Transform transform = GameManager.Instance.GameCamera.transform;
		RaycastHit raycastHit;
		if (Physics.SphereCast(transform.position, 0.7f, transform.forward, out raycastHit, this.m_WeaponRange + 1.5f, ~this.m_IgnoreLayers))
		{
			this.OnRaycastHit(raycastHit);
			if (this.m_debugHitObject)
			{
				Debug.Log("Weapon Hit Object: " + raycastHit.transform.name);
			}
		}
	}

	// Token: 0x0600164F RID: 5711 RVA: 0x000785B0 File Offset: 0x000767B0
	private void OnRaycastHit(RaycastHit _hitData)
	{
		GameObject gameObject = _hitData.transform.gameObject;
		IHittable componentInParent = gameObject.GetComponentInParent<IHittable>();
		string text = "OnRaycastHit() ";
		GameObject gameObject2 = gameObject;
		Debug.Log(text + ((gameObject2 != null) ? gameObject2.ToString() : null), gameObject);
		if (componentInParent != null)
		{
			componentInParent.Hit(_hitData, this.m_WeaponInfo);
		}
	}

	// Token: 0x06001650 RID: 5712 RVA: 0x00078600 File Offset: 0x00076800
	private void UpdateLayer(string layer)
	{
		if (this.m_WeaponModel)
		{
			this.m_WeaponModel.layer = LayerMask.NameToLayer(layer);
			Transform[] componentsInChildren = this.m_WeaponModel.GetComponentsInChildren<Transform>(true);
			if (componentsInChildren != null && componentsInChildren.Length != 0)
			{
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].gameObject.layer = LayerMask.NameToLayer(layer);
				}
			}
		}
	}

	// Token: 0x06001651 RID: 5713 RVA: 0x00078660 File Offset: 0x00076860
	public void SetDamage(int damage)
	{
		this.m_WeaponInfo.Damage = damage;
	}

	// Token: 0x06001652 RID: 5714 RVA: 0x0007866E File Offset: 0x0007686E
	protected void ResetAttackSequence()
	{
		this.KillAttackSequence();
		this.m_AttackSequence = DOTween.Sequence();
	}

	// Token: 0x06001653 RID: 5715 RVA: 0x00078681 File Offset: 0x00076881
	protected void KillAttackSequence()
	{
		if (this.m_AttackSequence != null)
		{
			this.m_AttackSequence.Kill(false);
			this.m_AttackSequence = null;
		}
	}

	// Token: 0x06001654 RID: 5716 RVA: 0x0007869E File Offset: 0x0007689E
	protected void SendOnEquipped()
	{
		this.OnEquipped.Send(this);
	}

	// Token: 0x06001655 RID: 5717 RVA: 0x000786AC File Offset: 0x000768AC
	protected override void OnDisposed()
	{
		this.KillAttackSequence();
		base.OnDisposed();
	}

	// Token: 0x04001490 RID: 5264
	[Header("Layer Masks")]
	[SerializeField]
	private LayerMask m_IgnoreLayers;

	// Token: 0x04001491 RID: 5265
	[Header("Interaction")]
	[SerializeField]
	private Interactable m_Interaction;

	// Token: 0x04001492 RID: 5266
	[Header("Weapon Model")]
	[SerializeField]
	private bool m_IsHoldToAttack;

	// Token: 0x04001493 RID: 5267
	[SerializeField]
	protected GameObject m_WeaponModel;

	// Token: 0x04001494 RID: 5268
	[SerializeField]
	private float m_WeaponRange;

	// Token: 0x04001495 RID: 5269
	[Header("WeaponInfo")]
	[SerializeField]
	protected AudioClip m_EquipSound;

	// Token: 0x04001496 RID: 5270
	[SerializeField]
	protected List<AudioClip> m_AttackClips;

	// Token: 0x04001497 RID: 5271
	[SerializeField]
	private WeaponInfo m_WeaponInfo;

	// Token: 0x04001498 RID: 5272
	[Header("Debug")]
	[SerializeField]
	private bool m_debugHitObject;

	// Token: 0x04001499 RID: 5273
	protected Sequence m_AttackSequence;

	// Token: 0x0400149A RID: 5274
	protected bool m_CanAttack;

	// Token: 0x0400149B RID: 5275
	protected bool m_IsEquipped;

	// Token: 0x0400149C RID: 5276
	private bool m_HasAttackedThisSwing;
}
