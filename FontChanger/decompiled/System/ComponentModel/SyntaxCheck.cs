using System;
using System.IO;

namespace System.ComponentModel
{
	// Token: 0x020003EE RID: 1006
	public static class SyntaxCheck
	{
		// Token: 0x060020EA RID: 8426 RVA: 0x00071914 File Offset: 0x0006FB14
		public static bool CheckMachineName(string value)
		{
			if (value == null)
			{
				return false;
			}
			value = value.Trim();
			return !value.Equals(string.Empty) && value.IndexOf('\\') == -1;
		}

		// Token: 0x060020EB RID: 8427 RVA: 0x0007193D File Offset: 0x0006FB3D
		public static bool CheckPath(string value)
		{
			if (value == null)
			{
				return false;
			}
			value = value.Trim();
			return !value.Equals(string.Empty) && value.StartsWith("\\\\");
		}

		// Token: 0x060020EC RID: 8428 RVA: 0x00071966 File Offset: 0x0006FB66
		public static bool CheckRootedPath(string value)
		{
			if (value == null)
			{
				return false;
			}
			value = value.Trim();
			return !value.Equals(string.Empty) && Path.IsPathRooted(value);
		}
	}
}
