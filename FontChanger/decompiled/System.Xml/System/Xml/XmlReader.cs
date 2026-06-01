using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace System.Xml
{
	// Token: 0x0200009B RID: 155
	[DebuggerDisplay("{debuggerDisplayProxy}")]
	[DebuggerDisplay("{debuggerDisplayProxy}")]
	public abstract class XmlReader : IDisposable
	{
		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060005C9 RID: 1481 RVA: 0x0001DA42 File Offset: 0x0001BC42
		public virtual XmlReaderSettings Settings
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060005CA RID: 1482
		public abstract XmlNodeType NodeType { get; }

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060005CB RID: 1483 RVA: 0x0001E4D6 File Offset: 0x0001C6D6
		public virtual string Name
		{
			get
			{
				if (this.Prefix.Length == 0)
				{
					return this.LocalName;
				}
				return this.NameTable.Add(this.Prefix + ":" + this.LocalName);
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060005CC RID: 1484
		public abstract string LocalName { get; }

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060005CD RID: 1485
		public abstract string NamespaceURI { get; }

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060005CE RID: 1486
		public abstract string Prefix { get; }

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060005CF RID: 1487 RVA: 0x0001E50D File Offset: 0x0001C70D
		public virtual bool HasValue
		{
			get
			{
				return XmlReader.HasValueInternal(this.NodeType);
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060005D0 RID: 1488
		public abstract string Value { get; }

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060005D1 RID: 1489
		public abstract int Depth { get; }

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060005D2 RID: 1490
		public abstract string BaseURI { get; }

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060005D3 RID: 1491
		public abstract bool IsEmptyElement { get; }

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060005D4 RID: 1492 RVA: 0x0000D1C5 File Offset: 0x0000B3C5
		public virtual bool IsDefault
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060005D5 RID: 1493 RVA: 0x0001E51A File Offset: 0x0001C71A
		public virtual char QuoteChar
		{
			get
			{
				return '"';
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060005D6 RID: 1494 RVA: 0x0000D1C5 File Offset: 0x0000B3C5
		public virtual XmlSpace XmlSpace
		{
			get
			{
				return XmlSpace.None;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060005D7 RID: 1495 RVA: 0x0001E51E File Offset: 0x0001C71E
		public virtual string XmlLang
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060005D8 RID: 1496 RVA: 0x0001E525 File Offset: 0x0001C725
		public virtual IXmlSchemaInfo SchemaInfo
		{
			get
			{
				return this as IXmlSchemaInfo;
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060005D9 RID: 1497 RVA: 0x0001E52D File Offset: 0x0001C72D
		public virtual Type ValueType
		{
			get
			{
				return typeof(string);
			}
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x0001E539 File Offset: 0x0001C739
		public virtual object ReadContentAsObject()
		{
			if (!this.CanReadContentAs())
			{
				throw this.CreateReadContentAsException("ReadContentAsObject");
			}
			return this.InternalReadContentAsString();
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x0001E558 File Offset: 0x0001C758
		public virtual bool ReadContentAsBoolean()
		{
			if (!this.CanReadContentAs())
			{
				throw this.CreateReadContentAsException("ReadContentAsBoolean");
			}
			bool flag;
			try
			{
				flag = XmlConvert.ToBoolean(this.InternalReadContentAsString());
			}
			catch (FormatException ex)
			{
				throw new XmlException("Content cannot be converted to the type {0}.", "Boolean", ex, this as IXmlLineInfo);
			}
			return flag;
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x0001E5B4 File Offset: 0x0001C7B4
		public virtual DateTime ReadContentAsDateTime()
		{
			if (!this.CanReadContentAs())
			{
				throw this.CreateReadContentAsException("ReadContentAsDateTime");
			}
			DateTime dateTime;
			try
			{
				dateTime = XmlConvert.ToDateTime(this.InternalReadContentAsString(), XmlDateTimeSerializationMode.RoundtripKind);
			}
			catch (FormatException ex)
			{
				throw new XmlException("Content cannot be converted to the type {0}.", "DateTime", ex, this as IXmlLineInfo);
			}
			return dateTime;
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x0001E610 File Offset: 0x0001C810
		public virtual DateTimeOffset ReadContentAsDateTimeOffset()
		{
			if (!this.CanReadContentAs())
			{
				throw this.CreateReadContentAsException("ReadContentAsDateTimeOffset");
			}
			DateTimeOffset dateTimeOffset;
			try
			{
				dateTimeOffset = XmlConvert.ToDateTimeOffset(this.InternalReadContentAsString());
			}
			catch (FormatException ex)
			{
				throw new XmlException("Content cannot be converted to the type {0}.", "DateTimeOffset", ex, this as IXmlLineInfo);
			}
			return dateTimeOffset;
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x0001E66C File Offset: 0x0001C86C
		public virtual double ReadContentAsDouble()
		{
			if (!this.CanReadContentAs())
			{
				throw this.CreateReadContentAsException("ReadContentAsDouble");
			}
			double num;
			try
			{
				num = XmlConvert.ToDouble(this.InternalReadContentAsString());
			}
			catch (FormatException ex)
			{
				throw new XmlException("Content cannot be converted to the type {0}.", "Double", ex, this as IXmlLineInfo);
			}
			return num;
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x0001E6C8 File Offset: 0x0001C8C8
		public virtual float ReadContentAsFloat()
		{
			if (!this.CanReadContentAs())
			{
				throw this.CreateReadContentAsException("ReadContentAsFloat");
			}
			float num;
			try
			{
				num = XmlConvert.ToSingle(this.InternalReadContentAsString());
			}
			catch (FormatException ex)
			{
				throw new XmlException("Content cannot be converted to the type {0}.", "Float", ex, this as IXmlLineInfo);
			}
			return num;
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x0001E724 File Offset: 0x0001C924
		public virtual decimal ReadContentAsDecimal()
		{
			if (!this.CanReadContentAs())
			{
				throw this.CreateReadContentAsException("ReadContentAsDecimal");
			}
			decimal num;
			try
			{
				num = XmlConvert.ToDecimal(this.InternalReadContentAsString());
			}
			catch (FormatException ex)
			{
				throw new XmlException("Content cannot be converted to the type {0}.", "Decimal", ex, this as IXmlLineInfo);
			}
			return num;
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x0001E780 File Offset: 0x0001C980
		public virtual int ReadContentAsInt()
		{
			if (!this.CanReadContentAs())
			{
				throw this.CreateReadContentAsException("ReadContentAsInt");
			}
			int num;
			try
			{
				num = XmlConvert.ToInt32(this.InternalReadContentAsString());
			}
			catch (FormatException ex)
			{
				throw new XmlException("Content cannot be converted to the type {0}.", "Int", ex, this as IXmlLineInfo);
			}
			return num;
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x0001E7DC File Offset: 0x0001C9DC
		public virtual long ReadContentAsLong()
		{
			if (!this.CanReadContentAs())
			{
				throw this.CreateReadContentAsException("ReadContentAsLong");
			}
			long num;
			try
			{
				num = XmlConvert.ToInt64(this.InternalReadContentAsString());
			}
			catch (FormatException ex)
			{
				throw new XmlException("Content cannot be converted to the type {0}.", "Long", ex, this as IXmlLineInfo);
			}
			return num;
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x0001E838 File Offset: 0x0001CA38
		public virtual string ReadContentAsString()
		{
			if (!this.CanReadContentAs())
			{
				throw this.CreateReadContentAsException("ReadContentAsString");
			}
			return this.InternalReadContentAsString();
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x0001E854 File Offset: 0x0001CA54
		public virtual object ReadContentAs(Type returnType, IXmlNamespaceResolver namespaceResolver)
		{
			if (!this.CanReadContentAs())
			{
				throw this.CreateReadContentAsException("ReadContentAs");
			}
			string text = this.InternalReadContentAsString();
			if (returnType == typeof(string))
			{
				return text;
			}
			object obj;
			try
			{
				obj = XmlUntypedConverter.Untyped.ChangeType(text, returnType, (namespaceResolver == null) ? (this as IXmlNamespaceResolver) : namespaceResolver);
			}
			catch (FormatException ex)
			{
				throw new XmlException("Content cannot be converted to the type {0}.", returnType.ToString(), ex, this as IXmlLineInfo);
			}
			catch (InvalidCastException ex2)
			{
				throw new XmlException("Content cannot be converted to the type {0}.", returnType.ToString(), ex2, this as IXmlLineInfo);
			}
			return obj;
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x0001E8FC File Offset: 0x0001CAFC
		public virtual object ReadElementContentAsObject()
		{
			if (this.SetupReadElementContentAsXxx("ReadElementContentAsObject"))
			{
				object obj = this.ReadContentAsObject();
				this.FinishReadElementContentAsXxx();
				return obj;
			}
			return string.Empty;
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x0001E91D File Offset: 0x0001CB1D
		public virtual object ReadElementContentAsObject(string localName, string namespaceURI)
		{
			this.CheckElement(localName, namespaceURI);
			return this.ReadElementContentAsObject();
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x0001E92D File Offset: 0x0001CB2D
		public virtual bool ReadElementContentAsBoolean()
		{
			if (this.SetupReadElementContentAsXxx("ReadElementContentAsBoolean"))
			{
				bool flag = this.ReadContentAsBoolean();
				this.FinishReadElementContentAsXxx();
				return flag;
			}
			return XmlConvert.ToBoolean(string.Empty);
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x0001E953 File Offset: 0x0001CB53
		public virtual bool ReadElementContentAsBoolean(string localName, string namespaceURI)
		{
			this.CheckElement(localName, namespaceURI);
			return this.ReadElementContentAsBoolean();
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x0001E963 File Offset: 0x0001CB63
		public virtual DateTime ReadElementContentAsDateTime()
		{
			if (this.SetupReadElementContentAsXxx("ReadElementContentAsDateTime"))
			{
				DateTime dateTime = this.ReadContentAsDateTime();
				this.FinishReadElementContentAsXxx();
				return dateTime;
			}
			return XmlConvert.ToDateTime(string.Empty, XmlDateTimeSerializationMode.RoundtripKind);
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x0001E98A File Offset: 0x0001CB8A
		public virtual DateTime ReadElementContentAsDateTime(string localName, string namespaceURI)
		{
			this.CheckElement(localName, namespaceURI);
			return this.ReadElementContentAsDateTime();
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x0001E99A File Offset: 0x0001CB9A
		public virtual double ReadElementContentAsDouble()
		{
			if (this.SetupReadElementContentAsXxx("ReadElementContentAsDouble"))
			{
				double num = this.ReadContentAsDouble();
				this.FinishReadElementContentAsXxx();
				return num;
			}
			return XmlConvert.ToDouble(string.Empty);
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x0001E9C0 File Offset: 0x0001CBC0
		public virtual double ReadElementContentAsDouble(string localName, string namespaceURI)
		{
			this.CheckElement(localName, namespaceURI);
			return this.ReadElementContentAsDouble();
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x0001E9D0 File Offset: 0x0001CBD0
		public virtual float ReadElementContentAsFloat()
		{
			if (this.SetupReadElementContentAsXxx("ReadElementContentAsFloat"))
			{
				float num = this.ReadContentAsFloat();
				this.FinishReadElementContentAsXxx();
				return num;
			}
			return XmlConvert.ToSingle(string.Empty);
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x0001E9F6 File Offset: 0x0001CBF6
		public virtual float ReadElementContentAsFloat(string localName, string namespaceURI)
		{
			this.CheckElement(localName, namespaceURI);
			return this.ReadElementContentAsFloat();
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x0001EA06 File Offset: 0x0001CC06
		public virtual decimal ReadElementContentAsDecimal()
		{
			if (this.SetupReadElementContentAsXxx("ReadElementContentAsDecimal"))
			{
				decimal num = this.ReadContentAsDecimal();
				this.FinishReadElementContentAsXxx();
				return num;
			}
			return XmlConvert.ToDecimal(string.Empty);
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x0001EA2C File Offset: 0x0001CC2C
		public virtual decimal ReadElementContentAsDecimal(string localName, string namespaceURI)
		{
			this.CheckElement(localName, namespaceURI);
			return this.ReadElementContentAsDecimal();
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x0001EA3C File Offset: 0x0001CC3C
		public virtual int ReadElementContentAsInt()
		{
			if (this.SetupReadElementContentAsXxx("ReadElementContentAsInt"))
			{
				int num = this.ReadContentAsInt();
				this.FinishReadElementContentAsXxx();
				return num;
			}
			return XmlConvert.ToInt32(string.Empty);
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x0001EA62 File Offset: 0x0001CC62
		public virtual int ReadElementContentAsInt(string localName, string namespaceURI)
		{
			this.CheckElement(localName, namespaceURI);
			return this.ReadElementContentAsInt();
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x0001EA72 File Offset: 0x0001CC72
		public virtual long ReadElementContentAsLong()
		{
			if (this.SetupReadElementContentAsXxx("ReadElementContentAsLong"))
			{
				long num = this.ReadContentAsLong();
				this.FinishReadElementContentAsXxx();
				return num;
			}
			return XmlConvert.ToInt64(string.Empty);
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x0001EA98 File Offset: 0x0001CC98
		public virtual long ReadElementContentAsLong(string localName, string namespaceURI)
		{
			this.CheckElement(localName, namespaceURI);
			return this.ReadElementContentAsLong();
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x0001EAA8 File Offset: 0x0001CCA8
		public virtual string ReadElementContentAsString()
		{
			if (this.SetupReadElementContentAsXxx("ReadElementContentAsString"))
			{
				string text = this.ReadContentAsString();
				this.FinishReadElementContentAsXxx();
				return text;
			}
			return string.Empty;
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x0001EAC9 File Offset: 0x0001CCC9
		public virtual string ReadElementContentAsString(string localName, string namespaceURI)
		{
			this.CheckElement(localName, namespaceURI);
			return this.ReadElementContentAsString();
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x0001EADC File Offset: 0x0001CCDC
		public virtual object ReadElementContentAs(Type returnType, IXmlNamespaceResolver namespaceResolver)
		{
			if (this.SetupReadElementContentAsXxx("ReadElementContentAs"))
			{
				object obj = this.ReadContentAs(returnType, namespaceResolver);
				this.FinishReadElementContentAsXxx();
				return obj;
			}
			if (!(returnType == typeof(string)))
			{
				return XmlUntypedConverter.Untyped.ChangeType(string.Empty, returnType, namespaceResolver);
			}
			return string.Empty;
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x0001EB2E File Offset: 0x0001CD2E
		public virtual object ReadElementContentAs(Type returnType, IXmlNamespaceResolver namespaceResolver, string localName, string namespaceURI)
		{
			this.CheckElement(localName, namespaceURI);
			return this.ReadElementContentAs(returnType, namespaceResolver);
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060005F9 RID: 1529
		public abstract int AttributeCount { get; }

		// Token: 0x060005FA RID: 1530
		public abstract string GetAttribute(string name);

		// Token: 0x060005FB RID: 1531
		public abstract string GetAttribute(string name, string namespaceURI);

		// Token: 0x060005FC RID: 1532
		public abstract string GetAttribute(int i);

		// Token: 0x170000C5 RID: 197
		public virtual string this[int i]
		{
			get
			{
				return this.GetAttribute(i);
			}
		}

		// Token: 0x170000C6 RID: 198
		public virtual string this[string name]
		{
			get
			{
				return this.GetAttribute(name);
			}
		}

		// Token: 0x170000C7 RID: 199
		public virtual string this[string name, string namespaceURI]
		{
			get
			{
				return this.GetAttribute(name, namespaceURI);
			}
		}

		// Token: 0x06000600 RID: 1536
		public abstract bool MoveToAttribute(string name);

		// Token: 0x06000601 RID: 1537
		public abstract bool MoveToAttribute(string name, string ns);

		// Token: 0x06000602 RID: 1538 RVA: 0x0001EB60 File Offset: 0x0001CD60
		public virtual void MoveToAttribute(int i)
		{
			if (i < 0 || i >= this.AttributeCount)
			{
				throw new ArgumentOutOfRangeException("i");
			}
			this.MoveToElement();
			this.MoveToFirstAttribute();
			for (int j = 0; j < i; j++)
			{
				this.MoveToNextAttribute();
			}
		}

		// Token: 0x06000603 RID: 1539
		public abstract bool MoveToFirstAttribute();

		// Token: 0x06000604 RID: 1540
		public abstract bool MoveToNextAttribute();

		// Token: 0x06000605 RID: 1541
		public abstract bool MoveToElement();

		// Token: 0x06000606 RID: 1542
		public abstract bool ReadAttributeValue();

		// Token: 0x06000607 RID: 1543
		public abstract bool Read();

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000608 RID: 1544
		public abstract bool EOF { get; }

		// Token: 0x06000609 RID: 1545 RVA: 0x0000B528 File Offset: 0x00009728
		public virtual void Close()
		{
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600060A RID: 1546
		public abstract ReadState ReadState { get; }

		// Token: 0x0600060B RID: 1547 RVA: 0x0001EBA6 File Offset: 0x0001CDA6
		public virtual void Skip()
		{
			if (this.ReadState != ReadState.Interactive)
			{
				return;
			}
			this.SkipSubtree();
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x0600060C RID: 1548
		public abstract XmlNameTable NameTable { get; }

		// Token: 0x0600060D RID: 1549
		public abstract string LookupNamespace(string prefix);

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x0600060E RID: 1550 RVA: 0x0000D1C5 File Offset: 0x0000B3C5
		public virtual bool CanResolveEntity
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600060F RID: 1551
		public abstract void ResolveEntity();

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000610 RID: 1552 RVA: 0x0000D1C5 File Offset: 0x0000B3C5
		public virtual bool CanReadBinaryContent
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x0001EBB9 File Offset: 0x0001CDB9
		public virtual int ReadContentAsBase64(byte[] buffer, int index, int count)
		{
			throw new NotSupportedException(Res.GetString("{0} method is not supported on this XmlReader. Use CanReadBinaryContent property to find out if a reader implements it.", new object[] { "ReadContentAsBase64" }));
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x0001EBD8 File Offset: 0x0001CDD8
		public virtual int ReadElementContentAsBase64(byte[] buffer, int index, int count)
		{
			throw new NotSupportedException(Res.GetString("{0} method is not supported on this XmlReader. Use CanReadBinaryContent property to find out if a reader implements it.", new object[] { "ReadElementContentAsBase64" }));
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x0001EBF7 File Offset: 0x0001CDF7
		public virtual int ReadContentAsBinHex(byte[] buffer, int index, int count)
		{
			throw new NotSupportedException(Res.GetString("{0} method is not supported on this XmlReader. Use CanReadBinaryContent property to find out if a reader implements it.", new object[] { "ReadContentAsBinHex" }));
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x0001EC16 File Offset: 0x0001CE16
		public virtual int ReadElementContentAsBinHex(byte[] buffer, int index, int count)
		{
			throw new NotSupportedException(Res.GetString("{0} method is not supported on this XmlReader. Use CanReadBinaryContent property to find out if a reader implements it.", new object[] { "ReadElementContentAsBinHex" }));
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000615 RID: 1557 RVA: 0x0000D1C5 File Offset: 0x0000B3C5
		public virtual bool CanReadValueChunk
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x0001EC35 File Offset: 0x0001CE35
		public virtual int ReadValueChunk(char[] buffer, int index, int count)
		{
			throw new NotSupportedException(Res.GetString("ReadValueChunk method is not supported on this XmlReader. Use CanReadValueChunk property to find out if an XmlReader implements it."));
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x0001EC48 File Offset: 0x0001CE48
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual string ReadString()
		{
			if (this.ReadState != ReadState.Interactive)
			{
				return string.Empty;
			}
			this.MoveToElement();
			if (this.NodeType == XmlNodeType.Element)
			{
				if (this.IsEmptyElement)
				{
					return string.Empty;
				}
				if (!this.Read())
				{
					throw new InvalidOperationException(Res.GetString("Operation is not valid due to the current state of the object."));
				}
				if (this.NodeType == XmlNodeType.EndElement)
				{
					return string.Empty;
				}
			}
			string text = string.Empty;
			while (XmlReader.IsTextualNode(this.NodeType))
			{
				text += this.Value;
				if (!this.Read())
				{
					break;
				}
			}
			return text;
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x0001ECD8 File Offset: 0x0001CED8
		public virtual XmlNodeType MoveToContent()
		{
			for (;;)
			{
				XmlNodeType nodeType = this.NodeType;
				switch (nodeType)
				{
				case XmlNodeType.Element:
				case XmlNodeType.Text:
				case XmlNodeType.CDATA:
				case XmlNodeType.EntityReference:
					goto IL_0033;
				case XmlNodeType.Attribute:
					goto IL_002C;
				default:
					if (nodeType - XmlNodeType.EndElement <= 1)
					{
						goto IL_0033;
					}
					if (!this.Read())
					{
						goto Block_2;
					}
					break;
				}
			}
			IL_002C:
			this.MoveToElement();
			IL_0033:
			return this.NodeType;
			Block_2:
			return this.NodeType;
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x0001ED30 File Offset: 0x0001CF30
		public virtual void ReadStartElement()
		{
			if (this.MoveToContent() != XmlNodeType.Element)
			{
				throw new XmlException("'{0}' is an invalid XmlNodeType.", this.NodeType.ToString(), this as IXmlLineInfo);
			}
			this.Read();
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x0001ED74 File Offset: 0x0001CF74
		public virtual void ReadStartElement(string name)
		{
			if (this.MoveToContent() != XmlNodeType.Element)
			{
				throw new XmlException("'{0}' is an invalid XmlNodeType.", this.NodeType.ToString(), this as IXmlLineInfo);
			}
			if (this.Name == name)
			{
				this.Read();
				return;
			}
			throw new XmlException("Element '{0}' was not found.", name, this as IXmlLineInfo);
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x0001EDD8 File Offset: 0x0001CFD8
		public virtual void ReadStartElement(string localname, string ns)
		{
			if (this.MoveToContent() != XmlNodeType.Element)
			{
				throw new XmlException("'{0}' is an invalid XmlNodeType.", this.NodeType.ToString(), this as IXmlLineInfo);
			}
			if (this.LocalName == localname && this.NamespaceURI == ns)
			{
				this.Read();
				return;
			}
			throw new XmlException("Element '{0}' with namespace name '{1}' was not found.", new string[] { localname, ns }, this as IXmlLineInfo);
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x0001EE58 File Offset: 0x0001D058
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual string ReadElementString()
		{
			string text = string.Empty;
			if (this.MoveToContent() != XmlNodeType.Element)
			{
				throw new XmlException("'{0}' is an invalid XmlNodeType.", this.NodeType.ToString(), this as IXmlLineInfo);
			}
			if (!this.IsEmptyElement)
			{
				this.Read();
				text = this.ReadString();
				if (this.NodeType != XmlNodeType.EndElement)
				{
					throw new XmlException("Unexpected node type {0}. {1} method can only be called on elements with simple or empty content.", new string[]
					{
						this.NodeType.ToString(),
						"ReadElementString"
					}, this as IXmlLineInfo);
				}
				this.Read();
			}
			else
			{
				this.Read();
			}
			return text;
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x0001EF00 File Offset: 0x0001D100
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual string ReadElementString(string name)
		{
			string text = string.Empty;
			if (this.MoveToContent() != XmlNodeType.Element)
			{
				throw new XmlException("'{0}' is an invalid XmlNodeType.", this.NodeType.ToString(), this as IXmlLineInfo);
			}
			if (this.Name != name)
			{
				throw new XmlException("Element '{0}' was not found.", name, this as IXmlLineInfo);
			}
			if (!this.IsEmptyElement)
			{
				text = this.ReadString();
				if (this.NodeType != XmlNodeType.EndElement)
				{
					throw new XmlException("'{0}' is an invalid XmlNodeType.", this.NodeType.ToString(), this as IXmlLineInfo);
				}
				this.Read();
			}
			else
			{
				this.Read();
			}
			return text;
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x0001EFB0 File Offset: 0x0001D1B0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual string ReadElementString(string localname, string ns)
		{
			string text = string.Empty;
			if (this.MoveToContent() != XmlNodeType.Element)
			{
				throw new XmlException("'{0}' is an invalid XmlNodeType.", this.NodeType.ToString(), this as IXmlLineInfo);
			}
			if (this.LocalName != localname || this.NamespaceURI != ns)
			{
				throw new XmlException("Element '{0}' with namespace name '{1}' was not found.", new string[] { localname, ns }, this as IXmlLineInfo);
			}
			if (!this.IsEmptyElement)
			{
				text = this.ReadString();
				if (this.NodeType != XmlNodeType.EndElement)
				{
					throw new XmlException("'{0}' is an invalid XmlNodeType.", this.NodeType.ToString(), this as IXmlLineInfo);
				}
				this.Read();
			}
			else
			{
				this.Read();
			}
			return text;
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x0001F07C File Offset: 0x0001D27C
		public virtual void ReadEndElement()
		{
			if (this.MoveToContent() != XmlNodeType.EndElement)
			{
				throw new XmlException("'{0}' is an invalid XmlNodeType.", this.NodeType.ToString(), this as IXmlLineInfo);
			}
			this.Read();
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x0001F0BF File Offset: 0x0001D2BF
		public virtual bool IsStartElement()
		{
			return this.MoveToContent() == XmlNodeType.Element;
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x0001F0CA File Offset: 0x0001D2CA
		public virtual bool IsStartElement(string name)
		{
			return this.MoveToContent() == XmlNodeType.Element && this.Name == name;
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x0001F0E3 File Offset: 0x0001D2E3
		public virtual bool IsStartElement(string localname, string ns)
		{
			return this.MoveToContent() == XmlNodeType.Element && this.LocalName == localname && this.NamespaceURI == ns;
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x0001F10C File Offset: 0x0001D30C
		public virtual bool ReadToFollowing(string name)
		{
			if (name == null || name.Length == 0)
			{
				throw XmlConvert.CreateInvalidNameArgumentException(name, "name");
			}
			name = this.NameTable.Add(name);
			while (this.Read())
			{
				if (this.NodeType == XmlNodeType.Element && Ref.Equal(name, this.Name))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x0001F164 File Offset: 0x0001D364
		public virtual bool ReadToFollowing(string localName, string namespaceURI)
		{
			if (localName == null || localName.Length == 0)
			{
				throw XmlConvert.CreateInvalidNameArgumentException(localName, "localName");
			}
			if (namespaceURI == null)
			{
				throw new ArgumentNullException("namespaceURI");
			}
			localName = this.NameTable.Add(localName);
			namespaceURI = this.NameTable.Add(namespaceURI);
			while (this.Read())
			{
				if (this.NodeType == XmlNodeType.Element && Ref.Equal(localName, this.LocalName) && Ref.Equal(namespaceURI, this.NamespaceURI))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x0001F1E4 File Offset: 0x0001D3E4
		public virtual bool ReadToDescendant(string name)
		{
			if (name == null || name.Length == 0)
			{
				throw XmlConvert.CreateInvalidNameArgumentException(name, "name");
			}
			int num = this.Depth;
			if (this.NodeType != XmlNodeType.Element)
			{
				if (this.ReadState != ReadState.Initial)
				{
					return false;
				}
				num--;
			}
			else if (this.IsEmptyElement)
			{
				return false;
			}
			name = this.NameTable.Add(name);
			while (this.Read() && this.Depth > num)
			{
				if (this.NodeType == XmlNodeType.Element && Ref.Equal(name, this.Name))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x0001F270 File Offset: 0x0001D470
		public virtual bool ReadToDescendant(string localName, string namespaceURI)
		{
			if (localName == null || localName.Length == 0)
			{
				throw XmlConvert.CreateInvalidNameArgumentException(localName, "localName");
			}
			if (namespaceURI == null)
			{
				throw new ArgumentNullException("namespaceURI");
			}
			int num = this.Depth;
			if (this.NodeType != XmlNodeType.Element)
			{
				if (this.ReadState != ReadState.Initial)
				{
					return false;
				}
				num--;
			}
			else if (this.IsEmptyElement)
			{
				return false;
			}
			localName = this.NameTable.Add(localName);
			namespaceURI = this.NameTable.Add(namespaceURI);
			while (this.Read() && this.Depth > num)
			{
				if (this.NodeType == XmlNodeType.Element && Ref.Equal(localName, this.LocalName) && Ref.Equal(namespaceURI, this.NamespaceURI))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x0001F324 File Offset: 0x0001D524
		public virtual bool ReadToNextSibling(string name)
		{
			if (name == null || name.Length == 0)
			{
				throw XmlConvert.CreateInvalidNameArgumentException(name, "name");
			}
			name = this.NameTable.Add(name);
			while (this.SkipSubtree())
			{
				XmlNodeType nodeType = this.NodeType;
				if (nodeType == XmlNodeType.Element && Ref.Equal(name, this.Name))
				{
					return true;
				}
				if (nodeType == XmlNodeType.EndElement || this.EOF)
				{
					break;
				}
			}
			return false;
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x0001F388 File Offset: 0x0001D588
		public virtual bool ReadToNextSibling(string localName, string namespaceURI)
		{
			if (localName == null || localName.Length == 0)
			{
				throw XmlConvert.CreateInvalidNameArgumentException(localName, "localName");
			}
			if (namespaceURI == null)
			{
				throw new ArgumentNullException("namespaceURI");
			}
			localName = this.NameTable.Add(localName);
			namespaceURI = this.NameTable.Add(namespaceURI);
			while (this.SkipSubtree())
			{
				XmlNodeType nodeType = this.NodeType;
				if (nodeType == XmlNodeType.Element && Ref.Equal(localName, this.LocalName) && Ref.Equal(namespaceURI, this.NamespaceURI))
				{
					return true;
				}
				if (nodeType == XmlNodeType.EndElement || this.EOF)
				{
					break;
				}
			}
			return false;
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x0001F415 File Offset: 0x0001D615
		public static bool IsName(string str)
		{
			if (str == null)
			{
				throw new NullReferenceException();
			}
			return ValidateNames.IsNameNoNamespaces(str);
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x0001F426 File Offset: 0x0001D626
		public static bool IsNameToken(string str)
		{
			if (str == null)
			{
				throw new NullReferenceException();
			}
			return ValidateNames.IsNmtokenNoNamespaces(str);
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x0001F438 File Offset: 0x0001D638
		public virtual string ReadInnerXml()
		{
			if (this.ReadState != ReadState.Interactive)
			{
				return string.Empty;
			}
			if (this.NodeType != XmlNodeType.Attribute && this.NodeType != XmlNodeType.Element)
			{
				this.Read();
				return string.Empty;
			}
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			XmlWriter xmlWriter = this.CreateWriterForInnerOuterXml(stringWriter);
			try
			{
				if (this.NodeType == XmlNodeType.Attribute)
				{
					((XmlTextWriter)xmlWriter).QuoteChar = this.QuoteChar;
					this.WriteAttributeValue(xmlWriter);
				}
				if (this.NodeType == XmlNodeType.Element)
				{
					this.WriteNode(xmlWriter, false);
				}
			}
			finally
			{
				xmlWriter.Close();
			}
			return stringWriter.ToString();
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x0001F4D8 File Offset: 0x0001D6D8
		private void WriteNode(XmlWriter xtw, bool defattr)
		{
			int num = ((this.NodeType == XmlNodeType.None) ? (-1) : this.Depth);
			while (this.Read() && num < this.Depth)
			{
				switch (this.NodeType)
				{
				case XmlNodeType.Element:
					xtw.WriteStartElement(this.Prefix, this.LocalName, this.NamespaceURI);
					((XmlTextWriter)xtw).QuoteChar = this.QuoteChar;
					xtw.WriteAttributes(this, defattr);
					if (this.IsEmptyElement)
					{
						xtw.WriteEndElement();
					}
					break;
				case XmlNodeType.Text:
					xtw.WriteString(this.Value);
					break;
				case XmlNodeType.CDATA:
					xtw.WriteCData(this.Value);
					break;
				case XmlNodeType.EntityReference:
					xtw.WriteEntityRef(this.Name);
					break;
				case XmlNodeType.ProcessingInstruction:
				case XmlNodeType.XmlDeclaration:
					xtw.WriteProcessingInstruction(this.Name, this.Value);
					break;
				case XmlNodeType.Comment:
					xtw.WriteComment(this.Value);
					break;
				case XmlNodeType.DocumentType:
					xtw.WriteDocType(this.Name, this.GetAttribute("PUBLIC"), this.GetAttribute("SYSTEM"), this.Value);
					break;
				case XmlNodeType.Whitespace:
				case XmlNodeType.SignificantWhitespace:
					xtw.WriteWhitespace(this.Value);
					break;
				case XmlNodeType.EndElement:
					xtw.WriteFullEndElement();
					break;
				}
			}
			if (num == this.Depth && this.NodeType == XmlNodeType.EndElement)
			{
				this.Read();
			}
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x0001F654 File Offset: 0x0001D854
		private void WriteAttributeValue(XmlWriter xtw)
		{
			string name = this.Name;
			while (this.ReadAttributeValue())
			{
				if (this.NodeType == XmlNodeType.EntityReference)
				{
					xtw.WriteEntityRef(this.Name);
				}
				else
				{
					xtw.WriteString(this.Value);
				}
			}
			this.MoveToAttribute(name);
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x0001F6A0 File Offset: 0x0001D8A0
		public virtual string ReadOuterXml()
		{
			if (this.ReadState != ReadState.Interactive)
			{
				return string.Empty;
			}
			if (this.NodeType != XmlNodeType.Attribute && this.NodeType != XmlNodeType.Element)
			{
				this.Read();
				return string.Empty;
			}
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			XmlWriter xmlWriter = this.CreateWriterForInnerOuterXml(stringWriter);
			try
			{
				if (this.NodeType == XmlNodeType.Attribute)
				{
					xmlWriter.WriteStartAttribute(this.Prefix, this.LocalName, this.NamespaceURI);
					this.WriteAttributeValue(xmlWriter);
					xmlWriter.WriteEndAttribute();
				}
				else
				{
					xmlWriter.WriteNode(this, false);
				}
			}
			finally
			{
				xmlWriter.Close();
			}
			return stringWriter.ToString();
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x0001F748 File Offset: 0x0001D948
		private XmlWriter CreateWriterForInnerOuterXml(StringWriter sw)
		{
			XmlTextWriter xmlTextWriter = new XmlTextWriter(sw);
			this.SetNamespacesFlag(xmlTextWriter);
			return xmlTextWriter;
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x0001F764 File Offset: 0x0001D964
		private void SetNamespacesFlag(XmlTextWriter xtw)
		{
			XmlTextReader xmlTextReader = this as XmlTextReader;
			if (xmlTextReader != null)
			{
				xtw.Namespaces = xmlTextReader.Namespaces;
				return;
			}
			XmlValidatingReader xmlValidatingReader = this as XmlValidatingReader;
			if (xmlValidatingReader != null)
			{
				xtw.Namespaces = xmlValidatingReader.Namespaces;
			}
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x0001F79E File Offset: 0x0001D99E
		public virtual XmlReader ReadSubtree()
		{
			if (this.NodeType != XmlNodeType.Element)
			{
				throw new InvalidOperationException(Res.GetString("ReadSubtree() can be called only if the reader is on an element node."));
			}
			return new XmlSubtreeReader(this);
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000632 RID: 1586 RVA: 0x0001F7BF File Offset: 0x0001D9BF
		public virtual bool HasAttributes
		{
			get
			{
				return this.AttributeCount > 0;
			}
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x0001F7CA File Offset: 0x0001D9CA
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x0001F7D3 File Offset: 0x0001D9D3
		protected virtual void Dispose(bool disposing)
		{
			if (disposing && this.ReadState != ReadState.Closed)
			{
				this.Close();
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000635 RID: 1589 RVA: 0x0001DA42 File Offset: 0x0001BC42
		internal virtual XmlNamespaceManager NamespaceManager
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x0001F7E7 File Offset: 0x0001D9E7
		internal static bool IsTextualNode(XmlNodeType nodeType)
		{
			return ((ulong)XmlReader.IsTextualNodeBitmap & (ulong)(1L << (int)(nodeType & (XmlNodeType)31))) > 0UL;
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x0001F7FB File Offset: 0x0001D9FB
		internal static bool CanReadContentAs(XmlNodeType nodeType)
		{
			return ((ulong)XmlReader.CanReadContentAsBitmap & (ulong)(1L << (int)(nodeType & (XmlNodeType)31))) > 0UL;
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x0001F80F File Offset: 0x0001DA0F
		internal static bool HasValueInternal(XmlNodeType nodeType)
		{
			return ((ulong)XmlReader.HasValueBitmap & (ulong)(1L << (int)(nodeType & (XmlNodeType)31))) > 0UL;
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x0001F824 File Offset: 0x0001DA24
		private bool SkipSubtree()
		{
			this.MoveToElement();
			if (this.NodeType == XmlNodeType.Element && !this.IsEmptyElement)
			{
				int depth = this.Depth;
				while (this.Read() && depth < this.Depth)
				{
				}
				return this.NodeType == XmlNodeType.EndElement && this.Read();
			}
			return this.Read();
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x0001F87C File Offset: 0x0001DA7C
		internal void CheckElement(string localName, string namespaceURI)
		{
			if (localName == null || localName.Length == 0)
			{
				throw XmlConvert.CreateInvalidNameArgumentException(localName, "localName");
			}
			if (namespaceURI == null)
			{
				throw new ArgumentNullException("namespaceURI");
			}
			if (this.NodeType != XmlNodeType.Element)
			{
				throw new XmlException("'{0}' is an invalid XmlNodeType.", this.NodeType.ToString(), this as IXmlLineInfo);
			}
			if (this.LocalName != localName || this.NamespaceURI != namespaceURI)
			{
				throw new XmlException("Element '{0}' with namespace name '{1}' was not found.", new string[] { localName, namespaceURI }, this as IXmlLineInfo);
			}
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x0001F917 File Offset: 0x0001DB17
		internal Exception CreateReadContentAsException(string methodName)
		{
			return XmlReader.CreateReadContentAsException(methodName, this.NodeType, this as IXmlLineInfo);
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x0001F92B File Offset: 0x0001DB2B
		internal Exception CreateReadElementContentAsException(string methodName)
		{
			return XmlReader.CreateReadElementContentAsException(methodName, this.NodeType, this as IXmlLineInfo);
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x0001F93F File Offset: 0x0001DB3F
		internal bool CanReadContentAs()
		{
			return XmlReader.CanReadContentAs(this.NodeType);
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x0001F94C File Offset: 0x0001DB4C
		internal static Exception CreateReadContentAsException(string methodName, XmlNodeType nodeType, IXmlLineInfo lineInfo)
		{
			string text = "The {0} method is not supported on node type {1}. If you want to read typed content of an element, use the ReadElementContentAs method.";
			object[] array = new string[]
			{
				methodName,
				nodeType.ToString()
			};
			return new InvalidOperationException(XmlReader.AddLineInfo(Res.GetString(text, array), lineInfo));
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x0001F98C File Offset: 0x0001DB8C
		internal static Exception CreateReadElementContentAsException(string methodName, XmlNodeType nodeType, IXmlLineInfo lineInfo)
		{
			string text = "The {0} method is not supported on node type {1}.";
			object[] array = new string[]
			{
				methodName,
				nodeType.ToString()
			};
			return new InvalidOperationException(XmlReader.AddLineInfo(Res.GetString(text, array), lineInfo));
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x0001F9CC File Offset: 0x0001DBCC
		private static string AddLineInfo(string message, IXmlLineInfo lineInfo)
		{
			if (lineInfo != null)
			{
				string[] array = new string[]
				{
					lineInfo.LineNumber.ToString(CultureInfo.InvariantCulture),
					lineInfo.LinePosition.ToString(CultureInfo.InvariantCulture)
				};
				string text = message;
				string text2 = " ";
				string text3 = "Line {0}, position {1}.";
				object[] array2 = array;
				message = text + text2 + Res.GetString(text3, array2);
			}
			return message;
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x0001FA2C File Offset: 0x0001DC2C
		internal string InternalReadContentAsString()
		{
			string text = string.Empty;
			StringBuilder stringBuilder = null;
			do
			{
				switch (this.NodeType)
				{
				case XmlNodeType.Attribute:
					goto IL_0055;
				case XmlNodeType.Text:
				case XmlNodeType.CDATA:
				case XmlNodeType.Whitespace:
				case XmlNodeType.SignificantWhitespace:
					if (text.Length == 0)
					{
						text = this.Value;
						goto IL_009B;
					}
					if (stringBuilder == null)
					{
						stringBuilder = new StringBuilder();
						stringBuilder.Append(text);
					}
					stringBuilder.Append(this.Value);
					goto IL_009B;
				case XmlNodeType.EntityReference:
					if (this.CanResolveEntity)
					{
						this.ResolveEntity();
						goto IL_009B;
					}
					break;
				case XmlNodeType.ProcessingInstruction:
				case XmlNodeType.Comment:
				case XmlNodeType.EndEntity:
					goto IL_009B;
				}
				break;
				IL_009B:;
			}
			while ((this.AttributeCount != 0) ? this.ReadAttributeValue() : this.Read());
			goto IL_00B6;
			IL_0055:
			return this.Value;
			IL_00B6:
			if (stringBuilder != null)
			{
				return stringBuilder.ToString();
			}
			return text;
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x0001FAFC File Offset: 0x0001DCFC
		private bool SetupReadElementContentAsXxx(string methodName)
		{
			if (this.NodeType != XmlNodeType.Element)
			{
				throw this.CreateReadElementContentAsException(methodName);
			}
			bool isEmptyElement = this.IsEmptyElement;
			this.Read();
			if (isEmptyElement)
			{
				return false;
			}
			XmlNodeType nodeType = this.NodeType;
			if (nodeType == XmlNodeType.EndElement)
			{
				this.Read();
				return false;
			}
			if (nodeType == XmlNodeType.Element)
			{
				throw new XmlException("ReadElementContentAs() methods cannot be called on an element that has child elements.", string.Empty, this as IXmlLineInfo);
			}
			return true;
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x0001FB5C File Offset: 0x0001DD5C
		private void FinishReadElementContentAsXxx()
		{
			if (this.NodeType != XmlNodeType.EndElement)
			{
				throw new XmlException("'{0}' is an invalid XmlNodeType.", this.NodeType.ToString());
			}
			this.Read();
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000644 RID: 1604 RVA: 0x0001FB9C File Offset: 0x0001DD9C
		internal bool IsDefaultInternal
		{
			get
			{
				if (this.IsDefault)
				{
					return true;
				}
				IXmlSchemaInfo schemaInfo = this.SchemaInfo;
				return schemaInfo != null && schemaInfo.IsDefault;
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000645 RID: 1605 RVA: 0x0001DA42 File Offset: 0x0001BC42
		internal virtual IDtdInfo DtdInfo
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x0001FBC8 File Offset: 0x0001DDC8
		internal static Encoding GetEncoding(XmlReader reader)
		{
			XmlTextReaderImpl xmlTextReaderImpl = XmlReader.GetXmlTextReaderImpl(reader);
			if (xmlTextReaderImpl == null)
			{
				return null;
			}
			return xmlTextReaderImpl.Encoding;
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x0001FBE8 File Offset: 0x0001DDE8
		internal static ConformanceLevel GetV1ConformanceLevel(XmlReader reader)
		{
			XmlTextReaderImpl xmlTextReaderImpl = XmlReader.GetXmlTextReaderImpl(reader);
			if (xmlTextReaderImpl == null)
			{
				return ConformanceLevel.Document;
			}
			return xmlTextReaderImpl.V1ComformanceLevel;
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x0001FC08 File Offset: 0x0001DE08
		private static XmlTextReaderImpl GetXmlTextReaderImpl(XmlReader reader)
		{
			XmlTextReaderImpl xmlTextReaderImpl = reader as XmlTextReaderImpl;
			if (xmlTextReaderImpl != null)
			{
				return xmlTextReaderImpl;
			}
			XmlTextReader xmlTextReader = reader as XmlTextReader;
			if (xmlTextReader != null)
			{
				return xmlTextReader.Impl;
			}
			XmlValidatingReaderImpl xmlValidatingReaderImpl = reader as XmlValidatingReaderImpl;
			if (xmlValidatingReaderImpl != null)
			{
				return xmlValidatingReaderImpl.ReaderImpl;
			}
			XmlValidatingReader xmlValidatingReader = reader as XmlValidatingReader;
			if (xmlValidatingReader != null)
			{
				return xmlValidatingReader.Impl.ReaderImpl;
			}
			return null;
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x0001FC5A File Offset: 0x0001DE5A
		public static XmlReader Create(string inputUri)
		{
			return XmlReader.Create(inputUri, null, null);
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x0001FC64 File Offset: 0x0001DE64
		public static XmlReader Create(string inputUri, XmlReaderSettings settings)
		{
			return XmlReader.Create(inputUri, settings, null);
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x0001FC6E File Offset: 0x0001DE6E
		public static XmlReader Create(string inputUri, XmlReaderSettings settings, XmlParserContext inputContext)
		{
			if (settings == null)
			{
				settings = new XmlReaderSettings();
			}
			return settings.CreateReader(inputUri, inputContext);
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x0001FC82 File Offset: 0x0001DE82
		public static XmlReader Create(Stream input)
		{
			return XmlReader.Create(input, null, string.Empty);
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x0001FC90 File Offset: 0x0001DE90
		public static XmlReader Create(Stream input, XmlReaderSettings settings)
		{
			return XmlReader.Create(input, settings, string.Empty);
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x0001FC9E File Offset: 0x0001DE9E
		public static XmlReader Create(Stream input, XmlReaderSettings settings, string baseUri)
		{
			if (settings == null)
			{
				settings = new XmlReaderSettings();
			}
			return settings.CreateReader(input, null, baseUri, null);
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x0001FCB4 File Offset: 0x0001DEB4
		public static XmlReader Create(Stream input, XmlReaderSettings settings, XmlParserContext inputContext)
		{
			if (settings == null)
			{
				settings = new XmlReaderSettings();
			}
			return settings.CreateReader(input, null, string.Empty, inputContext);
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x0001FCCE File Offset: 0x0001DECE
		public static XmlReader Create(TextReader input)
		{
			return XmlReader.Create(input, null, string.Empty);
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x0001FCDC File Offset: 0x0001DEDC
		public static XmlReader Create(TextReader input, XmlReaderSettings settings)
		{
			return XmlReader.Create(input, settings, string.Empty);
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x0001FCEA File Offset: 0x0001DEEA
		public static XmlReader Create(TextReader input, XmlReaderSettings settings, string baseUri)
		{
			if (settings == null)
			{
				settings = new XmlReaderSettings();
			}
			return settings.CreateReader(input, baseUri, null);
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x0001FCFF File Offset: 0x0001DEFF
		public static XmlReader Create(TextReader input, XmlReaderSettings settings, XmlParserContext inputContext)
		{
			if (settings == null)
			{
				settings = new XmlReaderSettings();
			}
			return settings.CreateReader(input, string.Empty, inputContext);
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x0001FD18 File Offset: 0x0001DF18
		public static XmlReader Create(XmlReader reader, XmlReaderSettings settings)
		{
			if (settings == null)
			{
				settings = new XmlReaderSettings();
			}
			return settings.CreateReader(reader);
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x0001FD2C File Offset: 0x0001DF2C
		internal static XmlReader CreateSqlReader(Stream input, XmlReaderSettings settings, XmlParserContext inputContext)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			if (settings == null)
			{
				settings = new XmlReaderSettings();
			}
			byte[] array = new byte[XmlReader.CalcBufferSize(input)];
			int num = 0;
			int num2;
			do
			{
				num2 = input.Read(array, num, array.Length - num);
				num += num2;
			}
			while (num2 > 0 && num < 2);
			XmlReader xmlReader;
			if (num >= 2 && array[0] == 223 && array[1] == 255)
			{
				if (inputContext != null)
				{
					throw new ArgumentException(Res.GetString("BinaryXml Parser does not support initialization with XmlParserContext."), "inputContext");
				}
				xmlReader = new XmlSqlBinaryReader(input, array, num, string.Empty, settings.CloseInput, settings);
			}
			else
			{
				xmlReader = new XmlTextReaderImpl(input, array, num, settings, null, string.Empty, inputContext, settings.CloseInput);
			}
			if (settings.ValidationType != ValidationType.None)
			{
				xmlReader = settings.AddValidation(xmlReader);
			}
			if (settings.Async)
			{
				xmlReader = XmlAsyncCheckReader.CreateAsyncCheckWrapper(xmlReader);
			}
			return xmlReader;
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x0001FDF8 File Offset: 0x0001DFF8
		internal static int CalcBufferSize(Stream input)
		{
			int num = 4096;
			if (input.CanSeek)
			{
				long length = input.Length;
				if (length < (long)num)
				{
					num = checked((int)length);
				}
				else if (length > 65536L)
				{
					num = 8192;
				}
			}
			return num;
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000657 RID: 1623 RVA: 0x0001FE34 File Offset: 0x0001E034
		private object debuggerDisplayProxy
		{
			get
			{
				return new XmlReader.XmlReaderDebuggerDisplayProxy(this);
			}
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x0000349C File Offset: 0x0000169C
		public virtual Task<string> GetValueAsync()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x0001FE44 File Offset: 0x0001E044
		public virtual async Task<object> ReadContentAsObjectAsync()
		{
			if (!this.CanReadContentAs())
			{
				throw this.CreateReadContentAsException("ReadContentAsObject");
			}
			return await this.InternalReadContentAsStringAsync().ConfigureAwait(false);
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x0001FE87 File Offset: 0x0001E087
		public virtual Task<string> ReadContentAsStringAsync()
		{
			if (!this.CanReadContentAs())
			{
				throw this.CreateReadContentAsException("ReadContentAsString");
			}
			return this.InternalReadContentAsStringAsync();
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x0001FEA4 File Offset: 0x0001E0A4
		public virtual async Task<object> ReadContentAsAsync(Type returnType, IXmlNamespaceResolver namespaceResolver)
		{
			if (!this.CanReadContentAs())
			{
				throw this.CreateReadContentAsException("ReadContentAs");
			}
			string text = await this.InternalReadContentAsStringAsync().ConfigureAwait(false);
			object obj;
			if (returnType == typeof(string))
			{
				obj = text;
			}
			else
			{
				try
				{
					obj = XmlUntypedConverter.Untyped.ChangeType(text, returnType, (namespaceResolver == null) ? (this as IXmlNamespaceResolver) : namespaceResolver);
				}
				catch (FormatException ex)
				{
					throw new XmlException("Content cannot be converted to the type {0}.", returnType.ToString(), ex, this as IXmlLineInfo);
				}
				catch (InvalidCastException ex2)
				{
					throw new XmlException("Content cannot be converted to the type {0}.", returnType.ToString(), ex2, this as IXmlLineInfo);
				}
			}
			return obj;
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x0001FEF8 File Offset: 0x0001E0F8
		public virtual async Task<object> ReadElementContentAsObjectAsync()
		{
			ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter configuredTaskAwaiter = this.SetupReadElementContentAsXxxAsync("ReadElementContentAsObject").ConfigureAwait(false).GetAwaiter();
			if (!configuredTaskAwaiter.IsCompleted)
			{
				await configuredTaskAwaiter;
				ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter configuredTaskAwaiter2;
				configuredTaskAwaiter = configuredTaskAwaiter2;
				configuredTaskAwaiter2 = default(ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter);
			}
			object obj;
			if (configuredTaskAwaiter.GetResult())
			{
				object value = await this.ReadContentAsObjectAsync().ConfigureAwait(false);
				await this.FinishReadElementContentAsXxxAsync().ConfigureAwait(false);
				obj = value;
			}
			else
			{
				obj = string.Empty;
			}
			return obj;
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x0001FF3C File Offset: 0x0001E13C
		public virtual async Task<string> ReadElementContentAsStringAsync()
		{
			ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter configuredTaskAwaiter = this.SetupReadElementContentAsXxxAsync("ReadElementContentAsString").ConfigureAwait(false).GetAwaiter();
			if (!configuredTaskAwaiter.IsCompleted)
			{
				await configuredTaskAwaiter;
				ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter configuredTaskAwaiter2;
				configuredTaskAwaiter = configuredTaskAwaiter2;
				configuredTaskAwaiter2 = default(ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter);
			}
			string text;
			if (configuredTaskAwaiter.GetResult())
			{
				string value = await this.ReadContentAsStringAsync().ConfigureAwait(false);
				await this.FinishReadElementContentAsXxxAsync().ConfigureAwait(false);
				text = value;
			}
			else
			{
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x0001FF80 File Offset: 0x0001E180
		public virtual async Task<object> ReadElementContentAsAsync(Type returnType, IXmlNamespaceResolver namespaceResolver)
		{
			ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter configuredTaskAwaiter = this.SetupReadElementContentAsXxxAsync("ReadElementContentAs").ConfigureAwait(false).GetAwaiter();
			if (!configuredTaskAwaiter.IsCompleted)
			{
				await configuredTaskAwaiter;
				ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter configuredTaskAwaiter2;
				configuredTaskAwaiter = configuredTaskAwaiter2;
				configuredTaskAwaiter2 = default(ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter);
			}
			object obj;
			if (configuredTaskAwaiter.GetResult())
			{
				object value = await this.ReadContentAsAsync(returnType, namespaceResolver).ConfigureAwait(false);
				await this.FinishReadElementContentAsXxxAsync().ConfigureAwait(false);
				obj = value;
			}
			else
			{
				obj = ((returnType == typeof(string)) ? string.Empty : XmlUntypedConverter.Untyped.ChangeType(string.Empty, returnType, namespaceResolver));
			}
			return obj;
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x0000349C File Offset: 0x0000169C
		public virtual Task<bool> ReadAsync()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x0001FFD3 File Offset: 0x0001E1D3
		public virtual Task SkipAsync()
		{
			if (this.ReadState != ReadState.Interactive)
			{
				return AsyncHelper.DoneTask;
			}
			return this.SkipSubtreeAsync();
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x0001EBB9 File Offset: 0x0001CDB9
		public virtual Task<int> ReadContentAsBase64Async(byte[] buffer, int index, int count)
		{
			throw new NotSupportedException(Res.GetString("{0} method is not supported on this XmlReader. Use CanReadBinaryContent property to find out if a reader implements it.", new object[] { "ReadContentAsBase64" }));
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x0001EBD8 File Offset: 0x0001CDD8
		public virtual Task<int> ReadElementContentAsBase64Async(byte[] buffer, int index, int count)
		{
			throw new NotSupportedException(Res.GetString("{0} method is not supported on this XmlReader. Use CanReadBinaryContent property to find out if a reader implements it.", new object[] { "ReadElementContentAsBase64" }));
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x0001EBF7 File Offset: 0x0001CDF7
		public virtual Task<int> ReadContentAsBinHexAsync(byte[] buffer, int index, int count)
		{
			throw new NotSupportedException(Res.GetString("{0} method is not supported on this XmlReader. Use CanReadBinaryContent property to find out if a reader implements it.", new object[] { "ReadContentAsBinHex" }));
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x0001EC16 File Offset: 0x0001CE16
		public virtual Task<int> ReadElementContentAsBinHexAsync(byte[] buffer, int index, int count)
		{
			throw new NotSupportedException(Res.GetString("{0} method is not supported on this XmlReader. Use CanReadBinaryContent property to find out if a reader implements it.", new object[] { "ReadElementContentAsBinHex" }));
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x0001EC35 File Offset: 0x0001CE35
		public virtual Task<int> ReadValueChunkAsync(char[] buffer, int index, int count)
		{
			throw new NotSupportedException(Res.GetString("ReadValueChunk method is not supported on this XmlReader. Use CanReadValueChunk property to find out if an XmlReader implements it."));
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x0001FFEC File Offset: 0x0001E1EC
		public virtual async Task<XmlNodeType> MoveToContentAsync()
		{
			for (;;)
			{
				XmlNodeType nodeType = this.NodeType;
				switch (nodeType)
				{
				case XmlNodeType.Element:
				case XmlNodeType.Text:
				case XmlNodeType.CDATA:
				case XmlNodeType.EntityReference:
					goto IL_0047;
				case XmlNodeType.Attribute:
					goto IL_0040;
				default:
				{
					if (nodeType - XmlNodeType.EndElement <= 1)
					{
						goto IL_0047;
					}
					ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter configuredTaskAwaiter = this.ReadAsync().ConfigureAwait(false).GetAwaiter();
					if (!configuredTaskAwaiter.IsCompleted)
					{
						await configuredTaskAwaiter;
						ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter configuredTaskAwaiter2;
						configuredTaskAwaiter = configuredTaskAwaiter2;
						configuredTaskAwaiter2 = default(ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter);
					}
					if (!configuredTaskAwaiter.GetResult())
					{
						goto Block_3;
					}
					break;
				}
				}
			}
			IL_0040:
			this.MoveToElement();
			IL_0047:
			return this.NodeType;
			Block_3:
			return this.NodeType;
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x00020030 File Offset: 0x0001E230
		public virtual async Task<string> ReadInnerXmlAsync()
		{
			string text;
			if (this.ReadState != ReadState.Interactive)
			{
				text = string.Empty;
			}
			else if (this.NodeType != XmlNodeType.Attribute && this.NodeType != XmlNodeType.Element)
			{
				await this.ReadAsync().ConfigureAwait(false);
				text = string.Empty;
			}
			else
			{
				StringWriter sw = new StringWriter(CultureInfo.InvariantCulture);
				XmlWriter xtw = this.CreateWriterForInnerOuterXml(sw);
				try
				{
					if (this.NodeType == XmlNodeType.Attribute)
					{
						((XmlTextWriter)xtw).QuoteChar = this.QuoteChar;
						this.WriteAttributeValue(xtw);
					}
					if (this.NodeType == XmlNodeType.Element)
					{
						await this.WriteNodeAsync(xtw, false).ConfigureAwait(false);
					}
				}
				finally
				{
					xtw.Close();
				}
				text = sw.ToString();
			}
			return text;
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x00020074 File Offset: 0x0001E274
		private async Task WriteNodeAsync(XmlWriter xtw, bool defattr)
		{
			int d = ((this.NodeType == XmlNodeType.None) ? (-1) : this.Depth);
			for (;;)
			{
				ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter configuredTaskAwaiter = this.ReadAsync().ConfigureAwait(false).GetAwaiter();
				if (!configuredTaskAwaiter.IsCompleted)
				{
					await configuredTaskAwaiter;
					ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter configuredTaskAwaiter2;
					configuredTaskAwaiter = configuredTaskAwaiter2;
					configuredTaskAwaiter2 = default(ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter);
				}
				if (!configuredTaskAwaiter.GetResult() || d >= this.Depth)
				{
					break;
				}
				switch (this.NodeType)
				{
				case XmlNodeType.Element:
					xtw.WriteStartElement(this.Prefix, this.LocalName, this.NamespaceURI);
					((XmlTextWriter)xtw).QuoteChar = this.QuoteChar;
					xtw.WriteAttributes(this, defattr);
					if (this.IsEmptyElement)
					{
						xtw.WriteEndElement();
					}
					break;
				case XmlNodeType.Text:
				{
					XmlWriter xmlWriter = xtw;
					string text = await this.GetValueAsync().ConfigureAwait(false);
					xmlWriter.WriteString(text);
					xmlWriter = null;
					break;
				}
				case XmlNodeType.CDATA:
					xtw.WriteCData(this.Value);
					break;
				case XmlNodeType.EntityReference:
					xtw.WriteEntityRef(this.Name);
					break;
				case XmlNodeType.ProcessingInstruction:
				case XmlNodeType.XmlDeclaration:
					xtw.WriteProcessingInstruction(this.Name, this.Value);
					break;
				case XmlNodeType.Comment:
					xtw.WriteComment(this.Value);
					break;
				case XmlNodeType.DocumentType:
					xtw.WriteDocType(this.Name, this.GetAttribute("PUBLIC"), this.GetAttribute("SYSTEM"), this.Value);
					break;
				case XmlNodeType.Whitespace:
				case XmlNodeType.SignificantWhitespace:
				{
					XmlWriter xmlWriter = xtw;
					string text = await this.GetValueAsync().ConfigureAwait(false);
					xmlWriter.WriteWhitespace(text);
					xmlWriter = null;
					break;
				}
				case XmlNodeType.EndElement:
					xtw.WriteFullEndElement();
					break;
				}
			}
			if (d == this.Depth && this.NodeType == XmlNodeType.EndElement)
			{
				await this.ReadAsync().ConfigureAwait(false);
			}
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x000200C8 File Offset: 0x0001E2C8
		public virtual async Task<string> ReadOuterXmlAsync()
		{
			string text;
			if (this.ReadState != ReadState.Interactive)
			{
				text = string.Empty;
			}
			else if (this.NodeType != XmlNodeType.Attribute && this.NodeType != XmlNodeType.Element)
			{
				await this.ReadAsync().ConfigureAwait(false);
				text = string.Empty;
			}
			else
			{
				StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
				XmlWriter xmlWriter = this.CreateWriterForInnerOuterXml(stringWriter);
				try
				{
					if (this.NodeType == XmlNodeType.Attribute)
					{
						xmlWriter.WriteStartAttribute(this.Prefix, this.LocalName, this.NamespaceURI);
						this.WriteAttributeValue(xmlWriter);
						xmlWriter.WriteEndAttribute();
					}
					else
					{
						xmlWriter.WriteNode(this, false);
					}
				}
				finally
				{
					xmlWriter.Close();
				}
				text = stringWriter.ToString();
			}
			return text;
		}

		// Token: 0x0600066A RID: 1642 RVA: 0x0002010C File Offset: 0x0001E30C
		private async Task<bool> SkipSubtreeAsync()
		{
			this.MoveToElement();
			bool flag;
			if (this.NodeType == XmlNodeType.Element && !this.IsEmptyElement)
			{
				int depth = this.Depth;
				ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter configuredTaskAwaiter;
				do
				{
					configuredTaskAwaiter = this.ReadAsync().ConfigureAwait(false).GetAwaiter();
					if (!configuredTaskAwaiter.IsCompleted)
					{
						await configuredTaskAwaiter;
						ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter configuredTaskAwaiter2;
						configuredTaskAwaiter = configuredTaskAwaiter2;
						configuredTaskAwaiter2 = default(ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter);
					}
				}
				while (configuredTaskAwaiter.GetResult() && depth < this.Depth);
				if (this.NodeType == XmlNodeType.EndElement)
				{
					flag = await this.ReadAsync().ConfigureAwait(false);
				}
				else
				{
					flag = false;
				}
			}
			else
			{
				flag = await this.ReadAsync().ConfigureAwait(false);
			}
			return flag;
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x00020150 File Offset: 0x0001E350
		internal async Task<string> InternalReadContentAsStringAsync()
		{
			string value = string.Empty;
			StringBuilder sb = null;
			do
			{
				switch (this.NodeType)
				{
				case XmlNodeType.Attribute:
					goto IL_0082;
				case XmlNodeType.Text:
				case XmlNodeType.CDATA:
				case XmlNodeType.Whitespace:
				case XmlNodeType.SignificantWhitespace:
				{
					string text;
					if (value.Length == 0)
					{
						text = await this.GetValueAsync().ConfigureAwait(false);
						value = text;
						goto IL_01D5;
					}
					if (sb == null)
					{
						sb = new StringBuilder();
						sb.Append(value);
					}
					StringBuilder stringBuilder = sb;
					text = await this.GetValueAsync().ConfigureAwait(false);
					stringBuilder.Append(text);
					stringBuilder = null;
					goto IL_01D5;
				}
				case XmlNodeType.EntityReference:
					if (this.CanResolveEntity)
					{
						this.ResolveEntity();
						goto IL_01D5;
					}
					break;
				case XmlNodeType.ProcessingInstruction:
				case XmlNodeType.Comment:
				case XmlNodeType.EndEntity:
					goto IL_01D5;
				}
				break;
				IL_01D5:;
			}
			while ((this.AttributeCount == 0) ? (await this.ReadAsync().ConfigureAwait(false)) : this.ReadAttributeValue());
			goto IL_0258;
			IL_0082:
			return this.Value;
			IL_0258:
			return (sb == null) ? value : sb.ToString();
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x00020194 File Offset: 0x0001E394
		private async Task<bool> SetupReadElementContentAsXxxAsync(string methodName)
		{
			if (this.NodeType != XmlNodeType.Element)
			{
				throw this.CreateReadElementContentAsException(methodName);
			}
			bool isEmptyElement = this.IsEmptyElement;
			await this.ReadAsync().ConfigureAwait(false);
			bool flag;
			if (isEmptyElement)
			{
				flag = false;
			}
			else
			{
				XmlNodeType nodeType = this.NodeType;
				if (nodeType == XmlNodeType.EndElement)
				{
					await this.ReadAsync().ConfigureAwait(false);
					flag = false;
				}
				else
				{
					if (nodeType == XmlNodeType.Element)
					{
						throw new XmlException("ReadElementContentAs() methods cannot be called on an element that has child elements.", string.Empty, this as IXmlLineInfo);
					}
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x000201E0 File Offset: 0x0001E3E0
		private Task FinishReadElementContentAsXxxAsync()
		{
			if (this.NodeType != XmlNodeType.EndElement)
			{
				throw new XmlException("'{0}' is an invalid XmlNodeType.", this.NodeType.ToString());
			}
			return this.ReadAsync();
		}

		// Token: 0x0400083C RID: 2108
		private static uint IsTextualNodeBitmap = 24600U;

		// Token: 0x0400083D RID: 2109
		private static uint CanReadContentAsBitmap = 123324U;

		// Token: 0x0400083E RID: 2110
		private static uint HasValueBitmap = 157084U;

		// Token: 0x0400083F RID: 2111
		internal const int DefaultBufferSize = 4096;

		// Token: 0x04000840 RID: 2112
		internal const int BiggerBufferSize = 8192;

		// Token: 0x04000841 RID: 2113
		internal const int MaxStreamLengthForDefaultBufferSize = 65536;

		// Token: 0x04000842 RID: 2114
		internal const int AsyncBufferSize = 65536;

		// Token: 0x0200009C RID: 156
		[DebuggerDisplay("{ToString()}")]
		private struct XmlReaderDebuggerDisplayProxy
		{
			// Token: 0x06000670 RID: 1648 RVA: 0x0002023C File Offset: 0x0001E43C
			internal XmlReaderDebuggerDisplayProxy(XmlReader reader)
			{
				this.reader = reader;
			}

			// Token: 0x06000671 RID: 1649 RVA: 0x00020248 File Offset: 0x0001E448
			public override string ToString()
			{
				XmlNodeType nodeType = this.reader.NodeType;
				string text = nodeType.ToString();
				switch (nodeType)
				{
				case XmlNodeType.Element:
				case XmlNodeType.EntityReference:
				case XmlNodeType.EndElement:
				case XmlNodeType.EndEntity:
					text = text + ", Name=\"" + this.reader.Name + "\"";
					break;
				case XmlNodeType.Attribute:
				case XmlNodeType.ProcessingInstruction:
					text = string.Concat(new string[]
					{
						text,
						", Name=\"",
						this.reader.Name,
						"\", Value=\"",
						XmlConvert.EscapeValueForDebuggerDisplay(this.reader.Value),
						"\""
					});
					break;
				case XmlNodeType.Text:
				case XmlNodeType.CDATA:
				case XmlNodeType.Comment:
				case XmlNodeType.Whitespace:
				case XmlNodeType.SignificantWhitespace:
				case XmlNodeType.XmlDeclaration:
					text = text + ", Value=\"" + XmlConvert.EscapeValueForDebuggerDisplay(this.reader.Value) + "\"";
					break;
				case XmlNodeType.DocumentType:
					text = text + ", Name=\"" + this.reader.Name + "'";
					text = text + ", SYSTEM=\"" + this.reader.GetAttribute("SYSTEM") + "\"";
					text = text + ", PUBLIC=\"" + this.reader.GetAttribute("PUBLIC") + "\"";
					text = text + ", Value=\"" + XmlConvert.EscapeValueForDebuggerDisplay(this.reader.Value) + "\"";
					break;
				}
				return text;
			}

			// Token: 0x04000843 RID: 2115
			private XmlReader reader;
		}
	}
}
