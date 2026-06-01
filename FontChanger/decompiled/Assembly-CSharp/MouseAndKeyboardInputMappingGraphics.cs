using System;
using UnityEngine;

// Token: 0x02000024 RID: 36
[CreateAssetMenu]
public class MouseAndKeyboardInputMappingGraphics : ScriptableObject
{
	// Token: 0x06000145 RID: 325 RVA: 0x00007694 File Offset: 0x00005894
	public Sprite GetSpriteForInput(KeyCode keyCode)
	{
		foreach (MouseAndKeyboardInputMappingGraphics.InputToGfxMapping inputToGfxMapping in this.mappings)
		{
			if (keyCode == inputToGfxMapping.keyCode)
			{
				return inputToGfxMapping.gfx;
			}
		}
		return null;
	}

	// Token: 0x040000F8 RID: 248
	[SerializeField]
	private MouseAndKeyboardInputMappingGraphics.InputToGfxMapping[] mappings;

	// Token: 0x020004E9 RID: 1257
	[Serializable]
	public class InputToGfxMapping
	{
		// Token: 0x0400204F RID: 8271
		public KeyCode keyCode;

		// Token: 0x04002050 RID: 8272
		public Sprite gfx;
	}
}
