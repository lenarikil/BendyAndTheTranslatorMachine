using System;

namespace InControl.NativeProfile
{
	// Token: 0x020003E6 RID: 998
	public class HoriDOA4ArcadeStickMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002558 RID: 9560 RVA: 0x000DEC54 File Offset: 0x000DCE54
		public HoriDOA4ArcadeStickMacProfile()
		{
			base.Name = "Hori DOA4 Arcade Stick";
			base.Meta = "Hori DOA4 Arcade Stick on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3853),
					ProductID = new ushort?((ushort)10)
				}
			};
		}
	}
}
