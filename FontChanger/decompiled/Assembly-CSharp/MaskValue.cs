using System;

// Token: 0x0200001A RID: 26
public struct MaskValue
{
	// Token: 0x0600011A RID: 282 RVA: 0x0000697E File Offset: 0x00004B7E
	public MaskValue(bool Layer1, bool Layer2, bool Layer3, bool Layer4)
	{
		this.layer1 = Layer1;
		this.layer2 = Layer2;
		this.layer3 = Layer3;
		this.layer4 = Layer4;
	}

	// Token: 0x040000CC RID: 204
	public bool layer1;

	// Token: 0x040000CD RID: 205
	public bool layer2;

	// Token: 0x040000CE RID: 206
	public bool layer3;

	// Token: 0x040000CF RID: 207
	public bool layer4;
}
