using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000462 RID: 1122
	[AutoDiscover]
	public class XTR_G2_MacNativeProfile : NativeInputDeviceProfile
	{
		// Token: 0x060025D4 RID: 9684 RVA: 0x000E51EC File Offset: 0x000E33EC
		public XTR_G2_MacNativeProfile()
		{
			base.Name = "KMODEL Simulator XTR G2 FMS Controller";
			base.Meta = "KMODEL Simulator XTR G2 FMS Controller on OS X";
			base.DeviceClass = InputDeviceClass.Controller;
			base.IncludePlatforms = new string[] { "OS X" };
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
