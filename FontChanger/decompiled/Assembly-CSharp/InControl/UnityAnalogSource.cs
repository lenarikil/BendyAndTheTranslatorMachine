using System;

namespace InControl
{
	// Token: 0x02000331 RID: 817
	public class UnityAnalogSource : InputControlSource
	{
		// Token: 0x060023C7 RID: 9159 RVA: 0x000C0702 File Offset: 0x000BE902
		public UnityAnalogSource(int analogIndex)
		{
			this.AnalogIndex = analogIndex;
		}

		// Token: 0x060023C8 RID: 9160 RVA: 0x000C0711 File Offset: 0x000BE911
		public float GetValue(InputDevice inputDevice)
		{
			return (inputDevice as UnityInputDevice).ReadRawAnalogValue(this.AnalogIndex);
		}

		// Token: 0x060023C9 RID: 9161 RVA: 0x000C0724 File Offset: 0x000BE924
		public bool GetState(InputDevice inputDevice)
		{
			return Utility.IsNotZero(this.GetValue(inputDevice));
		}

		// Token: 0x04001E3A RID: 7738
		public int AnalogIndex;
	}
}
