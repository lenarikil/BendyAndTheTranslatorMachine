using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

namespace InControl
{
	// Token: 0x02000312 RID: 786
	public static class InputManager
	{
		// Token: 0x140000CC RID: 204
		// (add) Token: 0x0600224D RID: 8781 RVA: 0x000BAEC0 File Offset: 0x000B90C0
		// (remove) Token: 0x0600224E RID: 8782 RVA: 0x000BAEF4 File Offset: 0x000B90F4
		public static event Action OnSetup;

		// Token: 0x140000CD RID: 205
		// (add) Token: 0x0600224F RID: 8783 RVA: 0x000BAF28 File Offset: 0x000B9128
		// (remove) Token: 0x06002250 RID: 8784 RVA: 0x000BAF5C File Offset: 0x000B915C
		public static event Action<ulong, float> OnUpdate;

		// Token: 0x140000CE RID: 206
		// (add) Token: 0x06002251 RID: 8785 RVA: 0x000BAF90 File Offset: 0x000B9190
		// (remove) Token: 0x06002252 RID: 8786 RVA: 0x000BAFC4 File Offset: 0x000B91C4
		public static event Action OnReset;

		// Token: 0x140000CF RID: 207
		// (add) Token: 0x06002253 RID: 8787 RVA: 0x000BAFF8 File Offset: 0x000B91F8
		// (remove) Token: 0x06002254 RID: 8788 RVA: 0x000BB02C File Offset: 0x000B922C
		public static event Action<InputDevice> OnDeviceAttached;

		// Token: 0x140000D0 RID: 208
		// (add) Token: 0x06002255 RID: 8789 RVA: 0x000BB060 File Offset: 0x000B9260
		// (remove) Token: 0x06002256 RID: 8790 RVA: 0x000BB094 File Offset: 0x000B9294
		public static event Action<InputDevice> OnDeviceDetached;

		// Token: 0x140000D1 RID: 209
		// (add) Token: 0x06002257 RID: 8791 RVA: 0x000BB0C8 File Offset: 0x000B92C8
		// (remove) Token: 0x06002258 RID: 8792 RVA: 0x000BB0FC File Offset: 0x000B92FC
		public static event Action<InputDevice> OnActiveDeviceChanged;

		// Token: 0x140000D2 RID: 210
		// (add) Token: 0x06002259 RID: 8793 RVA: 0x000BB130 File Offset: 0x000B9330
		// (remove) Token: 0x0600225A RID: 8794 RVA: 0x000BB164 File Offset: 0x000B9364
		internal static event Action<ulong, float> OnUpdateDevices;

		// Token: 0x140000D3 RID: 211
		// (add) Token: 0x0600225B RID: 8795 RVA: 0x000BB198 File Offset: 0x000B9398
		// (remove) Token: 0x0600225C RID: 8796 RVA: 0x000BB1CC File Offset: 0x000B93CC
		internal static event Action<ulong, float> OnCommitDevices;

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x0600225D RID: 8797 RVA: 0x000BB1FF File Offset: 0x000B93FF
		// (set) Token: 0x0600225E RID: 8798 RVA: 0x000BB206 File Offset: 0x000B9406
		public static bool CommandWasPressed { get; private set; }

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x0600225F RID: 8799 RVA: 0x000BB20E File Offset: 0x000B940E
		// (set) Token: 0x06002260 RID: 8800 RVA: 0x000BB215 File Offset: 0x000B9415
		public static bool InvertYAxis { get; set; }

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06002261 RID: 8801 RVA: 0x000BB21D File Offset: 0x000B941D
		// (set) Token: 0x06002262 RID: 8802 RVA: 0x000BB224 File Offset: 0x000B9424
		public static bool IsSetup { get; private set; }

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06002263 RID: 8803 RVA: 0x000BB22C File Offset: 0x000B942C
		// (set) Token: 0x06002264 RID: 8804 RVA: 0x000BB233 File Offset: 0x000B9433
		internal static string Platform { get; private set; }

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06002265 RID: 8805 RVA: 0x000BB23B File Offset: 0x000B943B
		[Obsolete("Use InputManager.CommandWasPressed instead.")]
		public static bool MenuWasPressed
		{
			get
			{
				return InputManager.CommandWasPressed;
			}
		}

		// Token: 0x06002266 RID: 8806 RVA: 0x000BB242 File Offset: 0x000B9442
		[Obsolete("Calling InputManager.Setup() directly is no longer supported. Use the InControlManager component to manage the lifecycle of the input manager instead.", true)]
		public static void Setup()
		{
			InputManager.SetupInternal();
		}

		// Token: 0x06002267 RID: 8807 RVA: 0x000BB24C File Offset: 0x000B944C
		internal static bool SetupInternal()
		{
			if (InputManager.IsSetup)
			{
				return false;
			}
			InputManager.Platform = Utility.GetWindowsVersion().ToUpper();
			InputManager.enabled = true;
			InputManager.initialTime = 0f;
			InputManager.currentTime = 0f;
			InputManager.lastUpdateTime = 0f;
			InputManager.currentTick = 0UL;
			InputManager.applicationIsFocused = true;
			InputManager.deviceManagers.Clear();
			InputManager.deviceManagerTable.Clear();
			InputManager.devices.Clear();
			InputManager.Devices = InputManager.devices.AsReadOnly();
			InputManager.activeDevice = InputDevice.Null;
			InputManager.activeDevices.Clear();
			InputManager.ActiveDevices = InputManager.activeDevices.AsReadOnly();
			InputManager.playerActionSets.Clear();
			InputManager.IsSetup = true;
			bool flag = true;
			if (InputManager.EnableNativeInput && NativeInputDeviceManager.Enable())
			{
				flag = false;
			}
			if (InputManager.EnableXInput && flag)
			{
				XInputDeviceManager.Enable();
			}
			if (InputManager.OnSetup != null)
			{
				InputManager.OnSetup();
				InputManager.OnSetup = null;
			}
			if (flag)
			{
				InputManager.AddDeviceManager<UnityInputDeviceManager>();
			}
			return true;
		}

		// Token: 0x06002268 RID: 8808 RVA: 0x000BB345 File Offset: 0x000B9545
		[Obsolete("Calling InputManager.Reset() method directly is no longer supported. Use the InControlManager component to manage the lifecycle of the input manager instead.", true)]
		public static void Reset()
		{
			InputManager.ResetInternal();
		}

		// Token: 0x06002269 RID: 8809 RVA: 0x000BB34C File Offset: 0x000B954C
		internal static void ResetInternal()
		{
			if (InputManager.OnReset != null)
			{
				InputManager.OnReset();
			}
			InputManager.OnSetup = null;
			InputManager.OnUpdate = null;
			InputManager.OnReset = null;
			InputManager.OnActiveDeviceChanged = null;
			InputManager.OnDeviceAttached = null;
			InputManager.OnDeviceDetached = null;
			InputManager.OnUpdateDevices = null;
			InputManager.OnCommitDevices = null;
			InputManager.DestroyDeviceManagers();
			InputManager.DestroyDevices();
			InputManager.playerActionSets.Clear();
			InputManager.IsSetup = false;
		}

		// Token: 0x0600226A RID: 8810 RVA: 0x000BB3B4 File Offset: 0x000B95B4
		[Obsolete("Calling InputManager.Update() directly is no longer supported. Use the InControlManager component to manage the lifecycle of the input manager instead.", true)]
		public static void Update()
		{
			InputManager.UpdateInternal();
		}

		// Token: 0x0600226B RID: 8811 RVA: 0x000BB3BC File Offset: 0x000B95BC
		internal static void UpdateInternal()
		{
			InputManager.AssertIsSetup();
			if (InputManager.OnSetup != null)
			{
				InputManager.OnSetup();
				InputManager.OnSetup = null;
			}
			if (!InputManager.enabled)
			{
				return;
			}
			if (InputManager.SuspendInBackground && !InputManager.applicationIsFocused)
			{
				return;
			}
			InputManager.currentTick += 1UL;
			InputManager.UpdateCurrentTime();
			float num = InputManager.currentTime - InputManager.lastUpdateTime;
			InputManager.UpdateDeviceManagers(num);
			InputManager.CommandWasPressed = false;
			InputManager.UpdateDevices(num);
			InputManager.CommitDevices(num);
			InputDevice inputDevice = InputManager.ActiveDevice;
			InputManager.UpdateActiveDevice();
			InputManager.UpdatePlayerActionSets(num);
			if (inputDevice != InputManager.ActiveDevice && InputManager.OnActiveDeviceChanged != null)
			{
				InputManager.OnActiveDeviceChanged(InputManager.ActiveDevice);
			}
			if (InputManager.OnUpdate != null)
			{
				InputManager.OnUpdate(InputManager.currentTick, num);
			}
			InputManager.lastUpdateTime = InputManager.currentTime;
		}

		// Token: 0x0600226C RID: 8812 RVA: 0x000BB480 File Offset: 0x000B9680
		public static void Reload()
		{
			InputManager.ResetInternal();
			InputManager.SetupInternal();
		}

		// Token: 0x0600226D RID: 8813 RVA: 0x000BB48D File Offset: 0x000B968D
		private static void AssertIsSetup()
		{
			if (!InputManager.IsSetup)
			{
				throw new Exception("InputManager is not initialized. Call InputManager.Setup() first.");
			}
		}

		// Token: 0x0600226E RID: 8814 RVA: 0x000BB4A4 File Offset: 0x000B96A4
		private static void SetZeroTickOnAllControls()
		{
			int count = InputManager.devices.Count;
			for (int i = 0; i < count; i++)
			{
				ReadOnlyCollection<InputControl> controls = InputManager.devices[i].Controls;
				int count2 = controls.Count;
				for (int j = 0; j < count2; j++)
				{
					InputControl inputControl = controls[j];
					if (inputControl != null)
					{
						inputControl.SetZeroTick();
					}
				}
			}
		}

		// Token: 0x0600226F RID: 8815 RVA: 0x000BB508 File Offset: 0x000B9708
		public static void ClearInputState()
		{
			int count = InputManager.devices.Count;
			for (int i = 0; i < count; i++)
			{
				InputManager.devices[i].ClearInputState();
			}
			int count2 = InputManager.playerActionSets.Count;
			for (int j = 0; j < count2; j++)
			{
				InputManager.playerActionSets[j].ClearInputState();
			}
			InputManager.activeDevice = InputDevice.Null;
		}

		// Token: 0x06002270 RID: 8816 RVA: 0x000BB56D File Offset: 0x000B976D
		internal static void OnApplicationFocus(bool focusState)
		{
			if (!focusState)
			{
				if (InputManager.SuspendInBackground)
				{
					InputManager.ClearInputState();
				}
				InputManager.SetZeroTickOnAllControls();
			}
			InputManager.applicationIsFocused = focusState;
		}

		// Token: 0x06002271 RID: 8817 RVA: 0x000BB589 File Offset: 0x000B9789
		internal static void OnApplicationPause(bool pauseState)
		{
		}

		// Token: 0x06002272 RID: 8818 RVA: 0x000BB58B File Offset: 0x000B978B
		internal static void OnApplicationQuit()
		{
			InputManager.ResetInternal();
		}

		// Token: 0x06002273 RID: 8819 RVA: 0x000BB592 File Offset: 0x000B9792
		internal static void OnLevelWasLoaded()
		{
			InputManager.SetZeroTickOnAllControls();
			InputManager.UpdateInternal();
		}

		// Token: 0x06002274 RID: 8820 RVA: 0x000BB5A0 File Offset: 0x000B97A0
		public static void AddDeviceManager(InputDeviceManager deviceManager)
		{
			InputManager.AssertIsSetup();
			Type type = deviceManager.GetType();
			if (InputManager.deviceManagerTable.ContainsKey(type))
			{
				Logger.LogError("A device manager of type '" + type.Name + "' already exists; cannot add another.");
				return;
			}
			InputManager.deviceManagers.Add(deviceManager);
			InputManager.deviceManagerTable.Add(type, deviceManager);
			deviceManager.Update(InputManager.currentTick, InputManager.currentTime - InputManager.lastUpdateTime);
		}

		// Token: 0x06002275 RID: 8821 RVA: 0x000BB60E File Offset: 0x000B980E
		public static void AddDeviceManager<T>() where T : InputDeviceManager, new()
		{
			InputManager.AddDeviceManager(new T());
		}

		// Token: 0x06002276 RID: 8822 RVA: 0x000BB620 File Offset: 0x000B9820
		public static T GetDeviceManager<T>() where T : InputDeviceManager
		{
			InputDeviceManager inputDeviceManager;
			if (InputManager.deviceManagerTable.TryGetValue(typeof(T), out inputDeviceManager))
			{
				return inputDeviceManager as T;
			}
			return default(T);
		}

		// Token: 0x06002277 RID: 8823 RVA: 0x000BB65A File Offset: 0x000B985A
		public static bool HasDeviceManager<T>() where T : InputDeviceManager
		{
			return InputManager.deviceManagerTable.ContainsKey(typeof(T));
		}

		// Token: 0x06002278 RID: 8824 RVA: 0x000BB670 File Offset: 0x000B9870
		private static void UpdateCurrentTime()
		{
			if (InputManager.initialTime < 1E-45f)
			{
				InputManager.initialTime = Time.realtimeSinceStartup;
			}
			InputManager.currentTime = Mathf.Max(0f, Time.realtimeSinceStartup - InputManager.initialTime);
		}

		// Token: 0x06002279 RID: 8825 RVA: 0x000BB6A4 File Offset: 0x000B98A4
		private static void UpdateDeviceManagers(float deltaTime)
		{
			int count = InputManager.deviceManagers.Count;
			for (int i = 0; i < count; i++)
			{
				InputManager.deviceManagers[i].Update(InputManager.currentTick, deltaTime);
			}
		}

		// Token: 0x0600227A RID: 8826 RVA: 0x000BB6E0 File Offset: 0x000B98E0
		private static void DestroyDeviceManagers()
		{
			int count = InputManager.deviceManagers.Count;
			for (int i = 0; i < count; i++)
			{
				InputManager.deviceManagers[i].Destroy();
			}
			InputManager.deviceManagers.Clear();
			InputManager.deviceManagerTable.Clear();
		}

		// Token: 0x0600227B RID: 8827 RVA: 0x000BB728 File Offset: 0x000B9928
		private static void DestroyDevices()
		{
			int count = InputManager.devices.Count;
			for (int i = 0; i < count; i++)
			{
				InputManager.devices[i].OnDetached();
			}
			InputManager.devices.Clear();
			InputManager.activeDevice = InputDevice.Null;
		}

		// Token: 0x0600227C RID: 8828 RVA: 0x000BB770 File Offset: 0x000B9970
		private static void UpdateDevices(float deltaTime)
		{
			int count = InputManager.devices.Count;
			for (int i = 0; i < count; i++)
			{
				InputManager.devices[i].Update(InputManager.currentTick, deltaTime);
			}
			if (InputManager.OnUpdateDevices != null)
			{
				InputManager.OnUpdateDevices(InputManager.currentTick, deltaTime);
			}
		}

		// Token: 0x0600227D RID: 8829 RVA: 0x000BB7C4 File Offset: 0x000B99C4
		private static void CommitDevices(float deltaTime)
		{
			int count = InputManager.devices.Count;
			for (int i = 0; i < count; i++)
			{
				InputDevice inputDevice = InputManager.devices[i];
				inputDevice.Commit(InputManager.currentTick, deltaTime);
				if (inputDevice.CommandWasPressed)
				{
					InputManager.CommandWasPressed = true;
				}
			}
			if (InputManager.OnCommitDevices != null)
			{
				InputManager.OnCommitDevices(InputManager.currentTick, deltaTime);
			}
		}

		// Token: 0x0600227E RID: 8830 RVA: 0x000BB824 File Offset: 0x000B9A24
		private static void UpdateActiveDevice()
		{
			InputManager.activeDevices.Clear();
			int count = InputManager.devices.Count;
			for (int i = 0; i < count; i++)
			{
				InputDevice inputDevice = InputManager.devices[i];
				if (inputDevice.LastInputAfter(InputManager.ActiveDevice) && !inputDevice.Passive)
				{
					InputManager.ActiveDevice = inputDevice;
				}
				if (inputDevice.IsActive)
				{
					InputManager.activeDevices.Add(inputDevice);
				}
			}
		}

		// Token: 0x0600227F RID: 8831 RVA: 0x000BB88C File Offset: 0x000B9A8C
		public static void AttachDevice(InputDevice inputDevice)
		{
			InputManager.AssertIsSetup();
			if (!inputDevice.IsSupportedOnThisPlatform)
			{
				return;
			}
			if (inputDevice.IsAttached)
			{
				return;
			}
			if (!InputManager.devices.Contains(inputDevice))
			{
				InputManager.devices.Add(inputDevice);
				InputManager.devices.Sort((InputDevice d1, InputDevice d2) => d1.SortOrder.CompareTo(d2.SortOrder));
			}
			inputDevice.OnAttached();
			if (InputManager.OnDeviceAttached != null)
			{
				InputManager.OnDeviceAttached(inputDevice);
			}
		}

		// Token: 0x06002280 RID: 8832 RVA: 0x000BB90C File Offset: 0x000B9B0C
		public static void DetachDevice(InputDevice inputDevice)
		{
			if (!InputManager.IsSetup)
			{
				return;
			}
			if (!inputDevice.IsAttached)
			{
				return;
			}
			InputManager.devices.Remove(inputDevice);
			if (InputManager.ActiveDevice == inputDevice)
			{
				InputManager.ActiveDevice = InputDevice.Null;
			}
			inputDevice.OnDetached();
			if (InputManager.OnDeviceDetached != null)
			{
				InputManager.OnDeviceDetached(inputDevice);
			}
		}

		// Token: 0x06002281 RID: 8833 RVA: 0x000BB960 File Offset: 0x000B9B60
		public static void HideDevicesWithProfile(Type type)
		{
			if (type.IsSubclassOf(typeof(UnityInputDeviceProfile)))
			{
				InputDeviceProfile.Hide(type);
			}
		}

		// Token: 0x06002282 RID: 8834 RVA: 0x000BB97A File Offset: 0x000B9B7A
		internal static void AttachPlayerActionSet(PlayerActionSet playerActionSet)
		{
			if (!InputManager.playerActionSets.Contains(playerActionSet))
			{
				InputManager.playerActionSets.Add(playerActionSet);
			}
		}

		// Token: 0x06002283 RID: 8835 RVA: 0x000BB994 File Offset: 0x000B9B94
		internal static void DetachPlayerActionSet(PlayerActionSet playerActionSet)
		{
			InputManager.playerActionSets.Remove(playerActionSet);
		}

		// Token: 0x06002284 RID: 8836 RVA: 0x000BB9A4 File Offset: 0x000B9BA4
		internal static void UpdatePlayerActionSets(float deltaTime)
		{
			int count = InputManager.playerActionSets.Count;
			for (int i = 0; i < count; i++)
			{
				InputManager.playerActionSets[i].Update(InputManager.currentTick, deltaTime);
			}
		}

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06002285 RID: 8837 RVA: 0x000BB9E0 File Offset: 0x000B9BE0
		public static bool AnyKeyIsPressed
		{
			get
			{
				return KeyCombo.Detect(true).IncludeCount > 0;
			}
		}

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06002286 RID: 8838 RVA: 0x000BB9FE File Offset: 0x000B9BFE
		// (set) Token: 0x06002287 RID: 8839 RVA: 0x000BBA0E File Offset: 0x000B9C0E
		public static InputDevice ActiveDevice
		{
			get
			{
				return InputManager.activeDevice ?? InputDevice.Null;
			}
			private set
			{
				InputManager.activeDevice = value ?? InputDevice.Null;
			}
		}

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06002288 RID: 8840 RVA: 0x000BBA1F File Offset: 0x000B9C1F
		// (set) Token: 0x06002289 RID: 8841 RVA: 0x000BBA26 File Offset: 0x000B9C26
		public static bool Enabled
		{
			get
			{
				return InputManager.enabled;
			}
			set
			{
				if (InputManager.enabled != value)
				{
					if (value)
					{
						InputManager.SetZeroTickOnAllControls();
						InputManager.UpdateInternal();
					}
					else
					{
						InputManager.ClearInputState();
						InputManager.SetZeroTickOnAllControls();
					}
					InputManager.enabled = value;
				}
			}
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x0600228A RID: 8842 RVA: 0x000BBA4F File Offset: 0x000B9C4F
		// (set) Token: 0x0600228B RID: 8843 RVA: 0x000BBA56 File Offset: 0x000B9C56
		public static bool SuspendInBackground { get; internal set; }

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x0600228C RID: 8844 RVA: 0x000BBA5E File Offset: 0x000B9C5E
		// (set) Token: 0x0600228D RID: 8845 RVA: 0x000BBA65 File Offset: 0x000B9C65
		public static bool EnableNativeInput { get; internal set; }

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x0600228E RID: 8846 RVA: 0x000BBA6D File Offset: 0x000B9C6D
		// (set) Token: 0x0600228F RID: 8847 RVA: 0x000BBA74 File Offset: 0x000B9C74
		public static bool EnableXInput { get; internal set; }

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x06002290 RID: 8848 RVA: 0x000BBA7C File Offset: 0x000B9C7C
		// (set) Token: 0x06002291 RID: 8849 RVA: 0x000BBA83 File Offset: 0x000B9C83
		public static uint XInputUpdateRate { get; internal set; }

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06002292 RID: 8850 RVA: 0x000BBA8B File Offset: 0x000B9C8B
		// (set) Token: 0x06002293 RID: 8851 RVA: 0x000BBA92 File Offset: 0x000B9C92
		public static uint XInputBufferSize { get; internal set; }

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x06002294 RID: 8852 RVA: 0x000BBA9A File Offset: 0x000B9C9A
		// (set) Token: 0x06002295 RID: 8853 RVA: 0x000BBAA1 File Offset: 0x000B9CA1
		public static bool NativeInputEnableXInput { get; internal set; }

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x06002296 RID: 8854 RVA: 0x000BBAA9 File Offset: 0x000B9CA9
		// (set) Token: 0x06002297 RID: 8855 RVA: 0x000BBAB0 File Offset: 0x000B9CB0
		public static bool NativeInputPreventSleep { get; internal set; }

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x06002298 RID: 8856 RVA: 0x000BBAB8 File Offset: 0x000B9CB8
		// (set) Token: 0x06002299 RID: 8857 RVA: 0x000BBABF File Offset: 0x000B9CBF
		public static uint NativeInputUpdateRate { get; internal set; }

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x0600229A RID: 8858 RVA: 0x000BBAC7 File Offset: 0x000B9CC7
		// (set) Token: 0x0600229B RID: 8859 RVA: 0x000BBACE File Offset: 0x000B9CCE
		public static bool EnableICade { get; internal set; }

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x0600229C RID: 8860 RVA: 0x000BBAD6 File Offset: 0x000B9CD6
		internal static VersionInfo UnityVersion
		{
			get
			{
				if (InputManager.unityVersion == null)
				{
					InputManager.unityVersion = new VersionInfo?(VersionInfo.UnityVersion());
				}
				return InputManager.unityVersion.Value;
			}
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x0600229D RID: 8861 RVA: 0x000BBAFD File Offset: 0x000B9CFD
		public static ulong CurrentTick
		{
			get
			{
				return InputManager.currentTick;
			}
		}

		// Token: 0x04001D39 RID: 7481
		public static readonly VersionInfo Version = VersionInfo.InControlVersion();

		// Token: 0x04001D42 RID: 7490
		private static readonly List<InputDeviceManager> deviceManagers = new List<InputDeviceManager>();

		// Token: 0x04001D43 RID: 7491
		private static readonly Dictionary<Type, InputDeviceManager> deviceManagerTable = new Dictionary<Type, InputDeviceManager>();

		// Token: 0x04001D44 RID: 7492
		private static readonly List<InputDevice> devices = new List<InputDevice>();

		// Token: 0x04001D45 RID: 7493
		private static InputDevice activeDevice = InputDevice.Null;

		// Token: 0x04001D46 RID: 7494
		private static readonly List<InputDevice> activeDevices = new List<InputDevice>();

		// Token: 0x04001D47 RID: 7495
		private static readonly List<PlayerActionSet> playerActionSets = new List<PlayerActionSet>();

		// Token: 0x04001D48 RID: 7496
		public static ReadOnlyCollection<InputDevice> Devices;

		// Token: 0x04001D49 RID: 7497
		public static ReadOnlyCollection<InputDevice> ActiveDevices;

		// Token: 0x04001D4E RID: 7502
		private static bool applicationIsFocused;

		// Token: 0x04001D4F RID: 7503
		private static float initialTime;

		// Token: 0x04001D50 RID: 7504
		private static float currentTime;

		// Token: 0x04001D51 RID: 7505
		private static float lastUpdateTime;

		// Token: 0x04001D52 RID: 7506
		private static ulong currentTick;

		// Token: 0x04001D53 RID: 7507
		private static VersionInfo? unityVersion;

		// Token: 0x04001D54 RID: 7508
		private static bool enabled;
	}
}
