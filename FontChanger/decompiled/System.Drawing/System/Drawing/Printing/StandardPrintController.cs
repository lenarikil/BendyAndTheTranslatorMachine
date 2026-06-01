using System;

namespace System.Drawing.Printing
{
	// Token: 0x020000F1 RID: 241
	public class StandardPrintController : PrintController
	{
		// Token: 0x06000BFC RID: 3068 RVA: 0x0001BA77 File Offset: 0x00019C77
		public override void OnEndPage(PrintDocument document, PrintPageEventArgs e)
		{
			SysPrn.GlobalService.EndPage(e.GraphicsContext);
		}

		// Token: 0x06000BFD RID: 3069 RVA: 0x0001BA8C File Offset: 0x00019C8C
		public override void OnStartPrint(PrintDocument document, PrintEventArgs e)
		{
			IntPtr intPtr = SysPrn.GlobalService.CreateGraphicsContext(document.PrinterSettings, document.DefaultPageSettings);
			e.GraphicsContext = new GraphicsPrinter(null, intPtr);
			SysPrn.GlobalService.StartDoc(e.GraphicsContext, document.DocumentName, string.Empty);
		}

		// Token: 0x06000BFE RID: 3070 RVA: 0x0001BAD9 File Offset: 0x00019CD9
		public override void OnEndPrint(PrintDocument document, PrintEventArgs e)
		{
			SysPrn.GlobalService.EndDoc(e.GraphicsContext);
		}

		// Token: 0x06000BFF RID: 3071 RVA: 0x0001BAEC File Offset: 0x00019CEC
		public override Graphics OnStartPage(PrintDocument document, PrintPageEventArgs e)
		{
			SysPrn.GlobalService.StartPage(e.GraphicsContext);
			return e.Graphics;
		}
	}
}
