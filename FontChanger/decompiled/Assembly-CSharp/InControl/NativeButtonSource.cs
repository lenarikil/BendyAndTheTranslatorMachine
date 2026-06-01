using System;

namespace InControl
{
	// Token: 0x02000314 RID: 788
	public class NativeButtonSource : InputControlSource
	{
		// Token: 0x060022A2 RID: 8866 RVA: 0x000BBB87 File Offset: 0x000B9D87
		public NativeButtonSource(int buttonIndex)
		{
			this.ButtonIndex = buttonIndex;
		}

		// Token: 0x060022A3 RID: 8867 RVA: 0x000BBB96 File Offset: 0x000B9D96
		public float GetValue(InputDevice inputDevice)
		{
			if (!this.GetState(inputDevice))
			{
				return 0f;
			}
			return 1f;
		}

		// Token: 0x060022A4 RID: 8868 RVA: 0x000BBBAC File Offset: 0x000B9DAC
		public bool GetState(InputDevice inputDevice)
		{
			return (inputDevice as NativeInputDevice).ReadRawButtonState(this.ButtonIndex);
		}

		// Token: 0x04001D5F RID: 7519
		public int ButtonIndex;
	}
}
