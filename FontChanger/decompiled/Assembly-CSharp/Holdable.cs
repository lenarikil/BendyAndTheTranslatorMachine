using System;
using S13Audio;
using UnityEngine;

// Token: 0x0200019A RID: 410
public class Holdable : Interactable
{
	// Token: 0x14000091 RID: 145
	// (add) Token: 0x060011E9 RID: 4585 RVA: 0x00064E64 File Offset: 0x00063064
	// (remove) Token: 0x060011EA RID: 4586 RVA: 0x00064E9C File Offset: 0x0006309C
	public event EventHandler OnHeld;

	// Token: 0x060011EB RID: 4587 RVA: 0x00064ED4 File Offset: 0x000630D4
	public override void OnInteract()
	{
		if (GameManager.Instance.Player.WeaponGameObject && GameManager.Instance.Player.InactiveWeapon)
		{
			base.ResetInteraction();
			return;
		}
		base.OnInteract();
		if (this.m_PickUpEffects)
		{
			this.m_PickUpEffects.transform.SetParent(null);
			this.m_PickUpEffects.SetActive(true);
			Object.Destroy(this.m_PickUpEffects, 3f);
		}
		this.m_HoldModel.SetParent(this.m_HoldTransform);
		this.m_HoldModel.localPosition = Vector3.zero;
		this.m_HoldModel.localEulerAngles = Vector3.zero;
		base.transform.SetParent(GameManager.Instance.Player.WeaponParent);
		base.transform.localPosition = Vector3.zero;
		base.transform.localEulerAngles = Vector3.zero;
		base.transform.localScale = Vector3.one;
		base.SetActive(false);
		PlayerController player = GameManager.Instance.Player;
		if (player.WeaponGameObject)
		{
			player.InactiveWeapon = player.WeaponGameObject;
			player.InactiveWeapon.SetActive(false);
		}
		player.WeaponGameObject = base.gameObject;
		player.UnEquipWeapon();
		if (this.m_HoldModel)
		{
			this.m_HoldModel.gameObject.layer = LayerMask.NameToLayer("Weapon");
			Transform[] componentsInChildren = this.m_HoldModel.GetComponentsInChildren<Transform>(true);
			if (componentsInChildren != null && componentsInChildren.Length != 0)
			{
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].gameObject.layer = LayerMask.NameToLayer("Weapon");
				}
			}
		}
		if (this.m_HoldableType == Holdable.HoldableType.INK)
		{
			S13AudioManager.Instance.InvokeEvent("evt_ink_collected", 0f);
		}
		this.OnHeld.Send(this);
	}

	// Token: 0x060011EC RID: 4588 RVA: 0x000650A0 File Offset: 0x000632A0
	public void Remove()
	{
		if (this.m_HoldableType == Holdable.HoldableType.INK)
		{
			S13AudioManager.Instance.InvokeEvent("evt_ink_deposited", 0f);
		}
		if (GameManager.Instance.Player.InactiveWeapon)
		{
			GameManager.Instance.Player.WeaponGameObject = GameManager.Instance.Player.InactiveWeapon;
			GameManager.Instance.Player.WeaponGameObject.SetActive(true);
			GameManager.Instance.Player.EquipWeapon();
			GameManager.Instance.Player.InactiveWeapon = null;
		}
	}

	// Token: 0x060011ED RID: 4589 RVA: 0x00065131 File Offset: 0x00063331
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x0400116A RID: 4458
	[SerializeField]
	private Holdable.HoldableType m_HoldableType;

	// Token: 0x0400116B RID: 4459
	[Header("Transforms")]
	[SerializeField]
	private Transform m_HoldModel;

	// Token: 0x0400116C RID: 4460
	[SerializeField]
	private Transform m_HoldTransform;

	// Token: 0x0400116D RID: 4461
	[Header("Effects")]
	[SerializeField]
	private GameObject m_PickUpEffects;

	// Token: 0x02000583 RID: 1411
	private enum HoldableType
	{
		// Token: 0x04002219 RID: 8729
		INK
	}
}
