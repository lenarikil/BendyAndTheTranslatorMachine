using System;
using System.Runtime.InteropServices;

namespace InControl
{
	// Token: 0x02000317 RID: 791
	public struct NativeDeviceInfo
	{
		// Token: 0x060022AE RID: 8878 RVA: 0x000BBBBF File Offset: 0x000B9DBF
		public bool HasSameVendorID(NativeDeviceInfo deviceInfo)
		{
			return this.vendorID == deviceInfo.vendorID;
		}

		// Token: 0x060022AF RID: 8879 RVA: 0x000BBBCF File Offset: 0x000B9DCF
		public bool HasSameProductID(NativeDeviceInfo deviceInfo)
		{
			return this.productID == deviceInfo.productID;
		}

		// Token: 0x060022B0 RID: 8880 RVA: 0x000BBBDF File Offset: 0x000B9DDF
		public bool HasSameVersionNumber(NativeDeviceInfo deviceInfo)
		{
			return this.versionNumber == deviceInfo.versionNumber;
		}

		// Token: 0x060022B1 RID: 8881 RVA: 0x000BBBEF File Offset: 0x000B9DEF
		public bool HasSameLocation(NativeDeviceInfo deviceInfo)
		{
			return !string.IsNullOrEmpty(this.location) && this.location == deviceInfo.location;
		}

		// Token: 0x060022B2 RID: 8882 RVA: 0x000BBC11 File Offset: 0x000B9E11
		public bool HasSameSerialNumber(NativeDeviceInfo deviceInfo)
		{
			return !string.IsNullOrEmpty(this.serialNumber) && this.serialNumber == deviceInfo.serialNumber;
		}

		// Token: 0x04001D69 RID: 7529
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		public string name;

		// Token: 0x04001D6A RID: 7530
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		public string location;

		// Token: 0x04001D6B RID: 7531
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
		public string serialNumber;

		// Token: 0x04001D6C RID: 7532
		public ushort vendorID;

		// Token: 0x04001D6D RID: 7533
		public ushort productID;

		// Token: 0x04001D6E RID: 7534
		public uint versionNumber;

		// Token: 0x04001D6F RID: 7535
		public NativeDeviceDriverType driverType;

		// Token: 0x04001D70 RID: 7536
		public NativeDeviceTransportType transportType;

		// Token: 0x04001D71 RID: 7537
		public uint numButtons;

		// Token: 0x04001D72 RID: 7538
		public uint numAnalogs;
	}
}
