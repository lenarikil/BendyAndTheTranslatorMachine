using System;
using System.Collections;
using System.Collections.Specialized;

namespace System.CodeDom.Compiler
{
	// Token: 0x02000346 RID: 838
	public class CodeGeneratorOptions
	{
		// Token: 0x17000574 RID: 1396
		public object this[string index]
		{
			get
			{
				return this._options[index];
			}
			set
			{
				this._options[index] = value;
			}
		}

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x06001B47 RID: 6983 RVA: 0x00064850 File Offset: 0x00062A50
		// (set) Token: 0x06001B48 RID: 6984 RVA: 0x0006487D File Offset: 0x00062A7D
		public string IndentString
		{
			get
			{
				object obj = this._options["IndentString"];
				if (obj == null)
				{
					return "    ";
				}
				return (string)obj;
			}
			set
			{
				this._options["IndentString"] = value;
			}
		}

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x06001B49 RID: 6985 RVA: 0x00064890 File Offset: 0x00062A90
		// (set) Token: 0x06001B4A RID: 6986 RVA: 0x000648BD File Offset: 0x00062ABD
		public string BracingStyle
		{
			get
			{
				object obj = this._options["BracingStyle"];
				if (obj == null)
				{
					return "Block";
				}
				return (string)obj;
			}
			set
			{
				this._options["BracingStyle"] = value;
			}
		}

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x06001B4B RID: 6987 RVA: 0x000648D0 File Offset: 0x00062AD0
		// (set) Token: 0x06001B4C RID: 6988 RVA: 0x000648F9 File Offset: 0x00062AF9
		public bool ElseOnClosing
		{
			get
			{
				object obj = this._options["ElseOnClosing"];
				return obj != null && (bool)obj;
			}
			set
			{
				this._options["ElseOnClosing"] = value;
			}
		}

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x06001B4D RID: 6989 RVA: 0x00064914 File Offset: 0x00062B14
		// (set) Token: 0x06001B4E RID: 6990 RVA: 0x0006493D File Offset: 0x00062B3D
		public bool BlankLinesBetweenMembers
		{
			get
			{
				object obj = this._options["BlankLinesBetweenMembers"];
				return obj == null || (bool)obj;
			}
			set
			{
				this._options["BlankLinesBetweenMembers"] = value;
			}
		}

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x06001B4F RID: 6991 RVA: 0x00064958 File Offset: 0x00062B58
		// (set) Token: 0x06001B50 RID: 6992 RVA: 0x00064981 File Offset: 0x00062B81
		public bool VerbatimOrder
		{
			get
			{
				object obj = this._options["VerbatimOrder"];
				return obj != null && (bool)obj;
			}
			set
			{
				this._options["VerbatimOrder"] = value;
			}
		}

		// Token: 0x04000E26 RID: 3622
		private readonly IDictionary _options = new ListDictionary();
	}
}
