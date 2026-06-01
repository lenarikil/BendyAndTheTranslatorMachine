using System;
using UnityEngine;

namespace InControl
{
	// Token: 0x02000338 RID: 824
	public class UnityMouseButtonSource : InputControlSource
	{
		// Token: 0x060023E5 RID: 9189 RVA: 0x000C09BE File Offset: 0x000BEBBE
		public UnityMouseButtonSource()
		{
		}

		// Token: 0x060023E6 RID: 9190 RVA: 0x000C09C6 File Offset: 0x000BEBC6
		public UnityMouseButtonSource(int buttonId)
		{
			this.ButtonId = buttonId;
		}

		// Token: 0x060023E7 RID: 9191 RVA: 0x000C09D5 File Offset: 0x000BEBD5
		public float GetValue(InputDevice inputDevice)
		{
			if (!this.GetState(inputDevice))
			{
				return 0f;
			}
			return 1f;
		}

		// Token: 0x060023E8 RID: 9192 RVA: 0x000C09EB File Offset: 0x000BEBEB
		public bool GetState(InputDevice inputDevice)
		{
			return Input.GetMouseButton(this.ButtonId);
		}

		// Token: 0x04001E43 RID: 7747
		public int ButtonId;
	}
}
