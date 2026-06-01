using System;
using System.Text;

namespace System.Collections.Specialized
{
	// Token: 0x020004A3 RID: 1187
	public struct BitVector32
	{
		// Token: 0x06002611 RID: 9745 RVA: 0x00085816 File Offset: 0x00083A16
		public BitVector32(int data)
		{
			this._data = (uint)data;
		}

		// Token: 0x06002612 RID: 9746 RVA: 0x0008581F File Offset: 0x00083A1F
		public BitVector32(BitVector32 value)
		{
			this._data = value._data;
		}

		// Token: 0x170007A7 RID: 1959
		public bool this[int bit]
		{
			get
			{
				return ((ulong)this._data & (ulong)((long)bit)) == (ulong)bit;
			}
			set
			{
				if (value)
				{
					this._data |= (uint)bit;
					return;
				}
				this._data &= (uint)(~(uint)bit);
			}
		}

		// Token: 0x170007A8 RID: 1960
		public int this[BitVector32.Section section]
		{
			get
			{
				return (int)((this._data & (uint)((uint)section.Mask << (int)section.Offset)) >> (int)section.Offset);
			}
			set
			{
				value <<= (int)section.Offset;
				int num = (65535 & (int)section.Mask) << (int)section.Offset;
				this._data = (this._data & (uint)(~(uint)num)) | (uint)(value & num);
			}
		}

		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x06002617 RID: 9751 RVA: 0x000858CF File Offset: 0x00083ACF
		public int Data
		{
			get
			{
				return (int)this._data;
			}
		}

		// Token: 0x06002618 RID: 9752 RVA: 0x000858D8 File Offset: 0x00083AD8
		private static short CountBitsSet(short mask)
		{
			short num = 0;
			while ((mask & 1) != 0)
			{
				num += 1;
				mask = (short)(mask >> 1);
			}
			return num;
		}

		// Token: 0x06002619 RID: 9753 RVA: 0x000858FA File Offset: 0x00083AFA
		public static int CreateMask()
		{
			return BitVector32.CreateMask(0);
		}

		// Token: 0x0600261A RID: 9754 RVA: 0x00085902 File Offset: 0x00083B02
		public static int CreateMask(int previous)
		{
			if (previous == 0)
			{
				return 1;
			}
			if (previous == -2147483648)
			{
				throw new InvalidOperationException("Bit vector is full.");
			}
			return previous << 1;
		}

		// Token: 0x0600261B RID: 9755 RVA: 0x00085920 File Offset: 0x00083B20
		private static short CreateMaskFromHighValue(short highValue)
		{
			short num = 16;
			while (((int)highValue & 32768) == 0)
			{
				num -= 1;
				highValue = (short)(highValue << 1);
			}
			ushort num2 = 0;
			while (num > 0)
			{
				num -= 1;
				num2 = (ushort)(num2 << 1);
				num2 |= 1;
			}
			return (short)num2;
		}

		// Token: 0x0600261C RID: 9756 RVA: 0x0008595F File Offset: 0x00083B5F
		public static BitVector32.Section CreateSection(short maxValue)
		{
			return BitVector32.CreateSectionHelper(maxValue, 0, 0);
		}

		// Token: 0x0600261D RID: 9757 RVA: 0x00085969 File Offset: 0x00083B69
		public static BitVector32.Section CreateSection(short maxValue, BitVector32.Section previous)
		{
			return BitVector32.CreateSectionHelper(maxValue, previous.Mask, previous.Offset);
		}

		// Token: 0x0600261E RID: 9758 RVA: 0x00085980 File Offset: 0x00083B80
		private static BitVector32.Section CreateSectionHelper(short maxValue, short priorMask, short priorOffset)
		{
			if (maxValue < 1)
			{
				throw new ArgumentException(SR.Format("Argument {0} should be larger than {1}.", "maxValue", 1), "maxValue");
			}
			short num = priorOffset + BitVector32.CountBitsSet(priorMask);
			if (num >= 32)
			{
				throw new InvalidOperationException("Bit vector is full.");
			}
			return new BitVector32.Section(BitVector32.CreateMaskFromHighValue(maxValue), num);
		}

		// Token: 0x0600261F RID: 9759 RVA: 0x000859D7 File Offset: 0x00083BD7
		public override bool Equals(object o)
		{
			return o is BitVector32 && this._data == ((BitVector32)o)._data;
		}

		// Token: 0x06002620 RID: 9760 RVA: 0x000859F6 File Offset: 0x00083BF6
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06002621 RID: 9761 RVA: 0x00085A08 File Offset: 0x00083C08
		public static string ToString(BitVector32 value)
		{
			StringBuilder stringBuilder = new StringBuilder(45);
			stringBuilder.Append("BitVector32{");
			int num = (int)value._data;
			for (int i = 0; i < 32; i++)
			{
				if (((long)num & (long)((ulong)(-2147483648))) != 0L)
				{
					stringBuilder.Append('1');
				}
				else
				{
					stringBuilder.Append('0');
				}
				num <<= 1;
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		// Token: 0x06002622 RID: 9762 RVA: 0x00085A6F File Offset: 0x00083C6F
		public override string ToString()
		{
			return BitVector32.ToString(this);
		}

		// Token: 0x040014E1 RID: 5345
		private uint _data;

		// Token: 0x020004A4 RID: 1188
		public readonly struct Section
		{
			// Token: 0x06002623 RID: 9763 RVA: 0x00085A7C File Offset: 0x00083C7C
			internal Section(short mask, short offset)
			{
				this._mask = mask;
				this._offset = offset;
			}

			// Token: 0x170007AA RID: 1962
			// (get) Token: 0x06002624 RID: 9764 RVA: 0x00085A8C File Offset: 0x00083C8C
			public short Mask
			{
				get
				{
					return this._mask;
				}
			}

			// Token: 0x170007AB RID: 1963
			// (get) Token: 0x06002625 RID: 9765 RVA: 0x00085A94 File Offset: 0x00083C94
			public short Offset
			{
				get
				{
					return this._offset;
				}
			}

			// Token: 0x06002626 RID: 9766 RVA: 0x00085A9C File Offset: 0x00083C9C
			public override bool Equals(object o)
			{
				return o is BitVector32.Section && this.Equals((BitVector32.Section)o);
			}

			// Token: 0x06002627 RID: 9767 RVA: 0x00085AB4 File Offset: 0x00083CB4
			public bool Equals(BitVector32.Section obj)
			{
				return obj._mask == this._mask && obj._offset == this._offset;
			}

			// Token: 0x06002628 RID: 9768 RVA: 0x00085AD4 File Offset: 0x00083CD4
			public static bool operator ==(BitVector32.Section a, BitVector32.Section b)
			{
				return a.Equals(b);
			}

			// Token: 0x06002629 RID: 9769 RVA: 0x00085ADE File Offset: 0x00083CDE
			public static bool operator !=(BitVector32.Section a, BitVector32.Section b)
			{
				return !(a == b);
			}

			// Token: 0x0600262A RID: 9770 RVA: 0x00085AEA File Offset: 0x00083CEA
			public override int GetHashCode()
			{
				return base.GetHashCode();
			}

			// Token: 0x0600262B RID: 9771 RVA: 0x00085AFC File Offset: 0x00083CFC
			public static string ToString(BitVector32.Section value)
			{
				return string.Concat(new string[]
				{
					"Section{0x",
					Convert.ToString(value.Mask, 16),
					", 0x",
					Convert.ToString(value.Offset, 16),
					"}"
				});
			}

			// Token: 0x0600262C RID: 9772 RVA: 0x00085B4E File Offset: 0x00083D4E
			public override string ToString()
			{
				return BitVector32.Section.ToString(this);
			}

			// Token: 0x040014E2 RID: 5346
			private readonly short _mask;

			// Token: 0x040014E3 RID: 5347
			private readonly short _offset;
		}
	}
}
