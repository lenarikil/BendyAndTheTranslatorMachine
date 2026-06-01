using System;

namespace InControl.NativeProfile
{
	// Token: 0x0200043A RID: 1082
	public class QanbaFightStickPlusMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x060025AC RID: 9644 RVA: 0x000E13A0 File Offset: 0x000DF5A0
		public QanbaFightStickPlusMacProfile()
		{
			base.Name = "Qanba Fight Stick Plus";
			base.Meta = "Qanba Fight Stick Plus on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)1848),
					ProductID = new ushort?((ushort)48879)
				}
			};
		}
	}
}
