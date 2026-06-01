using System;

namespace System.CodeDom
{
	// Token: 0x020002F3 RID: 755
	[Serializable]
	public class CodeAttachEventStatement : CodeStatement
	{
		// Token: 0x06001827 RID: 6183 RVA: 0x0005F0D5 File Offset: 0x0005D2D5
		public CodeAttachEventStatement()
		{
		}

		// Token: 0x06001828 RID: 6184 RVA: 0x0005F115 File Offset: 0x0005D315
		public CodeAttachEventStatement(CodeEventReferenceExpression eventRef, CodeExpression listener)
		{
			this._eventRef = eventRef;
			this.Listener = listener;
		}

		// Token: 0x06001829 RID: 6185 RVA: 0x0005F12B File Offset: 0x0005D32B
		public CodeAttachEventStatement(CodeExpression targetObject, string eventName, CodeExpression listener)
			: this(new CodeEventReferenceExpression(targetObject, eventName), listener)
		{
		}

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x0600182A RID: 6186 RVA: 0x0005F13C File Offset: 0x0005D33C
		// (set) Token: 0x0600182B RID: 6187 RVA: 0x0005F161 File Offset: 0x0005D361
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

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x0600182C RID: 6188 RVA: 0x0005F16A File Offset: 0x0005D36A
		// (set) Token: 0x0600182D RID: 6189 RVA: 0x0005F172 File Offset: 0x0005D372
		public CodeExpression Listener { get; set; }

		// Token: 0x04000D4F RID: 3407
		private CodeEventReferenceExpression _eventRef;
	}
}
