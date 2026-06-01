using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000451 RID: 1105
	public class Xbox360MortalKombatFightStickMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x060025C3 RID: 9667 RVA: 0x000E1DE4 File Offset: 0x000DFFE4
		public Xbox360MortalKombatFightStickMacProfile()
		{
			base.Name = "Xbox 360 Mortal Kombat Fight Stick";
			base.Meta = "Xbox 360 Mortal Kombat Fight Stick on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)7085),
					ProductID = new ushort?((ushort)63750)
				}
			};
		}
	}
}
