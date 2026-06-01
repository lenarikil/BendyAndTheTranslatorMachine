using System;
using System.IO;

namespace System.CodeDom.Compiler
{
	// Token: 0x02000353 RID: 851
	public interface ICodeParser
	{
		// Token: 0x06001C1E RID: 7198
		CodeCompileUnit Parse(TextReader codeStream);
	}
}
