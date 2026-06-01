using System;
using UnityEngine;

namespace InControl
{
	// Token: 0x02000334 RID: 820
	public class UnityKeyCodeAxisSource : InputControlSource
	{
		// Token: 0x060023D5 RID: 9173 RVA: 0x000C085F File Offset: 0x000BEA5F
		public UnityKeyCodeAxisSource()
		{
		}

		// Token: 0x060023D6 RID: 9174 RVA: 0x000C0867 File Offset: 0x000BEA67
		public UnityKeyCodeAxisSource(KeyCode negativeKeyCode, KeyCode positiveKeyCode)
		{
			this.NegativeKeyCode = negativeKeyCode;
			this.PositiveKeyCode = positiveKeyCode;
		}

		// Token: 0x060023D7 RID: 9175 RVA: 0x000C0880 File Offset: 0x000BEA80
		public float GetValue(InputDevice inputDevice)
		{
			int num = 0;
			if (Input.GetKey(this.NegativeKeyCode))
			{
				num--;
			}
			if (Input.GetKey(this.PositiveKeyCode))
			{
				num++;
			}
			return (float)num;
		}

		// Token: 0x060023D8 RID: 9176 RVA: 0x000C08B3 File Offset: 0x000BEAB3
		public bool GetState(InputDevice inputDevice)
		{
			return Utility.IsNotZero(this.GetValue(inputDevice));
		}

		// Token: 0x04001E3E RID: 7742
		public KeyCode NegativeKeyCode;

		// Token: 0x04001E3F RID: 7743
		public KeyCode PositiveKeyCode;
	}
}
