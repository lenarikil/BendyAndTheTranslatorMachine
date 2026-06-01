using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;

namespace System.Data.Common
{
	// Token: 0x0200037E RID: 894
	[TypeConverter(typeof(DataColumnMapping.DataColumnMappingConverter))]
	public sealed class DataColumnMapping : MarshalByRefObject, IColumnMapping, ICloneable
	{
		// Token: 0x06002A25 RID: 10789 RVA: 0x00003DB9 File Offset: 0x00001FB9
		public DataColumnMapping()
		{
		}

		// Token: 0x06002A26 RID: 10790 RVA: 0x000B89E7 File Offset: 0x000B6BE7
		public DataColumnMapping(string sourceColumn, string dataSetColumn)
		{
			this.SourceColumn = sourceColumn;
			this.DataSetColumn = dataSetColumn;
		}

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x06002A27 RID: 10791 RVA: 0x000B89FD File Offset: 0x000B6BFD
		// (set) Token: 0x06002A28 RID: 10792 RVA: 0x000B8A0E File Offset: 0x000B6C0E
		[DefaultValue("")]
		public string DataSetColumn
		{
			get
			{
				return this._dataSetColumnName ?? string.Empty;
			}
			set
			{
				this._dataSetColumnName = value;
			}
		}

		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x06002A29 RID: 10793 RVA: 0x000B8A17 File Offset: 0x000B6C17
		// (set) Token: 0x06002A2A RID: 10794 RVA: 0x000B8A1F File Offset: 0x000B6C1F
		internal DataColumnMappingCollection Parent
		{
			get
			{
				return this._parent;
			}
			set
			{
				this._parent = value;
			}
		}

		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x06002A2B RID: 10795 RVA: 0x000B8A28 File Offset: 0x000B6C28
		// (set) Token: 0x06002A2C RID: 10796 RVA: 0x000B8A39 File Offset: 0x000B6C39
		[DefaultValue("")]
		public string SourceColumn
		{
			get
			{
				return this._sourceColumnName ?? string.Empty;
			}
			set
			{
				if (this.Parent != null && ADP.SrcCompare(this._sourceColumnName, value) != 0)
				{
					this.Parent.ValidateSourceColumn(-1, value);
				}
				this._sourceColumnName = value;
			}
		}

		// Token: 0x06002A2D RID: 10797 RVA: 0x000B8A65 File Offset: 0x000B6C65
		object ICloneable.Clone()
		{
			return new DataColumnMapping
			{
				_sourceColumnName = this._sourceColumnName,
				_dataSetColumnName = this._dataSetColumnName
			};
		}

		// Token: 0x06002A2E RID: 10798 RVA: 0x000B8A84 File Offset: 0x000B6C84
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public DataColumn GetDataColumnBySchemaAction(DataTable dataTable, Type dataType, MissingSchemaAction schemaAction)
		{
			return DataColumnMapping.GetDataColumnBySchemaAction(this.SourceColumn, this.DataSetColumn, dataTable, dataType, schemaAction);
		}

		// Token: 0x06002A2F RID: 10799 RVA: 0x000B8A9C File Offset: 0x000B6C9C
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public static DataColumn GetDataColumnBySchemaAction(string sourceColumn, string dataSetColumn, DataTable dataTable, Type dataType, MissingSchemaAction schemaAction)
		{
			if (dataTable == null)
			{
				throw ADP.ArgumentNull("dataTable");
			}
			if (string.IsNullOrEmpty(dataSetColumn))
			{
				return null;
			}
			DataColumnCollection columns = dataTable.Columns;
			int num = columns.IndexOf(dataSetColumn);
			if (0 > num || num >= columns.Count)
			{
				return DataColumnMapping.CreateDataColumnBySchemaAction(sourceColumn, dataSetColumn, dataTable, dataType, schemaAction);
			}
			DataColumn dataColumn = columns[num];
			if (!string.IsNullOrEmpty(dataColumn.Expression))
			{
				throw ADP.ColumnSchemaExpression(sourceColumn, dataSetColumn);
			}
			if (null == dataType || dataType.IsArray == dataColumn.DataType.IsArray)
			{
				return dataColumn;
			}
			throw ADP.ColumnSchemaMismatch(sourceColumn, dataType, dataColumn);
		}

		// Token: 0x06002A30 RID: 10800 RVA: 0x000B8B2C File Offset: 0x000B6D2C
		internal static DataColumn CreateDataColumnBySchemaAction(string sourceColumn, string dataSetColumn, DataTable dataTable, Type dataType, MissingSchemaAction schemaAction)
		{
			if (string.IsNullOrEmpty(dataSetColumn))
			{
				return null;
			}
			switch (schemaAction)
			{
			case MissingSchemaAction.Add:
			case MissingSchemaAction.AddWithKey:
				return new DataColumn(dataSetColumn, dataType);
			case MissingSchemaAction.Ignore:
				return null;
			case MissingSchemaAction.Error:
				throw ADP.ColumnSchemaMissing(dataSetColumn, dataTable.TableName, sourceColumn);
			default:
				throw ADP.InvalidMissingSchemaAction(schemaAction);
			}
		}

		// Token: 0x06002A31 RID: 10801 RVA: 0x000B8B7D File Offset: 0x000B6D7D
		public override string ToString()
		{
			return this.SourceColumn;
		}

		// Token: 0x04001ACE RID: 6862
		private DataColumnMappingCollection _parent;

		// Token: 0x04001ACF RID: 6863
		private string _dataSetColumnName;

		// Token: 0x04001AD0 RID: 6864
		private string _sourceColumnName;

		// Token: 0x0200037F RID: 895
		internal sealed class DataColumnMappingConverter : ExpandableObjectConverter
		{
			// Token: 0x06002A33 RID: 10803 RVA: 0x00079687 File Offset: 0x00077887
			public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
			{
				return typeof(InstanceDescriptor) == destinationType || base.CanConvertTo(context, destinationType);
			}

			// Token: 0x06002A34 RID: 10804 RVA: 0x000B8B88 File Offset: 0x000B6D88
			public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
			{
				if (null == destinationType)
				{
					throw ADP.ArgumentNull("destinationType");
				}
				if (typeof(InstanceDescriptor) == destinationType && value is DataColumnMapping)
				{
					DataColumnMapping dataColumnMapping = (DataColumnMapping)value;
					object[] array = new object[] { dataColumnMapping.SourceColumn, dataColumnMapping.DataSetColumn };
					Type[] array2 = new Type[]
					{
						typeof(string),
						typeof(string)
					};
					return new InstanceDescriptor(typeof(DataColumnMapping).GetConstructor(array2), array);
				}
				return base.ConvertTo(context, culture, value, destinationType);
			}
		}
	}
}
