using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using UnityEngine;

namespace InControl
{
	// Token: 0x0200031A RID: 794
	public class NativeInputDeviceManager : InputDeviceManager
	{
		// Token: 0x060022CA RID: 8906 RVA: 0x000BC21C File Offset: 0x000BA41C
		public NativeInputDeviceManager()
		{
			this.attachedDevices = new List<NativeInputDevice>();
			this.detachedDevices = new List<NativeInputDevice>();
			this.systemDeviceProfiles = new List<NativeInputDeviceProfile>(NativeInputDeviceProfileList.Profiles.Length);
			this.customDeviceProfiles = new List<NativeInputDeviceProfile>();
			this.deviceEvents = new uint[32];
			this.AddSystemDeviceProfiles();
			NativeInputOptions nativeInputOptions = default(NativeInputOptions);
			nativeInputOptions.enableXInput = (InputManager.NativeInputEnableXInput ? 1 : 0);
			nativeInputOptions.preventSleep = (InputManager.NativeInputPreventSleep ? 1 : 0);
			if (InputManager.NativeInputUpdateRate > 0U)
			{
				nativeInputOptions.updateRate = (ushort)InputManager.NativeInputUpdateRate;
			}
			else
			{
				nativeInputOptions.updateRate = (ushort)Mathf.FloorToInt(1f / Time.fixedDeltaTime);
			}
			Native.Init(nativeInputOptions);
		}

		// Token: 0x060022CB RID: 8907 RVA: 0x000BC2D6 File Offset: 0x000BA4D6
		public override void Destroy()
		{
			Native.Stop();
		}

		// Token: 0x060022CC RID: 8908 RVA: 0x000BC2DD File Offset: 0x000BA4DD
		private uint NextPowerOfTwo(uint x)
		{
			if (x < 0U)
			{
				return 0U;
			}
			x -= 1U;
			x |= x >> 1;
			x |= x >> 2;
			x |= x >> 4;
			x |= x >> 8;
			x |= x >> 16;
			return x + 1U;
		}

		// Token: 0x060022CD RID: 8909 RVA: 0x000BC314 File Offset: 0x000BA514
		public override void Update(ulong updateTick, float deltaTime)
		{
			IntPtr intPtr;
			int num = Native.GetDeviceEvents(out intPtr);
			if (num > 0)
			{
				Utility.ArrayExpand<uint>(ref this.deviceEvents, num);
				MarshalUtility.Copy(intPtr, this.deviceEvents, num);
				int num2 = 0;
				uint num3 = this.deviceEvents[num2++];
				int num4 = 0;
				while ((long)num4 < (long)((ulong)num3))
				{
					uint num5 = this.deviceEvents[num2++];
					StringBuilder stringBuilder = new StringBuilder(256);
					stringBuilder.Append("Attached native device with handle " + num5.ToString() + ":\n");
					NativeDeviceInfo nativeDeviceInfo;
					if (Native.GetDeviceInfo(num5, out nativeDeviceInfo))
					{
						stringBuilder.AppendFormat("Name: {0}\n", nativeDeviceInfo.name);
						stringBuilder.AppendFormat("Driver Type: {0}\n", nativeDeviceInfo.driverType);
						stringBuilder.AppendFormat("Location ID: {0}\n", nativeDeviceInfo.location);
						stringBuilder.AppendFormat("Serial Number: {0}\n", nativeDeviceInfo.serialNumber);
						stringBuilder.AppendFormat("Vendor ID: 0x{0:x}\n", nativeDeviceInfo.vendorID);
						stringBuilder.AppendFormat("Product ID: 0x{0:x}\n", nativeDeviceInfo.productID);
						stringBuilder.AppendFormat("Version Number: 0x{0:x}\n", nativeDeviceInfo.versionNumber);
						stringBuilder.AppendFormat("Buttons: {0}\n", nativeDeviceInfo.numButtons);
						stringBuilder.AppendFormat("Analogs: {0}\n", nativeDeviceInfo.numAnalogs);
						this.DetectDevice(num5, nativeDeviceInfo);
					}
					Logger.LogInfo(stringBuilder.ToString());
					num4++;
				}
				uint num6 = this.deviceEvents[num2++];
				int num7 = 0;
				while ((long)num7 < (long)((ulong)num6))
				{
					uint num8 = this.deviceEvents[num2++];
					Logger.LogInfo("Detached native device with handle " + num8.ToString() + ":");
					NativeInputDevice nativeInputDevice = this.FindAttachedDevice(num8);
					if (nativeInputDevice != null)
					{
						this.DetachDevice(nativeInputDevice);
					}
					else
					{
						Logger.LogWarning("Couldn't find device to detach with handle: " + num8.ToString());
					}
					num7++;
				}
			}
		}

		// Token: 0x060022CE RID: 8910 RVA: 0x000BC518 File Offset: 0x000BA718
		private void DetectDevice(uint deviceHandle, NativeDeviceInfo deviceInfo)
		{
			NativeInputDeviceProfile nativeInputDeviceProfile = null;
			nativeInputDeviceProfile = nativeInputDeviceProfile ?? this.customDeviceProfiles.Find((NativeInputDeviceProfile profile) => profile.Matches(deviceInfo));
			nativeInputDeviceProfile = nativeInputDeviceProfile ?? this.systemDeviceProfiles.Find((NativeInputDeviceProfile profile) => profile.Matches(deviceInfo));
			nativeInputDeviceProfile = nativeInputDeviceProfile ?? this.customDeviceProfiles.Find((NativeInputDeviceProfile profile) => profile.LastResortMatches(deviceInfo));
			nativeInputDeviceProfile = nativeInputDeviceProfile ?? this.systemDeviceProfiles.Find((NativeInputDeviceProfile profile) => profile.LastResortMatches(deviceInfo));
			NativeInputDevice nativeInputDevice = this.FindDetachedDevice(deviceInfo) ?? new NativeInputDevice();
			nativeInputDevice.Initialize(deviceHandle, deviceInfo, nativeInputDeviceProfile);
			this.AttachDevice(nativeInputDevice);
		}

		// Token: 0x060022CF RID: 8911 RVA: 0x000BC5D3 File Offset: 0x000BA7D3
		private void AttachDevice(NativeInputDevice device)
		{
			this.detachedDevices.Remove(device);
			this.attachedDevices.Add(device);
			InputManager.AttachDevice(device);
		}

		// Token: 0x060022D0 RID: 8912 RVA: 0x000BC5F4 File Offset: 0x000BA7F4
		private void DetachDevice(NativeInputDevice device)
		{
			this.attachedDevices.Remove(device);
			this.detachedDevices.Add(device);
			InputManager.DetachDevice(device);
		}

		// Token: 0x060022D1 RID: 8913 RVA: 0x000BC618 File Offset: 0x000BA818
		private NativeInputDevice FindAttachedDevice(uint deviceHandle)
		{
			int count = this.attachedDevices.Count;
			for (int i = 0; i < count; i++)
			{
				NativeInputDevice nativeInputDevice = this.attachedDevices[i];
				if (nativeInputDevice.Handle == deviceHandle)
				{
					return nativeInputDevice;
				}
			}
			return null;
		}

		// Token: 0x060022D2 RID: 8914 RVA: 0x000BC658 File Offset: 0x000BA858
		private NativeInputDevice FindDetachedDevice(NativeDeviceInfo deviceInfo)
		{
			ReadOnlyCollection<NativeInputDevice> readOnlyCollection = new ReadOnlyCollection<NativeInputDevice>(this.detachedDevices);
			if (NativeInputDeviceManager.CustomFindDetachedDevice != null)
			{
				return NativeInputDeviceManager.CustomFindDetachedDevice(deviceInfo, readOnlyCollection);
			}
			return NativeInputDeviceManager.SystemFindDetachedDevice(deviceInfo, readOnlyCollection);
		}

		// Token: 0x060022D3 RID: 8915 RVA: 0x000BC68C File Offset: 0x000BA88C
		private static NativeInputDevice SystemFindDetachedDevice(NativeDeviceInfo deviceInfo, ReadOnlyCollection<NativeInputDevice> detachedDevices)
		{
			int count = detachedDevices.Count;
			for (int i = 0; i < count; i++)
			{
				NativeInputDevice nativeInputDevice = detachedDevices[i];
				if (nativeInputDevice.Info.HasSameVendorID(deviceInfo) && nativeInputDevice.Info.HasSameProductID(deviceInfo) && nativeInputDevice.Info.HasSameSerialNumber(deviceInfo))
				{
					return nativeInputDevice;
				}
			}
			for (int j = 0; j < count; j++)
			{
				NativeInputDevice nativeInputDevice2 = detachedDevices[j];
				if (nativeInputDevice2.Info.HasSameVendorID(deviceInfo) && nativeInputDevice2.Info.HasSameProductID(deviceInfo) && nativeInputDevice2.Info.HasSameLocation(deviceInfo))
				{
					return nativeInputDevice2;
				}
			}
			for (int k = 0; k < count; k++)
			{
				NativeInputDevice nativeInputDevice3 = detachedDevices[k];
				if (nativeInputDevice3.Info.HasSameVendorID(deviceInfo) && nativeInputDevice3.Info.HasSameProductID(deviceInfo) && nativeInputDevice3.Info.HasSameVersionNumber(deviceInfo))
				{
					return nativeInputDevice3;
				}
			}
			for (int l = 0; l < count; l++)
			{
				NativeInputDevice nativeInputDevice4 = detachedDevices[l];
				if (nativeInputDevice4.Info.HasSameLocation(deviceInfo))
				{
					return nativeInputDevice4;
				}
			}
			return null;
		}

		// Token: 0x060022D4 RID: 8916 RVA: 0x000BC7BF File Offset: 0x000BA9BF
		private void AddSystemDeviceProfile(NativeInputDeviceProfile deviceProfile)
		{
			if (deviceProfile.IsSupportedOnThisPlatform)
			{
				this.systemDeviceProfiles.Add(deviceProfile);
			}
		}

		// Token: 0x060022D5 RID: 8917 RVA: 0x000BC7D8 File Offset: 0x000BA9D8
		private void AddSystemDeviceProfiles()
		{
			string[] profiles = NativeInputDeviceProfileList.Profiles;
			for (int i = 0; i < profiles.Length; i++)
			{
				NativeInputDeviceProfile nativeInputDeviceProfile = (NativeInputDeviceProfile)Activator.CreateInstance(Type.GetType(profiles[i]));
				this.AddSystemDeviceProfile(nativeInputDeviceProfile);
			}
		}

		// Token: 0x060022D6 RID: 8918 RVA: 0x000BC814 File Offset: 0x000BAA14
		public static bool CheckPlatformSupport(ICollection<string> errors)
		{
			if (Application.platform != RuntimePlatform.OSXPlayer && Application.platform != RuntimePlatform.OSXEditor && Application.platform != RuntimePlatform.WindowsPlayer && Application.platform != RuntimePlatform.WindowsEditor)
			{
				return false;
			}
			try
			{
				NativeVersionInfo nativeVersionInfo;
				Native.GetVersionInfo(out nativeVersionInfo);
				Logger.LogInfo(string.Concat(new string[]
				{
					"InControl Native (version ",
					nativeVersionInfo.major.ToString(),
					".",
					nativeVersionInfo.minor.ToString(),
					".",
					nativeVersionInfo.patch.ToString(),
					")"
				}));
			}
			catch (DllNotFoundException ex)
			{
				if (errors != null)
				{
					errors.Add(ex.Message + Utility.PluginFileExtension() + " could not be found or is missing a dependency.");
				}
				return false;
			}
			return true;
		}

		// Token: 0x060022D7 RID: 8919 RVA: 0x000BC8E0 File Offset: 0x000BAAE0
		internal static bool Enable()
		{
			List<string> list = new List<string>();
			if (NativeInputDeviceManager.CheckPlatformSupport(list))
			{
				InputManager.AddDeviceManager<NativeInputDeviceManager>();
				return true;
			}
			foreach (string text in list)
			{
				Debug.LogError("Error enabling NativeInputDeviceManager: " + text);
			}
			return false;
		}

		// Token: 0x04001D81 RID: 7553
		public static Func<NativeDeviceInfo, ReadOnlyCollection<NativeInputDevice>, NativeInputDevice> CustomFindDetachedDevice;

		// Token: 0x04001D82 RID: 7554
		private List<NativeInputDevice> attachedDevices;

		// Token: 0x04001D83 RID: 7555
		private List<NativeInputDevice> detachedDevices;

		// Token: 0x04001D84 RID: 7556
		private List<NativeInputDeviceProfile> systemDeviceProfiles;

		// Token: 0x04001D85 RID: 7557
		private List<NativeInputDeviceProfile> customDeviceProfiles;

		// Token: 0x04001D86 RID: 7558
		private uint[] deviceEvents;
	}
}
