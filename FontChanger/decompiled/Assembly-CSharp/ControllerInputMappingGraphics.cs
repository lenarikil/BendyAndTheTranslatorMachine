using System;
using InControl;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x0200001F RID: 31
[CreateAssetMenu]
public class ControllerInputMappingGraphics : ScriptableObject
{
	// Token: 0x0600012B RID: 299 RVA: 0x00006EF0 File Offset: 0x000050F0
	public Sprite GetSpriteForInputAndPlatform(InputControlType inputControlType, RuntimePlatform platform)
	{
		ControllerInputMappingGraphics.InputToGFX[] array = this.inputToGfxMappings;
		int i = 0;
		while (i < array.Length)
		{
			ControllerInputMappingGraphics.InputToGFX inputToGFX = array[i];
			if (inputToGFX.inputControlType == inputControlType)
			{
				if (platform == RuntimePlatform.PS4)
				{
					return inputToGFX.playstationGFX;
				}
				if (platform == RuntimePlatform.XboxOne)
				{
					return inputToGFX.xboxGFX;
				}
				if (platform == RuntimePlatform.Switch)
				{
					return inputToGFX.switchGFX;
				}
				return inputToGFX.xboxGFX;
			}
			else
			{
				i++;
			}
		}
		return null;
	}

	// Token: 0x040000E9 RID: 233
	[FormerlySerializedAs("InputToGfxMappings")]
	public ControllerInputMappingGraphics.InputToGFX[] inputToGfxMappings;

	// Token: 0x020004E6 RID: 1254
	[Serializable]
	public class InputToGFX
	{
		// Token: 0x04002042 RID: 8258
		public string name;

		// Token: 0x04002043 RID: 8259
		public InputControlType inputControlType;

		// Token: 0x04002044 RID: 8260
		public Sprite playstationGFX;

		// Token: 0x04002045 RID: 8261
		public Sprite xboxGFX;

		// Token: 0x04002046 RID: 8262
		public Sprite switchGFX;
	}
}
