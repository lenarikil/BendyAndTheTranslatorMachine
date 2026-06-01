using System;
using System.Text;

namespace System.Net.NetworkInformation
{
	// Token: 0x020006FB RID: 1787
	public class PhysicalAddress
	{
		// Token: 0x0600396A RID: 14698 RVA: 0x000C8823 File Offset: 0x000C6A23
		public PhysicalAddress(byte[] address)
		{
			this.address = address;
		}

		// Token: 0x0600396B RID: 14699 RVA: 0x000C883C File Offset: 0x000C6A3C
		public override int GetHashCode()
		{
			if (this.changed)
			{
				this.changed = false;
				this.hash = 0;
				int num = this.address.Length & -4;
				int i;
				for (i = 0; i < num; i += 4)
				{
					this.hash ^= (int)this.address[i] | ((int)this.address[i + 1] << 8) | ((int)this.address[i + 2] << 16) | ((int)this.address[i + 3] << 24);
				}
				if ((this.address.Length & 3) != 0)
				{
					int num2 = 0;
					int num3 = 0;
					while (i < this.address.Length)
					{
						num2 |= (int)this.address[i] << num3;
						num3 += 8;
						i++;
					}
					this.hash ^= num2;
				}
			}
			return this.hash;
		}

		// Token: 0x0600396C RID: 14700 RVA: 0x000C8904 File Offset: 0x000C6B04
		public override bool Equals(object comparand)
		{
			PhysicalAddress physicalAddress = comparand as PhysicalAddress;
			if (physicalAddress == null)
			{
				return false;
			}
			if (this.address.Length != physicalAddress.address.Length)
			{
				return false;
			}
			for (int i = 0; i < physicalAddress.address.Length; i++)
			{
				if (this.address[i] != physicalAddress.address[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600396D RID: 14701 RVA: 0x000C895C File Offset: 0x000C6B5C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (byte b in this.address)
			{
				int num = (b >> 4) & 15;
				for (int j = 0; j < 2; j++)
				{
					if (num < 10)
					{
						stringBuilder.Append((char)(num + 48));
					}
					else
					{
						stringBuilder.Append((char)(num + 55));
					}
					num = (int)(b & 15);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600396E RID: 14702 RVA: 0x000C89D0 File Offset: 0x000C6BD0
		public byte[] GetAddressBytes()
		{
			byte[] array = new byte[this.address.Length];
			Buffer.BlockCopy(this.address, 0, array, 0, this.address.Length);
			return array;
		}

		// Token: 0x0600396F RID: 14703 RVA: 0x000C8A04 File Offset: 0x000C6C04
		public static PhysicalAddress Parse(string address)
		{
			int num = 0;
			bool flag = false;
			if (address == null)
			{
				return PhysicalAddress.None;
			}
			byte[] array;
			if (address.IndexOf('-') >= 0)
			{
				flag = true;
				array = new byte[(address.Length + 1) / 3];
			}
			else
			{
				if (address.Length % 2 > 0)
				{
					throw new FormatException(SR.GetString("An invalid physical address was specified."));
				}
				array = new byte[address.Length / 2];
			}
			int num2 = 0;
			int i = 0;
			while (i < address.Length)
			{
				int num3 = (int)address[i];
				if (num3 >= 48 && num3 <= 57)
				{
					num3 -= 48;
					goto IL_00C3;
				}
				if (num3 >= 65 && num3 <= 70)
				{
					num3 -= 55;
					goto IL_00C3;
				}
				if (num3 != 45)
				{
					throw new FormatException(SR.GetString("An invalid physical address was specified."));
				}
				if (num != 2)
				{
					throw new FormatException(SR.GetString("An invalid physical address was specified."));
				}
				num = 0;
				IL_0100:
				i++;
				continue;
				IL_00C3:
				if (flag && num >= 2)
				{
					throw new FormatException(SR.GetString("An invalid physical address was specified."));
				}
				if (num % 2 == 0)
				{
					array[num2] = (byte)(num3 << 4);
				}
				else
				{
					byte[] array2 = array;
					int num4 = num2++;
					array2[num4] |= (byte)num3;
				}
				num++;
				goto IL_0100;
			}
			if (num < 2)
			{
				throw new FormatException(SR.GetString("An invalid physical address was specified."));
			}
			return new PhysicalAddress(array);
		}

		// Token: 0x040021A4 RID: 8612
		private byte[] address;

		// Token: 0x040021A5 RID: 8613
		private bool changed = true;

		// Token: 0x040021A6 RID: 8614
		private int hash;

		// Token: 0x040021A7 RID: 8615
		public static readonly PhysicalAddress None = new PhysicalAddress(new byte[0]);
	}
}
