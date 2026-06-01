using System;
using System.Collections.Generic;
using TMG.Core;
using UnityEngine;

// Token: 0x020000A5 RID: 165
public class CH3Flashlight : TMGMonoBehaviour
{
	// Token: 0x14000015 RID: 21
	// (add) Token: 0x0600078F RID: 1935 RVA: 0x000311AC File Offset: 0x0002F3AC
	// (remove) Token: 0x06000790 RID: 1936 RVA: 0x000311E4 File Offset: 0x0002F3E4
	public event EventHandler OnInteracted;

	// Token: 0x06000791 RID: 1937 RVA: 0x0003121C File Offset: 0x0002F41C
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		for (int i = 0; i < this.m_Lights.Count; i++)
		{
			this.m_Lights[i].gameObject.SetActive(false);
		}
		this.m_Interaction.SetActive(false);
	}

	// Token: 0x06000792 RID: 1938 RVA: 0x00031268 File Offset: 0x0002F468
	public void Activate()
	{
		this.m_Interaction.SetActive(true);
		this.m_Interaction.OnInteracted += this.HandleInteractionOnInteracted;
	}

	// Token: 0x06000793 RID: 1939 RVA: 0x0003128D File Offset: 0x0002F48D
	private void HandleInteractionOnInteracted(object sender, EventArgs e)
	{
		this.Equip();
		this.OnInteracted.Send(this);
	}

	// Token: 0x06000794 RID: 1940 RVA: 0x000312A4 File Offset: 0x0002F4A4
	public void Equip()
	{
		this.m_Interaction.OnInteracted -= this.HandleInteractionOnInteracted;
		this.m_Interaction.SetActive(false);
		this.m_Interaction.gameObject.layer = LayerMask.NameToLayer("Weapon");
		GameManager.Instance.Player.WeaponGameObject = base.gameObject;
		GameManager.Instance.Player.UnEquipWeapon();
		base.transform.SetParent(GameManager.Instance.Player.WeaponParent);
		base.transform.localPosition = Vector3.zero;
		base.transform.localEulerAngles = Vector3.zero;
		for (int i = 0; i < this.m_Lights.Count; i++)
		{
			this.m_Lights[i].gameObject.SetActive(true);
		}
	}

	// Token: 0x06000795 RID: 1941 RVA: 0x00031379 File Offset: 0x0002F579
	protected override void OnDisposed()
	{
		this.m_Interaction.OnInteracted -= this.HandleInteractionOnInteracted;
		base.OnDisposed();
	}

	// Token: 0x040006CD RID: 1741
	[SerializeField]
	private List<Light> m_Lights;

	// Token: 0x040006CE RID: 1742
	[SerializeField]
	private Interactable m_Interaction;
}
