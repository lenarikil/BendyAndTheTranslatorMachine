using System;
using System.Collections;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;

namespace System.ComponentModel.Design
{
	// Token: 0x0200044F RID: 1103
	public class DesigntimeLicenseContextSerializer
	{
		// Token: 0x060023E1 RID: 9185 RVA: 0x0000219B File Offset: 0x0000039B
		private DesigntimeLicenseContextSerializer()
		{
		}

		// Token: 0x060023E2 RID: 9186 RVA: 0x0008171F File Offset: 0x0007F91F
		public static void Serialize(Stream o, string cryptoKey, DesigntimeLicenseContext context)
		{
			((IFormatter)new BinaryFormatter()).Serialize(o, new object[] { cryptoKey, context.savedLicenseKeys });
		}

		// Token: 0x060023E3 RID: 9187 RVA: 0x00081740 File Offset: 0x0007F940
		internal static void Deserialize(Stream o, string cryptoKey, RuntimeLicenseContext context)
		{
			object obj = ((IFormatter)new BinaryFormatter()).Deserialize(o);
			if (obj is object[])
			{
				object[] array = (object[])obj;
				if (array[0] is string && (string)array[0] == cryptoKey)
				{
					context.savedLicenseKeys = (Hashtable)array[1];
				}
			}
		}
	}
}
