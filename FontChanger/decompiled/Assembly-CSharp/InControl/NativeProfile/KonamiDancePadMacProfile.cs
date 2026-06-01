using System;

namespace InControl.NativeProfile
{
	// Token: 0x020003FF RID: 1023
	public class KonamiDancePadMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002571 RID: 9585 RVA: 0x000DF6E4 File Offset: 0x000DD8E4
		public KonamiDancePadMacProfile()
		{
			base.Name = "Konami Dance Pad";
			base.Meta = "Konami Dance Pad on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)4779),
					ProductID = new ushort?((ushort)4)
				}
			};
		}
	}
}
