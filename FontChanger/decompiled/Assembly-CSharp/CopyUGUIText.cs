using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020001FB RID: 507
public class CopyUGUIText : MonoBehaviour
{
	// Token: 0x060015C6 RID: 5574 RVA: 0x000769B9 File Offset: 0x00074BB9
	private void Awake()
	{
		this.m_TMPro = base.GetComponent<TextMeshProUGUI>();
	}

	// Token: 0x060015C7 RID: 5575 RVA: 0x000769C7 File Offset: 0x00074BC7
	private void Start()
	{
		this.m_TMPro.text = this.m_Text.text;
	}

	// Token: 0x04001434 RID: 5172
	[SerializeField]
	private Text m_Text;

	// Token: 0x04001435 RID: 5173
	private TextMeshProUGUI m_TMPro;
}
