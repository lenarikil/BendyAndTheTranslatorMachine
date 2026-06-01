using System;
using System.Collections;
using System.ComponentModel;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace System.Data.Common
{
	// Token: 0x02000392 RID: 914
	public abstract class DbDataReader : MarshalByRefObject, IDataReader, IDisposable, IDataRecord, IEnumerable, IAsyncDisposable
	{
		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x06002C40 RID: 11328
		public abstract int Depth { get; }

		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x06002C41 RID: 11329
		public abstract int FieldCount { get; }

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x06002C42 RID: 11330
		public abstract bool HasRows { get; }

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x06002C43 RID: 11331
		public abstract bool IsClosed { get; }

		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x06002C44 RID: 11332
		public abstract int RecordsAffected { get; }

		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x06002C45 RID: 11333 RVA: 0x000BE7B0 File Offset: 0x000BC9B0
		public virtual int VisibleFieldCount
		{
			get
			{
				return this.FieldCount;
			}
		}

		// Token: 0x1700078D RID: 1933
		public abstract object this[int ordinal] { get; }

		// Token: 0x1700078E RID: 1934
		public abstract object this[string name] { get; }

		// Token: 0x06002C48 RID: 11336 RVA: 0x00007EED File Offset: 0x000060ED
		public virtual void Close()
		{
		}

		// Token: 0x06002C49 RID: 11337 RVA: 0x000BE7B8 File Offset: 0x000BC9B8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06002C4A RID: 11338 RVA: 0x000BE7C1 File Offset: 0x000BC9C1
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.Close();
			}
		}

		// Token: 0x06002C4B RID: 11339
		public abstract string GetDataTypeName(int ordinal);

		// Token: 0x06002C4C RID: 11340
		[EditorBrowsable(EditorBrowsableState.Never)]
		public abstract IEnumerator GetEnumerator();

		// Token: 0x06002C4D RID: 11341
		public abstract Type GetFieldType(int ordinal);

		// Token: 0x06002C4E RID: 11342
		public abstract string GetName(int ordinal);

		// Token: 0x06002C4F RID: 11343
		public abstract int GetOrdinal(string name);

		// Token: 0x06002C50 RID: 11344 RVA: 0x00087F51 File Offset: 0x00086151
		public virtual DataTable GetSchemaTable()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06002C51 RID: 11345
		public abstract bool GetBoolean(int ordinal);

		// Token: 0x06002C52 RID: 11346
		public abstract byte GetByte(int ordinal);

		// Token: 0x06002C53 RID: 11347
		public abstract long GetBytes(int ordinal, long dataOffset, byte[] buffer, int bufferOffset, int length);

		// Token: 0x06002C54 RID: 11348
		public abstract char GetChar(int ordinal);

		// Token: 0x06002C55 RID: 11349
		public abstract long GetChars(int ordinal, long dataOffset, char[] buffer, int bufferOffset, int length);

		// Token: 0x06002C56 RID: 11350 RVA: 0x000BE7CC File Offset: 0x000BC9CC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public DbDataReader GetData(int ordinal)
		{
			return this.GetDbDataReader(ordinal);
		}

		// Token: 0x06002C57 RID: 11351 RVA: 0x000BE7CC File Offset: 0x000BC9CC
		IDataReader IDataRecord.GetData(int ordinal)
		{
			return this.GetDbDataReader(ordinal);
		}

		// Token: 0x06002C58 RID: 11352 RVA: 0x00008E4B File Offset: 0x0000704B
		protected virtual DbDataReader GetDbDataReader(int ordinal)
		{
			throw ADP.NotSupported();
		}

		// Token: 0x06002C59 RID: 11353
		public abstract DateTime GetDateTime(int ordinal);

		// Token: 0x06002C5A RID: 11354
		public abstract decimal GetDecimal(int ordinal);

		// Token: 0x06002C5B RID: 11355
		public abstract double GetDouble(int ordinal);

		// Token: 0x06002C5C RID: 11356
		public abstract float GetFloat(int ordinal);

		// Token: 0x06002C5D RID: 11357
		public abstract Guid GetGuid(int ordinal);

		// Token: 0x06002C5E RID: 11358
		public abstract short GetInt16(int ordinal);

		// Token: 0x06002C5F RID: 11359
		public abstract int GetInt32(int ordinal);

		// Token: 0x06002C60 RID: 11360
		public abstract long GetInt64(int ordinal);

		// Token: 0x06002C61 RID: 11361 RVA: 0x000BE7D5 File Offset: 0x000BC9D5
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual Type GetProviderSpecificFieldType(int ordinal)
		{
			return this.GetFieldType(ordinal);
		}

		// Token: 0x06002C62 RID: 11362 RVA: 0x0006AE3E File Offset: 0x0006903E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual object GetProviderSpecificValue(int ordinal)
		{
			return this.GetValue(ordinal);
		}

		// Token: 0x06002C63 RID: 11363 RVA: 0x000BE7DE File Offset: 0x000BC9DE
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual int GetProviderSpecificValues(object[] values)
		{
			return this.GetValues(values);
		}

		// Token: 0x06002C64 RID: 11364
		public abstract string GetString(int ordinal);

		// Token: 0x06002C65 RID: 11365 RVA: 0x000BE7E8 File Offset: 0x000BC9E8
		public virtual Stream GetStream(int ordinal)
		{
			Stream stream;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				long num = 0L;
				byte[] array = new byte[4096];
				long bytes;
				do
				{
					bytes = this.GetBytes(ordinal, num, array, 0, array.Length);
					memoryStream.Write(array, 0, (int)bytes);
					num += bytes;
				}
				while (bytes > 0L);
				stream = new MemoryStream(memoryStream.ToArray(), false);
			}
			return stream;
		}

		// Token: 0x06002C66 RID: 11366 RVA: 0x000BE85C File Offset: 0x000BCA5C
		public virtual TextReader GetTextReader(int ordinal)
		{
			if (this.IsDBNull(ordinal))
			{
				return new StringReader(string.Empty);
			}
			return new StringReader(this.GetString(ordinal));
		}

		// Token: 0x06002C67 RID: 11367
		public abstract object GetValue(int ordinal);

		// Token: 0x06002C68 RID: 11368 RVA: 0x000BE87E File Offset: 0x000BCA7E
		public virtual T GetFieldValue<T>(int ordinal)
		{
			return (T)((object)this.GetValue(ordinal));
		}

		// Token: 0x06002C69 RID: 11369 RVA: 0x000BE88C File Offset: 0x000BCA8C
		public Task<T> GetFieldValueAsync<T>(int ordinal)
		{
			return this.GetFieldValueAsync<T>(ordinal, CancellationToken.None);
		}

		// Token: 0x06002C6A RID: 11370 RVA: 0x000BE89C File Offset: 0x000BCA9C
		public virtual Task<T> GetFieldValueAsync<T>(int ordinal, CancellationToken cancellationToken)
		{
			if (cancellationToken.IsCancellationRequested)
			{
				return ADP.CreatedTaskWithCancellation<T>();
			}
			Task<T> task;
			try
			{
				task = Task.FromResult<T>(this.GetFieldValue<T>(ordinal));
			}
			catch (Exception ex)
			{
				task = Task.FromException<T>(ex);
			}
			return task;
		}

		// Token: 0x06002C6B RID: 11371
		public abstract int GetValues(object[] values);

		// Token: 0x06002C6C RID: 11372
		public abstract bool IsDBNull(int ordinal);

		// Token: 0x06002C6D RID: 11373 RVA: 0x000BE8E4 File Offset: 0x000BCAE4
		public Task<bool> IsDBNullAsync(int ordinal)
		{
			return this.IsDBNullAsync(ordinal, CancellationToken.None);
		}

		// Token: 0x06002C6E RID: 11374 RVA: 0x000BE8F4 File Offset: 0x000BCAF4
		public virtual Task<bool> IsDBNullAsync(int ordinal, CancellationToken cancellationToken)
		{
			if (cancellationToken.IsCancellationRequested)
			{
				return ADP.CreatedTaskWithCancellation<bool>();
			}
			Task<bool> task;
			try
			{
				task = (this.IsDBNull(ordinal) ? ADP.TrueTask : ADP.FalseTask);
			}
			catch (Exception ex)
			{
				task = Task.FromException<bool>(ex);
			}
			return task;
		}

		// Token: 0x06002C6F RID: 11375
		public abstract bool NextResult();

		// Token: 0x06002C70 RID: 11376
		public abstract bool Read();

		// Token: 0x06002C71 RID: 11377 RVA: 0x000BE944 File Offset: 0x000BCB44
		public Task<bool> ReadAsync()
		{
			return this.ReadAsync(CancellationToken.None);
		}

		// Token: 0x06002C72 RID: 11378 RVA: 0x000BE954 File Offset: 0x000BCB54
		public virtual Task<bool> ReadAsync(CancellationToken cancellationToken)
		{
			if (cancellationToken.IsCancellationRequested)
			{
				return ADP.CreatedTaskWithCancellation<bool>();
			}
			Task<bool> task;
			try
			{
				task = (this.Read() ? ADP.TrueTask : ADP.FalseTask);
			}
			catch (Exception ex)
			{
				task = Task.FromException<bool>(ex);
			}
			return task;
		}

		// Token: 0x06002C73 RID: 11379 RVA: 0x000BE9A4 File Offset: 0x000BCBA4
		public Task<bool> NextResultAsync()
		{
			return this.NextResultAsync(CancellationToken.None);
		}

		// Token: 0x06002C74 RID: 11380 RVA: 0x000BE9B4 File Offset: 0x000BCBB4
		public virtual Task<bool> NextResultAsync(CancellationToken cancellationToken)
		{
			if (cancellationToken.IsCancellationRequested)
			{
				return ADP.CreatedTaskWithCancellation<bool>();
			}
			Task<bool> task;
			try
			{
				task = (this.NextResult() ? ADP.TrueTask : ADP.FalseTask);
			}
			catch (Exception ex)
			{
				task = Task.FromException<bool>(ex);
			}
			return task;
		}

		// Token: 0x06002C75 RID: 11381 RVA: 0x000BEA04 File Offset: 0x000BCC04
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

		// Token: 0x06002C76 RID: 11382 RVA: 0x000BEA38 File Offset: 0x000BCC38
		public virtual ValueTask DisposeAsync()
		{
			this.Dispose();
			return default(ValueTask);
		}
	}
}
