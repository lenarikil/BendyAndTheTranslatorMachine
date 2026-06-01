using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.Serialization;
using Microsoft.CSharp;
using Microsoft.VisualBasic;

namespace System.CodeDom.Compiler
{
	// Token: 0x02000343 RID: 835
	public abstract class CodeDomProvider : Component
	{
		// Token: 0x06001A95 RID: 6805 RVA: 0x000621DC File Offset: 0x000603DC
		static CodeDomProvider()
		{
			CodeDomProvider.AddCompilerInfo(new CompilerInfo(new CompilerParameters
			{
				WarningLevel = 4
			}, typeof(CSharpCodeProvider).FullName)
			{
				_compilerLanguages = new string[] { "c#", "cs", "csharp" },
				_compilerExtensions = new string[] { ".cs", "cs" }
			});
			CodeDomProvider.AddCompilerInfo(new CompilerInfo(new CompilerParameters
			{
				WarningLevel = 4
			}, typeof(VBCodeProvider).FullName)
			{
				_compilerLanguages = new string[] { "vb", "vbs", "visualbasic", "vbscript" },
				_compilerExtensions = new string[] { ".vb", "vb" }
			});
		}

		// Token: 0x06001A96 RID: 6806 RVA: 0x000622E8 File Offset: 0x000604E8
		private static void AddCompilerInfo(CompilerInfo compilerInfo)
		{
			foreach (string text in compilerInfo._compilerLanguages)
			{
				CodeDomProvider.s_compilerLanguages[text] = compilerInfo;
			}
			foreach (string text2 in compilerInfo._compilerExtensions)
			{
				CodeDomProvider.s_compilerExtensions[text2] = compilerInfo;
			}
			CodeDomProvider.s_allCompilerInfo.Add(compilerInfo);
		}

		// Token: 0x06001A97 RID: 6807 RVA: 0x0006234A File Offset: 0x0006054A
		public static CodeDomProvider CreateProvider(string language, IDictionary<string, string> providerOptions)
		{
			return CodeDomProvider.GetCompilerInfo(language).CreateProvider(providerOptions);
		}

		// Token: 0x06001A98 RID: 6808 RVA: 0x00062358 File Offset: 0x00060558
		public static CodeDomProvider CreateProvider(string language)
		{
			return CodeDomProvider.GetCompilerInfo(language).CreateProvider();
		}

		// Token: 0x06001A99 RID: 6809 RVA: 0x00062365 File Offset: 0x00060565
		public static string GetLanguageFromExtension(string extension)
		{
			CompilerInfo compilerInfoForExtensionNoThrow = CodeDomProvider.GetCompilerInfoForExtensionNoThrow(extension);
			if (compilerInfoForExtensionNoThrow == null)
			{
				throw new CodeDomProvider.ConfigurationErrorsException("There is no CodeDom provider defined for the language.");
			}
			return compilerInfoForExtensionNoThrow._compilerLanguages[0];
		}

		// Token: 0x06001A9A RID: 6810 RVA: 0x00062382 File Offset: 0x00060582
		public static bool IsDefinedLanguage(string language)
		{
			return CodeDomProvider.GetCompilerInfoForLanguageNoThrow(language) != null;
		}

		// Token: 0x06001A9B RID: 6811 RVA: 0x0006238D File Offset: 0x0006058D
		public static bool IsDefinedExtension(string extension)
		{
			return CodeDomProvider.GetCompilerInfoForExtensionNoThrow(extension) != null;
		}

		// Token: 0x06001A9C RID: 6812 RVA: 0x00062398 File Offset: 0x00060598
		public static CompilerInfo GetCompilerInfo(string language)
		{
			CompilerInfo compilerInfoForLanguageNoThrow = CodeDomProvider.GetCompilerInfoForLanguageNoThrow(language);
			if (compilerInfoForLanguageNoThrow == null)
			{
				throw new CodeDomProvider.ConfigurationErrorsException("There is no CodeDom provider defined for the language.");
			}
			return compilerInfoForLanguageNoThrow;
		}

		// Token: 0x06001A9D RID: 6813 RVA: 0x000623B0 File Offset: 0x000605B0
		private static CompilerInfo GetCompilerInfoForLanguageNoThrow(string language)
		{
			if (language == null)
			{
				throw new ArgumentNullException("language");
			}
			CompilerInfo compilerInfo;
			CodeDomProvider.s_compilerLanguages.TryGetValue(language.Trim(), out compilerInfo);
			return compilerInfo;
		}

		// Token: 0x06001A9E RID: 6814 RVA: 0x000623E0 File Offset: 0x000605E0
		private static CompilerInfo GetCompilerInfoForExtensionNoThrow(string extension)
		{
			if (extension == null)
			{
				throw new ArgumentNullException("extension");
			}
			CompilerInfo compilerInfo;
			CodeDomProvider.s_compilerExtensions.TryGetValue(extension.Trim(), out compilerInfo);
			return compilerInfo;
		}

		// Token: 0x06001A9F RID: 6815 RVA: 0x0006240F File Offset: 0x0006060F
		public static CompilerInfo[] GetAllCompilerInfo()
		{
			return CodeDomProvider.s_allCompilerInfo.ToArray();
		}

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x06001AA0 RID: 6816 RVA: 0x0006241B File Offset: 0x0006061B
		public virtual string FileExtension
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x06001AA1 RID: 6817 RVA: 0x00003062 File Offset: 0x00001262
		public virtual LanguageOptions LanguageOptions
		{
			get
			{
				return LanguageOptions.None;
			}
		}

		// Token: 0x06001AA2 RID: 6818
		[Obsolete("Callers should not use the ICodeGenerator interface and should instead use the methods directly on the CodeDomProvider class. Those inheriting from CodeDomProvider must still implement this interface, and should exclude this warning or also obsolete this method.")]
		public abstract ICodeGenerator CreateGenerator();

		// Token: 0x06001AA3 RID: 6819 RVA: 0x00062422 File Offset: 0x00060622
		public virtual ICodeGenerator CreateGenerator(TextWriter output)
		{
			return this.CreateGenerator();
		}

		// Token: 0x06001AA4 RID: 6820 RVA: 0x00062422 File Offset: 0x00060622
		public virtual ICodeGenerator CreateGenerator(string fileName)
		{
			return this.CreateGenerator();
		}

		// Token: 0x06001AA5 RID: 6821
		[Obsolete("Callers should not use the ICodeCompiler interface and should instead use the methods directly on the CodeDomProvider class. Those inheriting from CodeDomProvider must still implement this interface, and should exclude this warning or also obsolete this method.")]
		public abstract ICodeCompiler CreateCompiler();

		// Token: 0x06001AA6 RID: 6822 RVA: 0x00002F6A File Offset: 0x0000116A
		[Obsolete("Callers should not use the ICodeParser interface and should instead use the methods directly on the CodeDomProvider class. Those inheriting from CodeDomProvider must still implement this interface, and should exclude this warning or also obsolete this method.")]
		public virtual ICodeParser CreateParser()
		{
			return null;
		}

		// Token: 0x06001AA7 RID: 6823 RVA: 0x0006242A File Offset: 0x0006062A
		public virtual TypeConverter GetConverter(Type type)
		{
			return TypeDescriptor.GetConverter(type);
		}

		// Token: 0x06001AA8 RID: 6824 RVA: 0x00062432 File Offset: 0x00060632
		public virtual CompilerResults CompileAssemblyFromDom(CompilerParameters options, params CodeCompileUnit[] compilationUnits)
		{
			return this.CreateCompilerHelper().CompileAssemblyFromDomBatch(options, compilationUnits);
		}

		// Token: 0x06001AA9 RID: 6825 RVA: 0x00062441 File Offset: 0x00060641
		public virtual CompilerResults CompileAssemblyFromFile(CompilerParameters options, params string[] fileNames)
		{
			return this.CreateCompilerHelper().CompileAssemblyFromFileBatch(options, fileNames);
		}

		// Token: 0x06001AAA RID: 6826 RVA: 0x00062450 File Offset: 0x00060650
		public virtual CompilerResults CompileAssemblyFromSource(CompilerParameters options, params string[] sources)
		{
			return this.CreateCompilerHelper().CompileAssemblyFromSourceBatch(options, sources);
		}

		// Token: 0x06001AAB RID: 6827 RVA: 0x0006245F File Offset: 0x0006065F
		public virtual bool IsValidIdentifier(string value)
		{
			return this.CreateGeneratorHelper().IsValidIdentifier(value);
		}

		// Token: 0x06001AAC RID: 6828 RVA: 0x0006246D File Offset: 0x0006066D
		public virtual string CreateEscapedIdentifier(string value)
		{
			return this.CreateGeneratorHelper().CreateEscapedIdentifier(value);
		}

		// Token: 0x06001AAD RID: 6829 RVA: 0x0006247B File Offset: 0x0006067B
		public virtual string CreateValidIdentifier(string value)
		{
			return this.CreateGeneratorHelper().CreateValidIdentifier(value);
		}

		// Token: 0x06001AAE RID: 6830 RVA: 0x00062489 File Offset: 0x00060689
		public virtual string GetTypeOutput(CodeTypeReference type)
		{
			return this.CreateGeneratorHelper().GetTypeOutput(type);
		}

		// Token: 0x06001AAF RID: 6831 RVA: 0x00062497 File Offset: 0x00060697
		public virtual bool Supports(GeneratorSupport generatorSupport)
		{
			return this.CreateGeneratorHelper().Supports(generatorSupport);
		}

		// Token: 0x06001AB0 RID: 6832 RVA: 0x000624A5 File Offset: 0x000606A5
		public virtual void GenerateCodeFromExpression(CodeExpression expression, TextWriter writer, CodeGeneratorOptions options)
		{
			this.CreateGeneratorHelper().GenerateCodeFromExpression(expression, writer, options);
		}

		// Token: 0x06001AB1 RID: 6833 RVA: 0x000624B5 File Offset: 0x000606B5
		public virtual void GenerateCodeFromStatement(CodeStatement statement, TextWriter writer, CodeGeneratorOptions options)
		{
			this.CreateGeneratorHelper().GenerateCodeFromStatement(statement, writer, options);
		}

		// Token: 0x06001AB2 RID: 6834 RVA: 0x000624C5 File Offset: 0x000606C5
		public virtual void GenerateCodeFromNamespace(CodeNamespace codeNamespace, TextWriter writer, CodeGeneratorOptions options)
		{
			this.CreateGeneratorHelper().GenerateCodeFromNamespace(codeNamespace, writer, options);
		}

		// Token: 0x06001AB3 RID: 6835 RVA: 0x000624D5 File Offset: 0x000606D5
		public virtual void GenerateCodeFromCompileUnit(CodeCompileUnit compileUnit, TextWriter writer, CodeGeneratorOptions options)
		{
			this.CreateGeneratorHelper().GenerateCodeFromCompileUnit(compileUnit, writer, options);
		}

		// Token: 0x06001AB4 RID: 6836 RVA: 0x000624E5 File Offset: 0x000606E5
		public virtual void GenerateCodeFromType(CodeTypeDeclaration codeType, TextWriter writer, CodeGeneratorOptions options)
		{
			this.CreateGeneratorHelper().GenerateCodeFromType(codeType, writer, options);
		}

		// Token: 0x06001AB5 RID: 6837 RVA: 0x000624F5 File Offset: 0x000606F5
		public virtual void GenerateCodeFromMember(CodeTypeMember member, TextWriter writer, CodeGeneratorOptions options)
		{
			throw new NotImplementedException("This CodeDomProvider does not support this method.");
		}

		// Token: 0x06001AB6 RID: 6838 RVA: 0x00062501 File Offset: 0x00060701
		public virtual CodeCompileUnit Parse(TextReader codeStream)
		{
			return this.CreateParserHelper().Parse(codeStream);
		}

		// Token: 0x06001AB7 RID: 6839 RVA: 0x0006250F File Offset: 0x0006070F
		private ICodeCompiler CreateCompilerHelper()
		{
			ICodeCompiler codeCompiler = this.CreateCompiler();
			if (codeCompiler == null)
			{
				throw new NotImplementedException("This CodeDomProvider does not support this method.");
			}
			return codeCompiler;
		}

		// Token: 0x06001AB8 RID: 6840 RVA: 0x00062525 File Offset: 0x00060725
		private ICodeGenerator CreateGeneratorHelper()
		{
			ICodeGenerator codeGenerator = this.CreateGenerator();
			if (codeGenerator == null)
			{
				throw new NotImplementedException("This CodeDomProvider does not support this method.");
			}
			return codeGenerator;
		}

		// Token: 0x06001AB9 RID: 6841 RVA: 0x0006253B File Offset: 0x0006073B
		private ICodeParser CreateParserHelper()
		{
			ICodeParser codeParser = this.CreateParser();
			if (codeParser == null)
			{
				throw new NotImplementedException("This CodeDomProvider does not support this method.");
			}
			return codeParser;
		}

		// Token: 0x04000E1D RID: 3613
		private static readonly Dictionary<string, CompilerInfo> s_compilerLanguages = new Dictionary<string, CompilerInfo>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x04000E1E RID: 3614
		private static readonly Dictionary<string, CompilerInfo> s_compilerExtensions = new Dictionary<string, CompilerInfo>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x04000E1F RID: 3615
		private static readonly List<CompilerInfo> s_allCompilerInfo = new List<CompilerInfo>();

		// Token: 0x02000344 RID: 836
		private sealed class ConfigurationErrorsException : SystemException
		{
			// Token: 0x06001ABB RID: 6843 RVA: 0x0002F15C File Offset: 0x0002D35C
			public ConfigurationErrorsException(string message)
				: base(message)
			{
			}

			// Token: 0x06001ABC RID: 6844 RVA: 0x00062551 File Offset: 0x00060751
			public ConfigurationErrorsException(SerializationInfo info, StreamingContext context)
				: base(info, context)
			{
				throw new PlatformNotSupportedException();
			}
		}
	}
}
