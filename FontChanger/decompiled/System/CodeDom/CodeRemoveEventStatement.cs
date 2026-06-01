using System;

namespace System.CodeDom
{
	// Token: 0x02000328 RID: 808
	[Serializable]
	public class CodeRemoveEventStatement : CodeStatement
	{
		// Token: 0x060019B4 RID: 6580 RVA: 0x0005F0D5 File Offset: 0x0005D2D5
		public CodeRemoveEventStatement()
		{
		}

		// Token: 0x060019B5 RID: 6581 RVA: 0x00060C3A File Offset: 0x0005EE3A
		public CodeRemoveEventStatement(CodeEventReferenceExpression eventRef, CodeExpression listener)
		{
			this._eventRef = eventRef;
			this.Listener = listener;
		}

		// Token: 0x060019B6 RID: 6582 RVA: 0x00060C50 File Offset: 0x0005EE50
		public CodeRemoveEventStatement(CodeExpression targetObject, string eventName, CodeExpression listener)
		{
			this._eventRef = new CodeEventReferenceExpression(targetObject, eventName);
			this.Listener = listener;
		}

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x060019B7 RID: 6583 RVA: 0x00060C6C File Offset: 0x0005EE6C
		// (set) Token: 0x060019B8 RID: 6584 RVA: 0x00060C91 File Offset: 0x0005EE91
		public CodeEventReferenceExpression Event
		{
			get
			{
				CodeEventReferenceExpression codeEventReferenceExpression;
				if ((codeEventReferenceExpression = this._eventRef) == null)
				{
					codeEventReferenceExpression = (this._eventRef = new CodeEventReferenceExpression());
				}
				return codeEventReferenceExpression;
			}
			set
			{
				this._eventRef = value;
			}
		}

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x060019B9 RID: 6585 RVA: 0x00060C9A File Offset: 0x0005EE9A
		// (set) Token: 0x060019BA RID: 6586 RVA: 0x00060CA2 File Offset: 0x0005EEA2
		public CodeExpression Listener { get; set; }

		// Token: 0x04000DD4 RID: 3540
		private CodeEventReferenceExpression _eventRef;
	}
}
