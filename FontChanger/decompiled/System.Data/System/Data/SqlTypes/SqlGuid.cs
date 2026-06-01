using System;
using System.Data.Common;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace System.Data.SqlTypes
{
	// Token: 0x02000310 RID: 784
	[XmlSchemaProvider("GetXsdType")]
	[Serializable]
	public struct SqlGuid : INullable, IComparable, IXmlSerializable
	{
		// Token: 0x06002420 RID: 9248 RVA: 0x000A57FD File Offset: 0x000A39FD
		private SqlGuid(bool fNull)
		{
			this.m_value = null;
		}

		// Token: 0x06002421 RID: 9249 RVA: 0x000A5806 File Offset: 0x000A3A06
		public SqlGuid(byte[] value)
		{
			if (value == null || value.Length != SqlGuid.s_sizeOfGuid)
			{
				throw new ArgumentException(SQLResource.InvalidArraySizeMessage);
			}
			this.m_value = new byte[SqlGuid.s_sizeOfGuid];
			value.CopyTo(this.m_value, 0);
		}

		// Token: 0x06002422 RID: 9250 RVA: 0x000A583D File Offset: 0x000A3A3D
		internal SqlGuid(byte[] value, bool ignored)
		{
			if (value == null || value.Length != SqlGuid.s_sizeOfGuid)
			{
				throw new ArgumentException(SQLResource.InvalidArraySizeMessage);
			}
			this.m_value = value;
		}

		// Token: 0x06002423 RID: 9251 RVA: 0x000A5860 File Offset: 0x000A3A60
		public SqlGuid(string s)
		{
			this.m_value = new Guid(s).ToByteArray();
		}

		// Token: 0x06002424 RID: 9252 RVA: 0x000A5881 File Offset: 0x000A3A81
		public SqlGuid(Guid g)
		{
			this.m_value = g.ToByteArray();
		}

		// Token: 0x06002425 RID: 9253 RVA: 0x000A5890 File Offset: 0x000A3A90
		public SqlGuid(int a, short b, short c, byte d, byte e, byte f, byte g, byte h, byte i, byte j, byte k)
		{
			this = new SqlGuid(new Guid(a, b, c, d, e, f, g, h, i, j, k));
		}

		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x06002426 RID: 9254 RVA: 0x000A58BB File Offset: 0x000A3ABB
		public bool IsNull
		{
			get
			{
				return this.m_value == null;
			}
		}

		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x06002427 RID: 9255 RVA: 0x000A58C6 File Offset: 0x000A3AC6
		public Guid Value
		{
			get
			{
				if (this.IsNull)
				{
					throw new SqlNullValueException();
				}
				return new Guid(this.m_value);
			}
		}

		// Token: 0x06002428 RID: 9256 RVA: 0x000A58E1 File Offset: 0x000A3AE1
		public static implicit operator SqlGuid(Guid x)
		{
			return new SqlGuid(x);
		}

		// Token: 0x06002429 RID: 9257 RVA: 0x000A58E9 File Offset: 0x000A3AE9
		public static explicit operator Guid(SqlGuid x)
		{
			return x.Value;
		}

		// Token: 0x0600242A RID: 9258 RVA: 0x000A58F4 File Offset: 0x000A3AF4
		public byte[] ToByteArray()
		{
			byte[] array = new byte[SqlGuid.s_sizeOfGuid];
			this.m_value.CopyTo(array, 0);
			return array;
		}

		// Token: 0x0600242B RID: 9259 RVA: 0x000A591C File Offset: 0x000A3B1C
		public override string ToString()
		{
			if (this.IsNull)
			{
				return SQLResource.NullString;
			}
			Guid guid = new Guid(this.m_value);
			return guid.ToString();
		}

		// Token: 0x0600242C RID: 9260 RVA: 0x000A5951 File Offset: 0x000A3B51
		public static SqlGuid Parse(string s)
		{
			if (s == SQLResource.NullString)
			{
				return SqlGuid.Null;
			}
			return new SqlGuid(s);
		}

		// Token: 0x0600242D RID: 9261 RVA: 0x000A596C File Offset: 0x000A3B6C
		private static EComparison Compare(SqlGuid x, SqlGuid y)
		{
			int i = 0;
			while (i < SqlGuid.s_sizeOfGuid)
			{
				byte b = x.m_value[SqlGuid.s_rgiGuidOrder[i]];
				byte b2 = y.m_value[SqlGuid.s_rgiGuidOrder[i]];
				if (b != b2)
				{
					if (b >= b2)
					{
						return EComparison.GT;
					}
					return EComparison.LT;
				}
				else
				{
					i++;
				}
			}
			return EComparison.EQ;
		}

		// Token: 0x0600242E RID: 9262 RVA: 0x000A59B4 File Offset: 0x000A3BB4
		public static explicit operator SqlGuid(SqlString x)
		{
			if (!x.IsNull)
			{
				return new SqlGuid(x.Value);
			}
			return SqlGuid.Null;
		}

		// Token: 0x0600242F RID: 9263 RVA: 0x000A59D1 File Offset: 0x000A3BD1
		public static explicit operator SqlGuid(SqlBinary x)
		{
			if (!x.IsNull)
			{
				return new SqlGuid(x.Value);
			}
			return SqlGuid.Null;
		}

		// Token: 0x06002430 RID: 9264 RVA: 0x000A59EE File Offset: 0x000A3BEE
		public static SqlBoolean operator ==(SqlGuid x, SqlGuid y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(SqlGuid.Compare(x, y) == EComparison.EQ);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x06002431 RID: 9265 RVA: 0x000A5A17 File Offset: 0x000A3C17
		public static SqlBoolean operator !=(SqlGuid x, SqlGuid y)
		{
			return !(x == y);
		}

		// Token: 0x06002432 RID: 9266 RVA: 0x000A5A25 File Offset: 0x000A3C25
		public static SqlBoolean operator <(SqlGuid x, SqlGuid y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(SqlGuid.Compare(x, y) == EComparison.LT);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x06002433 RID: 9267 RVA: 0x000A5A4E File Offset: 0x000A3C4E
		public static SqlBoolean operator >(SqlGuid x, SqlGuid y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(SqlGuid.Compare(x, y) == EComparison.GT);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x06002434 RID: 9268 RVA: 0x000A5A78 File Offset: 0x000A3C78
		public static SqlBoolean operator <=(SqlGuid x, SqlGuid y)
		{
			if (x.IsNull || y.IsNull)
			{
				return SqlBoolean.Null;
			}
			EComparison ecomparison = SqlGuid.Compare(x, y);
			return new SqlBoolean(ecomparison == EComparison.LT || ecomparison == EComparison.EQ);
		}

		// Token: 0x06002435 RID: 9269 RVA: 0x000A5AB4 File Offset: 0x000A3CB4
		public static SqlBoolean operator >=(SqlGuid x, SqlGuid y)
		{
			if (x.IsNull || y.IsNull)
			{
				return SqlBoolean.Null;
			}
			EComparison ecomparison = SqlGuid.Compare(x, y);
			return new SqlBoolean(ecomparison == EComparison.GT || ecomparison == EComparison.EQ);
		}

		// Token: 0x06002436 RID: 9270 RVA: 0x000A5AF1 File Offset: 0x000A3CF1
		public static SqlBoolean Equals(SqlGuid x, SqlGuid y)
		{
			return x == y;
		}

		// Token: 0x06002437 RID: 9271 RVA: 0x000A5AFA File Offset: 0x000A3CFA
		public static SqlBoolean NotEquals(SqlGuid x, SqlGuid y)
		{
			return x != y;
		}

		// Token: 0x06002438 RID: 9272 RVA: 0x000A5B03 File Offset: 0x000A3D03
		public static SqlBoolean LessThan(SqlGuid x, SqlGuid y)
		{
			return x < y;
		}

		// Token: 0x06002439 RID: 9273 RVA: 0x000A5B0C File Offset: 0x000A3D0C
		public static SqlBoolean GreaterThan(SqlGuid x, SqlGuid y)
		{
			return x > y;
		}

		// Token: 0x0600243A RID: 9274 RVA: 0x000A5B15 File Offset: 0x000A3D15
		public static SqlBoolean LessThanOrEqual(SqlGuid x, SqlGuid y)
		{
			return x <= y;
		}

		// Token: 0x0600243B RID: 9275 RVA: 0x000A5B1E File Offset: 0x000A3D1E
		public static SqlBoolean GreaterThanOrEqual(SqlGuid x, SqlGuid y)
		{
			return x >= y;
		}

		// Token: 0x0600243C RID: 9276 RVA: 0x000A5B27 File Offset: 0x000A3D27
		public SqlString ToSqlString()
		{
			return (SqlString)this;
		}

		// Token: 0x0600243D RID: 9277 RVA: 0x000A5B34 File Offset: 0x000A3D34
		public SqlBinary ToSqlBinary()
		{
			return (SqlBinary)this;
		}

		// Token: 0x0600243E RID: 9278 RVA: 0x000A5B44 File Offset: 0x000A3D44
		public int CompareTo(object value)
		{
			if (value is SqlGuid)
			{
				SqlGuid sqlGuid = (SqlGuid)value;
				return this.CompareTo(sqlGuid);
			}
			throw ADP.WrongType(value.GetType(), typeof(SqlGuid));
		}

		// Token: 0x0600243F RID: 9279 RVA: 0x000A5B80 File Offset: 0x000A3D80
		public int CompareTo(SqlGuid value)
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

		// Token: 0x06002440 RID: 9280 RVA: 0x000A5BD8 File Offset: 0x000A3DD8
		public override bool Equals(object value)
		{
			if (!(value is SqlGuid))
			{
				return false;
			}
			SqlGuid sqlGuid = (SqlGuid)value;
			if (sqlGuid.IsNull || this.IsNull)
			{
				return sqlGuid.IsNull && this.IsNull;
			}
			return (this == sqlGuid).Value;
		}

		// Token: 0x06002441 RID: 9281 RVA: 0x000A5C30 File Offset: 0x000A3E30
		public override int GetHashCode()
		{
			if (!this.IsNull)
			{
				return this.Value.GetHashCode();
			}
			return 0;
		}

		// Token: 0x06002442 RID: 9282 RVA: 0x00003E32 File Offset: 0x00002032
		XmlSchema IXmlSerializable.GetSchema()
		{
			return null;
		}

		// Token: 0x06002443 RID: 9283 RVA: 0x000A5C5C File Offset: 0x000A3E5C
		void IXmlSerializable.ReadXml(XmlReader reader)
		{
			string attribute = reader.GetAttribute("nil", "http://www.w3.org/2001/XMLSchema-instance");
			if (attribute != null && XmlConvert.ToBoolean(attribute))
			{
				reader.ReadElementString();
				this.m_value = null;
				return;
			}
			this.m_value = new Guid(reader.ReadElementString()).ToByteArray();
		}

		// Token: 0x06002444 RID: 9284 RVA: 0x000A5CAD File Offset: 0x000A3EAD
		void IXmlSerializable.WriteXml(XmlWriter writer)
		{
			if (this.IsNull)
			{
				writer.WriteAttributeString("xsi", "nil", "http://www.w3.org/2001/XMLSchema-instance", "true");
				return;
			}
			writer.WriteString(XmlConvert.ToString(new Guid(this.m_value)));
		}

		// Token: 0x06002445 RID: 9285 RVA: 0x000A15D3 File Offset: 0x0009F7D3
		public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet)
		{
			return new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema");
		}

		// Token: 0x040018AE RID: 6318
		private static readonly int s_sizeOfGuid = 16;

		// Token: 0x040018AF RID: 6319
		private static readonly int[] s_rgiGuidOrder = new int[]
		{
			10, 11, 12, 13, 14, 15, 8, 9, 6, 7,
			4, 5, 0, 1, 2, 3
		};

		// Token: 0x040018B0 RID: 6320
		private byte[] m_value;

		// Token: 0x040018B1 RID: 6321
		public static readonly SqlGuid Null = new SqlGuid(true);
	}
}
