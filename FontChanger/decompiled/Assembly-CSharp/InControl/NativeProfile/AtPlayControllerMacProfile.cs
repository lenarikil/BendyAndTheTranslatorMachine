using System;

namespace InControl.NativeProfile
{
	// Token: 0x020003DA RID: 986
	public class AtPlayControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x0600254C RID: 9548 RVA: 0x000DE6AC File Offset: 0x000DC8AC
		public AtPlayControllerMacProfile()
		{
			base.Name = "At Play Controller";
			base.Meta = "At Play Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)9414),
					ProductID = new ushort?((ushort)64250)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)9414),
					ProductID = new ushort?((ushort)64251)
				}
			};
		}
	}
}
