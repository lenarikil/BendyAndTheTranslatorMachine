using System;

namespace System.Data
{
	// Token: 0x02000102 RID: 258
	public interface IDataRecord
	{
		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06000F2C RID: 3884
		int FieldCount { get; }

		// Token: 0x1700029B RID: 667
		object this[int i] { get; }

		// Token: 0x1700029C RID: 668
		object this[string name] { get; }

		// Token: 0x06000F2F RID: 3887
		string GetName(int i);

		// Token: 0x06000F30 RID: 3888
		string GetDataTypeName(int i);

		// Token: 0x06000F31 RID: 3889
		Type GetFieldType(int i);

		// Token: 0x06000F32 RID: 3890
		object GetValue(int i);

		// Token: 0x06000F33 RID: 3891
		int GetValues(object[] values);

		// Token: 0x06000F34 RID: 3892
		int GetOrdinal(string name);

		// Token: 0x06000F35 RID: 3893
		bool GetBoolean(int i);

		// Token: 0x06000F36 RID: 3894
		byte GetByte(int i);

		// Token: 0x06000F37 RID: 3895
		long GetBytes(int i, long fieldOffset, byte[] buffer, int bufferoffset, int length);

		// Token: 0x06000F38 RID: 3896
		char GetChar(int i);

		// Token: 0x06000F39 RID: 3897
		long GetChars(int i, long fieldoffset, char[] buffer, int bufferoffset, int length);

		// Token: 0x06000F3A RID: 3898
		Guid GetGuid(int i);

		// Token: 0x06000F3B RID: 3899
		short GetInt16(int i);

		// Token: 0x06000F3C RID: 3900
		int GetInt32(int i);

		// Token: 0x06000F3D RID: 3901
		long GetInt64(int i);

		// Token: 0x06000F3E RID: 3902
		float GetFloat(int i);

		// Token: 0x06000F3F RID: 3903
		double GetDouble(int i);

		// Token: 0x06000F40 RID: 3904
		string GetString(int i);

		// Token: 0x06000F41 RID: 3905
		decimal GetDecimal(int i);

		// Token: 0x06000F42 RID: 3906
		DateTime GetDateTime(int i);

		// Token: 0x06000F43 RID: 3907
		IDataReader GetData(int i);

		// Token: 0x06000F44 RID: 3908
		bool IsDBNull(int i);
	}
}
