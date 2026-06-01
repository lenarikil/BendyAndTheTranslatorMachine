using System;
using System.Data.Common;
using System.Globalization;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace System.Data.SqlTypes
{
	// Token: 0x02000305 RID: 773
	[XmlSchemaProvider("GetXsdType")]
	[Serializable]
	public struct SqlBinary : INullable, IComparable, IXmlSerializable
	{
		// Token: 0x06002243 RID: 8771 RVA: 0x0009EE33 File Offset: 0x0009D033
		private SqlBinary(bool fNull)
		{
			this._value = null;
		}

		// Token: 0x06002244 RID: 8772 RVA: 0x0009EE3C File Offset: 0x0009D03C
		public SqlBinary(byte[] value)
		{
			if (value == null)
			{
				this._value = null;
				return;
			}
			this._value = new byte[value.Length];
			value.CopyTo(this._value, 0);
		}

		// Token: 0x06002245 RID: 8773 RVA: 0x0009EE64 File Offset: 0x0009D064
		internal SqlBinary(byte[] value, bool ignored)
		{
			this._value = value;
		}

		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x06002246 RID: 8774 RVA: 0x0009EE6D File Offset: 0x0009D06D
		public bool IsNull
		{
			get
			{
				return this._value == null;
			}
		}

		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x06002247 RID: 8775 RVA: 0x0009EE78 File Offset: 0x0009D078
		public byte[] Value
		{
			get
			{
				if (this.IsNull)
				{
					throw new SqlNullValueException();
				}
				byte[] array = new byte[this._value.Length];
				this._value.CopyTo(array, 0);
				return array;
			}
		}

		// Token: 0x1700062D RID: 1581
		public byte this[int index]
		{
			get
			{
				if (this.IsNull)
				{
					throw new SqlNullValueException();
				}
				return this._value[index];
			}
		}

		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x06002249 RID: 8777 RVA: 0x0009EEC7 File Offset: 0x0009D0C7
		public int Length
		{
			get
			{
				if (!this.IsNull)
				{
					return this._value.Length;
				}
				throw new SqlNullValueException();
			}
		}

		// Token: 0x0600224A RID: 8778 RVA: 0x0009EEDF File Offset: 0x0009D0DF
		public static implicit operator SqlBinary(byte[] x)
		{
			return new SqlBinary(x);
		}

		// Token: 0x0600224B RID: 8779 RVA: 0x0009EEE7 File Offset: 0x0009D0E7
		public static explicit operator byte[](SqlBinary x)
		{
			return x.Value;
		}

		// Token: 0x0600224C RID: 8780 RVA: 0x0009EEF0 File Offset: 0x0009D0F0
		public override string ToString()
		{
			if (!this.IsNull)
			{
				return "SqlBinary(" + this._value.Length.ToString(CultureInfo.InvariantCulture) + ")";
			}
			return SQLResource.NullString;
		}

		// Token: 0x0600224D RID: 8781 RVA: 0x0009EF30 File Offset: 0x0009D130
		public static SqlBinary operator +(SqlBinary x, SqlBinary y)
		{
			if (x.IsNull || y.IsNull)
			{
				return SqlBinary.Null;
			}
			byte[] array = new byte[x.Value.Length + y.Value.Length];
			x.Value.CopyTo(array, 0);
			y.Value.CopyTo(array, x.Value.Length);
			return new SqlBinary(array);
		}

		// Token: 0x0600224E RID: 8782 RVA: 0x0009EF98 File Offset: 0x0009D198
		private static EComparison PerformCompareByte(byte[] x, byte[] y)
		{
			int num = ((x.Length < y.Length) ? x.Length : y.Length);
			int i = 0;
			while (i < num)
			{
				if (x[i] != y[i])
				{
					if (x[i] < y[i])
					{
						return EComparison.LT;
					}
					return EComparison.GT;
				}
				else
				{
					i++;
				}
			}
			if (x.Length == y.Length)
			{
				return EComparison.EQ;
			}
			byte b = 0;
			if (x.Length < y.Length)
			{
				for (i = num; i < y.Length; i++)
				{
					if (y[i] != b)
					{
						return EComparison.LT;
					}
				}
			}
			else
			{
				for (i = num; i < x.Length; i++)
				{
					if (x[i] != b)
					{
						return EComparison.GT;
					}
				}
			}
			return EComparison.EQ;
		}

		// Token: 0x0600224F RID: 8783 RVA: 0x0009F019 File Offset: 0x0009D219
		public static explicit operator SqlBinary(SqlGuid x)
		{
			if (!x.IsNull)
			{
				return new SqlBinary(x.ToByteArray());
			}
			return SqlBinary.Null;
		}

		// Token: 0x06002250 RID: 8784 RVA: 0x0009F036 File Offset: 0x0009D236
		public static SqlBoolean operator ==(SqlBinary x, SqlBinary y)
		{
			if (x.IsNull || y.IsNull)
			{
				return SqlBoolean.Null;
			}
			return new SqlBoolean(SqlBinary.PerformCompareByte(x.Value, y.Value) == EComparison.EQ);
		}

		// Token: 0x06002251 RID: 8785 RVA: 0x0009F06B File Offset: 0x0009D26B
		public static SqlBoolean operator !=(SqlBinary x, SqlBinary y)
		{
			return !(x == y);
		}

		// Token: 0x06002252 RID: 8786 RVA: 0x0009F079 File Offset: 0x0009D279
		public static SqlBoolean operator <(SqlBinary x, SqlBinary y)
		{
			if (x.IsNull || y.IsNull)
			{
				return SqlBoolean.Null;
			}
			return new SqlBoolean(SqlBinary.PerformCompareByte(x.Value, y.Value) == EComparison.LT);
		}

		// Token: 0x06002253 RID: 8787 RVA: 0x0009F0AE File Offset: 0x0009D2AE
		public static SqlBoolean operator >(SqlBinary x, SqlBinary y)
		{
			if (x.IsNull || y.IsNull)
			{
				return SqlBoolean.Null;
			}
			return new SqlBoolean(SqlBinary.PerformCompareByte(x.Value, y.Value) == EComparison.GT);
		}

		// Token: 0x06002254 RID: 8788 RVA: 0x0009F0E4 File Offset: 0x0009D2E4
		public static SqlBoolean operator <=(SqlBinary x, SqlBinary y)
		{
			if (x.IsNull || y.IsNull)
			{
				return SqlBoolean.Null;
			}
			EComparison ecomparison = SqlBinary.PerformCompareByte(x.Value, y.Value);
			return new SqlBoolean(ecomparison == EComparison.LT || ecomparison == EComparison.EQ);
		}

		// Token: 0x06002255 RID: 8789 RVA: 0x0009F12C File Offset: 0x0009D32C
		public static SqlBoolean operator >=(SqlBinary x, SqlBinary y)
		{
			if (x.IsNull || y.IsNull)
			{
				return SqlBoolean.Null;
			}
			EComparison ecomparison = SqlBinary.PerformCompareByte(x.Value, y.Value);
			return new SqlBoolean(ecomparison == EComparison.GT || ecomparison == EComparison.EQ);
		}

		// Token: 0x06002256 RID: 8790 RVA: 0x0009F175 File Offset: 0x0009D375
		public static SqlBinary Add(SqlBinary x, SqlBinary y)
		{
			return x + y;
		}

		// Token: 0x06002257 RID: 8791 RVA: 0x0009F175 File Offset: 0x0009D375
		public static SqlBinary Concat(SqlBinary x, SqlBinary y)
		{
			return x + y;
		}

		// Token: 0x06002258 RID: 8792 RVA: 0x0009F17E File Offset: 0x0009D37E
		public static SqlBoolean Equals(SqlBinary x, SqlBinary y)
		{
			return x == y;
		}

		// Token: 0x06002259 RID: 8793 RVA: 0x0009F187 File Offset: 0x0009D387
		public static SqlBoolean NotEquals(SqlBinary x, SqlBinary y)
		{
			return x != y;
		}

		// Token: 0x0600225A RID: 8794 RVA: 0x0009F190 File Offset: 0x0009D390
		public static SqlBoolean LessThan(SqlBinary x, SqlBinary y)
		{
			return x < y;
		}

		// Token: 0x0600225B RID: 8795 RVA: 0x0009F199 File Offset: 0x0009D399
		public static SqlBoolean GreaterThan(SqlBinary x, SqlBinary y)
		{
			return x > y;
		}

		// Token: 0x0600225C RID: 8796 RVA: 0x0009F1A2 File Offset: 0x0009D3A2
		public static SqlBoolean LessThanOrEqual(SqlBinary x, SqlBinary y)
		{
			return x <= y;
		}

		// Token: 0x0600225D RID: 8797 RVA: 0x0009F1AB File Offset: 0x0009D3AB
		public static SqlBoolean GreaterThanOrEqual(SqlBinary x, SqlBinary y)
		{
			return x >= y;
		}

		// Token: 0x0600225E RID: 8798 RVA: 0x0009F1B4 File Offset: 0x0009D3B4
		public SqlGuid ToSqlGuid()
		{
			return (SqlGuid)this;
		}

		// Token: 0x0600225F RID: 8799 RVA: 0x0009F1C4 File Offset: 0x0009D3C4
		public int CompareTo(object value)
		{
			if (value is SqlBinary)
			{
				SqlBinary sqlBinary = (SqlBinary)value;
				return this.CompareTo(sqlBinary);
			}
			throw ADP.WrongType(value.GetType(), typeof(SqlBinary));
		}

		// Token: 0x06002260 RID: 8800 RVA: 0x0009F200 File Offset: 0x0009D400
		public int CompareTo(SqlBinary value)
		{
			if (this.IsNull)
			{
				if (!value.IsNull)
				{
					return -1;
				}
				return 0;
			}
			else
			{
				if (value.IsNull)
				{
					return 1;
				}
				if (this < value)
				{
					return -1;
				}
				if (this > value)
				{
					return 1;
				}
				return 0;
			}
		}

		// Token: 0x06002261 RID: 8801 RVA: 0x0009F258 File Offset: 0x0009D458
		public override bool Equals(object value)
		{
			if (!(value is SqlBinary))
			{
				return false;
			}
			SqlBinary sqlBinary = (SqlBinary)value;
			if (sqlBinary.IsNull || this.IsNull)
			{
				return sqlBinary.IsNull && this.IsNull;
			}
			return (this == sqlBinary).Value;
		}

		// Token: 0x06002262 RID: 8802 RVA: 0x0009F2B0 File Offset: 0x0009D4B0
		internal static int HashByteArray(byte[] rgbValue, int length)
		{
			if (length <= 0)
			{
				return 0;
			}
			int num = 0;
			for (int i = 0; i < length; i++)
			{
				int num2 = (num >> 28) & 255;
				num <<= 4;
				num = num ^ (int)rgbValue[i] ^ num2;
			}
			return num;
		}

		// Token: 0x06002263 RID: 8803 RVA: 0x0009F2EC File Offset: 0x0009D4EC
		public override int GetHashCode()
		{
			if (this.IsNull)
			{
				return 0;
			}
			int num = this._value.Length;
			while (num > 0 && this._value[num - 1] == 0)
			{
				num--;
			}
			return SqlBinary.HashByteArray(this._value, num);
		}

		// Token: 0x06002264 RID: 8804 RVA: 0x00003E32 File Offset: 0x00002032
		XmlSchema IXmlSerializable.GetSchema()
		{
			return null;
		}

		// Token: 0x06002265 RID: 8805 RVA: 0x0009F330 File Offset: 0x0009D530
		void IXmlSerializable.ReadXml(XmlReader reader)
		{
			string attribute = reader.GetAttribute("nil", "http://www.w3.org/2001/XMLSchema-instance");
			if (attribute != null && XmlConvert.ToBoolean(attribute))
			{
				reader.ReadElementString();
				this._value = null;
				return;
			}
			string text = reader.ReadElementString();
			if (text == null)
			{
				this._value = Array.Empty<byte>();
				return;
			}
			text = text.Trim();
			if (text.Length == 0)
			{
				this._value = Array.Empty<byte>();
				return;
			}
			this._value = Convert.FromBase64String(text);
		}

		// Token: 0x06002266 RID: 8806 RVA: 0x0009F3A5 File Offset: 0x0009D5A5
		void IXmlSerializable.WriteXml(XmlWriter writer)
		{
			if (this.IsNull)
			{
				writer.WriteAttributeString("xsi", "nil", "http://www.w3.org/2001/XMLSchema-instance", "true");
				return;
			}
			writer.WriteString(Convert.ToBase64String(this._value));
		}

		// Token: 0x06002267 RID: 8807 RVA: 0x0009F3DB File Offset: 0x0009D5DB
		public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet)
		{
			return new XmlQualifiedName("base64Binary", "http://www.w3.org/2001/XMLSchema");
		}

		// Token: 0x04001822 RID: 6178
		private byte[] _value;

		// Token: 0x04001823 RID: 6179
		public static readonly SqlBinary Null = new SqlBinary(true);
	}
}
