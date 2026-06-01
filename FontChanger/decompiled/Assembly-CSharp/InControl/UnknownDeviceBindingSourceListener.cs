using System;

namespace InControl
{
	// Token: 0x020002F9 RID: 761
	public class UnknownDeviceBindingSourceListener : BindingSourceListener
	{
		// Token: 0x060020E4 RID: 8420 RVA: 0x000B6F00 File Offset: 0x000B5100
		public void Reset()
		{
			this.detectFound = UnknownDeviceControl.None;
			this.detectPhase = UnknownDeviceBindingSourceListener.DetectPhase.WaitForInitialRelease;
			this.TakeSnapshotOnUnknownDevices();
		}

		// Token: 0x060020E5 RID: 8421 RVA: 0x000B6F1C File Offset: 0x000B511C
		private void TakeSnapshotOnUnknownDevices()
		{
			int count = InputManager.Devices.Count;
			for (int i = 0; i < count; i++)
			{
				InputDevice inputDevice = InputManager.Devices[i];
				if (inputDevice.IsUnknown)
				{
					inputDevice.TakeSnapshot();
				}
			}
		}

		// Token: 0x060020E6 RID: 8422 RVA: 0x000B6F5C File Offset: 0x000B515C
		public BindingSource Listen(BindingListenOptions listenOptions, InputDevice device)
		{
			if (!listenOptions.IncludeUnknownControllers || device.IsKnown)
			{
				return null;
			}
			if (this.detectPhase == UnknownDeviceBindingSourceListener.DetectPhase.WaitForControlRelease && this.detectFound && !this.IsPressed(this.detectFound, device))
			{
				BindingSource bindingSource = new UnknownDeviceBindingSource(this.detectFound);
				this.Reset();
				return bindingSource;
			}
			UnknownDeviceControl unknownDeviceControl = this.ListenForControl(listenOptions, device);
			if (unknownDeviceControl)
			{
				if (this.detectPhase == UnknownDeviceBindingSourceListener.DetectPhase.WaitForControlPress)
				{
					this.detectFound = unknownDeviceControl;
					this.detectPhase = UnknownDeviceBindingSourceListener.DetectPhase.WaitForControlRelease;
				}
			}
			else if (this.detectPhase == UnknownDeviceBindingSourceListener.DetectPhase.WaitForInitialRelease)
			{
				this.detectPhase = UnknownDeviceBindingSourceListener.DetectPhase.WaitForControlPress;
			}
			return null;
		}

		// Token: 0x060020E7 RID: 8423 RVA: 0x000B6FEC File Offset: 0x000B51EC
		private bool IsPressed(UnknownDeviceControl control, InputDevice device)
		{
			return Utility.AbsoluteIsOverThreshold(control.GetValue(device), 0.5f);
		}

		// Token: 0x060020E8 RID: 8424 RVA: 0x000B7000 File Offset: 0x000B5200
		private UnknownDeviceControl ListenForControl(BindingListenOptions listenOptions, InputDevice device)
		{
			if (device.IsUnknown)
			{
				UnknownDeviceControl firstPressedButton = device.GetFirstPressedButton();
				if (firstPressedButton)
				{
					return firstPressedButton;
				}
				UnknownDeviceControl firstPressedAnalog = device.GetFirstPressedAnalog();
				if (firstPressedAnalog)
				{
					return firstPressedAnalog;
				}
			}
			return UnknownDeviceControl.None;
		}

		// Token: 0x04001BD4 RID: 7124
		private UnknownDeviceControl detectFound;

		// Token: 0x04001BD5 RID: 7125
		private UnknownDeviceBindingSourceListener.DetectPhase detectPhase;

		// Token: 0x02000618 RID: 1560
		private enum DetectPhase
		{
			// Token: 0x04003140 RID: 12608
			WaitForInitialRelease,
			// Token: 0x04003141 RID: 12609
			WaitForControlPress,
			// Token: 0x04003142 RID: 12610
			WaitForControlRelease
		}
	}
}
