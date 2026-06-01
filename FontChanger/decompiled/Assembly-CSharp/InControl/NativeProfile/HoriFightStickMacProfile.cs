using System;

namespace InControl.NativeProfile
{
	// Token: 0x020003EB RID: 1003
	public class HoriFightStickMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x0600255D RID: 9565 RVA: 0x000DEF28 File Offset: 0x000DD128
		public HoriFightStickMacProfile()
		{
			base.Name = "Hori Fight Stick";
			base.Meta = "Hori Fight Stick on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3853),
					ProductID = new ushort?((ushort)13)
				}
			};
		}
	}
}
