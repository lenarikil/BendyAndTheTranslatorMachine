using System;

namespace System.CodeDom.Compiler
{
	// Token: 0x02000350 RID: 848
	[Flags]
	public enum GeneratorSupport
	{
		// Token: 0x04000E51 RID: 3665
		ArraysOfArrays = 1,
		// Token: 0x04000E52 RID: 3666
		EntryPointMethod = 2,
		// Token: 0x04000E53 RID: 3667
		GotoStatements = 4,
		// Token: 0x04000E54 RID: 3668
		MultidimensionalArrays = 8,
		// Token: 0x04000E55 RID: 3669
		StaticConstructors = 16,
		// Token: 0x04000E56 RID: 3670
		TryCatchStatements = 32,
		// Token: 0x04000E57 RID: 3671
		ReturnTypeAttributes = 64,
		// Token: 0x04000E58 RID: 3672
		DeclareValueTypes = 128,
		// Token: 0x04000E59 RID: 3673
		DeclareEnums = 256,
		// Token: 0x04000E5A RID: 3674
		DeclareDelegates = 512,
		// Token: 0x04000E5B RID: 3675
		DeclareInterfaces = 1024,
		// Token: 0x04000E5C RID: 3676
		DeclareEvents = 2048,
		// Token: 0x04000E5D RID: 3677
		AssemblyAttributes = 4096,
		// Token: 0x04000E5E RID: 3678
		ParameterAttributes = 8192,
		// Token: 0x04000E5F RID: 3679
		ReferenceParameters = 16384,
		// Token: 0x04000E60 RID: 3680
		ChainedConstructorArguments = 32768,
		// Token: 0x04000E61 RID: 3681
		NestedTypes = 65536,
		// Token: 0x04000E62 RID: 3682
		MultipleInterfaceMembers = 131072,
		// Token: 0x04000E63 RID: 3683
		PublicStaticMembers = 262144,
		// Token: 0x04000E64 RID: 3684
		ComplexExpressions = 524288,
		// Token: 0x04000E65 RID: 3685
		Win32Resources = 1048576,
		// Token: 0x04000E66 RID: 3686
		Resources = 2097152,
		// Token: 0x04000E67 RID: 3687
		PartialTypes = 4194304,
		// Token: 0x04000E68 RID: 3688
		GenericTypeReference = 8388608,
		// Token: 0x04000E69 RID: 3689
		GenericTypeDeclaration = 16777216,
		// Token: 0x04000E6A RID: 3690
		DeclareIndexerProperties = 33554432
	}
}
