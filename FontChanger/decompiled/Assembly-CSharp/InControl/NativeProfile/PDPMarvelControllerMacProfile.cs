using System;

namespace InControl.NativeProfile
{
	// Token: 0x0200042B RID: 1067
	public class PDPMarvelControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x0600259D RID: 9629 RVA: 0x000E0BD8 File Offset: 0x000DEDD8
		public PDPMarvelControllerMacProfile()
		{
			base.Name = "PDP Marvel Controller";
			base.Meta = "PDP Marvel Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3695),
					ProductID = new ushort?((ushort)327)
				}
			};
		}
	}
}
