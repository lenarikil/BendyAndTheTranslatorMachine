using System;
using System.Reflection;

namespace System.ComponentModel.Design
{
	// Token: 0x0200046E RID: 1134
	public interface ITypeResolutionService
	{
		// Token: 0x06002480 RID: 9344
		Assembly GetAssembly(AssemblyName name);

		// Token: 0x06002481 RID: 9345
		Assembly GetAssembly(AssemblyName name, bool throwOnError);

		// Token: 0x06002482 RID: 9346
		Type GetType(string name);

		// Token: 0x06002483 RID: 9347
		Type GetType(string name, bool throwOnError);

		// Token: 0x06002484 RID: 9348
		Type GetType(string name, bool throwOnError, bool ignoreCase);

		// Token: 0x06002485 RID: 9349
		void ReferenceAssembly(AssemblyName name);

		// Token: 0x06002486 RID: 9350
		string GetPathOfAssembly(AssemblyName name);
	}
}
