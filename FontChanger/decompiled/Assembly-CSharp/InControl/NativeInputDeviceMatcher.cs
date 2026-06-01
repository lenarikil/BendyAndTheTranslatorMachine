using System;
using System.Text.RegularExpressions;

namespace InControl
{
	// Token: 0x0200031B RID: 795
	public class NativeInputDeviceMatcher
	{
		// Token: 0x060022D8 RID: 8920 RVA: 0x000BC950 File Offset: 0x000BAB50
		internal bool Matches(NativeDeviceInfo deviceInfo)
		{
			bool flag = false;
			if (this.VendorID != null)
			{
				if (this.VendorID.Value != deviceInfo.vendorID)
				{
					return false;
				}
				flag = true;
			}
			if (this.ProductID != null)
			{
				if (this.ProductID.Value != deviceInfo.productID)
				{
					return false;
				}
				flag = true;
			}
			if (this.VersionNumber != null)
			{
				if (this.VersionNumber.Value != deviceInfo.versionNumber)
				{
					return false;
				}
				flag = true;
			}
			if (this.DriverType != null)
			{
				if (this.DriverType.Value != deviceInfo.driverType)
				{
					return false;
				}
				flag = true;
			}
			if (this.TransportType != null)
			{
				if (this.TransportType.Value != deviceInfo.transportType)
				{
					return false;
				}
				flag = true;
			}
			if (this.NameLiterals != null && this.NameLiterals.Length != 0)
			{
				int num = this.NameLiterals.Length;
				for (int i = 0; i < num; i++)
				{
					if (string.Equals(deviceInfo.name, this.NameLiterals[i], StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
				}
				return false;
			}
			if (this.NamePatterns != null && this.NamePatterns.Length != 0)
			{
				int num2 = this.NamePatterns.Length;
				for (int j = 0; j < num2; j++)
				{
					if (Regex.IsMatch(deviceInfo.name, this.NamePatterns[j], RegexOptions.IgnoreCase))
					{
						return true;
					}
				}
				return false;
			}
			return flag;
		}

		// Token: 0x04001D87 RID: 7559
		public ushort? VendorID;

		// Token: 0x04001D88 RID: 7560
		public ushort? ProductID;

		// Token: 0x04001D89 RID: 7561
		public uint? VersionNumber;

		// Token: 0x04001D8A RID: 7562
		public NativeDeviceDriverType? DriverType;

		// Token: 0x04001D8B RID: 7563
		public NativeDeviceTransportType? TransportType;

		// Token: 0x04001D8C RID: 7564
		public string[] NameLiterals;

		// Token: 0x04001D8D RID: 7565
		public string[] NamePatterns;
	}
}
