using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000461 RID: 1121
	[AutoDiscover]
	public class XTR55_G2_MacNativeProfile : NativeInputDeviceProfile
	{
		// Token: 0x060025D3 RID: 9683 RVA: 0x000E515C File Offset: 0x000E335C
		public XTR55_G2_MacNativeProfile()
		{
			base.Name = "SAILI Simulator XTR5.5 G2 FMS Controller";
			base.Meta = "SAILI Simulator XTR5.5 G2 FMS Controller on OS X";
			base.DeviceClass = InputDeviceClass.Controller;
			base.IncludePlatforms = new string[] { "OS X" };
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
