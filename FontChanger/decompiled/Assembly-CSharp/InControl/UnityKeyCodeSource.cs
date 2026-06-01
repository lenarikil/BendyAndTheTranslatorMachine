using System;
using UnityEngine;

namespace InControl
{
	// Token: 0x02000336 RID: 822
	public class UnityKeyCodeSource : InputControlSource
	{
		// Token: 0x060023DD RID: 9181 RVA: 0x000C0922 File Offset: 0x000BEB22
		public UnityKeyCodeSource()
		{
		}

		// Token: 0x060023DE RID: 9182 RVA: 0x000C092A File Offset: 0x000BEB2A
		public UnityKeyCodeSource(params KeyCode[] keyCodeList)
		{
			this.KeyCodeList = keyCodeList;
		}

		// Token: 0x060023DF RID: 9183 RVA: 0x000C0939 File Offset: 0x000BEB39
		public float GetValue(InputDevice inputDevice)
		{
			if (!this.GetState(inputDevice))
			{
				return 0f;
			}
			return 1f;
		}

		// Token: 0x060023E0 RID: 9184 RVA: 0x000C0950 File Offset: 0x000BEB50
		public bool GetState(InputDevice inputDevice)
		{
			for (int i = 0; i < this.KeyCodeList.Length; i++)
			{
				if (Input.GetKey(this.KeyCodeList[i]))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x04001E41 RID: 7745
		public KeyCode[] KeyCodeList;
	}
}
