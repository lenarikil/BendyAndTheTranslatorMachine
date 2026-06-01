using System;
using System.Collections;
using System.Collections.Generic;
using TMG.Core;
using UnityEngine;

// Token: 0x0200021B RID: 539
public class ThrowWeaponRespawner : TMGMonoBehaviour
{
	// Token: 0x0600168D RID: 5773 RVA: 0x000795B7 File Offset: 0x000777B7
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.GenerateThrowWeapon();
	}

	// Token: 0x0600168E RID: 5774 RVA: 0x000795C8 File Offset: 0x000777C8
	private void HandleThrowWeaponOnInteract(object sender, EventArgs e)
	{
		this.m_ThrowWeapon.OnInteract -= this.HandleThrowWeaponOnInteract;
		ThrowWeapon throwWeapon = this.m_ThrowWeapon;
		if (GameManager.Instance.Player.WeaponGameObject && GameManager.Instance.Player.WeaponGameObject.GetComponent<ThrowWeapon>())
		{
			this.m_ThrowWeapon.Dispose();
			throwWeapon = GameManager.Instance.Player.WeaponGameObject.GetComponent<ThrowWeapon>();
		}
		throwWeapon.AddAmmo(this);
		throwWeapon.OnThrow += this.HandleBaconSoupOnThrow;
	}

	// Token: 0x0600168F RID: 5775 RVA: 0x0007965D File Offset: 0x0007785D
	private void HandleBaconSoupOnThrow(object sender, EventArgs e)
	{
		(sender as ThrowWeapon).OnThrow -= this.HandleBaconSoupOnThrow;
		if (!this.m_IsRespawner)
		{
			base.Dispose();
		}
	}

	// Token: 0x06001690 RID: 5776 RVA: 0x00079684 File Offset: 0x00077884
	public void CheckMeshVisibility(List<MeshRenderer> meshes)
	{
		this.m_IsRespawned = false;
		this.m_BrokenPieces = meshes;
	}

	// Token: 0x06001691 RID: 5777 RVA: 0x00079694 File Offset: 0x00077894
	public void Respawn()
	{
		base.StartCoroutine(this.OnRespawn());
	}

	// Token: 0x06001692 RID: 5778 RVA: 0x000796A3 File Offset: 0x000778A3
	private IEnumerator OnRespawn()
	{
		yield return new WaitForSeconds(30f);
		yield return new WaitForEndOfFrame();
		if (base.IsDisposed)
		{
			yield return null;
		}
		if (!this.m_IsRespawned)
		{
			this.m_IsSpawnerActive = true;
		}
		yield break;
	}

	// Token: 0x06001693 RID: 5779 RVA: 0x000796B4 File Offset: 0x000778B4
	private void Update()
	{
		if (!this.m_IsSpawnerActive)
		{
			return;
		}
		if (!this.m_InvisibleChecker.isVisible)
		{
			bool flag = false;
			if ((this.m_BrokenPieces != null) & (this.m_BrokenPieces.Count > 0))
			{
				for (int i = 0; i < this.m_BrokenPieces.Count; i++)
				{
					MeshRenderer meshRenderer = this.m_BrokenPieces[i];
					if (meshRenderer && meshRenderer.isVisible)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					for (int j = 0; j < this.m_BrokenPieces.Count; j++)
					{
						if (this.m_BrokenPieces[j])
						{
							Object.Destroy(this.m_BrokenPieces[j].gameObject);
						}
					}
					this.GenerateThrowWeapon();
				}
			}
		}
	}

	// Token: 0x06001694 RID: 5780 RVA: 0x00079778 File Offset: 0x00077978
	private void GenerateThrowWeapon()
	{
		this.m_IsSpawnerActive = false;
		this.m_IsRespawned = true;
		this.m_BrokenPieces.Clear();
		this.m_ThrowWeapon = Object.Instantiate<ThrowWeapon>(this.m_ThrowWeaponPrefab, base.transform.position, base.transform.rotation);
		this.m_ThrowWeapon.OnInteract += this.HandleThrowWeaponOnInteract;
		if (!this.m_IsRespawner)
		{
			this.m_ThrowWeapon.transform.SetParent(base.transform.parent);
		}
	}

	// Token: 0x06001695 RID: 5781 RVA: 0x000797FF File Offset: 0x000779FF
	protected override void OnDisposed()
	{
		if (this.m_ThrowWeapon && this.m_IsRespawner)
		{
			this.m_ThrowWeapon.Dispose();
		}
		base.OnDisposed();
	}

	// Token: 0x040014C9 RID: 5321
	[SerializeField]
	private MeshRenderer m_InvisibleChecker;

	// Token: 0x040014CA RID: 5322
	[SerializeField]
	private ThrowWeapon m_ThrowWeaponPrefab;

	// Token: 0x040014CB RID: 5323
	[SerializeField]
	private bool m_IsRespawner = true;

	// Token: 0x040014CC RID: 5324
	private ThrowWeapon m_ThrowWeapon;

	// Token: 0x040014CD RID: 5325
	private List<MeshRenderer> m_BrokenPieces = new List<MeshRenderer>();

	// Token: 0x040014CE RID: 5326
	private bool m_IsSpawnerActive;

	// Token: 0x040014CF RID: 5327
	private bool m_IsRespawned;
}
