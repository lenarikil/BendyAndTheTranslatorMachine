using System;

namespace System.Security.Cryptography.Pkcs
{
	// Token: 0x02000079 RID: 121
	public class Pkcs9AttributeObject : AsnEncodedData
	{
		// Token: 0x060003FA RID: 1018 RVA: 0x000128BC File Offset: 0x00010ABC
		public Pkcs9AttributeObject()
		{
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x000128C4 File Offset: 0x00010AC4
		public Pkcs9AttributeObject(string oid, byte[] encodedData)
			: this(new AsnEncodedData(oid, encodedData))
		{
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x000128D3 File Offset: 0x00010AD3
		public Pkcs9AttributeObject(Oid oid, byte[] encodedData)
			: this(new AsnEncodedData(oid, encodedData))
		{
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x000128E4 File Offset: 0x00010AE4
		public Pkcs9AttributeObject(AsnEncodedData asnEncodedData)
			: base(asnEncodedData)
		{
			if (asnEncodedData.Oid == null)
			{
				throw new ArgumentNullException("Oid");
			}
			string value = base.Oid.Value;
			if (value == null)
			{
				throw new ArgumentNullException("oid.Value");
			}
			if (value.Length == 0)
			{
				throw new ArgumentException("String cannot be empty or null.", "oid.Value");
			}
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x0001293B File Offset: 0x00010B3B
		internal Pkcs9AttributeObject(Oid oid)
		{
			base.Oid = oid;
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060003FF RID: 1023 RVA: 0x0001294A File Offset: 0x00010B4A
		public new Oid Oid
		{
			get
			{
				return base.Oid;
			}
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x00012952 File Offset: 0x00010B52
		public override void CopyFrom(AsnEncodedData asnEncodedData)
		{
			if (asnEncodedData == null)
			{
				throw new ArgumentNullException("asnEncodedData");
			}
			if (!(asnEncodedData is Pkcs9AttributeObject))
			{
				throw new ArgumentException("The parameter should be a PKCS 9 attribute.");
			}
			base.CopyFrom(asnEncodedData);
		}
	}
}
