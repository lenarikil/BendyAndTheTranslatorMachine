using System;

namespace InControl.NativeProfile
{
	// Token: 0x020003FD RID: 1021
	public class IonDrumRockerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x0600256F RID: 9583 RVA: 0x000DF624 File Offset: 0x000DD824
		public IonDrumRockerMacProfile()
		{
			base.Name = "Ion Drum Rocker";
			base.Meta = "Ion Drum Rocker on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)7085),
					ProductID = new ushort?((ushort)304)
				}
			};
		}
	}
}
