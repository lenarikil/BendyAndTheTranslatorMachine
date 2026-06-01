using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000420 RID: 1056
	public class MayflashMagicNSMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002592 RID: 9618 RVA: 0x000E03EC File Offset: 0x000DE5EC
		public MayflashMagicNSMacProfile()
		{
			base.Name = "Mayflash Magic-NS";
			base.Meta = "Mayflash Magic-NS on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)121),
					ProductID = new ushort?((ushort)6355)
				}
			};
		}
	}
}
