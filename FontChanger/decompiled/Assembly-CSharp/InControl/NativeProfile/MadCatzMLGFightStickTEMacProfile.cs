using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000414 RID: 1044
	public class MadCatzMLGFightStickTEMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002586 RID: 9606 RVA: 0x000DFF6C File Offset: 0x000DE16C
		public MadCatzMLGFightStickTEMacProfile()
		{
			base.Name = "Mad Catz MLG Fight Stick TE";
			base.Meta = "Mad Catz MLG Fight Stick TE on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)7085),
					ProductID = new ushort?((ushort)61502)
				}
			};
		}
	}
}
