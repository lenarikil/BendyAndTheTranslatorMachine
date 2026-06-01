using System;

namespace InControl
{
	// Token: 0x020002F3 RID: 755
	public class MouseBindingSourceListener : BindingSourceListener
	{
		// Token: 0x0600205A RID: 8282 RVA: 0x000B5260 File Offset: 0x000B3460
		public void Reset()
		{
			this.detectFound = Mouse.None;
			this.detectPhase = 0;
		}

		// Token: 0x0600205B RID: 8283 RVA: 0x000B5270 File Offset: 0x000B3470
		public BindingSource Listen(BindingListenOptions listenOptions, InputDevice device)
		{
			if (this.detectFound != Mouse.None && !this.IsPressed(this.detectFound) && this.detectPhase == 2)
			{
				BindingSource bindingSource = new MouseBindingSource(this.detectFound);
				this.Reset();
				return bindingSource;
			}
			Mouse mouse = this.ListenForControl(listenOptions);
			if (mouse != Mouse.None)
			{
				if (this.detectPhase == 1)
				{
					this.detectFound = mouse;
					this.detectPhase = 2;
				}
			}
			else if (this.detectPhase == 0)
			{
				this.detectPhase = 1;
			}
			return null;
		}

		// Token: 0x0600205C RID: 8284 RVA: 0x000B52E2 File Offset: 0x000B34E2
		private bool IsPressed(Mouse control)
		{
			if (control == Mouse.PositiveScrollWheel)
			{
				return MouseBindingSource.PositiveScrollWheelIsActive(MouseBindingSourceListener.ScrollWheelThreshold);
			}
			if (control == Mouse.NegativeScrollWheel)
			{
				return MouseBindingSource.NegativeScrollWheelIsActive(MouseBindingSourceListener.ScrollWheelThreshold);
			}
			return MouseBindingSource.ButtonIsPressed(control);
		}

		// Token: 0x0600205D RID: 8285 RVA: 0x000B530C File Offset: 0x000B350C
		private Mouse ListenForControl(BindingListenOptions listenOptions)
		{
			if (listenOptions.IncludeMouseButtons)
			{
				for (Mouse mouse = Mouse.None; mouse <= Mouse.Button9; mouse++)
				{
					if (MouseBindingSource.ButtonIsPressed(mouse))
					{
						return mouse;
					}
				}
			}
			if (listenOptions.IncludeMouseScrollWheel)
			{
				if (MouseBindingSource.NegativeScrollWheelIsActive(MouseBindingSourceListener.ScrollWheelThreshold))
				{
					return Mouse.NegativeScrollWheel;
				}
				if (MouseBindingSource.PositiveScrollWheelIsActive(MouseBindingSourceListener.ScrollWheelThreshold))
				{
					return Mouse.PositiveScrollWheel;
				}
			}
			return Mouse.None;
		}

		// Token: 0x04001B99 RID: 7065
		public static float ScrollWheelThreshold = 0.001f;

		// Token: 0x04001B9A RID: 7066
		private Mouse detectFound;

		// Token: 0x04001B9B RID: 7067
		private int detectPhase;
	}
}
