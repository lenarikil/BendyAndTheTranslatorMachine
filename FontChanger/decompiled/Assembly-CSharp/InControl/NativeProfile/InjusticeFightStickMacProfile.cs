using System;

namespace InControl.NativeProfile
{
	// Token: 0x020003FC RID: 1020
	public class InjusticeFightStickMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x0600256E RID: 9582 RVA: 0x000DF5C4 File Offset: 0x000DD7C4
		public InjusticeFightStickMacProfile()
		{
			base.Name = "Injustice Fight Stick";
			base.Meta = "Injustice Fight Stick on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3695),
					ProductID = new ushort?((ushort)293)
				}
			};
		}
	}
}
