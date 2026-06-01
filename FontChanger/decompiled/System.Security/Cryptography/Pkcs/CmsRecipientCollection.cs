using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;

namespace System.Security.Cryptography.Pkcs
{
	// Token: 0x0200006A RID: 106
	public sealed class CmsRecipientCollection : ICollection, IEnumerable
	{
		// Token: 0x06000382 RID: 898 RVA: 0x00010ED2 File Offset: 0x0000F0D2
		public CmsRecipientCollection()
		{
			this._recipients = new List<CmsRecipient>();
		}

		// Token: 0x06000383 RID: 899 RVA: 0x00010EE5 File Offset: 0x0000F0E5
		public CmsRecipientCollection(CmsRecipient recipient)
		{
			this._recipients = new List<CmsRecipient>(1);
			this._recipients.Add(recipient);
		}

		// Token: 0x06000384 RID: 900 RVA: 0x00010F08 File Offset: 0x0000F108
		public CmsRecipientCollection(SubjectIdentifierType recipientIdentifierType, X509Certificate2Collection certificates)
		{
			if (certificates == null)
			{
				throw new NullReferenceException();
			}
			this._recipients = new List<CmsRecipient>(certificates.Count);
			for (int i = 0; i < certificates.Count; i++)
			{
				this._recipients.Add(new CmsRecipient(recipientIdentifierType, certificates[i]));
			}
		}

		// Token: 0x170000BE RID: 190
		public CmsRecipient this[int index]
		{
			get
			{
				if (index < 0 || index >= this._recipients.Count)
				{
					throw new ArgumentOutOfRangeException("index", "Index was out of range. Must be non-negative and less than the size of the collection.");
				}
				return this._recipients[index];
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000386 RID: 902 RVA: 0x00010F8E File Offset: 0x0000F18E
		public int Count
		{
			get
			{
				return this._recipients.Count;
			}
		}

		// Token: 0x06000387 RID: 903 RVA: 0x00010F9B File Offset: 0x0000F19B
		public int Add(CmsRecipient recipient)
		{
			if (recipient == null)
			{
				throw new ArgumentNullException("recipient");
			}
			int count = this._recipients.Count;
			this._recipients.Add(recipient);
			return count;
		}

		// Token: 0x06000388 RID: 904 RVA: 0x00010FC2 File Offset: 0x0000F1C2
		public void Remove(CmsRecipient recipient)
		{
			if (recipient == null)
			{
				throw new ArgumentNullException("recipient");
			}
			this._recipients.Remove(recipient);
		}

		// Token: 0x06000389 RID: 905 RVA: 0x00010FDF File Offset: 0x0000F1DF
		public CmsRecipientEnumerator GetEnumerator()
		{
			return new CmsRecipientEnumerator(this);
		}

		// Token: 0x0600038A RID: 906 RVA: 0x00010FDF File Offset: 0x0000F1DF
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new CmsRecipientEnumerator(this);
		}

		// Token: 0x0600038B RID: 907 RVA: 0x00010FE8 File Offset: 0x0000F1E8
		public void CopyTo(Array array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (array.Rank != 1)
			{
				throw new ArgumentException("Only single dimensional arrays are supported for the requested action.");
			}
			if (index < 0 || index >= array.Length)
			{
				throw new ArgumentOutOfRangeException("index", "Index was out of range. Must be non-negative and less than the size of the collection.");
			}
			if (index > array.Length - this.Count)
			{
				throw new ArgumentException("Offset and length were out of bounds for the array or count is greater than the number of elements from index to the end of the source collection.");
			}
			for (int i = 0; i < this.Count; i++)
			{
				array.SetValue(this[i], index);
				index++;
			}
		}

		// Token: 0x0600038C RID: 908 RVA: 0x00011074 File Offset: 0x0000F274
		public void CopyTo(CmsRecipient[] array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (index < 0 || index >= array.Length)
			{
				throw new ArgumentOutOfRangeException("index", "Index was out of range. Must be non-negative and less than the size of the collection.");
			}
			if (index > array.Length - this.Count)
			{
				throw new ArgumentException("Offset and length were out of bounds for the array or count is greater than the number of elements from index to the end of the source collection.");
			}
			this._recipients.CopyTo(array, index);
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x0600038D RID: 909 RVA: 0x00002856 File Offset: 0x00000A56
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x0600038E RID: 910 RVA: 0x00002859 File Offset: 0x00000A59
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x04000266 RID: 614
		private readonly List<CmsRecipient> _recipients;
	}
}
