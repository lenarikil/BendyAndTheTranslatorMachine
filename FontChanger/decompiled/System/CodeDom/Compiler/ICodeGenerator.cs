using System;
using System.IO;

namespace System.CodeDom.Compiler
{
	// Token: 0x02000352 RID: 850
	public interface ICodeGenerator
	{
		// Token: 0x06001C13 RID: 7187
		bool IsValidIdentifier(string value);

		// Token: 0x06001C14 RID: 7188
		void ValidateIdentifier(string value);

		// Token: 0x06001C15 RID: 7189
		string CreateEscapedIdentifier(string value);

		// Token: 0x06001C16 RID: 7190
		string CreateValidIdentifier(string value);

		// Token: 0x06001C17 RID: 7191
		string GetTypeOutput(CodeTypeReference type);

		// Token: 0x06001C18 RID: 7192
		bool Supports(GeneratorSupport supports);

		// Token: 0x06001C19 RID: 7193
		void GenerateCodeFromExpression(CodeExpression e, TextWriter w, CodeGeneratorOptions o);

		// Token: 0x06001C1A RID: 7194
		void GenerateCodeFromStatement(CodeStatement e, TextWriter w, CodeGeneratorOptions o);

		// Token: 0x06001C1B RID: 7195
		void GenerateCodeFromNamespace(CodeNamespace e, TextWriter w, CodeGeneratorOptions o);

		// Token: 0x06001C1C RID: 7196
		void GenerateCodeFromCompileUnit(CodeCompileUnit e, TextWriter w, CodeGeneratorOptions o);

		// Token: 0x06001C1D RID: 7197
		void GenerateCodeFromType(CodeTypeDeclaration e, TextWriter w, CodeGeneratorOptions o);
	}
}
