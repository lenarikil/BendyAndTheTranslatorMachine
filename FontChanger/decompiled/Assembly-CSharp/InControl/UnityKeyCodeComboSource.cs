using System;
using UnityEngine;

namespace InControl
{
	// Token: 0x02000335 RID: 821
	public class UnityKeyCodeComboSource : InputControlSource
	{
		// Token: 0x060023D9 RID: 9177 RVA: 0x000C08C1 File Offset: 0x000BEAC1
		public UnityKeyCodeComboSource()
		{
		}

		// Token: 0x060023DA RID: 9178 RVA: 0x000C08C9 File Offset: 0x000BEAC9
		public UnityKeyCodeComboSource(params KeyCode[] keyCodeList)
		{
			this.KeyCodeList = keyCodeList;
		}

		// Token: 0x060023DB RID: 9179 RVA: 0x000C08D8 File Offset: 0x000BEAD8
		public float GetValue(InputDevice inputDevice)
		{
			if (!this.GetState(inputDevice))
			{
				return 0f;
			}
			return 1f;
		}

		// Token: 0x060023DC RID: 9180 RVA: 0x000C08F0 File Offset: 0x000BEAF0
		public bool GetState(InputDevice inputDevice)
		{
			for (int i = 0; i < this.KeyCodeList.Length; i++)
			{
				if (!Input.GetKey(this.KeyCodeList[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x04001E40 RID: 7744
		public KeyCode[] KeyCodeList;
	}
}
