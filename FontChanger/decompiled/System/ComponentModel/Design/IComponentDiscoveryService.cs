using System;
using System.Collections;

namespace System.ComponentModel.Design
{
	// Token: 0x02000457 RID: 1111
	public interface IComponentDiscoveryService
	{
		// Token: 0x0600240C RID: 9228
		ICollection GetComponentTypes(IDesignerHost designerHost, Type baseType);
	}
}
