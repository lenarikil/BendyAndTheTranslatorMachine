using System;

namespace S13Audio
{
	// Token: 0x02000246 RID: 582
	public class S13RingBuffer<T> where T : struct
	{
		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06001840 RID: 6208 RVA: 0x0007F50A File Offset: 0x0007D70A
		// (set) Token: 0x06001841 RID: 6209 RVA: 0x0007F512 File Offset: 0x0007D712
		public int Length
		{
			get
			{
				return this._length;
			}
			set
			{
				if (value < 0)
				{
					this._length = 0;
					return;
				}
				if (value <= this.MaxLength)
				{
					this._length = value;
					return;
				}
				this._length = this.MaxLength;
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06001842 RID: 6210 RVA: 0x0007F53D File Offset: 0x0007D73D
		public int MaxLength
		{
			get
			{
				return this._maxLength;
			}
		}

		// Token: 0x06001843 RID: 6211 RVA: 0x0007F548 File Offset: 0x0007D748
		public S13RingBuffer(int length)
		{
			this._length = length;
			this._maxLength = length;
			this._data = new T[this._maxLength];
			this._writeCursor = (this._readCursor = 0);
		}

		// Token: 0x06001844 RID: 6212 RVA: 0x0007F58C File Offset: 0x0007D78C
		public void Write(T data)
		{
			this._data[this._writeCursor] = data;
			int num = this._writeCursor + 1;
			this._writeCursor = num;
			this._writeCursor = ((num >= this._length) ? 0 : this._writeCursor);
		}

		// Token: 0x06001845 RID: 6213 RVA: 0x0007F5D4 File Offset: 0x0007D7D4
		public T Read()
		{
			T t = this._data[this._readCursor];
			int num = this._readCursor + 1;
			this._readCursor = num;
			this._readCursor = ((num >= this._length) ? 0 : this._readCursor);
			return t;
		}

		// Token: 0x06001846 RID: 6214 RVA: 0x0007F61C File Offset: 0x0007D81C
		public void Clear(T clearVal)
		{
			for (int i = 0; i < this._length; i++)
			{
				this._data[i] = clearVal;
			}
		}

		// Token: 0x040015F2 RID: 5618
		private T[] _data;

		// Token: 0x040015F3 RID: 5619
		private int _length;

		// Token: 0x040015F4 RID: 5620
		private int _maxLength;

		// Token: 0x040015F5 RID: 5621
		private int _writeCursor;

		// Token: 0x040015F6 RID: 5622
		private int _readCursor;
	}
}
