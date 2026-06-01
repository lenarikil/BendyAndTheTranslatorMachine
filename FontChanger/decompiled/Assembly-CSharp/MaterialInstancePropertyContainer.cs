using System;
using UnityEngine;

// Token: 0x0200015B RID: 347
[Serializable]
public class MaterialInstancePropertyContainer
{
	// Token: 0x060010D0 RID: 4304 RVA: 0x0005FED6 File Offset: 0x0005E0D6
	public MaterialInstancePropertyContainer(MaterialInstanceController.PropertyContainerType _propertyType, string _name)
	{
		this.PropertyType = _propertyType;
		this.Name = _name;
	}

	// Token: 0x04000E02 RID: 3586
	[SerializeField]
	public string Name;

	// Token: 0x04000E03 RID: 3587
	[SerializeField]
	public MaterialInstanceController.PropertyContainerType PropertyType;

	// Token: 0x04000E04 RID: 3588
	[SerializeField]
	public Texture2D NewTexture;

	// Token: 0x04000E05 RID: 3589
	[SerializeField]
	public float NewFloat;

	// Token: 0x04000E06 RID: 3590
	[SerializeField]
	public Color NewColor;
}
