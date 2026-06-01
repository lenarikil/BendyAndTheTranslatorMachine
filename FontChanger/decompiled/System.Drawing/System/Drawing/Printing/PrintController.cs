using System;

namespace System.Drawing.Printing
{
	// Token: 0x020000CF RID: 207
	public abstract class PrintController
	{
		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000AFC RID: 2812 RVA: 0x0000C228 File Offset: 0x0000A428
		public virtual bool IsPreview
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000AFD RID: 2813 RVA: 0x000049FE File Offset: 0x00002BFE
		public virtual void OnEndPage(PrintDocument document, PrintPageEventArgs e)
		{
		}

		// Token: 0x06000AFE RID: 2814 RVA: 0x000049FE File Offset: 0x00002BFE
		public virtual void OnStartPrint(PrintDocument document, PrintEventArgs e)
		{
		}

		// Token: 0x06000AFF RID: 2815 RVA: 0x000049FE File Offset: 0x00002BFE
		public virtual void OnEndPrint(PrintDocument document, PrintEventArgs e)
		{
		}

		// Token: 0x06000B00 RID: 2816 RVA: 0x00018785 File Offset: 0x00016985
		public virtual Graphics OnStartPage(PrintDocument document, PrintPageEventArgs e)
		{
			return null;
		}
	}
}
