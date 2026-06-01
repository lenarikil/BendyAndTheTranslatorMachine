using System;
using System.Collections.Generic;
using System.Reflection;

namespace S13Audio
{
	// Token: 0x0200025D RID: 605
	public static class S13EventList
	{
		// Token: 0x06001A6B RID: 6763 RVA: 0x00087BA8 File Offset: 0x00085DA8
		private static List<string> PopulateList()
		{
			MethodInfo[] methods = typeof(S13AudioEvents).GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.NonPublic);
			S13EventList.eventStrings = new List<string>(methods.Length);
			foreach (MethodInfo methodInfo in methods)
			{
				if (methodInfo.Name != "Start" && methodInfo.IsPrivate)
				{
					S13EventList.eventStrings.Add(methodInfo.Name);
				}
			}
			return S13EventList.eventStrings;
		}

		// Token: 0x06001A6C RID: 6764 RVA: 0x00087C15 File Offset: 0x00085E15
		public static List<string> GetList()
		{
			if (S13EventList.eventStrings == null || S13EventList.eventStrings.Count < 1)
			{
				S13EventList.PopulateList();
			}
			return S13EventList.eventStrings;
		}

		// Token: 0x06001A6D RID: 6765 RVA: 0x00087C36 File Offset: 0x00085E36
		public static void Refresh()
		{
			S13EventList.eventStrings.Clear();
		}

		// Token: 0x0400168C RID: 5772
		private static List<string> eventStrings = new List<string>();
	}
}
