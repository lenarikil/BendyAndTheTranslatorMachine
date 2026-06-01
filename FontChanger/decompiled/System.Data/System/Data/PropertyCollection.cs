using System;
using System.Collections;
using System.Runtime.Serialization;

namespace System.Data
{
	// Token: 0x02000115 RID: 277
	[Serializable]
	public class PropertyCollection : Hashtable, ICloneable
	{
		// Token: 0x06000F9A RID: 3994 RVA: 0x0003FD90 File Offset: 0x0003DF90
		public PropertyCollection()
		{
		}

		// Token: 0x06000F9B RID: 3995 RVA: 0x0003FD98 File Offset: 0x0003DF98
		protected PropertyCollection(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x06000F9C RID: 3996 RVA: 0x0003FDA4 File Offset: 0x0003DFA4
		public override object Clone()
		{
			PropertyCollection propertyCollection = new PropertyCollection();
			foreach (object obj in this)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				propertyCollection.Add(dictionaryEntry.Key, dictionaryEntry.Value);
			}
			return propertyCollection;
		}
	}
}
