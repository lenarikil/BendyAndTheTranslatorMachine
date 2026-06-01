using System;

namespace InControl.NativeProfile
{
	// Token: 0x0200044D RID: 1101
	public class ThrustmasterGPXControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x060025BF RID: 9663 RVA: 0x000E1C3C File Offset: 0x000DFE3C
		public ThrustmasterGPXControllerMacProfile()
		{
			base.Name = "Thrustmaster GPX Controller";
			base.Meta = "Thrustmaster GPX Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)1103),
					ProductID = new ushort?((ushort)45862)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)9414),
					ProductID = new ushort?((ushort)23298)
				}
			};
		}
	}
}
