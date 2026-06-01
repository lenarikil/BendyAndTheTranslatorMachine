using System;
using DG.Tweening;
using UnityEngine;

// Token: 0x020001D1 RID: 465
public class SqueakToy : Interactable
{
	// Token: 0x060013F3 RID: 5107 RVA: 0x0006D33A File Offset: 0x0006B53A
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_SqueakClip = GameManager.Instance.AssetManager.GetAsset<AudioClip>("Audio/SFX/Collectables/SFX_Toy_01");
	}

	// Token: 0x060013F4 RID: 5108 RVA: 0x0006D35C File Offset: 0x0006B55C
	public override void OnInteract()
	{
		base.OnInteract();
		this.m_Active = false;
		Sequence sequence = DOTween.Sequence();
		sequence.Insert(0f, base.transform.DOScale(0.9f, 0.15f).SetEase(Ease.Linear));
		sequence.Insert(0.15f, base.transform.DOScale(1f, 0.15f).SetEase(Ease.OutBack));
		this.PlaySound();
	}

	// Token: 0x060013F5 RID: 5109 RVA: 0x0006D3CF File Offset: 0x0006B5CF
	private void HandleInteractOnComplete(object sender, EventArgs e)
	{
		base.transform.DOKill(false);
		base.transform.localScale = Vector3.one;
		this.m_Active = true;
	}

	// Token: 0x060013F6 RID: 5110 RVA: 0x0006D3F8 File Offset: 0x0006B5F8
	private void PlaySound()
	{
		this.m_SqueakAudio = GameManager.Instance.AudioManager.PlayAtPosition(this.m_SqueakClip, base.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		this.m_SqueakAudio.OnComplete += this.HandleInteractOnComplete;
	}

	// Token: 0x060013F7 RID: 5111 RVA: 0x0006D448 File Offset: 0x0006B648
	public int SetID(int CurrentIDCount)
	{
		if (this.ID != -1)
		{
			return this.ID;
		}
		return this.ID = ++CurrentIDCount;
	}

	// Token: 0x060013F8 RID: 5112 RVA: 0x0006D474 File Offset: 0x0006B674
	public int GetID()
	{
		if (!SqueakToy.m_idManager)
		{
			SqueakToy.m_idManager = Object.FindObjectOfType<ItemIDManager>();
		}
		if (SqueakToy.m_idManager)
		{
			int itemId = SqueakToy.m_idManager.GetItemId(base.gameObject);
			if (itemId != -1)
			{
				return itemId;
			}
		}
		if (this.ID != -1)
		{
			return this.ID;
		}
		return -1;
	}

	// Token: 0x060013F9 RID: 5113 RVA: 0x0006D4CB File Offset: 0x0006B6CB
	public void ResetID()
	{
		this.ID = -1;
	}

	// Token: 0x060013FA RID: 5114 RVA: 0x0006D4D4 File Offset: 0x0006B6D4
	protected override void OnDisposed()
	{
		base.transform.DOKill(false);
		if (this.m_SqueakAudio != null)
		{
			this.m_SqueakAudio.Clear();
			this.m_SqueakAudio = null;
		}
		this.m_SqueakClip = null;
		base.OnDisposed();
	}

	// Token: 0x040012C2 RID: 4802
	[Header("ID")]
	[SerializeField]
	private int ID = -1;

	// Token: 0x040012C3 RID: 4803
	private AudioClip m_SqueakClip;

	// Token: 0x040012C4 RID: 4804
	private AudioObject m_SqueakAudio;

	// Token: 0x040012C5 RID: 4805
	private static ItemIDManager m_idManager;
}
