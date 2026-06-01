using System;
using TMG.Core;
using TMPro;
using UnityEngine;

// Token: 0x02000201 RID: 513
public class MenuItemCategory : TMGMonoBehaviour
{
	// Token: 0x060015F5 RID: 5621 RVA: 0x000770AE File Offset: 0x000752AE
	public void Init(Transform parent, string category)
	{
		base.SetParentAndAlignWithScale(parent);
		this.m_Category.text = category;
	}

	// Token: 0x060015F6 RID: 5622 RVA: 0x000770C3 File Offset: 0x000752C3
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x0400144A RID: 5194
	[SerializeField]
	private TextMeshProUGUI m_Category;
}
