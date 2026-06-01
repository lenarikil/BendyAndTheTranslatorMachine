using System;

namespace InControl.NativeProfile
{
	// Token: 0x0200041B RID: 1051
	public class MadCatzSF4FightStickTEMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x0600258D RID: 9613 RVA: 0x000E020C File Offset: 0x000DE40C
		public MadCatzSF4FightStickTEMacProfile()
		{
			base.Name = "Mad Catz SF4 Fight Stick TE";
			base.Meta = "Mad Catz SF4 Fight Stick TE on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)1848),
					ProductID = new ushort?((ushort)18232)
				}
			};
		}
	}
}
