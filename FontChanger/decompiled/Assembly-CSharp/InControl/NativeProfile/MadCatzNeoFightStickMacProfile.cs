using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000415 RID: 1045
	public class MadCatzNeoFightStickMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002587 RID: 9607 RVA: 0x000DFFCC File Offset: 0x000DE1CC
		public MadCatzNeoFightStickMacProfile()
		{
			base.Name = "Mad Catz Neo Fight Stick";
			base.Meta = "Mad Catz Neo Fight Stick on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)7085),
					ProductID = new ushort?((ushort)61498)
				}
			};
		}
	}
}
