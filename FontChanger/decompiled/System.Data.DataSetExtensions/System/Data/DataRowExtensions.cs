using System;

namespace System.Data
{
	// Token: 0x02000007 RID: 7
	public static class DataRowExtensions
	{
		// Token: 0x0600001A RID: 26 RVA: 0x00002553 File Offset: 0x00000753
		public static T Field<T>(this DataRow row, string columnName)
		{
			DataSetUtil.CheckArgumentNull<DataRow>(row, "row");
			return DataRowExtensions.UnboxT<T>.s_unbox(row[columnName]);
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002571 File Offset: 0x00000771
		public static T Field<T>(this DataRow row, DataColumn column)
		{
			DataSetUtil.CheckArgumentNull<DataRow>(row, "row");
			return DataRowExtensions.UnboxT<T>.s_unbox(row[column]);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x0000258F File Offset: 0x0000078F
		public static T Field<T>(this DataRow row, int columnIndex)
		{
			DataSetUtil.CheckArgumentNull<DataRow>(row, "row");
			return DataRowExtensions.UnboxT<T>.s_unbox(row[columnIndex]);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000025AD File Offset: 0x000007AD
		public static T Field<T>(this DataRow row, int columnIndex, DataRowVersion version)
		{
			DataSetUtil.CheckArgumentNull<DataRow>(row, "row");
			return DataRowExtensions.UnboxT<T>.s_unbox(row[columnIndex, version]);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x000025CC File Offset: 0x000007CC
		public static T Field<T>(this DataRow row, string columnName, DataRowVersion version)
		{
			DataSetUtil.CheckArgumentNull<DataRow>(row, "row");
			return DataRowExtensions.UnboxT<T>.s_unbox(row[columnName, version]);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000025EB File Offset: 0x000007EB
		public static T Field<T>(this DataRow row, DataColumn column, DataRowVersion version)
		{
			DataSetUtil.CheckArgumentNull<DataRow>(row, "row");
			return DataRowExtensions.UnboxT<T>.s_unbox(row[column, version]);
		}

		// Token: 0x06000020 RID: 32 RVA: 0x0000260A File Offset: 0x0000080A
		public static void SetField<T>(this DataRow row, int columnIndex, T value)
		{
			DataSetUtil.CheckArgumentNull<DataRow>(row, "row");
			row[columnIndex] = value ?? DBNull.Value;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x0000262D File Offset: 0x0000082D
		public static void SetField<T>(this DataRow row, string columnName, T value)
		{
			DataSetUtil.CheckArgumentNull<DataRow>(row, "row");
			row[columnName] = value ?? DBNull.Value;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002650 File Offset: 0x00000850
		public static void SetField<T>(this DataRow row, DataColumn column, T value)
		{
			DataSetUtil.CheckArgumentNull<DataRow>(row, "row");
			row[column] = value ?? DBNull.Value;
		}

		// Token: 0x02000008 RID: 8
		private static class UnboxT<T>
		{
			// Token: 0x06000023 RID: 35 RVA: 0x00002674 File Offset: 0x00000874
			private static Converter<object, T> Create()
			{
				if (default(T) == null)
				{
					return new Converter<object, T>(DataRowExtensions.UnboxT<T>.ReferenceOrNullableField);
				}
				return new Converter<object, T>(DataRowExtensions.UnboxT<T>.ValueField);
			}

			// Token: 0x06000024 RID: 36 RVA: 0x000026AC File Offset: 0x000008AC
			private static T ReferenceOrNullableField(object value)
			{
				if (DBNull.Value != value)
				{
					return (T)((object)value);
				}
				return default(T);
			}

			// Token: 0x06000025 RID: 37 RVA: 0x000026D1 File Offset: 0x000008D1
			private static T ValueField(object value)
			{
				if (DBNull.Value == value)
				{
					throw DataSetUtil.InvalidCast(string.Format("Cannot cast DBNull. Value to type '{0}'. Please use a nullable type.", typeof(T).ToString()));
				}
				return (T)((object)value);
			}

			// Token: 0x04000038 RID: 56
			internal static readonly Converter<object, T> s_unbox = DataRowExtensions.UnboxT<T>.Create();
		}
	}
}
