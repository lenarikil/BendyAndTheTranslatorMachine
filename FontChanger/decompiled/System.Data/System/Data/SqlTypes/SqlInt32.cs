using System;
using System.Data.Common;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace System.Data.SqlTypes
{
	// Token: 0x02000312 RID: 786
	[XmlSchemaProvider("GetXsdType")]
	[Serializable]
	public struct SqlInt32 : INullable, IComparable, IXmlSerializable
	{
		// Token: 0x0600248A RID: 9354 RVA: 0x000A65CB File Offset: 0x000A47CB
		private SqlInt32(bool fNull)
		{
			this.m_fNotNull = false;
			this.m_value = 0;
		}

		// Token: 0x0600248B RID: 9355 RVA: 0x000A65DB File Offset: 0x000A47DB
		public SqlInt32(int value)
		{
			this.m_value = value;
			this.m_fNotNull = true;
		}

		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x0600248C RID: 9356 RVA: 0x000A65EB File Offset: 0x000A47EB
		public bool IsNull
		{
			get
			{
				return !this.m_fNotNull;
			}
		}

		// Token: 0x17000662 RID: 1634
		// (get) Token: 0x0600248D RID: 9357 RVA: 0x000A65F6 File Offset: 0x000A47F6
		public int Value
		{
			get
			{
				if (this.IsNull)
				{
					throw new SqlNullValueException();
				}
				return this.m_value;
			}
		}

		// Token: 0x0600248E RID: 9358 RVA: 0x000A660C File Offset: 0x000A480C
		public static implicit operator SqlInt32(int x)
		{
			return new SqlInt32(x);
		}

		// Token: 0x0600248F RID: 9359 RVA: 0x000A6614 File Offset: 0x000A4814
		public static explicit operator int(SqlInt32 x)
		{
			return x.Value;
		}

		// Token: 0x06002490 RID: 9360 RVA: 0x000A661D File Offset: 0x000A481D
		public override string ToString()
		{
			if (!this.IsNull)
			{
				return this.m_value.ToString(null);
			}
			return SQLResource.NullString;
		}

		// Token: 0x06002491 RID: 9361 RVA: 0x000A6639 File Offset: 0x000A4839
		public static SqlInt32 Parse(string s)
		{
			if (s == SQLResource.NullString)
			{
				return SqlInt32.Null;
			}
			return new SqlInt32(int.Parse(s, null));
		}

		// Token: 0x06002492 RID: 9362 RVA: 0x000A665A File Offset: 0x000A485A
		public static SqlInt32 operator -(SqlInt32 x)
		{
			if (!x.IsNull)
			{
				return new SqlInt32(-x.m_value);
			}
			return SqlInt32.Null;
		}

		// Token: 0x06002493 RID: 9363 RVA: 0x000A6677 File Offset: 0x000A4877
		public static SqlInt32 operator ~(SqlInt32 x)
		{
			if (!x.IsNull)
			{
				return new SqlInt32(~x.m_value);
			}
			return SqlInt32.Null;
		}

		// Token: 0x06002494 RID: 9364 RVA: 0x000A6694 File Offset: 0x000A4894
		public static SqlInt32 operator +(SqlInt32 x, SqlInt32 y)
		{
			if (x.IsNull || y.IsNull)
			{
				return SqlInt32.Null;
			}
			int num = x.m_value + y.m_value;
			if (SqlInt32.SameSignInt(x.m_value, y.m_value) && !SqlInt32.SameSignInt(x.m_value, num))
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			return new SqlInt32(num);
		}

		// Token: 0x06002495 RID: 9365 RVA: 0x000A66FC File Offset: 0x000A48FC
		public static SqlInt32 operator -(SqlInt32 x, SqlInt32 y)
		{
			if (x.IsNull || y.IsNull)
			{
				return SqlInt32.Null;
			}
			int num = x.m_value - y.m_value;
			if (!SqlInt32.SameSignInt(x.m_value, y.m_value) && SqlInt32.SameSignInt(y.m_value, num))
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			return new SqlInt32(num);
		}

		// Token: 0x06002496 RID: 9366 RVA: 0x000A6764 File Offset: 0x000A4964
		public static SqlInt32 operator *(SqlInt32 x, SqlInt32 y)
		{
			if (x.IsNull || y.IsNull)
			{
				return SqlInt32.Null;
			}
			long num = (long)x.m_value * (long)y.m_value;
			long num2 = num & SqlInt32.s_lBitNotIntMax;
			if (num2 != 0L && num2 != SqlInt32.s_lBitNotIntMax)
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			return new SqlInt32((int)num);
		}

		// Token: 0x06002497 RID: 9367 RVA: 0x000A67C0 File Offset: 0x000A49C0
		public static SqlInt32 operator /(SqlInt32 x, SqlInt32 y)
		{
			if (x.IsNull || y.IsNull)
			{
				return SqlInt32.Null;
			}
			if (y.m_value == 0)
			{
				throw new DivideByZeroException(SQLResource.DivideByZeroMessage);
			}
			if ((long)x.m_value == SqlInt32.s_iIntMin && y.m_value == -1)
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			return new SqlInt32(x.m_value / y.m_value);
		}

		// Token: 0x06002498 RID: 9368 RVA: 0x000A682C File Offset: 0x000A4A2C
		public static SqlInt32 operator %(SqlInt32 x, SqlInt32 y)
		{
			if (x.IsNull || y.IsNull)
			{
				return SqlInt32.Null;
			}
			if (y.m_value == 0)
			{
				throw new DivideByZeroException(SQLResource.DivideByZeroMessage);
			}
			if ((long)x.m_value == SqlInt32.s_iIntMin && y.m_value == -1)
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			return new SqlInt32(x.m_value % y.m_value);
		}

		// Token: 0x06002499 RID: 9369 RVA: 0x000A6898 File Offset: 0x000A4A98
		public static SqlInt32 operator &(SqlInt32 x, SqlInt32 y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlInt32(x.m_value & y.m_value);
			}
			return SqlInt32.Null;
		}

		// Token: 0x0600249A RID: 9370 RVA: 0x000A68C4 File Offset: 0x000A4AC4
		public static SqlInt32 operator |(SqlInt32 x, SqlInt32 y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlInt32(x.m_value | y.m_value);
			}
			return SqlInt32.Null;
		}

		// Token: 0x0600249B RID: 9371 RVA: 0x000A68F0 File Offset: 0x000A4AF0
		public static SqlInt32 operator ^(SqlInt32 x, SqlInt32 y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlInt32(x.m_value ^ y.m_value);
			}
			return SqlInt32.Null;
		}

		// Token: 0x0600249C RID: 9372 RVA: 0x000A691C File Offset: 0x000A4B1C
		public static explicit operator SqlInt32(SqlBoolean x)
		{
			if (!x.IsNull)
			{
				return new SqlInt32((int)x.ByteValue);
			}
			return SqlInt32.Null;
		}

		// Token: 0x0600249D RID: 9373 RVA: 0x000A6939 File Offset: 0x000A4B39
		public static implicit operator SqlInt32(SqlByte x)
		{
			if (!x.IsNull)
			{
				return new SqlInt32((int)x.Value);
			}
			return SqlInt32.Null;
		}

		// Token: 0x0600249E RID: 9374 RVA: 0x000A6956 File Offset: 0x000A4B56
		public static implicit operator SqlInt32(SqlInt16 x)
		{
			if (!x.IsNull)
			{
				return new SqlInt32((int)x.Value);
			}
			return SqlInt32.Null;
		}

		// Token: 0x0600249F RID: 9375 RVA: 0x000A6974 File Offset: 0x000A4B74
		public static explicit operator SqlInt32(SqlInt64 x)
		{
			if (x.IsNull)
			{
				return SqlInt32.Null;
			}
			long value = x.Value;
			if (value > 2147483647L || value < -2147483648L)
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			return new SqlInt32((int)value);
		}

		// Token: 0x060024A0 RID: 9376 RVA: 0x000A69BC File Offset: 0x000A4BBC
		public static explicit operator SqlInt32(SqlSingle x)
		{
			if (x.IsNull)
			{
				return SqlInt32.Null;
			}
			float value = x.Value;
			if (value > 2.1474836E+09f || value < -2.1474836E+09f)
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			return new SqlInt32((int)value);
		}

		// Token: 0x060024A1 RID: 9377 RVA: 0x000A6A04 File Offset: 0x000A4C04
		public static explicit operator SqlInt32(SqlDouble x)
		{
			if (x.IsNull)
			{
				return SqlInt32.Null;
			}
			double value = x.Value;
			if (value > 2147483647.0 || value < -2147483648.0)
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			return new SqlInt32((int)value);
		}

		// Token: 0x060024A2 RID: 9378 RVA: 0x000A6A52 File Offset: 0x000A4C52
		public static explicit operator SqlInt32(SqlMoney x)
		{
			if (!x.IsNull)
			{
				return new SqlInt32(x.ToInt32());
			}
			return SqlInt32.Null;
		}

		// Token: 0x060024A3 RID: 9379 RVA: 0x000A6A70 File Offset: 0x000A4C70
		public static explicit operator SqlInt32(SqlDecimal x)
		{
			if (x.IsNull)
			{
				return SqlInt32.Null;
			}
			x.AdjustScale((int)(-(int)x.Scale), true);
			long num = (long)((ulong)x._data1);
			if (!x.IsPositive)
			{
				num = -num;
			}
			if (x._bLen > 1 || num > 2147483647L || num < -2147483648L)
			{
				throw new OverflowException(SQLResource.ConversionOverflowMessage);
			}
			return new SqlInt32((int)num);
		}

		// Token: 0x060024A4 RID: 9380 RVA: 0x000A6ADD File Offset: 0x000A4CDD
		public static explicit operator SqlInt32(SqlString x)
		{
			if (!x.IsNull)
			{
				return new SqlInt32(int.Parse(x.Value, null));
			}
			return SqlInt32.Null;
		}

		// Token: 0x060024A5 RID: 9381 RVA: 0x000A6B00 File Offset: 0x000A4D00
		private static bool SameSignInt(int x, int y)
		{
			return ((long)(x ^ y) & (long)((ulong)int.MinValue)) == 0L;
		}

		// Token: 0x060024A6 RID: 9382 RVA: 0x000A6B11 File Offset: 0x000A4D11
		public static SqlBoolean operator ==(SqlInt32 x, SqlInt32 y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(x.m_value == y.m_value);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x060024A7 RID: 9383 RVA: 0x000A6B3E File Offset: 0x000A4D3E
		public static SqlBoolean operator !=(SqlInt32 x, SqlInt32 y)
		{
			return !(x == y);
		}

		// Token: 0x060024A8 RID: 9384 RVA: 0x000A6B4C File Offset: 0x000A4D4C
		public static SqlBoolean operator <(SqlInt32 x, SqlInt32 y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(x.m_value < y.m_value);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x060024A9 RID: 9385 RVA: 0x000A6B79 File Offset: 0x000A4D79
		public static SqlBoolean operator >(SqlInt32 x, SqlInt32 y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(x.m_value > y.m_value);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x060024AA RID: 9386 RVA: 0x000A6BA6 File Offset: 0x000A4DA6
		public static SqlBoolean operator <=(SqlInt32 x, SqlInt32 y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(x.m_value <= y.m_value);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x060024AB RID: 9387 RVA: 0x000A6BD6 File Offset: 0x000A4DD6
		public static SqlBoolean operator >=(SqlInt32 x, SqlInt32 y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(x.m_value >= y.m_value);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x060024AC RID: 9388 RVA: 0x000A6C06 File Offset: 0x000A4E06
		public static SqlInt32 OnesComplement(SqlInt32 x)
		{
			return ~x;
		}

		// Token: 0x060024AD RID: 9389 RVA: 0x000A6C0E File Offset: 0x000A4E0E
		public static SqlInt32 Add(SqlInt32 x, SqlInt32 y)
		{
			return x + y;
		}

		// Token: 0x060024AE RID: 9390 RVA: 0x000A6C17 File Offset: 0x000A4E17
		public static SqlInt32 Subtract(SqlInt32 x, SqlInt32 y)
		{
			return x - y;
		}

		// Token: 0x060024AF RID: 9391 RVA: 0x000A6C20 File Offset: 0x000A4E20
		public static SqlInt32 Multiply(SqlInt32 x, SqlInt32 y)
		{
			return x * y;
		}

		// Token: 0x060024B0 RID: 9392 RVA: 0x000A6C29 File Offset: 0x000A4E29
		public static SqlInt32 Divide(SqlInt32 x, SqlInt32 y)
		{
			return x / y;
		}

		// Token: 0x060024B1 RID: 9393 RVA: 0x000A6C32 File Offset: 0x000A4E32
		public static SqlInt32 Mod(SqlInt32 x, SqlInt32 y)
		{
			return x % y;
		}

		// Token: 0x060024B2 RID: 9394 RVA: 0x000A6C32 File Offset: 0x000A4E32
		public static SqlInt32 Modulus(SqlInt32 x, SqlInt32 y)
		{
			return x % y;
		}

		// Token: 0x060024B3 RID: 9395 RVA: 0x000A6C3B File Offset: 0x000A4E3B
		public static SqlInt32 BitwiseAnd(SqlInt32 x, SqlInt32 y)
		{
			return x & y;
		}

		// Token: 0x060024B4 RID: 9396 RVA: 0x000A6C44 File Offset: 0x000A4E44
		public static SqlInt32 BitwiseOr(SqlInt32 x, SqlInt32 y)
		{
			return x | y;
		}

		// Token: 0x060024B5 RID: 9397 RVA: 0x000A6C4D File Offset: 0x000A4E4D
		public static SqlInt32 Xor(SqlInt32 x, SqlInt32 y)
		{
			return x ^ y;
		}

		// Token: 0x060024B6 RID: 9398 RVA: 0x000A6C56 File Offset: 0x000A4E56
		public static SqlBoolean Equals(SqlInt32 x, SqlInt32 y)
		{
			return x == y;
		}

		// Token: 0x060024B7 RID: 9399 RVA: 0x000A6C5F File Offset: 0x000A4E5F
		public static SqlBoolean NotEquals(SqlInt32 x, SqlInt32 y)
		{
			return x != y;
		}

		// Token: 0x060024B8 RID: 9400 RVA: 0x000A6C68 File Offset: 0x000A4E68
		public static SqlBoolean LessThan(SqlInt32 x, SqlInt32 y)
		{
			return x < y;
		}

		// Token: 0x060024B9 RID: 9401 RVA: 0x000A6C71 File Offset: 0x000A4E71
		public static SqlBoolean GreaterThan(SqlInt32 x, SqlInt32 y)
		{
			return x > y;
		}

		// Token: 0x060024BA RID: 9402 RVA: 0x000A6C7A File Offset: 0x000A4E7A
		public static SqlBoolean LessThanOrEqual(SqlInt32 x, SqlInt32 y)
		{
			return x <= y;
		}

		// Token: 0x060024BB RID: 9403 RVA: 0x000A6C83 File Offset: 0x000A4E83
		public static SqlBoolean GreaterThanOrEqual(SqlInt32 x, SqlInt32 y)
		{
			return x >= y;
		}

		// Token: 0x060024BC RID: 9404 RVA: 0x000A6C8C File Offset: 0x000A4E8C
		public SqlBoolean ToSqlBoolean()
		{
			return (SqlBoolean)this;
		}

		// Token: 0x060024BD RID: 9405 RVA: 0x000A6C99 File Offset: 0x000A4E99
		public SqlByte ToSqlByte()
		{
			return (SqlByte)this;
		}

		// Token: 0x060024BE RID: 9406 RVA: 0x000A6CA6 File Offset: 0x000A4EA6
		public SqlDouble ToSqlDouble()
		{
			return this;
		}

		// Token: 0x060024BF RID: 9407 RVA: 0x000A6CB3 File Offset: 0x000A4EB3
		public SqlInt16 ToSqlInt16()
		{
			return (SqlInt16)this;
		}

		// Token: 0x060024C0 RID: 9408 RVA: 0x000A6CC0 File Offset: 0x000A4EC0
		public SqlInt64 ToSqlInt64()
		{
			return this;
		}

		// Token: 0x060024C1 RID: 9409 RVA: 0x000A6CCD File Offset: 0x000A4ECD
		public SqlMoney ToSqlMoney()
		{
			return this;
		}

		// Token: 0x060024C2 RID: 9410 RVA: 0x000A6CDA File Offset: 0x000A4EDA
		public SqlDecimal ToSqlDecimal()
		{
			return this;
		}

		// Token: 0x060024C3 RID: 9411 RVA: 0x000A6CE7 File Offset: 0x000A4EE7
		public SqlSingle ToSqlSingle()
		{
			return this;
		}

		// Token: 0x060024C4 RID: 9412 RVA: 0x000A6CF4 File Offset: 0x000A4EF4
		public SqlString ToSqlString()
		{
			return (SqlString)this;
		}

		// Token: 0x060024C5 RID: 9413 RVA: 0x000A6D04 File Offset: 0x000A4F04
		public int CompareTo(object value)
		{
			if (value is SqlInt32)
			{
				SqlInt32 sqlInt = (SqlInt32)value;
				return this.CompareTo(sqlInt);
			}
			throw ADP.WrongType(value.GetType(), typeof(SqlInt32));
		}

		// Token: 0x060024C6 RID: 9414 RVA: 0x000A6D40 File Offset: 0x000A4F40
		public int CompareTo(SqlInt32 value)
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

		// Token: 0x060024C7 RID: 9415 RVA: 0x000A6D98 File Offset: 0x000A4F98
		public override bool Equals(object value)
		{
			if (!(value is SqlInt32))
			{
				return false;
			}
			SqlInt32 sqlInt = (SqlInt32)value;
			if (sqlInt.IsNull || this.IsNull)
			{
				return sqlInt.IsNull && this.IsNull;
			}
			return (this == sqlInt).Value;
		}

		// Token: 0x060024C8 RID: 9416 RVA: 0x000A6DF0 File Offset: 0x000A4FF0
		public override int GetHashCode()
		{
			if (!this.IsNull)
			{
				return this.Value.GetHashCode();
			}
			return 0;
		}

		// Token: 0x060024C9 RID: 9417 RVA: 0x00003E32 File Offset: 0x00002032
		XmlSchema IXmlSerializable.GetSchema()
		{
			return null;
		}

		// Token: 0x060024CA RID: 9418 RVA: 0x000A6E18 File Offset: 0x000A5018
		void IXmlSerializable.ReadXml(XmlReader reader)
		{
			string attribute = reader.GetAttribute("nil", "http://www.w3.org/2001/XMLSchema-instance");
			if (attribute != null && XmlConvert.ToBoolean(attribute))
			{
				reader.ReadElementString();
				this.m_fNotNull = false;
				return;
			}
			this.m_value = XmlConvert.ToInt32(reader.ReadElementString());
			this.m_fNotNull = true;
		}

		// Token: 0x060024CB RID: 9419 RVA: 0x000A6E68 File Offset: 0x000A5068
		void IXmlSerializable.WriteXml(XmlWriter writer)
		{
			if (this.IsNull)
			{
				writer.WriteAttributeString("xsi", "nil", "http://www.w3.org/2001/XMLSchema-instance", "true");
				return;
			}
			writer.WriteString(XmlConvert.ToString(this.m_value));
		}

		// Token: 0x060024CC RID: 9420 RVA: 0x000A6E9E File Offset: 0x000A509E
		public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet)
		{
			return new XmlQualifiedName("int", "http://www.w3.org/2001/XMLSchema");
		}

		// Token: 0x040018B9 RID: 6329
		private bool m_fNotNull;

		// Token: 0x040018BA RID: 6330
		private int m_value;

		// Token: 0x040018BB RID: 6331
		private static readonly long s_iIntMin = -2147483648L;

		// Token: 0x040018BC RID: 6332
		private static readonly long s_lBitNotIntMax = -2147483648L;

		// Token: 0x040018BD RID: 6333
		public static readonly SqlInt32 Null = new SqlInt32(true);

		// Token: 0x040018BE RID: 6334
		public static readonly SqlInt32 Zero = new SqlInt32(0);

		// Token: 0x040018BF RID: 6335
		public static readonly SqlInt32 MinValue = new SqlInt32(int.MinValue);

		// Token: 0x040018C0 RID: 6336
		public static readonly SqlInt32 MaxValue = new SqlInt32(int.MaxValue);
	}
}
