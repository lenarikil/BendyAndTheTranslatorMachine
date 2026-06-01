using System;
using UnityEngine;

// Token: 0x020001CC RID: 460
[Serializable]
public class VersionSettingsSO : ScriptableObject
{
	// Token: 0x040012AA RID: 4778
	[SerializeField]
	public int Major = 1;

	// Token: 0x040012AB RID: 4779
	[SerializeField]
	public int Minor;

	// Token: 0x040012AC RID: 4780
	[SerializeField]
	public int Patch;

	// Token: 0x040012AD RID: 4781
	[SerializeField]
	public int Hotfix;
}
