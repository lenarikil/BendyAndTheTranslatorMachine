using System;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x0200005D RID: 93
public class CH1PipeValve : TMGMonoBehaviour
{
	// Token: 0x14000007 RID: 7
	// (add) Token: 0x0600039B RID: 923 RVA: 0x00015990 File Offset: 0x00013B90
	// (remove) Token: 0x0600039C RID: 924 RVA: 0x000159C8 File Offset: 0x00013BC8
	public event EventHandler OnInteracted;

	// Token: 0x0600039D RID: 925 RVA: 0x000159FD File Offset: 0x00013BFD
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		if (this.m_EmptyValve)
		{
			this.m_Valve.gameObject.SetActive(false);
		}
	}

	// Token: 0x0600039E RID: 926 RVA: 0x00015A24 File Offset: 0x00013C24
	public void Activate()
	{
		if (this.m_EmptyValve)
		{
			this.m_EmptyValve.gameObject.SetActive(false);
		}
		this.m_Valve.gameObject.SetActive(true);
		this.m_Valve.SetActive(true);
		this.m_Valve.OnInteracted += this.HandleValveOnInteracted;
	}

	// Token: 0x0600039F RID: 927 RVA: 0x00015A83 File Offset: 0x00013C83
	public void ActivateEmpty()
	{
		this.m_Valve.gameObject.SetActive(false);
		this.m_EmptyValve.SetActive(true);
		this.m_EmptyValve.OnInteracted += this.HandleValveEmptyOnInteracted;
	}

	// Token: 0x060003A0 RID: 928 RVA: 0x00015AB9 File Offset: 0x00013CB9
	public void SetEmptyCollision(bool active)
	{
		this.m_EmptyValve.GetComponent<Collider>().enabled = active;
	}

	// Token: 0x060003A1 RID: 929 RVA: 0x00015ACC File Offset: 0x00013CCC
	public void Disable()
	{
		this.m_Valve.SetActive(false);
	}

	// Token: 0x060003A2 RID: 930 RVA: 0x00015ADA File Offset: 0x00013CDA
	private void HandleValveOnInteracted(object sender, EventArgs e)
	{
		this.m_Valve.OnInteracted -= this.HandleValveOnInteracted;
		this.m_Valve.SetActive(false);
		this.OnInteracted.Send(this);
	}

	// Token: 0x060003A3 RID: 931 RVA: 0x00015B0B File Offset: 0x00013D0B
	private void HandleValveEmptyOnInteracted(object sender, EventArgs e)
	{
		this.m_EmptyValve.OnInteracted -= this.HandleValveEmptyOnInteracted;
		this.m_EmptyValve.SetActive(false);
		this.OnInteracted.Send(this);
	}

	// Token: 0x060003A4 RID: 932 RVA: 0x00015B3C File Offset: 0x00013D3C
	public Tweener DORotate(float duration)
	{
		this.m_Valve.transform.DOKill(false);
		return this.m_Valve.transform.DOLocalRotate(new Vector3(-180f, 0f, 0f), duration, RotateMode.LocalAxisAdd).SetEase(Ease.InOutQuad);
	}

	// Token: 0x060003A5 RID: 933 RVA: 0x00015B7C File Offset: 0x00013D7C
	public Tweener DORotateReverse(float duration, Ease ease = Ease.InOutQuad)
	{
		this.m_Valve.transform.DOKill(false);
		return this.m_Valve.transform.DOLocalRotate(new Vector3(180f, 0f, 0f), duration, RotateMode.LocalAxisAdd).SetEase(ease);
	}

	// Token: 0x060003A6 RID: 934 RVA: 0x00015BBC File Offset: 0x00013DBC
	public void ForceComplete()
	{
		this.m_Valve.SetActive(false);
		this.m_Valve.ForceRemoveEffects();
		this.m_Valve.gameObject.SetActive(true);
		this.m_EmptyValve.gameObject.SetActive(false);
	}

	// Token: 0x060003A7 RID: 935 RVA: 0x00015BF7 File Offset: 0x00013DF7
	protected override void OnDisposed()
	{
		this.m_Valve.transform.DOKill(false);
		this.m_Valve.OnInteracted -= this.HandleValveOnInteracted;
		this.OnInteracted = null;
		base.OnDisposed();
	}

	// Token: 0x040002F7 RID: 759
	[SerializeField]
	private Interactable m_Valve;

	// Token: 0x040002F8 RID: 760
	[SerializeField]
	private Interactable m_EmptyValve;
}
