using System;

namespace InControl
{
	// Token: 0x02000302 RID: 770
	public struct InputControlState
	{
		// Token: 0x06002122 RID: 8482 RVA: 0x000B7826 File Offset: 0x000B5A26
		public void Reset()
		{
			this.State = false;
			this.Value = 0f;
			this.RawValue = 0f;
		}

		// Token: 0x06002123 RID: 8483 RVA: 0x000B7845 File Offset: 0x000B5A45
		public void Set(float value)
		{
			this.Value = value;
			this.State = Utility.IsNotZero(value);
		}

		// Token: 0x06002124 RID: 8484 RVA: 0x000B785A File Offset: 0x000B5A5A
		public void Set(float value, float threshold)
		{
			this.Value = value;
			this.State = Utility.AbsoluteIsOverThreshold(value, threshold);
		}

		// Token: 0x06002125 RID: 8485 RVA: 0x000B7870 File Offset: 0x000B5A70
		public void Set(bool state)
		{
			this.State = state;
			this.Value = (state ? 1f : 0f);
			this.RawValue = this.Value;
		}

		// Token: 0x06002126 RID: 8486 RVA: 0x000B789A File Offset: 0x000B5A9A
		public static implicit operator bool(InputControlState state)
		{
			return state.State;
		}

		// Token: 0x06002127 RID: 8487 RVA: 0x000B78A2 File Offset: 0x000B5AA2
		public static implicit operator float(InputControlState state)
		{
			return state.Value;
		}

		// Token: 0x06002128 RID: 8488 RVA: 0x000B78AA File Offset: 0x000B5AAA
		public static bool operator ==(InputControlState a, InputControlState b)
		{
			return a.State == b.State && Utility.Approximately(a.Value, b.Value);
		}

		// Token: 0x06002129 RID: 8489 RVA: 0x000B78CD File Offset: 0x000B5ACD
		public static bool operator !=(InputControlState a, InputControlState b)
		{
			return a.State != b.State || !Utility.Approximately(a.Value, b.Value);
		}

		// Token: 0x04001C00 RID: 7168
		public bool State;

		// Token: 0x04001C01 RID: 7169
		public float Value;

		// Token: 0x04001C02 RID: 7170
		public float RawValue;
	}
}
