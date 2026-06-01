using System;
using System.Collections.Generic;
using UnityEngine;

namespace InControl
{
	// Token: 0x020003C6 RID: 966
	public class UnityInputDeviceManager : InputDeviceManager
	{
		// Token: 0x0600248C RID: 9356 RVA: 0x000DA503 File Offset: 0x000D8703
		public UnityInputDeviceManager()
		{
			this.AddSystemDeviceProfiles();
			this.QueryJoystickInfo();
			this.AttachDevices();
		}

		// Token: 0x0600248D RID: 9357 RVA: 0x000DA53C File Offset: 0x000D873C
		public override void Update(ulong updateTick, float deltaTime)
		{
			this.deviceRefreshTimer += deltaTime;
			if (this.deviceRefreshTimer >= 1f)
			{
				this.deviceRefreshTimer = 0f;
				this.QueryJoystickInfo();
				if (this.JoystickInfoHasChanged)
				{
					Logger.LogInfo("Change in attached Unity joysticks detected; refreshing device list.");
					this.DetachDevices();
					this.AttachDevices();
				}
			}
		}

		// Token: 0x0600248E RID: 9358 RVA: 0x000DA594 File Offset: 0x000D8794
		private void QueryJoystickInfo()
		{
			this.joystickNames = Input.GetJoystickNames();
			this.joystickCount = this.joystickNames.Length;
			this.joystickHash = 527 + this.joystickCount;
			for (int i = 0; i < this.joystickCount; i++)
			{
				this.joystickHash = this.joystickHash * 31 + this.joystickNames[i].GetHashCode();
			}
		}

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x0600248F RID: 9359 RVA: 0x000DA5FA File Offset: 0x000D87FA
		private bool JoystickInfoHasChanged
		{
			get
			{
				return this.joystickHash != this.lastJoystickHash || this.joystickCount != this.lastJoystickCount;
			}
		}

		// Token: 0x06002490 RID: 9360 RVA: 0x000DA61D File Offset: 0x000D881D
		private void AttachDevices()
		{
			this.AttachKeyboardDevices();
			this.AttachJoystickDevices();
			this.lastJoystickCount = this.joystickCount;
			this.lastJoystickHash = this.joystickHash;
		}

		// Token: 0x06002491 RID: 9361 RVA: 0x000DA644 File Offset: 0x000D8844
		private void DetachDevices()
		{
			int count = this.devices.Count;
			for (int i = 0; i < count; i++)
			{
				InputManager.DetachDevice(this.devices[i]);
			}
			this.devices.Clear();
		}

		// Token: 0x06002492 RID: 9362 RVA: 0x000DA685 File Offset: 0x000D8885
		public void ReloadDevices()
		{
			this.QueryJoystickInfo();
			this.DetachDevices();
			this.AttachDevices();
		}

		// Token: 0x06002493 RID: 9363 RVA: 0x000DA699 File Offset: 0x000D8899
		private void AttachDevice(UnityInputDevice device)
		{
			this.devices.Add(device);
			InputManager.AttachDevice(device);
		}

		// Token: 0x06002494 RID: 9364 RVA: 0x000DA6B0 File Offset: 0x000D88B0
		private void AttachKeyboardDevices()
		{
			int count = this.systemDeviceProfiles.Count;
			for (int i = 0; i < count; i++)
			{
				UnityInputDeviceProfileBase unityInputDeviceProfileBase = this.systemDeviceProfiles[i];
				if (unityInputDeviceProfileBase.IsNotJoystick && unityInputDeviceProfileBase.IsSupportedOnThisPlatform)
				{
					this.AttachDevice(new UnityInputDevice(unityInputDeviceProfileBase));
				}
			}
		}

		// Token: 0x06002495 RID: 9365 RVA: 0x000DA700 File Offset: 0x000D8900
		private void AttachJoystickDevices()
		{
			try
			{
				for (int i = 0; i < this.joystickCount; i++)
				{
					this.DetectJoystickDevice(i + 1, this.joystickNames[i]);
				}
			}
			catch (Exception ex)
			{
				Logger.LogError(ex.Message);
				Logger.LogError(ex.StackTrace);
			}
		}

		// Token: 0x06002496 RID: 9366 RVA: 0x000DA758 File Offset: 0x000D8958
		private bool HasAttachedDeviceWithJoystickId(int unityJoystickId)
		{
			int count = this.devices.Count;
			for (int i = 0; i < count; i++)
			{
				UnityInputDevice unityInputDevice = this.devices[i] as UnityInputDevice;
				if (unityInputDevice != null && unityInputDevice.JoystickId == unityJoystickId)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002497 RID: 9367 RVA: 0x000DA7A0 File Offset: 0x000D89A0
		private void DetectJoystickDevice(int unityJoystickId, string unityJoystickName)
		{
			if (this.HasAttachedDeviceWithJoystickId(unityJoystickId))
			{
				return;
			}
			if (unityJoystickName.IndexOf("webcam", StringComparison.OrdinalIgnoreCase) != -1)
			{
				return;
			}
			if (InputManager.UnityVersion < new VersionInfo(4, 5, 0, 0) && (Application.platform == RuntimePlatform.OSXEditor || Application.platform == RuntimePlatform.OSXPlayer) && unityJoystickName == "Unknown Wireless Controller")
			{
				return;
			}
			if (InputManager.UnityVersion >= new VersionInfo(4, 6, 3, 0) && (Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.WindowsPlayer) && string.IsNullOrEmpty(unityJoystickName))
			{
				return;
			}
			UnityInputDeviceProfileBase unityInputDeviceProfileBase = null;
			if (unityInputDeviceProfileBase == null)
			{
				unityInputDeviceProfileBase = this.customDeviceProfiles.Find((UnityInputDeviceProfileBase config) => config.HasJoystickName(unityJoystickName));
			}
			if (unityInputDeviceProfileBase == null)
			{
				unityInputDeviceProfileBase = this.systemDeviceProfiles.Find((UnityInputDeviceProfileBase config) => config.HasJoystickName(unityJoystickName));
			}
			if (unityInputDeviceProfileBase == null)
			{
				unityInputDeviceProfileBase = this.customDeviceProfiles.Find((UnityInputDeviceProfileBase config) => config.HasLastResortRegex(unityJoystickName));
			}
			if (unityInputDeviceProfileBase == null)
			{
				unityInputDeviceProfileBase = this.systemDeviceProfiles.Find((UnityInputDeviceProfileBase config) => config.HasLastResortRegex(unityJoystickName));
			}
			if (unityInputDeviceProfileBase == null)
			{
				UnityInputDevice unityInputDevice = new UnityInputDevice(unityJoystickId, unityJoystickName);
				this.AttachDevice(unityInputDevice);
				Debug.Log(string.Concat(new string[]
				{
					"[InControl] Joystick ",
					unityJoystickId.ToString(),
					": \"",
					unityJoystickName,
					"\""
				}));
				Logger.LogWarning(string.Concat(new string[]
				{
					"Device ",
					unityJoystickId.ToString(),
					" with name \"",
					unityJoystickName,
					"\" does not match any supported profiles and will be considered an unknown controller."
				}));
				return;
			}
			if (!unityInputDeviceProfileBase.IsHidden)
			{
				UnityInputDevice unityInputDevice2 = new UnityInputDevice(unityInputDeviceProfileBase, unityJoystickId, unityJoystickName);
				this.AttachDevice(unityInputDevice2);
				Logger.LogInfo(string.Concat(new string[]
				{
					"Device ",
					unityJoystickId.ToString(),
					" matched profile ",
					unityInputDeviceProfileBase.GetType().Name,
					" (",
					unityInputDeviceProfileBase.Name,
					")"
				}));
				return;
			}
			Logger.LogInfo(string.Concat(new string[]
			{
				"Device ",
				unityJoystickId.ToString(),
				" matching profile ",
				unityInputDeviceProfileBase.GetType().Name,
				" (",
				unityInputDeviceProfileBase.Name,
				") is hidden and will not be attached."
			}));
		}

		// Token: 0x06002498 RID: 9368 RVA: 0x000DAA02 File Offset: 0x000D8C02
		private void AddSystemDeviceProfile(UnityInputDeviceProfile deviceProfile)
		{
			if (deviceProfile.IsSupportedOnThisPlatform)
			{
				this.systemDeviceProfiles.Add(deviceProfile);
			}
		}

		// Token: 0x06002499 RID: 9369 RVA: 0x000DAA18 File Offset: 0x000D8C18
		private void AddSystemDeviceProfiles()
		{
			string[] profiles = UnityInputDeviceProfileList.Profiles;
			for (int i = 0; i < profiles.Length; i++)
			{
				UnityInputDeviceProfile unityInputDeviceProfile = (UnityInputDeviceProfile)Activator.CreateInstance(Type.GetType(profiles[i]));
				this.AddSystemDeviceProfile(unityInputDeviceProfile);
			}
		}

		// Token: 0x04001E51 RID: 7761
		private const float deviceRefreshInterval = 1f;

		// Token: 0x04001E52 RID: 7762
		private float deviceRefreshTimer;

		// Token: 0x04001E53 RID: 7763
		private readonly List<UnityInputDeviceProfileBase> systemDeviceProfiles = new List<UnityInputDeviceProfileBase>(UnityInputDeviceProfileList.Profiles.Length);

		// Token: 0x04001E54 RID: 7764
		private readonly List<UnityInputDeviceProfileBase> customDeviceProfiles = new List<UnityInputDeviceProfileBase>();

		// Token: 0x04001E55 RID: 7765
		private string[] joystickNames;

		// Token: 0x04001E56 RID: 7766
		private int lastJoystickCount;

		// Token: 0x04001E57 RID: 7767
		private int lastJoystickHash;

		// Token: 0x04001E58 RID: 7768
		private int joystickCount;

		// Token: 0x04001E59 RID: 7769
		private int joystickHash;
	}
}
