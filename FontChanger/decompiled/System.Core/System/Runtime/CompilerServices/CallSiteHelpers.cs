using System;
using System.Dynamic;
using System.Reflection;

namespace System.Runtime.CompilerServices
{
	// Token: 0x020002E0 RID: 736
	public static class CallSiteHelpers
	{
		// Token: 0x06001660 RID: 5728 RVA: 0x0004BC70 File Offset: 0x00049E70
		public static bool IsInternalFrame(MethodBase mb)
		{
			return (mb.Name == "CallSite.Target" && mb.GetType() != CallSiteHelpers.s_knownNonDynamicMethodType) || mb.DeclaringType == typeof(UpdateDelegates);
		}

		// Token: 0x04000B53 RID: 2899
		private static readonly Type s_knownNonDynamicMethodType = typeof(object).GetMethod("ToString").GetType();
	}
}
