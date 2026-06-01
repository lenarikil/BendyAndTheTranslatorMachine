using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000428 RID: 1064
	public class NaconGC100XFControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x0600259A RID: 9626 RVA: 0x000E0910 File Offset: 0x000DEB10
		public NaconGC100XFControllerMacProfile()
		{
			base.Name = "Nacon GC-100XF Controller";
			base.Meta = "Nacon GC-100XF Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)4553),
					ProductID = new ushort?((ushort)22000)
				}
			};
		}
	}
}
