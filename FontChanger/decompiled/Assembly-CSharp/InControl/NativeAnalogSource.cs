using System;

namespace InControl
{
	// Token: 0x02000313 RID: 787
	public class NativeAnalogSource : InputControlSource
	{
		// Token: 0x0600229F RID: 8863 RVA: 0x000BBB57 File Offset: 0x000B9D57
		public NativeAnalogSource(int analogIndex)
		{
			this.AnalogIndex = analogIndex;
		}

		// Token: 0x060022A0 RID: 8864 RVA: 0x000BBB66 File Offset: 0x000B9D66
		public float GetValue(InputDevice inputDevice)
		{
			return (inputDevice as NativeInputDevice).ReadRawAnalogValue(this.AnalogIndex);
		}

		// Token: 0x060022A1 RID: 8865 RVA: 0x000BBB79 File Offset: 0x000B9D79
		public bool GetState(InputDevice inputDevice)
		{
			return Utility.IsNotZero(this.GetValue(inputDevice));
		}

		// Token: 0x04001D5E RID: 7518
		public int AnalogIndex;
	}
}
