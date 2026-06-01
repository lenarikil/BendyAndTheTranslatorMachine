using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000409 RID: 1033
	public class MadCatzBrawlStickMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x0600257B RID: 9595 RVA: 0x000DFAA0 File Offset: 0x000DDCA0
		public MadCatzBrawlStickMacProfile()
		{
			base.Name = "Mad Catz Brawl Stick";
			base.Meta = "Mad Catz Brawl Stick on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)7085),
					ProductID = new ushort?((ushort)61465)
				}
			};
		}
	}
}
