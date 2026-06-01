using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000416 RID: 1046
	public class MadCatzPortableDrumMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002588 RID: 9608 RVA: 0x000E002C File Offset: 0x000DE22C
		public MadCatzPortableDrumMacProfile()
		{
			base.Name = "Mad Catz Portable Drum";
			base.Meta = "Mad Catz Portable Drum on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)1848),
					ProductID = new ushort?((ushort)39025)
				}
			};
		}
	}
}
