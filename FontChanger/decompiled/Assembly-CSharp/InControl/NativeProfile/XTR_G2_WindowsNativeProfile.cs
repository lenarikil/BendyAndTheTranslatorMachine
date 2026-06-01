using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000480 RID: 1152
	[AutoDiscover]
	public class XTR_G2_WindowsNativeProfile : NativeInputDeviceProfile
	{
		// Token: 0x060025F2 RID: 9714 RVA: 0x000EE414 File Offset: 0x000EC614
		public XTR_G2_WindowsNativeProfile()
		{
			base.Name = "KMODEL Simulator XTR G2 FMS Controller";
			base.Meta = "KMODEL Simulator XTR G2 FMS Controller on Windows";
			base.DeviceClass = InputDeviceClass.Controller;
			base.IncludePlatforms = new string[] { "Windows" };
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)2971),
					ProductID = new ushort?((ushort)16402),
					NameLiterals = new string[] { "KMODEL Simulator - XTR+G2+FMS Controller" }
				}
			};
		}
	}
}
