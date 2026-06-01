using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000408 RID: 1032
	public class MadCatzArcadeStickMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x0600257A RID: 9594 RVA: 0x000DFA40 File Offset: 0x000DDC40
		public MadCatzArcadeStickMacProfile()
		{
			base.Name = "Mad Catz Arcade Stick";
			base.Meta = "Mad Catz Arcade Stick on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)1848),
					ProductID = new ushort?((ushort)18264)
				}
			};
		}
	}
}
