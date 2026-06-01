using System;

namespace System.Data.Common
{
	// Token: 0x0200039E RID: 926
	[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
	[Serializable]
	public sealed class DbProviderSpecificTypePropertyAttribute : Attribute
	{
		// Token: 0x06002D01 RID: 11521 RVA: 0x000BEFC8 File Offset: 0x000BD1C8
		public DbProviderSpecificTypePropertyAttribute(bool isProviderSpecificTypeProperty)
		{
			this.IsProviderSpecificTypeProperty = isProviderSpecificTypeProperty;
		}

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x06002D02 RID: 11522 RVA: 0x000BEFD7 File Offset: 0x000BD1D7
		public bool IsProviderSpecificTypeProperty { get; }
	}
}
