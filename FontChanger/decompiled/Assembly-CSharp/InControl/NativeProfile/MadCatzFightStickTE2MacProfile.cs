using System;

namespace InControl.NativeProfile
{
	// Token: 0x0200040E RID: 1038
	public class MadCatzFightStickTE2MacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002580 RID: 9600 RVA: 0x000DFD2C File Offset: 0x000DDF2C
		public MadCatzFightStickTE2MacProfile()
		{
			base.Name = "Mad Catz Fight Stick TE2";
			base.Meta = "Mad Catz Fight Stick TE2 on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)7085),
					ProductID = new ushort?((ushort)61568)
				}
			};
		}
	}
}
