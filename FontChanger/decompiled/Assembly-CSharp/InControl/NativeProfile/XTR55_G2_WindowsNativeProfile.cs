using System;

namespace InControl.NativeProfile
{
	// Token: 0x0200047F RID: 1151
	[AutoDiscover]
	public class XTR55_G2_WindowsNativeProfile : NativeInputDeviceProfile
	{
		// Token: 0x060025F1 RID: 9713 RVA: 0x000EE384 File Offset: 0x000EC584
		public XTR55_G2_WindowsNativeProfile()
		{
			base.Name = "SAILI Simulator XTR5.5 G2 FMS Controller";
			base.Meta = "SAILI Simulator XTR5.5 G2 FMS Controller on Windows";
			base.DeviceClass = InputDeviceClass.Controller;
			base.IncludePlatforms = new string[] { "Windows" };
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)2971),
					ProductID = new ushort?((ushort)16402),
					NameLiterals = new string[] { "SAILI Simulator --- XTR5.5+G2+FMS Controller" }
				}
			};
		}
	}
}
