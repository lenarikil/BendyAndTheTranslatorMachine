using System;
using I2.Loc;
using TMG.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000202 RID: 514
public class MenuItemChapterImage : TMGMonoBehaviour
{
	// Token: 0x060015F8 RID: 5624 RVA: 0x000770D4 File Offset: 0x000752D4
	public void Init(bool isUnlocked)
	{
		this.m_Overlay.enabled = !isUnlocked;
		this.m_Keys.enabled = !isUnlocked;
		this.m_LockLbl.gameObject.SetActive(!isUnlocked);
		string text = "MENU/MENU_LOCK";
		if (LocalizationManager.TryGetTranslation("MENU/MENU_LOCK", out text, true, 0, true, true, null, null))
		{
			this.m_LockLbl.GetComponent<TextMeshProUGUI>().text = text.ToUpper();
		}
	}

	// Token: 0x060015F9 RID: 5625 RVA: 0x00077143 File Offset: 0x00075343
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x0400144B RID: 5195
	[SerializeField]
	private Image m_Overlay;

	// Token: 0x0400144C RID: 5196
	[SerializeField]
	private Image m_Keys;

	// Token: 0x0400144D RID: 5197
	[SerializeField]
	private Localize m_LockLbl;
}
