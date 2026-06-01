using System;
using System.Collections;
using System.Collections.Generic;
using Unity;

namespace System.Net
{
	// Token: 0x0200068C RID: 1676
	public class HttpListenerPrefixCollection : ICollection<string>, IEnumerable<string>, IEnumerable
	{
		// Token: 0x060034EF RID: 13551 RVA: 0x000B9144 File Offset: 0x000B7344
		internal HttpListenerPrefixCollection(HttpListener listener)
		{
			this.prefixes = new List<string>();
			base..ctor();
			this.listener = listener;
		}

		// Token: 0x17000AB3 RID: 2739
		// (get) Token: 0x060034F0 RID: 13552 RVA: 0x000B915E File Offset: 0x000B735E
		public int Count
		{
			get
			{
				return this.prefixes.Count;
			}
		}

		// Token: 0x17000AB4 RID: 2740
		// (get) Token: 0x060034F1 RID: 13553 RVA: 0x00003062 File Offset: 0x00001262
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000AB5 RID: 2741
		// (get) Token: 0x060034F2 RID: 13554 RVA: 0x00003062 File Offset: 0x00001262
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060034F3 RID: 13555 RVA: 0x000B916C File Offset: 0x000B736C
		public void Add(string uriPrefix)
		{
			this.listener.CheckDisposed();
			ListenerPrefix.CheckUri(uriPrefix);
			if (this.prefixes.Contains(uriPrefix))
			{
				return;
			}
			this.prefixes.Add(uriPrefix);
			if (this.listener.IsListening)
			{
				EndPointManager.AddPrefix(uriPrefix, this.listener);
			}
		}

		// Token: 0x060034F4 RID: 13556 RVA: 0x000B91BE File Offset: 0x000B73BE
		public void Clear()
		{
			this.listener.CheckDisposed();
			this.prefixes.Clear();
			if (this.listener.IsListening)
			{
				EndPointManager.RemoveListener(this.listener);
			}
		}

		// Token: 0x060034F5 RID: 13557 RVA: 0x000B91EE File Offset: 0x000B73EE
		public bool Contains(string uriPrefix)
		{
			this.listener.CheckDisposed();
			return this.prefixes.Contains(uriPrefix);
		}

		// Token: 0x060034F6 RID: 13558 RVA: 0x000B9207 File Offset: 0x000B7407
		public void CopyTo(string[] array, int offset)
		{
			this.listener.CheckDisposed();
			this.prefixes.CopyTo(array, offset);
		}

		// Token: 0x060034F7 RID: 13559 RVA: 0x000B9221 File Offset: 0x000B7421
		public void CopyTo(Array array, int offset)
		{
			this.listener.CheckDisposed();
			((ICollection)this.prefixes).CopyTo(array, offset);
		}

		// Token: 0x060034F8 RID: 13560 RVA: 0x000B923B File Offset: 0x000B743B
		public IEnumerator<string> GetEnumerator()
		{
			return this.prefixes.GetEnumerator();
		}

		// Token: 0x060034F9 RID: 13561 RVA: 0x000B923B File Offset: 0x000B743B
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.prefixes.GetEnumerator();
		}

		// Token: 0x060034FA RID: 13562 RVA: 0x000B9250 File Offset: 0x000B7450
		public bool Remove(string uriPrefix)
		{
			this.listener.CheckDisposed();
			if (uriPrefix == null)
			{
				throw new ArgumentNullException("uriPrefix");
			}
			bool flag = this.prefixes.Remove(uriPrefix);
			if (flag && this.listener.IsListening)
			{
				EndPointManager.RemovePrefix(uriPrefix, this.listener);
			}
			return flag;
		}

		// Token: 0x060034FB RID: 13563 RVA: 0x00013BCA File Offset: 0x00011DCA
		internal HttpListenerPrefixCollection()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x04001EE7 RID: 7911
		private List<string> prefixes;

		// Token: 0x04001EE8 RID: 7912
		private HttpListener listener;
	}
}
