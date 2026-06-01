using System;

namespace InControl.NativeProfile
{
	// Token: 0x020003E9 RID: 1001
	public class HoriFightingStickEX2MacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x0600255B RID: 9563 RVA: 0x000DEDEC File Offset: 0x000DCFEC
		public HoriFightingStickEX2MacProfile()
		{
			base.Name = "Hori Fighting Stick EX2";
			base.Meta = "Hori Fighting Stick EX2 on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3853),
					ProductID = new ushort?((ushort)10)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)7085),
					ProductID = new ushort?((ushort)62725)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3853),
					ProductID = new ushort?((ushort)13)
				}
			};
		}
	}
}
