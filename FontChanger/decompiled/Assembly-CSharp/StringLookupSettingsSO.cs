using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200003F RID: 63
[Serializable]
public class StringLookupSettingsSO : ScriptableObject
{
	// Token: 0x040001AB RID: 427
	[SerializeField]
	public string Namespace = "UnityEngine";

	// Token: 0x040001AC RID: 428
	[SerializeField]
	public string StringLookupClass = "StringLookup";

	// Token: 0x040001AD RID: 429
	[SerializeField]
	public string ResourcesFilePath = "Assets/StringLookup/Resources/";

	// Token: 0x040001AE RID: 430
	[SerializeField]
	public string ScriptFilePath = "Assets/StringLookup/Scripts/";

	// Token: 0x040001AF RID: 431
	[SerializeField]
	public string LookupFilePath = "Lookup/";

	// Token: 0x040001B0 RID: 432
	[SerializeField]
	public bool HasWhiteList;

	// Token: 0x040001B1 RID: 433
	[SerializeField]
	public List<string> WhiteList = new List<string>();
}
