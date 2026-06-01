using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000400 RID: 1024
	public class LogitechChillStreamControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002572 RID: 9586 RVA: 0x000DF740 File Offset: 0x000DD940
		public LogitechChillStreamControllerMacProfile()
		{
			base.Name = "Logitech Chill Stream Controller";
			base.Meta = "Logitech Chill Stream Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)1133),
					ProductID = new ushort?((ushort)49730)
				}
			};
		}
	}
}
