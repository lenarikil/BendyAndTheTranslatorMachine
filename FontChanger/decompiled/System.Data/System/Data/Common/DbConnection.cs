using System;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using System.Transactions;

namespace System.Data.Common
{
	// Token: 0x0200038D RID: 909
	public abstract class DbConnection : Component, IDbConnection, IDisposable, IAsyncDisposable
	{
		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x06002B88 RID: 11144
		// (set) Token: 0x06002B89 RID: 11145
		[DefaultValue("")]
		[SettingsBindable(true)]
		[RefreshProperties(RefreshProperties.All)]
		[RecommendedAsConfigurable(true)]
		public abstract string ConnectionString { get; set; }

		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x06002B8A RID: 11146 RVA: 0x000BBC0D File Offset: 0x000B9E0D
		public virtual int ConnectionTimeout
		{
			get
			{
				return 15;
			}
		}

		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x06002B8B RID: 11147
		public abstract string Database { get; }

		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x06002B8C RID: 11148
		public abstract string DataSource { get; }

		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x06002B8D RID: 11149 RVA: 0x00003E32 File Offset: 0x00002032
		protected virtual DbProviderFactory DbProviderFactory
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x06002B8E RID: 11150 RVA: 0x000BBC11 File Offset: 0x000B9E11
		internal DbProviderFactory ProviderFactory
		{
			get
			{
				return this.DbProviderFactory;
			}
		}

		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x06002B8F RID: 11151
		[Browsable(false)]
		public abstract string ServerVersion { get; }

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x06002B90 RID: 11152
		[Browsable(false)]
		public abstract ConnectionState State { get; }

		// Token: 0x1400002D RID: 45
		// (add) Token: 0x06002B91 RID: 11153 RVA: 0x000BBC1C File Offset: 0x000B9E1C
		// (remove) Token: 0x06002B92 RID: 11154 RVA: 0x000BBC54 File Offset: 0x000B9E54
		public virtual event StateChangeEventHandler StateChange;

		// Token: 0x06002B93 RID: 11155
		protected abstract DbTransaction BeginDbTransaction(IsolationLevel isolationLevel);

		// Token: 0x06002B94 RID: 11156 RVA: 0x000BBC89 File Offset: 0x000B9E89
		public DbTransaction BeginTransaction()
		{
			return this.BeginDbTransaction(IsolationLevel.Unspecified);
		}

		// Token: 0x06002B95 RID: 11157 RVA: 0x000BBC92 File Offset: 0x000B9E92
		public DbTransaction BeginTransaction(IsolationLevel isolationLevel)
		{
			return this.BeginDbTransaction(isolationLevel);
		}

		// Token: 0x06002B96 RID: 11158 RVA: 0x000BBC89 File Offset: 0x000B9E89
		IDbTransaction IDbConnection.BeginTransaction()
		{
			return this.BeginDbTransaction(IsolationLevel.Unspecified);
		}

		// Token: 0x06002B97 RID: 11159 RVA: 0x000BBC92 File Offset: 0x000B9E92
		IDbTransaction IDbConnection.BeginTransaction(IsolationLevel isolationLevel)
		{
			return this.BeginDbTransaction(isolationLevel);
		}

		// Token: 0x06002B98 RID: 11160
		public abstract void Close();

		// Token: 0x06002B99 RID: 11161
		public abstract void ChangeDatabase(string databaseName);

		// Token: 0x06002B9A RID: 11162 RVA: 0x000BBC9B File Offset: 0x000B9E9B
		public DbCommand CreateCommand()
		{
			return this.CreateDbCommand();
		}

		// Token: 0x06002B9B RID: 11163 RVA: 0x000BBC9B File Offset: 0x000B9E9B
		IDbCommand IDbConnection.CreateCommand()
		{
			return this.CreateDbCommand();
		}

		// Token: 0x06002B9C RID: 11164
		protected abstract DbCommand CreateDbCommand();

		// Token: 0x06002B9D RID: 11165 RVA: 0x00008E4B File Offset: 0x0000704B
		public virtual void EnlistTransaction(Transaction transaction)
		{
			throw ADP.NotSupported();
		}

		// Token: 0x06002B9E RID: 11166 RVA: 0x00008E4B File Offset: 0x0000704B
		public virtual DataTable GetSchema()
		{
			throw ADP.NotSupported();
		}

		// Token: 0x06002B9F RID: 11167 RVA: 0x00008E4B File Offset: 0x0000704B
		public virtual DataTable GetSchema(string collectionName)
		{
			throw ADP.NotSupported();
		}

		// Token: 0x06002BA0 RID: 11168 RVA: 0x00008E4B File Offset: 0x0000704B
		public virtual DataTable GetSchema(string collectionName, string[] restrictionValues)
		{
			throw ADP.NotSupported();
		}

		// Token: 0x06002BA1 RID: 11169 RVA: 0x000BBCA3 File Offset: 0x000B9EA3
		protected virtual void OnStateChange(StateChangeEventArgs stateChange)
		{
			if (this._suppressStateChangeForReconnection)
			{
				return;
			}
			StateChangeEventHandler stateChange2 = this.StateChange;
			if (stateChange2 == null)
			{
				return;
			}
			stateChange2(this, stateChange);
		}

		// Token: 0x06002BA2 RID: 11170
		public abstract void Open();

		// Token: 0x06002BA3 RID: 11171 RVA: 0x000BBCC0 File Offset: 0x000B9EC0
		public Task OpenAsync()
		{
			return this.OpenAsync(CancellationToken.None);
		}

		// Token: 0x06002BA4 RID: 11172 RVA: 0x000BBCD0 File Offset: 0x000B9ED0
		public virtual Task OpenAsync(CancellationToken cancellationToken)
		{
			if (cancellationToken.IsCancellationRequested)
			{
				return Task.FromCanceled(cancellationToken);
			}
			Task task;
			try
			{
				this.Open();
				task = Task.CompletedTask;
			}
			catch (Exception ex)
			{
				task = Task.FromException(ex);
			}
			return task;
		}

		// Token: 0x06002BA5 RID: 11173 RVA: 0x000BBD18 File Offset: 0x000B9F18
		protected virtual ValueTask<DbTransaction> BeginDbTransactionAsync(IsolationLevel isolationLevel, CancellationToken cancellationToken)
		{
			if (cancellationToken.IsCancellationRequested)
			{
				return new ValueTask<DbTransaction>(Task.FromCanceled<DbTransaction>(cancellationToken));
			}
			ValueTask<DbTransaction> valueTask;
			try
			{
				valueTask = new ValueTask<DbTransaction>(this.BeginDbTransaction(isolationLevel));
			}
			catch (Exception ex)
			{
				valueTask = new ValueTask<DbTransaction>(Task.FromException<DbTransaction>(ex));
			}
			return valueTask;
		}

		// Token: 0x06002BA6 RID: 11174 RVA: 0x000BBD68 File Offset: 0x000B9F68
		public ValueTask<DbTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default(CancellationToken))
		{
			return this.BeginDbTransactionAsync(IsolationLevel.Unspecified, cancellationToken);
		}

		// Token: 0x06002BA7 RID: 11175 RVA: 0x000BBD72 File Offset: 0x000B9F72
		public ValueTask<DbTransaction> BeginTransactionAsync(IsolationLevel isolationLevel, CancellationToken cancellationToken = default(CancellationToken))
		{
			return this.BeginDbTransactionAsync(isolationLevel, cancellationToken);
		}

		// Token: 0x06002BA8 RID: 11176 RVA: 0x000BBD7C File Offset: 0x000B9F7C
		public virtual Task CloseAsync()
		{
			Task task;
			try
			{
				this.Close();
				task = Task.CompletedTask;
			}
			catch (Exception ex)
			{
				task = Task.FromException(ex);
			}
			return task;
		}

		// Token: 0x06002BA9 RID: 11177 RVA: 0x000BBDB0 File Offset: 0x000B9FB0
		public virtual ValueTask DisposeAsync()
		{
			base.Dispose();
			return default(ValueTask);
		}

		// Token: 0x06002BAA RID: 11178 RVA: 0x000BBDCC File Offset: 0x000B9FCC
		public virtual Task ChangeDatabaseAsync(string databaseName, CancellationToken cancellationToken = default(CancellationToken))
		{
			if (cancellationToken.IsCancellationRequested)
			{
				return Task.FromCanceled(cancellationToken);
			}
			Task task;
			try
			{
				this.ChangeDatabase(databaseName);
				task = Task.CompletedTask;
			}
			catch (Exception ex)
			{
				task = Task.FromException(ex);
			}
			return task;
		}

		// Token: 0x04001B35 RID: 6965
		internal bool _suppressStateChangeForReconnection;
	}
}
