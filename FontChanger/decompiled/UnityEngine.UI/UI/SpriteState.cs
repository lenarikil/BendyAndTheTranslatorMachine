using System;
using UnityEngine.Serialization;

namespace UnityEngine.UI
{
	// Token: 0x02000038 RID: 56
	[Serializable]
	public struct SpriteState : IEquatable<SpriteState>
	{
		// Token: 0x1700011F RID: 287
		// (get) Token: 0x0600042E RID: 1070 RVA: 0x00014B06 File Offset: 0x00012D06
		// (set) Token: 0x0600042F RID: 1071 RVA: 0x00014B0E File Offset: 0x00012D0E
		public Sprite highlightedSprite
		{
			get
			{
				return this.m_HighlightedSprite;
			}
			set
			{
				this.m_HighlightedSprite = value;
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000430 RID: 1072 RVA: 0x00014B17 File Offset: 0x00012D17
		// (set) Token: 0x06000431 RID: 1073 RVA: 0x00014B1F File Offset: 0x00012D1F
		public Sprite pressedSprite
		{
			get
			{
				return this.m_PressedSprite;
			}
			set
			{
				this.m_PressedSprite = value;
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000432 RID: 1074 RVA: 0x00014B28 File Offset: 0x00012D28
		// (set) Token: 0x06000433 RID: 1075 RVA: 0x00014B30 File Offset: 0x00012D30
		public Sprite selectedSprite
		{
			get
			{
				return this.m_SelectedSprite;
			}
			set
			{
				this.m_SelectedSprite = value;
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000434 RID: 1076 RVA: 0x00014B39 File Offset: 0x00012D39
		// (set) Token: 0x06000435 RID: 1077 RVA: 0x00014B41 File Offset: 0x00012D41
		public Sprite disabledSprite
		{
			get
			{
				return this.m_DisabledSprite;
			}
			set
			{
				this.m_DisabledSprite = value;
			}
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x00014B4C File Offset: 0x00012D4C
		public bool Equals(SpriteState other)
		{
			return this.highlightedSprite == other.highlightedSprite && this.pressedSprite == other.pressedSprite && this.selectedSprite == other.selectedSprite && this.disabledSprite == other.disabledSprite;
		}

		// Token: 0x0400016A RID: 362
		[SerializeField]
		private Sprite m_HighlightedSprite;

		// Token: 0x0400016B RID: 363
		[SerializeField]
		private Sprite m_PressedSprite;

		// Token: 0x0400016C RID: 364
		[FormerlySerializedAs("m_HighlightedSprite")]
		[SerializeField]
		private Sprite m_SelectedSprite;

		// Token: 0x0400016D RID: 365
		[SerializeField]
		private Sprite m_DisabledSprite;
	}
}
