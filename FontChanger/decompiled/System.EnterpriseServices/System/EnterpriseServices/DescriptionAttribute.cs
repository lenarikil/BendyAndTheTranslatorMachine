using System;
using System.Runtime.InteropServices;

namespace System.EnterpriseServices
{
	// Token: 0x0200001A RID: 26
	[ComVisible(false)]
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Method | AttributeTargets.Interface)]
	public sealed class DescriptionAttribute : Attribute
	{
		// Token: 0x0600005E RID: 94 RVA: 0x00002050 File Offset: 0x00000250
		public DescriptionAttribute(string desc)
		{
		}
	}
}
