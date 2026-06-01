using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000432 RID: 1074
	public class PowerAAirflowControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x060025A4 RID: 9636 RVA: 0x000E104C File Offset: 0x000DF24C
		public PowerAAirflowControllerMacProfile()
		{
			base.Name = "PowerA Airflow Controller";
			base.Meta = "PowerA Airflow Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)5604),
					ProductID = new ushort?((ushort)16138)
				}
			};
		}
	}
}
