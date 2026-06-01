using System;
using System.Data.Common;
using System.Globalization;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace System.Data.SqlTypes
{
	// Token: 0x02000315 RID: 789
	[XmlSchemaProvider("GetXsdType")]
	[Serializable]
	public struct SqlSingle : INullable, IComparable, IXmlSerializable
	{
		// Token: 0x06002555 RID: 9557 RVA: 0x000A822B File Offset: 0x000A642B
		private SqlSingle(bool fNull)
		{
			this._fNotNull = false;
			this._value = 0f;
		}

		// Token: 0x06002556 RID: 9558 RVA: 0x000A823F File Offset: 0x000A643F
		public SqlSingle(float value)
		{
			if (!float.IsFinite(value))
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			this._fNotNull = true;
			this._value = value;
		}

		// Token: 0x06002557 RID: 9559 RVA: 0x000A8262 File Offset: 0x000A6462
		public SqlSingle(double value)
		{
			this = new SqlSingle((float)value);
		}

		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x06002558 RID: 9560 RVA: 0x000A826C File Offset: 0x000A646C
		public bool IsNull
		{
			get
			{
				return !this._fNotNull;
			}
		}

		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x06002559 RID: 9561 RVA: 0x000A8277 File Offset: 0x000A6477
		public float Value
		{
			get
			{
				if (this._fNotNull)
				{
					return this._value;
				}
				throw new SqlNullValueException();
			}
		}

		// Token: 0x0600255A RID: 9562 RVA: 0x000A828D File Offset: 0x000A648D
		public static implicit operator SqlSingle(float x)
		{
			return new SqlSingle(x);
		}

		// Token: 0x0600255B RID: 9563 RVA: 0x000A8295 File Offset: 0x000A6495
		public static explicit operator float(SqlSingle x)
		{
			return x.Value;
		}

		// Token: 0x0600255C RID: 9564 RVA: 0x000A829E File Offset: 0x000A649E
		public override string ToString()
		{
			if (!this.IsNull)
			{
				return this._value.ToString(null);
			}
			return SQLResource.NullString;
		}

		// Token: 0x0600255D RID: 9565 RVA: 0x000A82BA File Offset: 0x000A64BA
		public static SqlSingle Parse(string s)
		{
			if (s == SQLResource.NullString)
			{
				return SqlSingle.Null;
			}
			return new SqlSingle(float.Parse(s, CultureInfo.InvariantCulture));
		}

		// Token: 0x0600255E RID: 9566 RVA: 0x000A82DF File Offset: 0x000A64DF
		public static SqlSingle operator -(SqlSingle x)
		{
			if (!x.IsNull)
			{
				return new SqlSingle(-x._value);
			}
			return SqlSingle.Null;
		}

		// Token: 0x0600255F RID: 9567 RVA: 0x000A82FC File Offset: 0x000A64FC
		public static SqlSingle operator +(SqlSingle x, SqlSingle y)
		{
			if (x.IsNull || y.IsNull)
			{
				return SqlSingle.Null;
			}
			float num = x._value + y._value;
			if (float.IsInfinity(num))
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			return new SqlSingle(num);
		}

		// Token: 0x06002560 RID: 9568 RVA: 0x000A833B File Offset: 0x000A653B
		public static SqlSingle operator -(SqlSingle x, SqlSingle y)
		{
			if (x.IsNull || y.IsNull)
			{
				return SqlSingle.Null;
			}
			float num = x._value - y._value;
			if (float.IsInfinity(num))
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			return new SqlSingle(num);
		}

		// Token: 0x06002561 RID: 9569 RVA: 0x000A837A File Offset: 0x000A657A
		public static SqlSingle operator *(SqlSingle x, SqlSingle y)
		{
			if (x.IsNull || y.IsNull)
			{
				return SqlSingle.Null;
			}
			float num = x._value * y._value;
			if (float.IsInfinity(num))
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			return new SqlSingle(num);
		}

		// Token: 0x06002562 RID: 9570 RVA: 0x000A83BC File Offset: 0x000A65BC
		public static SqlSingle operator /(SqlSingle x, SqlSingle y)
		{
			if (x.IsNull || y.IsNull)
			{
				return SqlSingle.Null;
			}
			if (y._value == 0f)
			{
				throw new DivideByZeroException(SQLResource.DivideByZeroMessage);
			}
			float num = x._value / y._value;
			if (float.IsInfinity(num))
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			return new SqlSingle(num);
		}

		// Token: 0x06002563 RID: 9571 RVA: 0x000A841E File Offset: 0x000A661E
		public static explicit operator SqlSingle(SqlBoolean x)
		{
			if (!x.IsNull)
			{
				return new SqlSingle((float)x.ByteValue);
			}
			return SqlSingle.Null;
		}

		// Token: 0x06002564 RID: 9572 RVA: 0x000A843C File Offset: 0x000A663C
		public static implicit operator SqlSingle(SqlByte x)
		{
			if (!x.IsNull)
			{
				return new SqlSingle((float)x.Value);
			}
			return SqlSingle.Null;
		}

		// Token: 0x06002565 RID: 9573 RVA: 0x000A845A File Offset: 0x000A665A
		public static implicit operator SqlSingle(SqlInt16 x)
		{
			if (!x.IsNull)
			{
				return new SqlSingle((float)x.Value);
			}
			return SqlSingle.Null;
		}

		// Token: 0x06002566 RID: 9574 RVA: 0x000A8478 File Offset: 0x000A6678
		public static implicit operator SqlSingle(SqlInt32 x)
		{
			if (!x.IsNull)
			{
				return new SqlSingle((float)x.Value);
			}
			return SqlSingle.Null;
		}

		// Token: 0x06002567 RID: 9575 RVA: 0x000A8496 File Offset: 0x000A6696
		public static implicit operator SqlSingle(SqlInt64 x)
		{
			if (!x.IsNull)
			{
				return new SqlSingle((float)x.Value);
			}
			return SqlSingle.Null;
		}

		// Token: 0x06002568 RID: 9576 RVA: 0x000A84B4 File Offset: 0x000A66B4
		public static implicit operator SqlSingle(SqlMoney x)
		{
			if (!x.IsNull)
			{
				return new SqlSingle(x.ToDouble());
			}
			return SqlSingle.Null;
		}

		// Token: 0x06002569 RID: 9577 RVA: 0x000A84D1 File Offset: 0x000A66D1
		public static implicit operator SqlSingle(SqlDecimal x)
		{
			if (!x.IsNull)
			{
				return new SqlSingle(x.ToDouble());
			}
			return SqlSingle.Null;
		}

		// Token: 0x0600256A RID: 9578 RVA: 0x000A84EE File Offset: 0x000A66EE
		public static explicit operator SqlSingle(SqlDouble x)
		{
			if (!x.IsNull)
			{
				return new SqlSingle(x.Value);
			}
			return SqlSingle.Null;
		}

		// Token: 0x0600256B RID: 9579 RVA: 0x000A850B File Offset: 0x000A670B
		public static explicit operator SqlSingle(SqlString x)
		{
			if (x.IsNull)
			{
				return SqlSingle.Null;
			}
			return SqlSingle.Parse(x.Value);
		}

		// Token: 0x0600256C RID: 9580 RVA: 0x000A8528 File Offset: 0x000A6728
		public static SqlBoolean operator ==(SqlSingle x, SqlSingle y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(x._value == y._value);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x0600256D RID: 9581 RVA: 0x000A8555 File Offset: 0x000A6755
		public static SqlBoolean operator !=(SqlSingle x, SqlSingle y)
		{
			return !(x == y);
		}

		// Token: 0x0600256E RID: 9582 RVA: 0x000A8563 File Offset: 0x000A6763
		public static SqlBoolean operator <(SqlSingle x, SqlSingle y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(x._value < y._value);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x0600256F RID: 9583 RVA: 0x000A8590 File Offset: 0x000A6790
		public static SqlBoolean operator >(SqlSingle x, SqlSingle y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(x._value > y._value);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x06002570 RID: 9584 RVA: 0x000A85BD File Offset: 0x000A67BD
		public static SqlBoolean operator <=(SqlSingle x, SqlSingle y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(x._value <= y._value);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x06002571 RID: 9585 RVA: 0x000A85ED File Offset: 0x000A67ED
		public static SqlBoolean operator >=(SqlSingle x, SqlSingle y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(x._value >= y._value);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x06002572 RID: 9586 RVA: 0x000A861D File Offset: 0x000A681D
		public static SqlSingle Add(SqlSingle x, SqlSingle y)
		{
			return x + y;
		}

		// Token: 0x06002573 RID: 9587 RVA: 0x000A8626 File Offset: 0x000A6826
		public static SqlSingle Subtract(SqlSingle x, SqlSingle y)
		{
			return x - y;
		}

		// Token: 0x06002574 RID: 9588 RVA: 0x000A862F File Offset: 0x000A682F
		public static SqlSingle Multiply(SqlSingle x, SqlSingle y)
		{
			return x * y;
		}

		// Token: 0x06002575 RID: 9589 RVA: 0x000A8638 File Offset: 0x000A6838
		public static SqlSingle Divide(SqlSingle x, SqlSingle y)
		{
			return x / y;
		}

		// Token: 0x06002576 RID: 9590 RVA: 0x000A8641 File Offset: 0x000A6841
		public static SqlBoolean Equals(SqlSingle x, SqlSingle y)
		{
			return x == y;
		}

		// Token: 0x06002577 RID: 9591 RVA: 0x000A864A File Offset: 0x000A684A
		public static SqlBoolean NotEquals(SqlSingle x, SqlSingle y)
		{
			return x != y;
		}

		// Token: 0x06002578 RID: 9592 RVA: 0x000A8653 File Offset: 0x000A6853
		public static SqlBoolean LessThan(SqlSingle x, SqlSingle y)
		{
			return x < y;
		}

		// Token: 0x06002579 RID: 9593 RVA: 0x000A865C File Offset: 0x000A685C
		public static SqlBoolean GreaterThan(SqlSingle x, SqlSingle y)
		{
			return x > y;
		}

		// Token: 0x0600257A RID: 9594 RVA: 0x000A8665 File Offset: 0x000A6865
		public static SqlBoolean LessThanOrEqual(SqlSingle x, SqlSingle y)
		{
			return x <= y;
		}

		// Token: 0x0600257B RID: 9595 RVA: 0x000A866E File Offset: 0x000A686E
		public static SqlBoolean GreaterThanOrEqual(SqlSingle x, SqlSingle y)
		{
			return x >= y;
		}

		// Token: 0x0600257C RID: 9596 RVA: 0x000A8677 File Offset: 0x000A6877
		public SqlBoolean ToSqlBoolean()
		{
			return (SqlBoolean)this;
		}

		// Token: 0x0600257D RID: 9597 RVA: 0x000A8684 File Offset: 0x000A6884
		public SqlByte ToSqlByte()
		{
			return (SqlByte)this;
		}

		// Token: 0x0600257E RID: 9598 RVA: 0x000A8691 File Offset: 0x000A6891
		public SqlDouble ToSqlDouble()
		{
			return this;
		}

		// Token: 0x0600257F RID: 9599 RVA: 0x000A869E File Offset: 0x000A689E
		public SqlInt16 ToSqlInt16()
		{
			return (SqlInt16)this;
		}

		// Token: 0x06002580 RID: 9600 RVA: 0x000A86AB File Offset: 0x000A68AB
		public SqlInt32 ToSqlInt32()
		{
			return (SqlInt32)this;
		}

		// Token: 0x06002581 RID: 9601 RVA: 0x000A86B8 File Offset: 0x000A68B8
		public SqlInt64 ToSqlInt64()
		{
			return (SqlInt64)this;
		}

		// Token: 0x06002582 RID: 9602 RVA: 0x000A86C5 File Offset: 0x000A68C5
		public SqlMoney ToSqlMoney()
		{
			return (SqlMoney)this;
		}

		// Token: 0x06002583 RID: 9603 RVA: 0x000A86D2 File Offset: 0x000A68D2
		public SqlDecimal ToSqlDecimal()
		{
			return (SqlDecimal)this;
		}

		// Token: 0x06002584 RID: 9604 RVA: 0x000A86DF File Offset: 0x000A68DF
		public SqlString ToSqlString()
		{
			return (SqlString)this;
		}

		// Token: 0x06002585 RID: 9605 RVA: 0x000A86EC File Offset: 0x000A68EC
		public int CompareTo(object value)
		{
			if (value is SqlSingle)
			{
				SqlSingle sqlSingle = (SqlSingle)value;
				return this.CompareTo(sqlSingle);
			}
			throw ADP.WrongType(value.GetType(), typeof(SqlSingle));
		}

		// Token: 0x06002586 RID: 9606 RVA: 0x000A8728 File Offset: 0x000A6928
		public int CompareTo(SqlSingle value)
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

		// Token: 0x06002587 RID: 9607 RVA: 0x000A8780 File Offset: 0x000A6980
		public override bool Equals(object value)
		{
			if (!(value is SqlSingle))
			{
				return false;
			}
			SqlSingle sqlSingle = (SqlSingle)value;
			if (sqlSingle.IsNull || this.IsNull)
			{
				return sqlSingle.IsNull && this.IsNull;
			}
			return (this == sqlSingle).Value;
		}

		// Token: 0x06002588 RID: 9608 RVA: 0x000A87D8 File Offset: 0x000A69D8
		public override int GetHashCode()
		{
			if (!this.IsNull)
			{
				return this.Value.GetHashCode();
			}
			return 0;
		}

		// Token: 0x06002589 RID: 9609 RVA: 0x00003E32 File Offset: 0x00002032
		XmlSchema IXmlSerializable.GetSchema()
		{
			return null;
		}

		// Token: 0x0600258A RID: 9610 RVA: 0x000A8800 File Offset: 0x000A6A00
		void IXmlSerializable.ReadXml(XmlReader reader)
		{
			string attribute = reader.GetAttribute("nil", "http://www.w3.org/2001/XMLSchema-instance");
			if (attribute != null && XmlConvert.ToBoolean(attribute))
			{
				reader.ReadElementString();
				this._fNotNull = false;
				return;
			}
			this._value = XmlConvert.ToSingle(reader.ReadElementString());
			this._fNotNull = true;
		}

		// Token: 0x0600258B RID: 9611 RVA: 0x000A8850 File Offset: 0x000A6A50
		void IXmlSerializable.WriteXml(XmlWriter writer)
		{
			if (this.IsNull)
			{
				writer.WriteAttributeString("xsi", "nil", "http://www.w3.org/2001/XMLSchema-instance", "true");
				return;
			}
			writer.WriteString(XmlConvert.ToString(this._value));
		}

		// Token: 0x0600258C RID: 9612 RVA: 0x000A8886 File Offset: 0x000A6A86
		public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet)
		{
			return new XmlQualifiedName("float", "http://www.w3.org/2001/XMLSchema");
		}

		// Token: 0x040018D4 RID: 6356
		private bool _fNotNull;

		// Token: 0x040018D5 RID: 6357
		private float _value;

		// Token: 0x040018D6 RID: 6358
		public static readonly SqlSingle Null = new SqlSingle(true);

		// Token: 0x040018D7 RID: 6359
		public static readonly SqlSingle Zero = new SqlSingle(0f);

		// Token: 0x040018D8 RID: 6360
		public static readonly SqlSingle MinValue = new SqlSingle(float.MinValue);

		// Token: 0x040018D9 RID: 6361
		public static readonly SqlSingle MaxValue = new SqlSingle(float.MaxValue);
	}
}
