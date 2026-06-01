using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace InControl
{
	// Token: 0x020002FB RID: 763
	public class InControlManager : SingletonMonoBehavior<InControlManager>
	{
		// Token: 0x060020F7 RID: 8439 RVA: 0x000B71CC File Offset: 0x000B53CC
		private void OnEnable()
		{
			if (base.EnforceSingleton)
			{
				return;
			}
			InputManager.InvertYAxis = this.invertYAxis;
			InputManager.SuspendInBackground = this.suspendInBackground;
			InputManager.EnableICade = this.enableICade;
			InputManager.EnableXInput = this.enableXInput;
			InputManager.XInputUpdateRate = (uint)Mathf.Max(this.xInputUpdateRate, 0);
			InputManager.XInputBufferSize = (uint)Mathf.Max(this.xInputBufferSize, 0);
			InputManager.EnableNativeInput = this.enableNativeInput;
			InputManager.NativeInputEnableXInput = this.nativeInputEnableXInput;
			InputManager.NativeInputUpdateRate = (uint)Mathf.Max(this.nativeInputUpdateRate, 0);
			InputManager.NativeInputPreventSleep = this.nativeInputPreventSleep;
			if (InputManager.SetupInternal())
			{
				if (this.logDebugInfo)
				{
					Debug.Log("InControl (version " + InputManager.Version.ToString() + ")");
					Logger.OnLogMessage -= InControlManager.LogMessage;
					Logger.OnLogMessage += InControlManager.LogMessage;
				}
				foreach (string text in this.customProfiles)
				{
					Type type = Type.GetType(text);
					if (type == null)
					{
						Debug.LogError("Cannot find class for custom profile: " + text);
					}
					else
					{
						UnityInputDeviceProfileBase unityInputDeviceProfileBase = Activator.CreateInstance(type) as UnityInputDeviceProfileBase;
						if (unityInputDeviceProfileBase != null)
						{
							InputManager.AttachDevice(new UnityInputDevice(unityInputDeviceProfileBase));
						}
					}
				}
			}
			SceneManager.sceneLoaded -= this.OnSceneWasLoaded;
			SceneManager.sceneLoaded += this.OnSceneWasLoaded;
			if (this.dontDestroyOnLoad)
			{
				Object.DontDestroyOnLoad(this);
			}
		}

		// Token: 0x060020F8 RID: 8440 RVA: 0x000B736C File Offset: 0x000B556C
		private void OnDisable()
		{
			if (base.IsNotTheSingleton)
			{
				return;
			}
			SceneManager.sceneLoaded -= this.OnSceneWasLoaded;
			InputManager.ResetInternal();
		}

		// Token: 0x060020F9 RID: 8441 RVA: 0x000B738D File Offset: 0x000B558D
		private void Update()
		{
			if (base.IsNotTheSingleton)
			{
				return;
			}
			if (!this.useFixedUpdate || Utility.IsZero(Time.timeScale))
			{
				InputManager.UpdateInternal();
			}
		}

		// Token: 0x060020FA RID: 8442 RVA: 0x000B73B1 File Offset: 0x000B55B1
		private void FixedUpdate()
		{
			if (base.IsNotTheSingleton)
			{
				return;
			}
			if (this.useFixedUpdate)
			{
				InputManager.UpdateInternal();
			}
		}

		// Token: 0x060020FB RID: 8443 RVA: 0x000B73C9 File Offset: 0x000B55C9
		private void OnApplicationFocus(bool focusState)
		{
			if (base.IsNotTheSingleton)
			{
				return;
			}
			InputManager.OnApplicationFocus(focusState);
		}

		// Token: 0x060020FC RID: 8444 RVA: 0x000B73DA File Offset: 0x000B55DA
		private void OnApplicationPause(bool pauseState)
		{
			if (base.IsNotTheSingleton)
			{
				return;
			}
			InputManager.OnApplicationPause(pauseState);
		}

		// Token: 0x060020FD RID: 8445 RVA: 0x000B73EB File Offset: 0x000B55EB
		private void OnApplicationQuit()
		{
			if (base.IsNotTheSingleton)
			{
				return;
			}
			InputManager.OnApplicationQuit();
		}

		// Token: 0x060020FE RID: 8446 RVA: 0x000B73FB File Offset: 0x000B55FB
		private void OnSceneWasLoaded(Scene scene, LoadSceneMode loadSceneMode)
		{
			if (base.IsNotTheSingleton)
			{
				return;
			}
			InputManager.OnLevelWasLoaded();
		}

		// Token: 0x060020FF RID: 8447 RVA: 0x000B740C File Offset: 0x000B560C
		private static void LogMessage(LogMessage logMessage)
		{
			switch (logMessage.type)
			{
			case LogMessageType.Info:
				Debug.Log(logMessage.text);
				return;
			case LogMessageType.Warning:
				Debug.LogWarning(logMessage.text);
				return;
			case LogMessageType.Error:
				Debug.LogError(logMessage.text);
				return;
			default:
				return;
			}
		}

		// Token: 0x04001BDB RID: 7131
		public bool logDebugInfo = true;

		// Token: 0x04001BDC RID: 7132
		public bool invertYAxis;

		// Token: 0x04001BDD RID: 7133
		public bool useFixedUpdate;

		// Token: 0x04001BDE RID: 7134
		public bool dontDestroyOnLoad = true;

		// Token: 0x04001BDF RID: 7135
		public bool suspendInBackground;

		// Token: 0x04001BE0 RID: 7136
		public bool enableICade;

		// Token: 0x04001BE1 RID: 7137
		public bool enableXInput;

		// Token: 0x04001BE2 RID: 7138
		public bool xInputOverrideUpdateRate;

		// Token: 0x04001BE3 RID: 7139
		public int xInputUpdateRate;

		// Token: 0x04001BE4 RID: 7140
		public bool xInputOverrideBufferSize;

		// Token: 0x04001BE5 RID: 7141
		public int xInputBufferSize;

		// Token: 0x04001BE6 RID: 7142
		public bool enableNativeInput = true;

		// Token: 0x04001BE7 RID: 7143
		public bool nativeInputEnableXInput = true;

		// Token: 0x04001BE8 RID: 7144
		public bool nativeInputPreventSleep;

		// Token: 0x04001BE9 RID: 7145
		public bool nativeInputOverrideUpdateRate;

		// Token: 0x04001BEA RID: 7146
		public int nativeInputUpdateRate;

		// Token: 0x04001BEB RID: 7147
		public List<string> customProfiles = new List<string>();
	}
}
