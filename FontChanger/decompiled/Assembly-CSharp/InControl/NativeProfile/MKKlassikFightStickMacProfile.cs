using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000425 RID: 1061
	public class MKKlassikFightStickMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002597 RID: 9623 RVA: 0x000E07C4 File Offset: 0x000DE9C4
		public MKKlassikFightStickMacProfile()
		{
			base.Name = "MK Klassik Fight Stick";
			base.Meta = "MK Klassik Fight Stick on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)4779),
					ProductID = new ushort?((ushort)771)
				}
			};
		}
	}
}
