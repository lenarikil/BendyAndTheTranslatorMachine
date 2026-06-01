using System;
using System.Collections;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x020002D6 RID: 726
	[Serializable]
	public class X509CertificateCollection : CollectionBase
	{
		// Token: 0x060016D0 RID: 5840 RVA: 0x0004E358 File Offset: 0x0004C558
		public X509CertificateCollection()
		{
		}

		// Token: 0x060016D1 RID: 5841 RVA: 0x0005AF2C File Offset: 0x0005912C
		public X509CertificateCollection(X509Certificate[] value)
		{
			this.AddRange(value);
		}

		// Token: 0x060016D2 RID: 5842 RVA: 0x0005AF3B File Offset: 0x0005913B
		public X509CertificateCollection(X509CertificateCollection value)
		{
			this.AddRange(value);
		}

		// Token: 0x17000461 RID: 1121
		public X509Certificate this[int index]
		{
			get
			{
				return (X509Certificate)base.InnerList[index];
			}
			set
			{
				base.InnerList[index] = value;
			}
		}

		// Token: 0x060016D5 RID: 5845 RVA: 0x0005AF5D File Offset: 0x0005915D
		public int Add(X509Certificate value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			return base.InnerList.Add(value);
		}

		// Token: 0x060016D6 RID: 5846 RVA: 0x0005AF7C File Offset: 0x0005917C
		public void AddRange(X509Certificate[] value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			for (int i = 0; i < value.Length; i++)
			{
				base.InnerList.Add(value[i]);
			}
		}

		// Token: 0x060016D7 RID: 5847 RVA: 0x0005AFB4 File Offset: 0x000591B4
		public void AddRange(X509CertificateCollection value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			for (int i = 0; i < value.InnerList.Count; i++)
			{
				base.InnerList.Add(value[i]);
			}
		}

		// Token: 0x060016D8 RID: 5848 RVA: 0x0005AFF8 File Offset: 0x000591F8
		public bool Contains(X509Certificate value)
		{
			if (value == null)
			{
				return false;
			}
			byte[] certHash = value.GetCertHash();
			for (int i = 0; i < base.InnerList.Count; i++)
			{
				X509Certificate x509Certificate = (X509Certificate)base.InnerList[i];
				if (this.Compare(x509Certificate.GetCertHash(), certHash))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060016D9 RID: 5849 RVA: 0x0004E442 File Offset: 0x0004C642
		public void CopyTo(X509Certificate[] array, int index)
		{
			base.InnerList.CopyTo(array, index);
		}

		// Token: 0x060016DA RID: 5850 RVA: 0x0005B04B File Offset: 0x0005924B
		public new X509CertificateCollection.X509CertificateEnumerator GetEnumerator()
		{
			return new X509CertificateCollection.X509CertificateEnumerator(this);
		}

		// Token: 0x060016DB RID: 5851 RVA: 0x0005B053 File Offset: 0x00059253
		public override int GetHashCode()
		{
			return base.InnerList.GetHashCode();
		}

		// Token: 0x060016DC RID: 5852 RVA: 0x0004E451 File Offset: 0x0004C651
		public int IndexOf(X509Certificate value)
		{
			return base.InnerList.IndexOf(value);
		}

		// Token: 0x060016DD RID: 5853 RVA: 0x0004E45F File Offset: 0x0004C65F
		public void Insert(int index, X509Certificate value)
		{
			base.InnerList.Insert(index, value);
		}

		// Token: 0x060016DE RID: 5854 RVA: 0x0005B060 File Offset: 0x00059260
		public void Remove(X509Certificate value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (this.IndexOf(value) == -1)
			{
				throw new ArgumentException("value", global::Locale.GetText("Not part of the collection."));
			}
			base.InnerList.Remove(value);
		}

		// Token: 0x060016DF RID: 5855 RVA: 0x0005B09C File Offset: 0x0005929C
		private bool Compare(byte[] array1, byte[] array2)
		{
			if (array1 == null && array2 == null)
			{
				return true;
			}
			if (array1 == null || array2 == null)
			{
				return false;
			}
			if (array1.Length != array2.Length)
			{
				return false;
			}
			for (int i = 0; i < array1.Length; i++)
			{
				if (array1[i] != array2[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x020002D7 RID: 727
		public class X509CertificateEnumerator : IEnumerator
		{
			// Token: 0x060016E0 RID: 5856 RVA: 0x0005B0DC File Offset: 0x000592DC
			public X509CertificateEnumerator(X509CertificateCollection mappings)
			{
				this.enumerator = ((IEnumerable)mappings).GetEnumerator();
			}

			// Token: 0x17000462 RID: 1122
			// (get) Token: 0x060016E1 RID: 5857 RVA: 0x0005B0F0 File Offset: 0x000592F0
			public X509Certificate Current
			{
				get
				{
					return (X509Certificate)this.enumerator.Current;
				}
			}

			// Token: 0x17000463 RID: 1123
			// (get) Token: 0x060016E2 RID: 5858 RVA: 0x0005B102 File Offset: 0x00059302
			object IEnumerator.Current
			{
				get
				{
					return this.enumerator.Current;
				}
			}

			// Token: 0x060016E3 RID: 5859 RVA: 0x0005B10F File Offset: 0x0005930F
			bool IEnumerator.MoveNext()
			{
				return this.enumerator.MoveNext();
			}

			// Token: 0x060016E4 RID: 5860 RVA: 0x0005B11C File Offset: 0x0005931C
			void IEnumerator.Reset()
			{
				this.enumerator.Reset();
			}

			// Token: 0x060016E5 RID: 5861 RVA: 0x0005B10F File Offset: 0x0005930F
			public bool MoveNext()
			{
				return this.enumerator.MoveNext();
			}

			// Token: 0x060016E6 RID: 5862 RVA: 0x0005B11C File Offset: 0x0005931C
			public void Reset()
			{
				this.enumerator.Reset();
			}

			// Token: 0x04000D00 RID: 3328
			private IEnumerator enumerator;
		}
	}
}
