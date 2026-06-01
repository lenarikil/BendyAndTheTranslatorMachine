using System;
using UnityEngine;

// Token: 0x020001CB RID: 459
[Serializable]
public class ProjectSettingsSO : ScriptableObject
{
	// Token: 0x0400129D RID: 4765
	[SerializeField]
	public bool ShowTriggerEvents;

	// Token: 0x0400129E RID: 4766
	[SerializeField]
	public Sprite NormalDecalSprite;

	// Token: 0x0400129F RID: 4767
	[SerializeField]
	public Material NormalDecalMaterial;

	// Token: 0x040012A0 RID: 4768
	[SerializeField]
	public float NormalDecalScale;

	// Token: 0x040012A1 RID: 4769
	[SerializeField]
	public Texture2D DynamicDecalTexture;

	// Token: 0x040012A2 RID: 4770
	[SerializeField]
	public Texture2D DynamicDecalNormal;

	// Token: 0x040012A3 RID: 4771
	[SerializeField]
	public float DynamicDecalScale;

	// Token: 0x040012A4 RID: 4772
	[SerializeField]
	public bool DynamicDecalViewAngleToggle;

	// Token: 0x040012A5 RID: 4773
	[SerializeField]
	public Material SimpleQuadMaterial;

	// Token: 0x040012A6 RID: 4774
	[SerializeField]
	public float SimpleQuadScale;

	// Token: 0x040012A7 RID: 4775
	[SerializeField]
	public Texture2D SecretDecalTexture;

	// Token: 0x040012A8 RID: 4776
	[SerializeField]
	public float SecretScale;

	// Token: 0x040012A9 RID: 4777
	[SerializeField]
	public bool SecretDecalViewAngleToggle;
}
