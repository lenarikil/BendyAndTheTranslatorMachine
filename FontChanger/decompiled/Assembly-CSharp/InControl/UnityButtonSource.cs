using System;

namespace InControl
{
	// Token: 0x02000332 RID: 818
	public class UnityButtonSource : InputControlSource
	{
		// Token: 0x060023CA RID: 9162 RVA: 0x000C0732 File Offset: 0x000BE932
		public UnityButtonSource(int buttonIndex)
		{
			this.ButtonIndex = buttonIndex;
		}

		// Token: 0x060023CB RID: 9163 RVA: 0x000C0741 File Offset: 0x000BE941
		public float GetValue(InputDevice inputDevice)
		{
			if (!this.GetState(inputDevice))
			{
				return 0f;
			}
			return 1f;
		}

		// Token: 0x060023CC RID: 9164 RVA: 0x000C0757 File Offset: 0x000BE957
		public bool GetState(InputDevice inputDevice)
		{
			return (inputDevice as UnityInputDevice).ReadRawButtonState(this.ButtonIndex);
		}

		// Token: 0x04001E3B RID: 7739
		public int ButtonIndex;
	}
}
