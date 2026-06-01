using System;
using System.Collections;

namespace System.ComponentModel.Design
{
	// Token: 0x0200046D RID: 1133
	public interface ITypeDiscoveryService
	{
		// Token: 0x0600247F RID: 9343
		ICollection GetTypes(Type baseType, bool excludeGlobalTypes);
	}
}
