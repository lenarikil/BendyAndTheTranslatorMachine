using System;

namespace UnityEngine.PostProcessing
{
	// Token: 0x02000024 RID: 36
	[Serializable]
	public class UserLutModel : PostProcessingModel
	{
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000BC RID: 188 RVA: 0x0000632B File Offset: 0x0000452B
		// (set) Token: 0x060000BD RID: 189 RVA: 0x00006333 File Offset: 0x00004533
		public UserLutModel.Settings settings
		{
			get
			{
				return this.m_Settings;
			}
			set
			{
				this.m_Settings = value;
			}
		}

		// Token: 0x060000BE RID: 190 RVA: 0x0000633C File Offset: 0x0000453C
		public override void Reset()
		{
			this.m_Settings = UserLutModel.Settings.defaultSettings;
		}

		// Token: 0x04000044 RID: 68
		[SerializeField]
		private UserLutModel.Settings m_Settings = UserLutModel.Settings.defaultSettings;

		// Token: 0x020000D7 RID: 215
		[Serializable]
		public struct Settings
		{
			// Token: 0x1700008F RID: 143
			// (get) Token: 0x06000354 RID: 852 RVA: 0x00016DD8 File Offset: 0x00014FD8
			public static UserLutModel.Settings defaultSettings
			{
				get
				{
					return new UserLutModel.Settings
					{
						lut = null,
						contribution = 1f
					};
				}
			}

			// Token: 0x04000431 RID: 1073
			[Tooltip("Custom lookup texture (strip format, e.g. 256x16).")]
			public Texture2D lut;

			// Token: 0x04000432 RID: 1074
			[Range(0f, 1f)]
			[Tooltip("Blending factor.")]
			public float contribution;
		}
	}
}
