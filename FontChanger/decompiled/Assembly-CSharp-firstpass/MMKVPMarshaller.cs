using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200012F RID: 303
	public class MMKVPMarshaller
	{
		// Token: 0x060006B9 RID: 1721 RVA: 0x000087F0 File Offset: 0x000069F0
		public MMKVPMarshaller(MatchMakingKeyValuePair_t[] filters)
		{
			if (filters == null)
			{
				return;
			}
			int num = Marshal.SizeOf(typeof(MatchMakingKeyValuePair_t));
			this.m_pNativeArray = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(IntPtr)) * filters.Length);
			this.m_pArrayEntries = Marshal.AllocHGlobal(num * filters.Length);
			for (int i = 0; i < filters.Length; i++)
			{
				Marshal.StructureToPtr<MatchMakingKeyValuePair_t>(filters[i], new IntPtr(this.m_pArrayEntries.ToInt64() + (long)(i * num)), false);
			}
			Marshal.WriteIntPtr(this.m_pNativeArray, this.m_pArrayEntries);
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x00008888 File Offset: 0x00006A88
		~MMKVPMarshaller()
		{
			if (this.m_pArrayEntries != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(this.m_pArrayEntries);
			}
			if (this.m_pNativeArray != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(this.m_pNativeArray);
			}
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x000088E8 File Offset: 0x00006AE8
		public static implicit operator IntPtr(MMKVPMarshaller that)
		{
			return that.m_pNativeArray;
		}

		// Token: 0x0400073E RID: 1854
		private IntPtr m_pNativeArray;

		// Token: 0x0400073F RID: 1855
		private IntPtr m_pArrayEntries;
	}
}
