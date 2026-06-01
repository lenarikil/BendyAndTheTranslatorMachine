using System;

namespace InControl.NativeProfile
{
	// Token: 0x0200041A RID: 1050
	public class MadCatzSF4FightStickSEMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x0600258C RID: 9612 RVA: 0x000E01AC File Offset: 0x000DE3AC
		public MadCatzSF4FightStickSEMacProfile()
		{
			base.Name = "Mad Catz SF4 Fight Stick SE";
			base.Meta = "Mad Catz SF4 Fight Stick SE on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)1848),
					ProductID = new ushort?((ushort)18200)
				}
			};
		}
	}
}
