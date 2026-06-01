using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020001F7 RID: 503
[RequireComponent(typeof(Dropdown))]
public class BaseUGUIDropdown : MonoBehaviour
{
	// Token: 0x04001404 RID: 5124
	[SerializeField]
	public TextMeshProUGUI CaptionText;

	// Token: 0x04001405 RID: 5125
	[SerializeField]
	public TextMeshProUGUI ItemTextMeshPro;

	// Token: 0x04001406 RID: 5126
	[SerializeField]
	public Dropdown Dropdown;
}
