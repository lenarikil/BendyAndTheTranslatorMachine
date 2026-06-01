using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000419 RID: 1049
	public class MadCatzSF4FightStickRound2TEMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x0600258B RID: 9611 RVA: 0x000E014C File Offset: 0x000DE34C
		public MadCatzSF4FightStickRound2TEMacProfile()
		{
			base.Name = "Mad Catz SF4 Fight Stick Round 2 TE";
			base.Meta = "Mad Catz SF4 Fight Stick Round 2 TE on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)7085),
					ProductID = new ushort?((ushort)61496)
				}
			};
		}
	}
}
