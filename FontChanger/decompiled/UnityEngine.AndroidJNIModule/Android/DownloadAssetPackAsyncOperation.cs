using System;
using System.Collections.Generic;
using System.Linq;

namespace UnityEngine.Android
{
	// Token: 0x02000016 RID: 22
	public class DownloadAssetPackAsyncOperation : CustomYieldInstruction
	{
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000227 RID: 551 RVA: 0x000095CC File Offset: 0x000077CC
		public override bool keepWaiting
		{
			get
			{
				Dictionary<string, AndroidAssetPackInfo> assetPackInfos = this.m_AssetPackInfos;
				bool flag4;
				lock (assetPackInfos)
				{
					foreach (AndroidAssetPackInfo androidAssetPackInfo in this.m_AssetPackInfos.Values)
					{
						bool flag2 = androidAssetPackInfo == null;
						if (flag2)
						{
							return true;
						}
						bool flag3 = androidAssetPackInfo.status != AndroidAssetPackStatus.Canceled && androidAssetPackInfo.status != AndroidAssetPackStatus.Completed && androidAssetPackInfo.status != AndroidAssetPackStatus.Failed && androidAssetPackInfo.status > AndroidAssetPackStatus.Unknown;
						if (flag3)
						{
							return true;
						}
					}
					flag4 = false;
				}
				return flag4;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000228 RID: 552 RVA: 0x00009698 File Offset: 0x00007898
		public bool isDone
		{
			get
			{
				return !this.keepWaiting;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000229 RID: 553 RVA: 0x000096A4 File Offset: 0x000078A4
		public float progress
		{
			get
			{
				Dictionary<string, AndroidAssetPackInfo> assetPackInfos = this.m_AssetPackInfos;
				float num4;
				lock (assetPackInfos)
				{
					float num = 0f;
					float num2 = 0f;
					foreach (AndroidAssetPackInfo androidAssetPackInfo in this.m_AssetPackInfos.Values)
					{
						bool flag2 = androidAssetPackInfo == null;
						if (!flag2)
						{
							bool flag3 = androidAssetPackInfo.status == AndroidAssetPackStatus.Canceled || androidAssetPackInfo.status == AndroidAssetPackStatus.Completed || androidAssetPackInfo.status == AndroidAssetPackStatus.Failed || androidAssetPackInfo.status == AndroidAssetPackStatus.Unknown;
							if (flag3)
							{
								num += 1f;
								num2 += 1f;
							}
							else
							{
								double num3 = androidAssetPackInfo.bytesDownloaded / androidAssetPackInfo.size;
								num += (float)num3;
								num2 += androidAssetPackInfo.transferProgress;
							}
						}
					}
					num4 = Mathf.Clamp((num * 0.8f + num2 * 0.2f) / (float)this.m_AssetPackInfos.Count, 0f, 1f);
				}
				return num4;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600022A RID: 554 RVA: 0x000097E4 File Offset: 0x000079E4
		public string[] downloadedAssetPacks
		{
			get
			{
				Dictionary<string, AndroidAssetPackInfo> assetPackInfos = this.m_AssetPackInfos;
				string[] array;
				lock (assetPackInfos)
				{
					List<string> list = new List<string>();
					foreach (AndroidAssetPackInfo androidAssetPackInfo in this.m_AssetPackInfos.Values)
					{
						bool flag2 = androidAssetPackInfo == null;
						if (!flag2)
						{
							bool flag3 = androidAssetPackInfo.status == AndroidAssetPackStatus.Completed;
							if (flag3)
							{
								list.Add(androidAssetPackInfo.name);
							}
						}
					}
					array = list.ToArray();
				}
				return array;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600022B RID: 555 RVA: 0x000098A4 File Offset: 0x00007AA4
		public string[] downloadFailedAssetPacks
		{
			get
			{
				Dictionary<string, AndroidAssetPackInfo> assetPackInfos = this.m_AssetPackInfos;
				string[] array;
				lock (assetPackInfos)
				{
					List<string> list = new List<string>();
					foreach (KeyValuePair<string, AndroidAssetPackInfo> keyValuePair in this.m_AssetPackInfos)
					{
						AndroidAssetPackInfo value = keyValuePair.Value;
						bool flag2 = value == null;
						if (flag2)
						{
							list.Add(keyValuePair.Key);
						}
						else
						{
							bool flag3 = value.status == AndroidAssetPackStatus.Canceled || value.status == AndroidAssetPackStatus.Failed || value.status == AndroidAssetPackStatus.Unknown;
							if (flag3)
							{
								list.Add(value.name);
							}
						}
					}
					array = list.ToArray();
				}
				return array;
			}
		}

		// Token: 0x0600022C RID: 556 RVA: 0x00009990 File Offset: 0x00007B90
		internal DownloadAssetPackAsyncOperation(string[] assetPackNames)
		{
			this.m_AssetPackInfos = assetPackNames.ToDictionary<string, string, AndroidAssetPackInfo>((string name) => name, (string name) => null);
		}

		// Token: 0x0600022D RID: 557 RVA: 0x000099F0 File Offset: 0x00007BF0
		internal void OnUpdate(AndroidAssetPackInfo info)
		{
			Dictionary<string, AndroidAssetPackInfo> assetPackInfos = this.m_AssetPackInfos;
			lock (assetPackInfos)
			{
				this.m_AssetPackInfos[info.name] = info;
			}
		}

		// Token: 0x04000046 RID: 70
		private Dictionary<string, AndroidAssetPackInfo> m_AssetPackInfos;
	}
}
