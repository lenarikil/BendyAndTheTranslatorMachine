using System;
using System.Collections.Generic;
using TMG.Core;
using UnityEngine;

// Token: 0x0200015C RID: 348
[Serializable]
public class MaterialInstanceController : TMGMonoBehaviour
{
	// Token: 0x17000144 RID: 324
	// (get) Token: 0x060010D1 RID: 4305 RVA: 0x0005FEEC File Offset: 0x0005E0EC
	public Renderer Renderer
	{
		get
		{
			if (this.m_Renderer == null)
			{
				this.m_Renderer = base.GetComponent<Renderer>();
			}
			return this.m_Renderer;
		}
	}

	// Token: 0x060010D2 RID: 4306 RVA: 0x0005FF0E File Offset: 0x0005E10E
	[ExecuteInEditMode]
	public override void OnEnable()
	{
		base.OnEnable();
		this.ApplyMaterialBlock();
	}

	// Token: 0x060010D3 RID: 4307 RVA: 0x0005FF1C File Offset: 0x0005E11C
	public string GetShaderType()
	{
		return this.Renderer.sharedMaterial.shader.name;
	}

	// Token: 0x060010D4 RID: 4308 RVA: 0x0005FF34 File Offset: 0x0005E134
	private string SetupContainers(string _checkedShader)
	{
		if (this.m_RefrenceShaderName == _checkedShader)
		{
			return _checkedShader;
		}
		this.m_RefrenceShaderName = _checkedShader;
		return _checkedShader;
	}

	// Token: 0x060010D5 RID: 4309 RVA: 0x0005FF5C File Offset: 0x0005E15C
	public bool CheckPropertyBlockStatus(string _Identifier = "")
	{
		int hashCode = _Identifier.GetHashCode();
		return this.m_MaterialHashIDs.Contains(hashCode);
	}

	// Token: 0x060010D6 RID: 4310 RVA: 0x0005FF7C File Offset: 0x0005E17C
	public MaterialInstancePropertyContainer GetPropertyBlock(string _Identifier)
	{
		int hashCode = _Identifier.GetHashCode();
		return this.m_MaterialChangedProperties[this.m_MaterialHashIDs.IndexOf(hashCode)];
	}

	// Token: 0x060010D7 RID: 4311 RVA: 0x0005FFA8 File Offset: 0x0005E1A8
	public void AddPropertyBlock(string _Identifier, MaterialInstanceController.PropertyContainerType _propertyType)
	{
		int hashCode = _Identifier.GetHashCode();
		if (!this.m_MaterialHashIDs.Contains(hashCode))
		{
			if (!this.m_MaterialChangedProperties.Contains(new MaterialInstancePropertyContainer(_propertyType, _Identifier)))
			{
				this.m_MaterialChangedProperties.Add(new MaterialInstancePropertyContainer(_propertyType, _Identifier));
			}
			this.m_MaterialHashIDs.Add(hashCode);
		}
	}

	// Token: 0x060010D8 RID: 4312 RVA: 0x0005FFFC File Offset: 0x0005E1FC
	public void RemovePropertyBlock(string _Identifier)
	{
		int hashCode = _Identifier.GetHashCode();
		if (this.m_MaterialHashIDs.Contains(hashCode))
		{
			this.m_MaterialChangedProperties.RemoveAt(this.m_MaterialHashIDs.IndexOf(hashCode));
			this.m_MaterialHashIDs.Remove(hashCode);
		}
	}

	// Token: 0x060010D9 RID: 4313 RVA: 0x00060044 File Offset: 0x0005E244
	public void ApplyMaterialBlock()
	{
		this.m_MaterialProperties = new MaterialPropertyBlock();
		for (int i = 0; i < this.m_MaterialChangedProperties.Count; i++)
		{
			MaterialInstancePropertyContainer materialInstancePropertyContainer = this.m_MaterialChangedProperties[i];
			switch (materialInstancePropertyContainer.PropertyType)
			{
			case MaterialInstanceController.PropertyContainerType.TextureProp:
				if (materialInstancePropertyContainer.NewTexture != null)
				{
					this.m_MaterialProperties.SetTexture(materialInstancePropertyContainer.Name, materialInstancePropertyContainer.NewTexture);
				}
				break;
			case MaterialInstanceController.PropertyContainerType.FloatProp:
			case MaterialInstanceController.PropertyContainerType.BoolProp:
			case MaterialInstanceController.PropertyContainerType.SliderProp:
				this.m_MaterialProperties.SetFloat(materialInstancePropertyContainer.Name, materialInstancePropertyContainer.NewFloat);
				break;
			case MaterialInstanceController.PropertyContainerType.ColorProp:
				this.m_MaterialProperties.SetColor(materialInstancePropertyContainer.Name, materialInstancePropertyContainer.NewColor);
				break;
			}
		}
		this.Renderer.SetPropertyBlock(this.m_MaterialProperties);
	}

	// Token: 0x060010DA RID: 4314 RVA: 0x00060110 File Offset: 0x0005E310
	public void ClearMaterialBlock()
	{
		this.Renderer.SetPropertyBlock(null);
	}

	// Token: 0x04000E07 RID: 3591
	[SerializeField]
	private string m_RefrenceShaderName;

	// Token: 0x04000E08 RID: 3592
	[SerializeField]
	private List<int> m_MaterialHashIDs = new List<int>();

	// Token: 0x04000E09 RID: 3593
	[SerializeField]
	private List<MaterialInstancePropertyContainer> m_MaterialChangedProperties = new List<MaterialInstancePropertyContainer>();

	// Token: 0x04000E0A RID: 3594
	private MaterialPropertyBlock m_MaterialProperties;

	// Token: 0x04000E0B RID: 3595
	private Renderer m_Renderer;

	// Token: 0x02000579 RID: 1401
	[SerializeField]
	public enum PropertyContainerType
	{
		// Token: 0x040021EE RID: 8686
		TextureProp,
		// Token: 0x040021EF RID: 8687
		FloatProp,
		// Token: 0x040021F0 RID: 8688
		ColorProp,
		// Token: 0x040021F1 RID: 8689
		BoolProp,
		// Token: 0x040021F2 RID: 8690
		SliderProp
	}
}
