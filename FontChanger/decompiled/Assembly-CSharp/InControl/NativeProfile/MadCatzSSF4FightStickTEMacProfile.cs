using System;

namespace InControl.NativeProfile
{
	// Token: 0x0200041E RID: 1054
	public class MadCatzSSF4FightStickTEMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002590 RID: 9616 RVA: 0x000E032C File Offset: 0x000DE52C
		public MadCatzSSF4FightStickTEMacProfile()
		{
			base.Name = "Mad Catz SSF4 Fight Stick TE";
			base.Meta = "Mad Catz SSF4 Fight Stick TE on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)1848),
					ProductID = new ushort?((ushort)63288)
				}
			};
		}
	}
}
