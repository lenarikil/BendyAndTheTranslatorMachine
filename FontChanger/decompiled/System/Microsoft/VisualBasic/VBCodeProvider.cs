using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Reflection;

namespace Microsoft.VisualBasic
{
	// Token: 0x02000136 RID: 310
	public class VBCodeProvider : CodeDomProvider
	{
		// Token: 0x060007AA RID: 1962 RVA: 0x0001831A File Offset: 0x0001651A
		public VBCodeProvider()
		{
			this._generator = new VBCodeGenerator();
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x0001832D File Offset: 0x0001652D
		public VBCodeProvider(IDictionary<string, string> providerOptions)
		{
			if (providerOptions == null)
			{
				throw new ArgumentNullException("providerOptions");
			}
			this._generator = new VBCodeGenerator(providerOptions);
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x060007AC RID: 1964 RVA: 0x0001834F File Offset: 0x0001654F
		public override string FileExtension
		{
			get
			{
				return "vb";
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x060007AD RID: 1965 RVA: 0x0000390E File Offset: 0x00001B0E
		public override LanguageOptions LanguageOptions
		{
			get
			{
				return LanguageOptions.CaseInsensitive;
			}
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x00018356 File Offset: 0x00016556
		[Obsolete("Callers should not use the ICodeGenerator interface and should instead use the methods directly on the CodeDomProvider class.")]
		public override ICodeGenerator CreateGenerator()
		{
			return this._generator;
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x00018356 File Offset: 0x00016556
		[Obsolete("Callers should not use the ICodeCompiler interface and should instead use the methods directly on the CodeDomProvider class.")]
		public override ICodeCompiler CreateCompiler()
		{
			return this._generator;
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x0001835E File Offset: 0x0001655E
		public override TypeConverter GetConverter(Type type)
		{
			if (type == typeof(MemberAttributes))
			{
				return VBMemberAttributeConverter.Default;
			}
			if (!(type == typeof(TypeAttributes)))
			{
				return base.GetConverter(type);
			}
			return VBTypeAttributeConverter.Default;
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x00018397 File Offset: 0x00016597
		public override void GenerateCodeFromMember(CodeTypeMember member, TextWriter writer, CodeGeneratorOptions options)
		{
			this._generator.GenerateCodeFromMember(member, writer, options);
		}

		// Token: 0x0400051E RID: 1310
		private VBCodeGenerator _generator;
	}
}
