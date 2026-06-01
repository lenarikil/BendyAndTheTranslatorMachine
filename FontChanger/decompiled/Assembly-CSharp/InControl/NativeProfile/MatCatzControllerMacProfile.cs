using System;

namespace InControl.NativeProfile
{
	// Token: 0x0200041F RID: 1055
	public class MatCatzControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002591 RID: 9617 RVA: 0x000E038C File Offset: 0x000DE58C
		public MatCatzControllerMacProfile()
		{
			base.Name = "Mat Catz Controller";
			base.Meta = "Mat Catz Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)7085),
					ProductID = new ushort?((ushort)61462)
				}
			};
		}
	}
}
