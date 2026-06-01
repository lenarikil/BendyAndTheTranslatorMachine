using System;
using System.CodeDom;
using System.Collections.ObjectModel;
using System.Reflection;

namespace System.Runtime.Serialization
{
	// Token: 0x020000E5 RID: 229
	public interface IDataContractSurrogate
	{
		// Token: 0x06000D2F RID: 3375
		Type GetDataContractType(Type type);

		// Token: 0x06000D30 RID: 3376
		object GetObjectToSerialize(object obj, Type targetType);

		// Token: 0x06000D31 RID: 3377
		object GetDeserializedObject(object obj, Type targetType);

		// Token: 0x06000D32 RID: 3378
		object GetCustomDataToExport(MemberInfo memberInfo, Type dataContractType);

		// Token: 0x06000D33 RID: 3379
		object GetCustomDataToExport(Type clrType, Type dataContractType);

		// Token: 0x06000D34 RID: 3380
		void GetKnownCustomDataTypes(Collection<Type> customDataTypes);

		// Token: 0x06000D35 RID: 3381
		Type GetReferencedTypeOnImport(string typeName, string typeNamespace, object customData);

		// Token: 0x06000D36 RID: 3382
		CodeTypeDeclaration ProcessImportedType(CodeTypeDeclaration typeDeclaration, CodeCompileUnit compileUnit);
	}
}
