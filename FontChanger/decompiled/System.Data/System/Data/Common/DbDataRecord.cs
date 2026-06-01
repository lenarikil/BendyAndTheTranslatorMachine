using System;
using System.ComponentModel;

namespace System.Data.Common
{
	// Token: 0x02000394 RID: 916
	public abstract class DbDataRecord : ICustomTypeDescriptor, IDataRecord
	{
		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x06002C7A RID: 11386
		public abstract int FieldCount { get; }

		// Token: 0x17000790 RID: 1936
		public abstract object this[int i] { get; }

		// Token: 0x17000791 RID: 1937
		public abstract object this[string name] { get; }

		// Token: 0x06002C7D RID: 11389
		public abstract bool GetBoolean(int i);

		// Token: 0x06002C7E RID: 11390
		public abstract byte GetByte(int i);

		// Token: 0x06002C7F RID: 11391
		public abstract long GetBytes(int i, long dataIndex, byte[] buffer, int bufferIndex, int length);

		// Token: 0x06002C80 RID: 11392
		public abstract char GetChar(int i);

		// Token: 0x06002C81 RID: 11393
		public abstract long GetChars(int i, long dataIndex, char[] buffer, int bufferIndex, int length);

		// Token: 0x06002C82 RID: 11394 RVA: 0x000BEA7A File Offset: 0x000BCC7A
		public IDataReader GetData(int i)
		{
			return this.GetDbDataReader(i);
		}

		// Token: 0x06002C83 RID: 11395 RVA: 0x00008E4B File Offset: 0x0000704B
		protected virtual DbDataReader GetDbDataReader(int i)
		{
			throw ADP.NotSupported();
		}

		// Token: 0x06002C84 RID: 11396
		public abstract string GetDataTypeName(int i);

		// Token: 0x06002C85 RID: 11397
		public abstract DateTime GetDateTime(int i);

		// Token: 0x06002C86 RID: 11398
		public abstract decimal GetDecimal(int i);

		// Token: 0x06002C87 RID: 11399
		public abstract double GetDouble(int i);

		// Token: 0x06002C88 RID: 11400
		public abstract Type GetFieldType(int i);

		// Token: 0x06002C89 RID: 11401
		public abstract float GetFloat(int i);

		// Token: 0x06002C8A RID: 11402
		public abstract Guid GetGuid(int i);

		// Token: 0x06002C8B RID: 11403
		public abstract short GetInt16(int i);

		// Token: 0x06002C8C RID: 11404
		public abstract int GetInt32(int i);

		// Token: 0x06002C8D RID: 11405
		public abstract long GetInt64(int i);

		// Token: 0x06002C8E RID: 11406
		public abstract string GetName(int i);

		// Token: 0x06002C8F RID: 11407
		public abstract int GetOrdinal(string name);

		// Token: 0x06002C90 RID: 11408
		public abstract string GetString(int i);

		// Token: 0x06002C91 RID: 11409
		public abstract object GetValue(int i);

		// Token: 0x06002C92 RID: 11410
		public abstract int GetValues(object[] values);

		// Token: 0x06002C93 RID: 11411
		public abstract bool IsDBNull(int i);

		// Token: 0x06002C94 RID: 11412 RVA: 0x0003279E File Offset: 0x0003099E
		AttributeCollection ICustomTypeDescriptor.GetAttributes()
		{
			return new AttributeCollection(null);
		}

		// Token: 0x06002C95 RID: 11413 RVA: 0x00003E32 File Offset: 0x00002032
		string ICustomTypeDescriptor.GetClassName()
		{
			return null;
		}

		// Token: 0x06002C96 RID: 11414 RVA: 0x00003E32 File Offset: 0x00002032
		string ICustomTypeDescriptor.GetComponentName()
		{
			return null;
		}

		// Token: 0x06002C97 RID: 11415 RVA: 0x00003E32 File Offset: 0x00002032
		TypeConverter ICustomTypeDescriptor.GetConverter()
		{
			return null;
		}

		// Token: 0x06002C98 RID: 11416 RVA: 0x00003E32 File Offset: 0x00002032
		EventDescriptor ICustomTypeDescriptor.GetDefaultEvent()
		{
			return null;
		}

		// Token: 0x06002C99 RID: 11417 RVA: 0x00003E32 File Offset: 0x00002032
		PropertyDescriptor ICustomTypeDescriptor.GetDefaultProperty()
		{
			return null;
		}

		// Token: 0x06002C9A RID: 11418 RVA: 0x00003E32 File Offset: 0x00002032
		object ICustomTypeDescriptor.GetEditor(Type editorBaseType)
		{
			return null;
		}

		// Token: 0x06002C9B RID: 11419 RVA: 0x000327A6 File Offset: 0x000309A6
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents()
		{
			return new EventDescriptorCollection(null);
		}

		// Token: 0x06002C9C RID: 11420 RVA: 0x000327A6 File Offset: 0x000309A6
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents(Attribute[] attributes)
		{
			return new EventDescriptorCollection(null);
		}

		// Token: 0x06002C9D RID: 11421 RVA: 0x000327AE File Offset: 0x000309AE
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
		{
			return ((ICustomTypeDescriptor)this).GetProperties(null);
		}

		// Token: 0x06002C9E RID: 11422 RVA: 0x000BEA83 File Offset: 0x000BCC83
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attributes)
		{
			return new PropertyDescriptorCollection(null);
		}

		// Token: 0x06002C9F RID: 11423 RVA: 0x00005696 File Offset: 0x00003896
		object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
		{
			return this;
		}
	}
}
