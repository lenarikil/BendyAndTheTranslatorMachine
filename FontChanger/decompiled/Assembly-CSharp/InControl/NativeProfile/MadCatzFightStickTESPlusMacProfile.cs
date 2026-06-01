using System;

namespace InControl.NativeProfile
{
	// Token: 0x0200040F RID: 1039
	public class MadCatzFightStickTESPlusMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002581 RID: 9601 RVA: 0x000DFD8C File Offset: 0x000DDF8C
		public MadCatzFightStickTESPlusMacProfile()
		{
			base.Name = "Mad Catz Fight Stick TES Plus";
			base.Meta = "Mad Catz Fight Stick TES Plus on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)7085),
					ProductID = new ushort?((ushort)61506)
				}
			};
		}
	}
}
