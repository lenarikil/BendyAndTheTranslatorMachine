using System;

namespace InControl.NativeProfile
{
	// Token: 0x0200044F RID: 1103
	public class TSZPelicanControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x060025C1 RID: 9665 RVA: 0x000E1D24 File Offset: 0x000DFF24
		public TSZPelicanControllerMacProfile()
		{
			base.Name = "TSZ Pelican Controller";
			base.Meta = "TSZ Pelican Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3695),
					ProductID = new ushort?((ushort)513)
				}
			};
		}
	}
}
