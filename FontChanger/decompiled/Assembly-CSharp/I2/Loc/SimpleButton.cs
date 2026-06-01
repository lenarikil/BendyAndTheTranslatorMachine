using System;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x02000487 RID: 1159
	public class SimpleButton : MonoBehaviour
	{
		// Token: 0x0600260D RID: 9741 RVA: 0x000EEA41 File Offset: 0x000ECC41
		public void OnMouseUp()
		{
			base.gameObject.SendMessage("OnClick", SendMessageOptions.DontRequireReceiver);
		}
	}
}
