using System;
using UnityEngine;

// Token: 0x0200009F RID: 159
public class CH3BorisBowl : Interactable
{
	// Token: 0x06000761 RID: 1889 RVA: 0x0003079F File Offset: 0x0002E99F
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		base.SetActive(false);
		this.m_FullBowl.SetActive(false);
		this.m_EmptyBowl.SetActive(false);
		this.m_HighlightBowl.gameObject.SetActive(false);
	}

	// Token: 0x06000762 RID: 1890 RVA: 0x000307D7 File Offset: 0x0002E9D7
	public void Activate()
	{
		this.m_HighlightBowl.gameObject.SetActive(true);
		this.m_HighlightBowl.material.SetFloat("_Shimmer", 1f);
		base.SetActive(true);
	}

	// Token: 0x06000763 RID: 1891 RVA: 0x0003080B File Offset: 0x0002EA0B
	public override void OnInteract()
	{
		base.OnInteract();
		this.m_HighlightBowl.gameObject.SetActive(false);
		this.m_FullBowl.SetActive(true);
	}

	// Token: 0x06000764 RID: 1892 RVA: 0x00030830 File Offset: 0x0002EA30
	public void Empty()
	{
		this.m_FullBowl.SetActive(false);
		this.m_EmptyBowl.SetActive(true);
	}

	// Token: 0x06000765 RID: 1893 RVA: 0x0003084A File Offset: 0x0002EA4A
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x040006A8 RID: 1704
	[SerializeField]
	private GameObject m_FullBowl;

	// Token: 0x040006A9 RID: 1705
	[SerializeField]
	private GameObject m_EmptyBowl;

	// Token: 0x040006AA RID: 1706
	[SerializeField]
	private Renderer m_HighlightBowl;
}
