using System;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;

namespace System.Data.Common
{
	// Token: 0x0200038B RID: 907
	public abstract class DbCommand : Component, IDbCommand, IDisposable, IAsyncDisposable
	{
		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x06002B51 RID: 11089
		// (set) Token: 0x06002B52 RID: 11090
		[DefaultValue("")]
		[RefreshProperties(RefreshProperties.All)]
		public abstract string CommandText { get; set; }

		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x06002B53 RID: 11091
		// (set) Token: 0x06002B54 RID: 11092
		public abstract int CommandTimeout { get; set; }

		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x06002B55 RID: 11093
		// (set) Token: 0x06002B56 RID: 11094
		[DefaultValue(CommandType.Text)]
		[RefreshProperties(RefreshProperties.All)]
		public abstract CommandType CommandType { get; set; }

		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x06002B57 RID: 11095 RVA: 0x000BB8FE File Offset: 0x000B9AFE
		// (set) Token: 0x06002B58 RID: 11096 RVA: 0x000BB906 File Offset: 0x000B9B06
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public DbConnection Connection
		{
			get
			{
				return this.DbConnection;
			}
			set
			{
				this.DbConnection = value;
			}
		}

		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x06002B59 RID: 11097 RVA: 0x000BB8FE File Offset: 0x000B9AFE
		// (set) Token: 0x06002B5A RID: 11098 RVA: 0x000BB90F File Offset: 0x000B9B0F
		IDbConnection IDbCommand.Connection
		{
			get
			{
				return this.DbConnection;
			}
			set
			{
				this.DbConnection = (DbConnection)value;
			}
		}

		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x06002B5B RID: 11099
		// (set) Token: 0x06002B5C RID: 11100
		protected abstract DbConnection DbConnection { get; set; }

		// Token: 0x17000757 RID: 1879
		// (get) Token: 0x06002B5D RID: 11101
		protected abstract DbParameterCollection DbParameterCollection { get; }

		// Token: 0x17000758 RID: 1880
		// (get) Token: 0x06002B5E RID: 11102
		// (set) Token: 0x06002B5F RID: 11103
		protected abstract DbTransaction DbTransaction { get; set; }

		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x06002B60 RID: 11104
		// (set) Token: 0x06002B61 RID: 11105
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DefaultValue(true)]
		[DesignOnly(true)]
		[Browsable(false)]
		public abstract bool DesignTimeVisible { get; set; }

		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x06002B62 RID: 11106 RVA: 0x000BB91D File Offset: 0x000B9B1D
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public DbParameterCollection Parameters
		{
			get
			{
				return this.DbParameterCollection;
			}
		}

		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x06002B63 RID: 11107 RVA: 0x000BB91D File Offset: 0x000B9B1D
		IDataParameterCollection IDbCommand.Parameters
		{
			get
			{
				return this.DbParameterCollection;
			}
		}

		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x06002B64 RID: 11108 RVA: 0x000BB925 File Offset: 0x000B9B25
		// (set) Token: 0x06002B65 RID: 11109 RVA: 0x000BB92D File Offset: 0x000B9B2D
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[DefaultValue(null)]
		public DbTransaction Transaction
		{
			get
			{
				return this.DbTransaction;
			}
			set
			{
				this.DbTransaction = value;
			}
		}

		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x06002B66 RID: 11110 RVA: 0x000BB925 File Offset: 0x000B9B25
		// (set) Token: 0x06002B67 RID: 11111 RVA: 0x000BB936 File Offset: 0x000B9B36
		IDbTransaction IDbCommand.Transaction
		{
			get
			{
				return this.DbTransaction;
			}
			set
			{
				this.DbTransaction = (DbTransaction)value;
			}
		}

		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x06002B68 RID: 11112
		// (set) Token: 0x06002B69 RID: 11113
		[DefaultValue(UpdateRowSource.Both)]
		public abstract UpdateRowSource UpdatedRowSource { get; set; }

		// Token: 0x06002B6A RID: 11114 RVA: 0x000BB944 File Offset: 0x000B9B44
		internal void CancelIgnoreFailure()
		{
			try
			{
				this.Cancel();
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06002B6B RID: 11115
		public abstract void Cancel();

		// Token: 0x06002B6C RID: 11116 RVA: 0x000BB96C File Offset: 0x000B9B6C
		public DbParameter CreateParameter()
		{
			return this.CreateDbParameter();
		}

		// Token: 0x06002B6D RID: 11117 RVA: 0x000BB96C File Offset: 0x000B9B6C
		IDbDataParameter IDbCommand.CreateParameter()
		{
			return this.CreateDbParameter();
		}

		// Token: 0x06002B6E RID: 11118
		protected abstract DbParameter CreateDbParameter();

		// Token: 0x06002B6F RID: 11119
		protected abstract DbDataReader ExecuteDbDataReader(CommandBehavior behavior);

		// Token: 0x06002B70 RID: 11120
		public abstract int ExecuteNonQuery();

		// Token: 0x06002B71 RID: 11121 RVA: 0x000BB974 File Offset: 0x000B9B74
		public DbDataReader ExecuteReader()
		{
			return this.ExecuteDbDataReader(CommandBehavior.Default);
		}

		// Token: 0x06002B72 RID: 11122 RVA: 0x000BB974 File Offset: 0x000B9B74
		IDataReader IDbCommand.ExecuteReader()
		{
			return this.ExecuteDbDataReader(CommandBehavior.Default);
		}

		// Token: 0x06002B73 RID: 11123 RVA: 0x000BB97D File Offset: 0x000B9B7D
		public DbDataReader ExecuteReader(CommandBehavior behavior)
		{
			return this.ExecuteDbDataReader(behavior);
		}

		// Token: 0x06002B74 RID: 11124 RVA: 0x000BB97D File Offset: 0x000B9B7D
		IDataReader IDbCommand.ExecuteReader(CommandBehavior behavior)
		{
			return this.ExecuteDbDataReader(behavior);
		}

		// Token: 0x06002B75 RID: 11125 RVA: 0x000BB986 File Offset: 0x000B9B86
		public Task<int> ExecuteNonQueryAsync()
		{
			return this.ExecuteNonQueryAsync(CancellationToken.None);
		}

		// Token: 0x06002B76 RID: 11126 RVA: 0x000BB994 File Offset: 0x000B9B94
		public virtual Task<int> ExecuteNonQueryAsync(CancellationToken cancellationToken)
		{
			if (cancellationToken.IsCancellationRequested)
			{
				return ADP.CreatedTaskWithCancellation<int>();
			}
			CancellationTokenRegistration cancellationTokenRegistration = default(CancellationTokenRegistration);
			if (cancellationToken.CanBeCanceled)
			{
				cancellationTokenRegistration = cancellationToken.Register(delegate(object s)
				{
					((DbCommand)s).CancelIgnoreFailure();
				}, this);
			}
			Task<int> task;
			try
			{
				task = Task.FromResult<int>(this.ExecuteNonQuery());
			}
			catch (Exception ex)
			{
				task = Task.FromException<int>(ex);
			}
			finally
			{
				cancellationTokenRegistration.Dispose();
			}
			return task;
		}

		// Token: 0x06002B77 RID: 11127 RVA: 0x000BBA28 File Offset: 0x000B9C28
		public Task<DbDataReader> ExecuteReaderAsync()
		{
			return this.ExecuteReaderAsync(CommandBehavior.Default, CancellationToken.None);
		}

		// Token: 0x06002B78 RID: 11128 RVA: 0x000BBA36 File Offset: 0x000B9C36
		public Task<DbDataReader> ExecuteReaderAsync(CancellationToken cancellationToken)
		{
			return this.ExecuteReaderAsync(CommandBehavior.Default, cancellationToken);
		}

		// Token: 0x06002B79 RID: 11129 RVA: 0x000BBA40 File Offset: 0x000B9C40
		public Task<DbDataReader> ExecuteReaderAsync(CommandBehavior behavior)
		{
			return this.ExecuteReaderAsync(behavior, CancellationToken.None);
		}

		// Token: 0x06002B7A RID: 11130 RVA: 0x000BBA4E File Offset: 0x000B9C4E
		public Task<DbDataReader> ExecuteReaderAsync(CommandBehavior behavior, CancellationToken cancellationToken)
		{
			return this.ExecuteDbDataReaderAsync(behavior, cancellationToken);
		}

		// Token: 0x06002B7B RID: 11131 RVA: 0x000BBA58 File Offset: 0x000B9C58
		protected virtual Task<DbDataReader> ExecuteDbDataReaderAsync(CommandBehavior behavior, CancellationToken cancellationToken)
		{
			if (cancellationToken.IsCancellationRequested)
			{
				return ADP.CreatedTaskWithCancellation<DbDataReader>();
			}
			CancellationTokenRegistration cancellationTokenRegistration = default(CancellationTokenRegistration);
			if (cancellationToken.CanBeCanceled)
			{
				cancellationTokenRegistration = cancellationToken.Register(delegate(object s)
				{
					((DbCommand)s).CancelIgnoreFailure();
				}, this);
			}
			Task<DbDataReader> task;
			try
			{
				task = Task.FromResult<DbDataReader>(this.ExecuteReader(behavior));
			}
			catch (Exception ex)
			{
				task = Task.FromException<DbDataReader>(ex);
			}
			finally
			{
				cancellationTokenRegistration.Dispose();
			}
			return task;
		}

		// Token: 0x06002B7C RID: 11132 RVA: 0x000BBAEC File Offset: 0x000B9CEC
		public Task<object> ExecuteScalarAsync()
		{
			return this.ExecuteScalarAsync(CancellationToken.None);
		}

		// Token: 0x06002B7D RID: 11133 RVA: 0x000BBAFC File Offset: 0x000B9CFC
		public virtual Task<object> ExecuteScalarAsync(CancellationToken cancellationToken)
		{
			if (cancellationToken.IsCancellationRequested)
			{
				return ADP.CreatedTaskWithCancellation<object>();
			}
			CancellationTokenRegistration cancellationTokenRegistration = default(CancellationTokenRegistration);
			if (cancellationToken.CanBeCanceled)
			{
				cancellationTokenRegistration = cancellationToken.Register(delegate(object s)
				{
					((DbCommand)s).CancelIgnoreFailure();
				}, this);
			}
			Task<object> task;
			try
			{
				task = Task.FromResult<object>(this.ExecuteScalar());
			}
			catch (Exception ex)
			{
				task = Task.FromException<object>(ex);
			}
			finally
			{
				cancellationTokenRegistration.Dispose();
			}
			return task;
		}

		// Token: 0x06002B7E RID: 11134
		public abstract object ExecuteScalar();

		// Token: 0x06002B7F RID: 11135
		public abstract void Prepare();

		// Token: 0x06002B80 RID: 11136 RVA: 0x000BBB90 File Offset: 0x000B9D90
		public virtual Task PrepareAsync(CancellationToken cancellationToken = default(CancellationToken))
		{
			if (cancellationToken.IsCancellationRequested)
			{
				return Task.FromCanceled(cancellationToken);
			}
			Task task;
			try
			{
				this.Prepare();
				task = Task.CompletedTask;
			}
			catch (Exception ex)
			{
				task = Task.FromException(ex);
			}
			return task;
		}

		// Token: 0x06002B81 RID: 11137 RVA: 0x000BBBD8 File Offset: 0x000B9DD8
		public virtual ValueTask DisposeAsync()
		{
			base.Dispose();
			return default(ValueTask);
		}
	}
}
