using System;
using System.Collections;

namespace System.Xml.Serialization
{
	// Token: 0x02000301 RID: 769
	public abstract class XmlSerializerImplementation
	{
		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x06001FE2 RID: 8162 RVA: 0x00005BD6 File Offset: 0x00003DD6
		public virtual XmlSerializationReader Reader
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x06001FE3 RID: 8163 RVA: 0x00005BD6 File Offset: 0x00003DD6
		public virtual XmlSerializationWriter Writer
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x06001FE4 RID: 8164 RVA: 0x00005BD6 File Offset: 0x00003DD6
		public virtual Hashtable ReadMethods
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x06001FE5 RID: 8165 RVA: 0x00005BD6 File Offset: 0x00003DD6
		public virtual Hashtable WriteMethods
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x06001FE6 RID: 8166 RVA: 0x00005BD6 File Offset: 0x00003DD6
		public virtual Hashtable TypedSerializers
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x06001FE7 RID: 8167 RVA: 0x00005BD6 File Offset: 0x00003DD6
		public virtual bool CanSerialize(Type type)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001FE8 RID: 8168 RVA: 0x00005BD6 File Offset: 0x00003DD6
		public virtual XmlSerializer GetSerializer(Type type)
		{
			throw new NotSupportedException();
		}
	}
}
