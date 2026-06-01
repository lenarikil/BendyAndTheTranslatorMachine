using System;
using System.Collections;

namespace System.CodeDom.Compiler
{
	// Token: 0x0200034A RID: 842
	[Serializable]
	public class CompilerErrorCollection : CollectionBase
	{
		// Token: 0x06001BBA RID: 7098 RVA: 0x0004E358 File Offset: 0x0004C558
		public CompilerErrorCollection()
		{
		}

		// Token: 0x06001BBB RID: 7099 RVA: 0x0006614F File Offset: 0x0006434F
		public CompilerErrorCollection(CompilerErrorCollection value)
		{
			this.AddRange(value);
		}

		// Token: 0x06001BBC RID: 7100 RVA: 0x0006615E File Offset: 0x0006435E
		public CompilerErrorCollection(CompilerError[] value)
		{
			this.AddRange(value);
		}

		// Token: 0x17000584 RID: 1412
		public CompilerError this[int index]
		{
			get
			{
				return (CompilerError)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x06001BBF RID: 7103 RVA: 0x00051042 File Offset: 0x0004F242
		public int Add(CompilerError value)
		{
			return base.List.Add(value);
		}

		// Token: 0x06001BC0 RID: 7104 RVA: 0x00066180 File Offset: 0x00064380
		public void AddRange(CompilerError[] value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			for (int i = 0; i < value.Length; i++)
			{
				this.Add(value[i]);
			}
		}

		// Token: 0x06001BC1 RID: 7105 RVA: 0x000661B4 File Offset: 0x000643B4
		public void AddRange(CompilerErrorCollection value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			int count = value.Count;
			for (int i = 0; i < count; i++)
			{
				this.Add(value[i]);
			}
		}

		// Token: 0x06001BC2 RID: 7106 RVA: 0x000510DC File Offset: 0x0004F2DC
		public bool Contains(CompilerError value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x06001BC3 RID: 7107 RVA: 0x000510EA File Offset: 0x0004F2EA
		public void CopyTo(CompilerError[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x06001BC4 RID: 7108 RVA: 0x000661F0 File Offset: 0x000643F0
		public bool HasErrors
		{
			get
			{
				if (base.Count > 0)
				{
					using (IEnumerator enumerator = base.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (!((CompilerError)enumerator.Current).IsWarning)
							{
								return true;
							}
						}
					}
					return false;
				}
				return false;
			}
		}

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x06001BC5 RID: 7109 RVA: 0x00066254 File Offset: 0x00064454
		public bool HasWarnings
		{
			get
			{
				if (base.Count > 0)
				{
					using (IEnumerator enumerator = base.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (((CompilerError)enumerator.Current).IsWarning)
							{
								return true;
							}
						}
					}
					return false;
				}
				return false;
			}
		}

		// Token: 0x06001BC6 RID: 7110 RVA: 0x000510F9 File Offset: 0x0004F2F9
		public int IndexOf(CompilerError value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x06001BC7 RID: 7111 RVA: 0x00051107 File Offset: 0x0004F307
		public void Insert(int index, CompilerError value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x06001BC8 RID: 7112 RVA: 0x00051159 File Offset: 0x0004F359
		public void Remove(CompilerError value)
		{
			base.List.Remove(value);
		}
	}
}
