using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000407 RID: 1031
	public class LogitechThunderpadMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002579 RID: 9593 RVA: 0x000DF9E0 File Offset: 0x000DDBE0
		public LogitechThunderpadMacProfile()
		{
			base.Name = "Logitech Thunderpad";
			base.Meta = "Logitech Thunderpad on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)1133),
					ProductID = new ushort?((ushort)51848)
				}
			};
		}
	}
}
