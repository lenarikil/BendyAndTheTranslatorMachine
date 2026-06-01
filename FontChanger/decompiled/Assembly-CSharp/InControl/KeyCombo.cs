using System;
using System.Collections.Generic;
using System.IO;

namespace InControl
{
	// Token: 0x020002EF RID: 751
	public struct KeyCombo
	{
		// Token: 0x06002023 RID: 8227 RVA: 0x000B3BB0 File Offset: 0x000B1DB0
		public KeyCombo(params Key[] keys)
		{
			this.includeData = 0UL;
			this.includeSize = 0;
			this.excludeData = 0UL;
			this.excludeSize = 0;
			for (int i = 0; i < keys.Length; i++)
			{
				this.AddInclude(keys[i]);
			}
		}

		// Token: 0x06002024 RID: 8228 RVA: 0x000B3BF2 File Offset: 0x000B1DF2
		private void AddIncludeInt(int key)
		{
			if (this.includeSize == 8)
			{
				return;
			}
			this.includeData |= (ulong)((ulong)((long)key & 255L) << this.includeSize * 8);
			this.includeSize++;
		}

		// Token: 0x06002025 RID: 8229 RVA: 0x000B3C2E File Offset: 0x000B1E2E
		private int GetIncludeInt(int index)
		{
			return (int)((this.includeData >> index * 8) & 255UL);
		}

		// Token: 0x06002026 RID: 8230 RVA: 0x000B3C45 File Offset: 0x000B1E45
		[Obsolete("Use KeyCombo.AddInclude instead.")]
		public void Add(Key key)
		{
			this.AddInclude(key);
		}

		// Token: 0x06002027 RID: 8231 RVA: 0x000B3C4E File Offset: 0x000B1E4E
		[Obsolete("Use KeyCombo.GetInclude instead.")]
		public Key Get(int index)
		{
			return this.GetInclude(index);
		}

		// Token: 0x06002028 RID: 8232 RVA: 0x000B3C57 File Offset: 0x000B1E57
		public void AddInclude(Key key)
		{
			this.AddIncludeInt((int)key);
		}

		// Token: 0x06002029 RID: 8233 RVA: 0x000B3C60 File Offset: 0x000B1E60
		public Key GetInclude(int index)
		{
			if (index < 0 || index >= this.includeSize)
			{
				throw new IndexOutOfRangeException("Index " + index.ToString() + " is out of the range 0.." + this.includeSize.ToString());
			}
			return (Key)this.GetIncludeInt(index);
		}

		// Token: 0x0600202A RID: 8234 RVA: 0x000B3C9D File Offset: 0x000B1E9D
		private void AddExcludeInt(int key)
		{
			if (this.excludeSize == 8)
			{
				return;
			}
			this.excludeData |= (ulong)((ulong)((long)key & 255L) << this.excludeSize * 8);
			this.excludeSize++;
		}

		// Token: 0x0600202B RID: 8235 RVA: 0x000B3CD9 File Offset: 0x000B1ED9
		private int GetExcludeInt(int index)
		{
			return (int)((this.excludeData >> index * 8) & 255UL);
		}

		// Token: 0x0600202C RID: 8236 RVA: 0x000B3CF0 File Offset: 0x000B1EF0
		public void AddExclude(Key key)
		{
			this.AddExcludeInt((int)key);
		}

		// Token: 0x0600202D RID: 8237 RVA: 0x000B3CF9 File Offset: 0x000B1EF9
		public Key GetExclude(int index)
		{
			if (index < 0 || index >= this.excludeSize)
			{
				throw new IndexOutOfRangeException("Index " + index.ToString() + " is out of the range 0.." + this.excludeSize.ToString());
			}
			return (Key)this.GetExcludeInt(index);
		}

		// Token: 0x0600202E RID: 8238 RVA: 0x000B3D36 File Offset: 0x000B1F36
		public static KeyCombo With(params Key[] keys)
		{
			return new KeyCombo(keys);
		}

		// Token: 0x0600202F RID: 8239 RVA: 0x000B3D40 File Offset: 0x000B1F40
		public KeyCombo AndNot(params Key[] keys)
		{
			for (int i = 0; i < keys.Length; i++)
			{
				this.AddExclude(keys[i]);
			}
			return this;
		}

		// Token: 0x06002030 RID: 8240 RVA: 0x000B3D6A File Offset: 0x000B1F6A
		public void Clear()
		{
			this.includeData = 0UL;
			this.includeSize = 0;
			this.excludeData = 0UL;
			this.excludeSize = 0;
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06002031 RID: 8241 RVA: 0x000B3D8A File Offset: 0x000B1F8A
		[Obsolete("Use KeyCombo.IncludeCount instead.")]
		public int Count
		{
			get
			{
				return this.includeSize;
			}
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06002032 RID: 8242 RVA: 0x000B3D92 File Offset: 0x000B1F92
		public int IncludeCount
		{
			get
			{
				return this.includeSize;
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06002033 RID: 8243 RVA: 0x000B3D9A File Offset: 0x000B1F9A
		public int ExcludeCount
		{
			get
			{
				return this.excludeSize;
			}
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06002034 RID: 8244 RVA: 0x000B3DA4 File Offset: 0x000B1FA4
		public bool IsPressed
		{
			get
			{
				if (this.includeSize == 0)
				{
					return false;
				}
				bool flag = true;
				for (int i = 0; i < this.includeSize; i++)
				{
					int includeInt = this.GetIncludeInt(i);
					flag = flag && KeyInfo.KeyList[includeInt].IsPressed;
				}
				for (int j = 0; j < this.excludeSize; j++)
				{
					int excludeInt = this.GetExcludeInt(j);
					if (KeyInfo.KeyList[excludeInt].IsPressed)
					{
						return false;
					}
				}
				return flag;
			}
		}

		// Token: 0x06002035 RID: 8245 RVA: 0x000B3E20 File Offset: 0x000B2020
		public static KeyCombo Detect(bool modifiersAsKeys)
		{
			KeyCombo keyCombo = default(KeyCombo);
			if (modifiersAsKeys)
			{
				for (int i = 5; i < 13; i++)
				{
					if (KeyInfo.KeyList[i].IsPressed)
					{
						keyCombo.AddIncludeInt(i);
						return keyCombo;
					}
				}
			}
			else
			{
				for (int j = 1; j < 5; j++)
				{
					if (KeyInfo.KeyList[j].IsPressed)
					{
						keyCombo.AddIncludeInt(j);
					}
				}
			}
			for (int k = 13; k < KeyInfo.KeyList.Length; k++)
			{
				if (KeyInfo.KeyList[k].IsPressed)
				{
					keyCombo.AddIncludeInt(k);
					return keyCombo;
				}
			}
			keyCombo.Clear();
			return keyCombo;
		}

		// Token: 0x06002036 RID: 8246 RVA: 0x000B3EC0 File Offset: 0x000B20C0
		public override string ToString()
		{
			string text;
			if (!KeyCombo.cachedStrings.TryGetValue(this.includeData, out text))
			{
				text = "";
				for (int i = 0; i < this.includeSize; i++)
				{
					if (i != 0)
					{
						text += " ";
					}
					int includeInt = this.GetIncludeInt(i);
					text += KeyInfo.KeyList[includeInt].Name;
				}
			}
			return text;
		}

		// Token: 0x06002037 RID: 8247 RVA: 0x000B3F27 File Offset: 0x000B2127
		public static bool operator ==(KeyCombo a, KeyCombo b)
		{
			return a.includeData == b.includeData && a.excludeData == b.excludeData;
		}

		// Token: 0x06002038 RID: 8248 RVA: 0x000B3F47 File Offset: 0x000B2147
		public static bool operator !=(KeyCombo a, KeyCombo b)
		{
			return a.includeData != b.includeData || a.excludeData != b.excludeData;
		}

		// Token: 0x06002039 RID: 8249 RVA: 0x000B3F6C File Offset: 0x000B216C
		public override bool Equals(object other)
		{
			if (other is KeyCombo)
			{
				KeyCombo keyCombo = (KeyCombo)other;
				return this.includeData == keyCombo.includeData && this.excludeData == keyCombo.excludeData;
			}
			return false;
		}

		// Token: 0x0600203A RID: 8250 RVA: 0x000B3FA8 File Offset: 0x000B21A8
		public override int GetHashCode()
		{
			return (17 * 31 + this.includeData.GetHashCode()) * 31 + this.excludeData.GetHashCode();
		}

		// Token: 0x0600203B RID: 8251 RVA: 0x000B3FCC File Offset: 0x000B21CC
		internal void Load(BinaryReader reader, ushort dataFormatVersion)
		{
			if (dataFormatVersion == 1)
			{
				this.includeSize = reader.ReadInt32();
				this.includeData = reader.ReadUInt64();
				return;
			}
			if (dataFormatVersion == 2)
			{
				this.includeSize = reader.ReadInt32();
				this.includeData = reader.ReadUInt64();
				this.excludeSize = reader.ReadInt32();
				this.excludeData = reader.ReadUInt64();
				return;
			}
			throw new InControlException("Unknown data format version: " + dataFormatVersion.ToString());
		}

		// Token: 0x0600203C RID: 8252 RVA: 0x000B4041 File Offset: 0x000B2241
		internal void Save(BinaryWriter writer)
		{
			writer.Write(this.includeSize);
			writer.Write(this.includeData);
			writer.Write(this.excludeSize);
			writer.Write(this.excludeData);
		}

		// Token: 0x04001B78 RID: 7032
		private int includeSize;

		// Token: 0x04001B79 RID: 7033
		private ulong includeData;

		// Token: 0x04001B7A RID: 7034
		private int excludeSize;

		// Token: 0x04001B7B RID: 7035
		private ulong excludeData;

		// Token: 0x04001B7C RID: 7036
		private static Dictionary<ulong, string> cachedStrings = new Dictionary<ulong, string>();
	}
}
