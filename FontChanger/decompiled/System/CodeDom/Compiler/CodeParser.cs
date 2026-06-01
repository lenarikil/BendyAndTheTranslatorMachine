using System;
using System.IO;

namespace System.CodeDom.Compiler
{
	// Token: 0x02000347 RID: 839
	public abstract class CodeParser : ICodeParser
	{
		// Token: 0x06001B51 RID: 6993
		public abstract CodeCompileUnit Parse(TextReader codeStream);
	}
}
