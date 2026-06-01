using System;

namespace System.CodeDom.Compiler
{
	// Token: 0x02000351 RID: 849
	public interface ICodeCompiler
	{
		// Token: 0x06001C0D RID: 7181
		CompilerResults CompileAssemblyFromDom(CompilerParameters options, CodeCompileUnit compilationUnit);

		// Token: 0x06001C0E RID: 7182
		CompilerResults CompileAssemblyFromFile(CompilerParameters options, string fileName);

		// Token: 0x06001C0F RID: 7183
		CompilerResults CompileAssemblyFromSource(CompilerParameters options, string source);

		// Token: 0x06001C10 RID: 7184
		CompilerResults CompileAssemblyFromDomBatch(CompilerParameters options, CodeCompileUnit[] compilationUnits);

		// Token: 0x06001C11 RID: 7185
		CompilerResults CompileAssemblyFromFileBatch(CompilerParameters options, string[] fileNames);

		// Token: 0x06001C12 RID: 7186
		CompilerResults CompileAssemblyFromSourceBatch(CompilerParameters options, string[] sources);
	}
}
