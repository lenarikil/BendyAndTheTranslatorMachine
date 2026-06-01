using System;
using System.Collections.Generic;
using UnityEngine;

namespace InControl
{
	// Token: 0x0200030F RID: 783
	public abstract class InputDeviceProfile
	{
		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06002205 RID: 8709 RVA: 0x000BA04C File Offset: 0x000B824C
		// (set) Token: 0x06002206 RID: 8710 RVA: 0x000BA054 File Offset: 0x000B8254
		public string Name { get; protected set; }

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06002207 RID: 8711 RVA: 0x000BA05D File Offset: 0x000B825D
		// (set) Token: 0x06002208 RID: 8712 RVA: 0x000BA065 File Offset: 0x000B8265
		public string Meta { get; protected set; }

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06002209 RID: 8713 RVA: 0x000BA06E File Offset: 0x000B826E
		// (set) Token: 0x0600220A RID: 8714 RVA: 0x000BA076 File Offset: 0x000B8276
		public InputControlMapping[] AnalogMappings { get; protected set; }

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x0600220B RID: 8715 RVA: 0x000BA07F File Offset: 0x000B827F
		// (set) Token: 0x0600220C RID: 8716 RVA: 0x000BA087 File Offset: 0x000B8287
		public InputControlMapping[] ButtonMappings { get; protected set; }

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x0600220D RID: 8717 RVA: 0x000BA090 File Offset: 0x000B8290
		// (set) Token: 0x0600220E RID: 8718 RVA: 0x000BA098 File Offset: 0x000B8298
		public string[] IncludePlatforms { get; protected set; }

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x0600220F RID: 8719 RVA: 0x000BA0A1 File Offset: 0x000B82A1
		// (set) Token: 0x06002210 RID: 8720 RVA: 0x000BA0A9 File Offset: 0x000B82A9
		public string[] ExcludePlatforms { get; protected set; }

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06002211 RID: 8721 RVA: 0x000BA0B2 File Offset: 0x000B82B2
		// (set) Token: 0x06002212 RID: 8722 RVA: 0x000BA0BA File Offset: 0x000B82BA
		public int MaxSystemBuildNumber { get; protected set; }

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x06002213 RID: 8723 RVA: 0x000BA0C3 File Offset: 0x000B82C3
		// (set) Token: 0x06002214 RID: 8724 RVA: 0x000BA0CB File Offset: 0x000B82CB
		public int MinSystemBuildNumber { get; protected set; }

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x06002215 RID: 8725 RVA: 0x000BA0D4 File Offset: 0x000B82D4
		// (set) Token: 0x06002216 RID: 8726 RVA: 0x000BA0DC File Offset: 0x000B82DC
		public InputDeviceClass DeviceClass { get; protected set; }

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x06002217 RID: 8727 RVA: 0x000BA0E5 File Offset: 0x000B82E5
		// (set) Token: 0x06002218 RID: 8728 RVA: 0x000BA0ED File Offset: 0x000B82ED
		public InputDeviceStyle DeviceStyle { get; protected set; }

		// Token: 0x06002219 RID: 8729 RVA: 0x000BA0F8 File Offset: 0x000B82F8
		public InputDeviceProfile()
		{
			this.Name = "";
			this.Meta = "";
			this.AnalogMappings = new InputControlMapping[0];
			this.ButtonMappings = new InputControlMapping[0];
			this.IncludePlatforms = new string[0];
			this.ExcludePlatforms = new string[0];
			this.MinSystemBuildNumber = 0;
			this.MaxSystemBuildNumber = 0;
			this.DeviceClass = InputDeviceClass.Unknown;
			this.DeviceStyle = InputDeviceStyle.Unknown;
		}

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x0600221A RID: 8730 RVA: 0x000BA183 File Offset: 0x000B8383
		// (set) Token: 0x0600221B RID: 8731 RVA: 0x000BA18B File Offset: 0x000B838B
		public float Sensitivity
		{
			get
			{
				return this.sensitivity;
			}
			protected set
			{
				this.sensitivity = Mathf.Clamp01(value);
			}
		}

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x0600221C RID: 8732 RVA: 0x000BA199 File Offset: 0x000B8399
		// (set) Token: 0x0600221D RID: 8733 RVA: 0x000BA1A1 File Offset: 0x000B83A1
		public float LowerDeadZone
		{
			get
			{
				return this.lowerDeadZone;
			}
			protected set
			{
				this.lowerDeadZone = Mathf.Clamp01(value);
			}
		}

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x0600221E RID: 8734 RVA: 0x000BA1AF File Offset: 0x000B83AF
		// (set) Token: 0x0600221F RID: 8735 RVA: 0x000BA1B7 File Offset: 0x000B83B7
		public float UpperDeadZone
		{
			get
			{
				return this.upperDeadZone;
			}
			protected set
			{
				this.upperDeadZone = Mathf.Clamp01(value);
			}
		}

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x06002220 RID: 8736 RVA: 0x000BA1C5 File Offset: 0x000B83C5
		// (set) Token: 0x06002221 RID: 8737 RVA: 0x000BA1CD File Offset: 0x000B83CD
		[Obsolete("This property has been renamed to IncludePlatforms.", false)]
		public string[] SupportedPlatforms
		{
			get
			{
				return this.IncludePlatforms;
			}
			protected set
			{
				this.IncludePlatforms = value;
			}
		}

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x06002222 RID: 8738 RVA: 0x000BA1D8 File Offset: 0x000B83D8
		public virtual bool IsSupportedOnThisPlatform
		{
			get
			{
				int systemBuildNumber = Utility.GetSystemBuildNumber();
				if (this.MaxSystemBuildNumber > 0 && systemBuildNumber > this.MaxSystemBuildNumber)
				{
					return false;
				}
				if (this.MinSystemBuildNumber > 0 && systemBuildNumber < this.MinSystemBuildNumber)
				{
					return false;
				}
				if (this.ExcludePlatforms != null)
				{
					int num = this.ExcludePlatforms.Length;
					for (int i = 0; i < num; i++)
					{
						if (InputManager.Platform.Contains(this.ExcludePlatforms[i].ToUpper()))
						{
							return false;
						}
					}
				}
				if (this.IncludePlatforms == null || this.IncludePlatforms.Length == 0)
				{
					return true;
				}
				if (this.IncludePlatforms != null)
				{
					int num2 = this.IncludePlatforms.Length;
					for (int j = 0; j < num2; j++)
					{
						if (InputManager.Platform.Contains(this.IncludePlatforms[j].ToUpper()))
						{
							return true;
						}
					}
				}
				return false;
			}
		}

		// Token: 0x06002223 RID: 8739 RVA: 0x000BA29C File Offset: 0x000B849C
		internal static void Hide(Type type)
		{
			InputDeviceProfile.hideList.Add(type);
		}

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06002224 RID: 8740 RVA: 0x000BA2AA File Offset: 0x000B84AA
		internal bool IsHidden
		{
			get
			{
				return InputDeviceProfile.hideList.Contains(base.GetType());
			}
		}

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x06002225 RID: 8741 RVA: 0x000BA2BC File Offset: 0x000B84BC
		public int AnalogCount
		{
			get
			{
				return this.AnalogMappings.Length;
			}
		}

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x06002226 RID: 8742 RVA: 0x000BA2C6 File Offset: 0x000B84C6
		public int ButtonCount
		{
			get
			{
				return this.ButtonMappings.Length;
			}
		}

		// Token: 0x04001D06 RID: 7430
		private static HashSet<Type> hideList = new HashSet<Type>();

		// Token: 0x04001D07 RID: 7431
		private float sensitivity = 1f;

		// Token: 0x04001D08 RID: 7432
		private float lowerDeadZone;

		// Token: 0x04001D09 RID: 7433
		private float upperDeadZone = 1f;
	}
}
