using System;

namespace I2.Loc.SimpleJSON
{
	// Token: 0x020004D4 RID: 1236
	internal class JSONLazyCreator : JSONNode
	{
		// Token: 0x0600287D RID: 10365 RVA: 0x000FE65F File Offset: 0x000FC85F
		public JSONLazyCreator(JSONNode aNode)
		{
			this.m_Node = aNode;
			this.m_Key = null;
		}

		// Token: 0x0600287E RID: 10366 RVA: 0x000FE675 File Offset: 0x000FC875
		public JSONLazyCreator(JSONNode aNode, string aKey)
		{
			this.m_Node = aNode;
			this.m_Key = aKey;
		}

		// Token: 0x0600287F RID: 10367 RVA: 0x000FE68B File Offset: 0x000FC88B
		private void Set(JSONNode aVal)
		{
			if (this.m_Key == null)
			{
				this.m_Node.Add(aVal);
			}
			else
			{
				this.m_Node.Add(this.m_Key, aVal);
			}
			this.m_Node = null;
		}

		// Token: 0x17000449 RID: 1097
		public override JSONNode this[int aIndex]
		{
			get
			{
				return new JSONLazyCreator(this);
			}
			set
			{
				this.Set(new JSONArray { value });
			}
		}

		// Token: 0x1700044A RID: 1098
		public override JSONNode this[string aKey]
		{
			get
			{
				return new JSONLazyCreator(this, aKey);
			}
			set
			{
				this.Set(new JSONClass { { aKey, value } });
			}
		}

		// Token: 0x06002884 RID: 10372 RVA: 0x000FE714 File Offset: 0x000FC914
		public override void Add(JSONNode aItem)
		{
			this.Set(new JSONArray { aItem });
		}

		// Token: 0x06002885 RID: 10373 RVA: 0x000FE738 File Offset: 0x000FC938
		public override void Add(string aKey, JSONNode aItem)
		{
			this.Set(new JSONClass { { aKey, aItem } });
		}

		// Token: 0x06002886 RID: 10374 RVA: 0x000FE75A File Offset: 0x000FC95A
		public static bool operator ==(JSONLazyCreator a, object b)
		{
			return b == null || a == b;
		}

		// Token: 0x06002887 RID: 10375 RVA: 0x000FE765 File Offset: 0x000FC965
		public static bool operator !=(JSONLazyCreator a, object b)
		{
			return !(a == b);
		}

		// Token: 0x06002888 RID: 10376 RVA: 0x000FE771 File Offset: 0x000FC971
		public override bool Equals(object obj)
		{
			return obj == null || this == obj;
		}

		// Token: 0x06002889 RID: 10377 RVA: 0x000FE77C File Offset: 0x000FC97C
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x0600288A RID: 10378 RVA: 0x000FE784 File Offset: 0x000FC984
		public override string ToString()
		{
			return "";
		}

		// Token: 0x0600288B RID: 10379 RVA: 0x000FE78B File Offset: 0x000FC98B
		public override string ToString(string aPrefix)
		{
			return "";
		}

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x0600288C RID: 10380 RVA: 0x000FE794 File Offset: 0x000FC994
		// (set) Token: 0x0600288D RID: 10381 RVA: 0x000FE7B0 File Offset: 0x000FC9B0
		public override int AsInt
		{
			get
			{
				JSONData jsondata = new JSONData(0);
				this.Set(jsondata);
				return 0;
			}
			set
			{
				JSONData jsondata = new JSONData(value);
				this.Set(jsondata);
			}
		}

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x0600288E RID: 10382 RVA: 0x000FE7CC File Offset: 0x000FC9CC
		// (set) Token: 0x0600288F RID: 10383 RVA: 0x000FE7F0 File Offset: 0x000FC9F0
		public override float AsFloat
		{
			get
			{
				JSONData jsondata = new JSONData(0f);
				this.Set(jsondata);
				return 0f;
			}
			set
			{
				JSONData jsondata = new JSONData(value);
				this.Set(jsondata);
			}
		}

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x06002890 RID: 10384 RVA: 0x000FE80C File Offset: 0x000FCA0C
		// (set) Token: 0x06002891 RID: 10385 RVA: 0x000FE838 File Offset: 0x000FCA38
		public override double AsDouble
		{
			get
			{
				JSONData jsondata = new JSONData(0.0);
				this.Set(jsondata);
				return 0.0;
			}
			set
			{
				JSONData jsondata = new JSONData(value);
				this.Set(jsondata);
			}
		}

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x06002892 RID: 10386 RVA: 0x000FE854 File Offset: 0x000FCA54
		// (set) Token: 0x06002893 RID: 10387 RVA: 0x000FE870 File Offset: 0x000FCA70
		public override bool AsBool
		{
			get
			{
				JSONData jsondata = new JSONData(false);
				this.Set(jsondata);
				return false;
			}
			set
			{
				JSONData jsondata = new JSONData(value);
				this.Set(jsondata);
			}
		}

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x06002894 RID: 10388 RVA: 0x000FE88C File Offset: 0x000FCA8C
		public override JSONArray AsArray
		{
			get
			{
				JSONArray jsonarray = new JSONArray();
				this.Set(jsonarray);
				return jsonarray;
			}
		}

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x06002895 RID: 10389 RVA: 0x000FE8A8 File Offset: 0x000FCAA8
		public override JSONClass AsObject
		{
			get
			{
				JSONClass jsonclass = new JSONClass();
				this.Set(jsonclass);
				return jsonclass;
			}
		}

		// Token: 0x04001FFB RID: 8187
		private JSONNode m_Node;

		// Token: 0x04001FFC RID: 8188
		private string m_Key;
	}
}
