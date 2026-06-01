using System;
using System.IO;

namespace I2.Loc.SimpleJSON
{
	// Token: 0x020004D3 RID: 1235
	public class JSONData : JSONNode
	{
		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x06002873 RID: 10355 RVA: 0x000FE4D4 File Offset: 0x000FC6D4
		// (set) Token: 0x06002874 RID: 10356 RVA: 0x000FE4DC File Offset: 0x000FC6DC
		public override string Value
		{
			get
			{
				return this.m_Data;
			}
			set
			{
				this.m_Data = value;
			}
		}

		// Token: 0x06002875 RID: 10357 RVA: 0x000FE4E5 File Offset: 0x000FC6E5
		public JSONData(string aData)
		{
			this.m_Data = aData;
		}

		// Token: 0x06002876 RID: 10358 RVA: 0x000FE4F4 File Offset: 0x000FC6F4
		public JSONData(float aData)
		{
			this.AsFloat = aData;
		}

		// Token: 0x06002877 RID: 10359 RVA: 0x000FE503 File Offset: 0x000FC703
		public JSONData(double aData)
		{
			this.AsDouble = aData;
		}

		// Token: 0x06002878 RID: 10360 RVA: 0x000FE512 File Offset: 0x000FC712
		public JSONData(bool aData)
		{
			this.AsBool = aData;
		}

		// Token: 0x06002879 RID: 10361 RVA: 0x000FE521 File Offset: 0x000FC721
		public JSONData(int aData)
		{
			this.AsInt = aData;
		}

		// Token: 0x0600287A RID: 10362 RVA: 0x000FE530 File Offset: 0x000FC730
		public override string ToString()
		{
			return "\"" + JSONNode.Escape(this.m_Data) + "\"";
		}

		// Token: 0x0600287B RID: 10363 RVA: 0x000FE54C File Offset: 0x000FC74C
		public override string ToString(string aPrefix)
		{
			return "\"" + JSONNode.Escape(this.m_Data) + "\"";
		}

		// Token: 0x0600287C RID: 10364 RVA: 0x000FE568 File Offset: 0x000FC768
		public override void Serialize(BinaryWriter aWriter)
		{
			JSONData jsondata = new JSONData("");
			jsondata.AsInt = this.AsInt;
			if (jsondata.m_Data == this.m_Data)
			{
				aWriter.Write(4);
				aWriter.Write(this.AsInt);
				return;
			}
			jsondata.AsFloat = this.AsFloat;
			if (jsondata.m_Data == this.m_Data)
			{
				aWriter.Write(7);
				aWriter.Write(this.AsFloat);
				return;
			}
			jsondata.AsDouble = this.AsDouble;
			if (jsondata.m_Data == this.m_Data)
			{
				aWriter.Write(5);
				aWriter.Write(this.AsDouble);
				return;
			}
			jsondata.AsBool = this.AsBool;
			if (jsondata.m_Data == this.m_Data)
			{
				aWriter.Write(6);
				aWriter.Write(this.AsBool);
				return;
			}
			aWriter.Write(3);
			aWriter.Write(this.m_Data);
		}

		// Token: 0x04001FFA RID: 8186
		private string m_Data;
	}
}
