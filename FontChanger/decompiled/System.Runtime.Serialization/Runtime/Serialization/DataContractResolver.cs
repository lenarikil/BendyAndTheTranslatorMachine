using System;
using System.Xml;

namespace System.Runtime.Serialization
{
	// Token: 0x020000C5 RID: 197
	public abstract class DataContractResolver
	{
		// Token: 0x06000B46 RID: 2886
		public abstract bool TryResolveType(Type type, Type declaredType, DataContractResolver knownTypeResolver, out XmlDictionaryString typeName, out XmlDictionaryString typeNamespace);

		// Token: 0x06000B47 RID: 2887
		public abstract Type ResolveName(string typeName, string typeNamespace, Type declaredType, DataContractResolver knownTypeResolver);
	}
}
