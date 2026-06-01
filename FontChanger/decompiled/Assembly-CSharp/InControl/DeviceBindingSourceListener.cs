using System;

namespace InControl
{
	// Token: 0x020002EB RID: 747
	public class DeviceBindingSourceListener : BindingSourceListener
	{
		// Token: 0x06002009 RID: 8201 RVA: 0x000B385B File Offset: 0x000B1A5B
		public void Reset()
		{
			this.detectFound = InputControlType.None;
			this.detectPhase = 0;
		}

		// Token: 0x0600200A RID: 8202 RVA: 0x000B386C File Offset: 0x000B1A6C
		public BindingSource Listen(BindingListenOptions listenOptions, InputDevice device)
		{
			if (!listenOptions.IncludeControllers || device.IsUnknown)
			{
				return null;
			}
			if (this.detectFound != InputControlType.None && !this.IsPressed(this.detectFound, device) && this.detectPhase == 2)
			{
				BindingSource bindingSource = new DeviceBindingSource(this.detectFound);
				this.Reset();
				return bindingSource;
			}
			InputControlType inputControlType = this.ListenForControl(listenOptions, device);
			if (inputControlType != InputControlType.None)
			{
				if (this.detectPhase == 1)
				{
					this.detectFound = inputControlType;
					this.detectPhase = 2;
				}
			}
			else if (this.detectPhase == 0)
			{
				this.detectPhase = 1;
			}
			return null;
		}

		// Token: 0x0600200B RID: 8203 RVA: 0x000B38F2 File Offset: 0x000B1AF2
		private bool IsPressed(InputControl control)
		{
			return Utility.AbsoluteIsOverThreshold(control.Value, 0.5f);
		}

		// Token: 0x0600200C RID: 8204 RVA: 0x000B3904 File Offset: 0x000B1B04
		private bool IsPressed(InputControlType control, InputDevice device)
		{
			return this.IsPressed(device.GetControl(control));
		}

		// Token: 0x0600200D RID: 8205 RVA: 0x000B3914 File Offset: 0x000B1B14
		private InputControlType ListenForControl(BindingListenOptions listenOptions, InputDevice device)
		{
			if (device.IsKnown)
			{
				int count = device.Controls.Count;
				for (int i = 0; i < count; i++)
				{
					InputControl inputControl = device.Controls[i];
					if (inputControl != null && this.IsPressed(inputControl) && (listenOptions.IncludeNonStandardControls || inputControl.IsStandard))
					{
						InputControlType target = inputControl.Target;
						if (target != InputControlType.Command || !listenOptions.IncludeNonStandardControls)
						{
							return target;
						}
					}
				}
			}
			return InputControlType.None;
		}

		// Token: 0x04001B03 RID: 6915
		private InputControlType detectFound;

		// Token: 0x04001B04 RID: 6916
		private int detectPhase;
	}
}
