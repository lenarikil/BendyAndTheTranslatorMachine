using System;
using System.Collections.Generic;

namespace ProBuilder2.Common
{
	// Token: 0x0200002A RID: 42
	[Serializable]
	public class pb_IntArray
	{
		// Token: 0x060000C8 RID: 200 RVA: 0x000109B6 File Offset: 0x0000EDB6
		public pb_IntArray(int[] intArray)
		{
			this.array = intArray;
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x000109C5 File Offset: 0x0000EDC5
		public pb_IntArray(pb_IntArray intArray)
		{
			this.array = intArray.array;
		}

		// Token: 0x060000CA RID: 202 RVA: 0x000109D9 File Offset: 0x0000EDD9
		public List<int> ToList()
		{
			return new List<int>(this.array);
		}

		// Token: 0x17000015 RID: 21
		public int this[int i]
		{
			get
			{
				return this.array[i];
			}
			set
			{
				this.array[i] = value;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060000CD RID: 205 RVA: 0x000109FB File Offset: 0x0000EDFB
		public int Length
		{
			get
			{
				return this.array.Length;
			}
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00010A05 File Offset: 0x0000EE05
		public static implicit operator int[](pb_IntArray intArr)
		{
			return intArr.array;
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00010A0D File Offset: 0x0000EE0D
		public static explicit operator pb_IntArray(int[] arr)
		{
			return new pb_IntArray(arr);
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00010A15 File Offset: 0x0000EE15
		public override string ToString()
		{
			return this.array.ToString<int>(",");
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00010A27 File Offset: 0x0000EE27
		public bool IsEmpty()
		{
			return this.array == null || this.array.Length < 1;
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00010A44 File Offset: 0x0000EE44
		public static void RemoveEmptyOrNull(ref pb_IntArray[] val)
		{
			List<pb_IntArray> list = new List<pb_IntArray>();
			foreach (pb_IntArray pb_IntArray in val)
			{
				if (pb_IntArray != null && !pb_IntArray.IsEmpty())
				{
					list.Add(pb_IntArray);
				}
			}
			val = list.ToArray();
		}

		// Token: 0x04000110 RID: 272
		public int[] array;
	}
}
