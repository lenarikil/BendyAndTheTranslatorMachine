using System;

namespace InControl.NativeProfile
{
	// Token: 0x020003EF RID: 1007
	public class HoriPadUltimateMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002561 RID: 9569 RVA: 0x000DF0A0 File Offset: 0x000DD2A0
		public HoriPadUltimateMacProfile()
		{
			base.Name = "HoriPad Ultimate";
			base.Meta = "HoriPad Ultimate on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3853),
					ProductID = new ushort?((ushort)144)
				}
			};
		}
	}
}
