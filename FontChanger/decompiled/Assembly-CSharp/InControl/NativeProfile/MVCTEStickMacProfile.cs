using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000427 RID: 1063
	public class MVCTEStickMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002599 RID: 9625 RVA: 0x000E0884 File Offset: 0x000DEA84
		public MVCTEStickMacProfile()
		{
			base.Name = "MVC TE Stick";
			base.Meta = "MVC TE Stick on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)7085),
					ProductID = new ushort?((ushort)61497)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)1848),
					ProductID = new ushort?((ushort)46904)
				}
			};
		}
	}
}
