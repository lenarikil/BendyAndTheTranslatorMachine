using System;
using System.Collections;

namespace System.ComponentModel.Design.Serialization
{
	// Token: 0x02000481 RID: 1153
	public sealed class ContextStack
	{
		// Token: 0x17000778 RID: 1912
		// (get) Token: 0x06002500 RID: 9472 RVA: 0x000829FE File Offset: 0x00080BFE
		public object Current
		{
			get
			{
				if (this._contextStack != null && this._contextStack.Count > 0)
				{
					return this._contextStack[this._contextStack.Count - 1];
				}
				return null;
			}
		}

		// Token: 0x17000779 RID: 1913
		public object this[int level]
		{
			get
			{
				if (level < 0)
				{
					throw new ArgumentOutOfRangeException("level");
				}
				if (this._contextStack != null && level < this._contextStack.Count)
				{
					return this._contextStack[this._contextStack.Count - 1 - level];
				}
				return null;
			}
		}

		// Token: 0x1700077A RID: 1914
		public object this[Type type]
		{
			get
			{
				if (type == null)
				{
					throw new ArgumentNullException("type");
				}
				if (this._contextStack != null)
				{
					int i = this._contextStack.Count;
					while (i > 0)
					{
						object obj = this._contextStack[--i];
						if (type.IsInstanceOfType(obj))
						{
							return obj;
						}
					}
				}
				return null;
			}
		}

		// Token: 0x06002503 RID: 9475 RVA: 0x00082AD8 File Offset: 0x00080CD8
		public void Append(object context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			if (this._contextStack == null)
			{
				this._contextStack = new ArrayList();
			}
			this._contextStack.Insert(0, context);
		}

		// Token: 0x06002504 RID: 9476 RVA: 0x00082B08 File Offset: 0x00080D08
		public object Pop()
		{
			object obj = null;
			if (this._contextStack != null && this._contextStack.Count > 0)
			{
				int num = this._contextStack.Count - 1;
				obj = this._contextStack[num];
				this._contextStack.RemoveAt(num);
			}
			return obj;
		}

		// Token: 0x06002505 RID: 9477 RVA: 0x00082B55 File Offset: 0x00080D55
		public void Push(object context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			if (this._contextStack == null)
			{
				this._contextStack = new ArrayList();
			}
			this._contextStack.Add(context);
		}

		// Token: 0x04001492 RID: 5266
		private ArrayList _contextStack;
	}
}
