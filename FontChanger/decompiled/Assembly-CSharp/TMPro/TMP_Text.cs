using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace TMPro
{
	// Token: 0x020002BB RID: 699
	public class TMP_Text : MaskableGraphic
	{
		// Token: 0x17000257 RID: 599
		// (get) Token: 0x06001DB1 RID: 7601 RVA: 0x000A5619 File Offset: 0x000A3819
		// (set) Token: 0x06001DB2 RID: 7602 RVA: 0x000A5621 File Offset: 0x000A3821
		public string text
		{
			get
			{
				return this.m_text;
			}
			set
			{
				if (this.m_text == value)
				{
					return;
				}
				this.m_text = value;
				this.m_inputSource = TMP_Text.TextInputSources.String;
				this.m_havePropertiesChanged = true;
				this.m_isCalculateSizeRequired = true;
				this.m_isInputParsingRequired = true;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x06001DB3 RID: 7603 RVA: 0x000A5661 File Offset: 0x000A3861
		// (set) Token: 0x06001DB4 RID: 7604 RVA: 0x000A5669 File Offset: 0x000A3869
		public bool isRightToLeftText
		{
			get
			{
				return this.m_isRightToLeft;
			}
			set
			{
				if (this.m_isRightToLeft == value)
				{
					return;
				}
				this.m_isRightToLeft = value;
				this.m_havePropertiesChanged = true;
				this.m_isCalculateSizeRequired = true;
				this.m_isInputParsingRequired = true;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x06001DB5 RID: 7605 RVA: 0x000A569D File Offset: 0x000A389D
		// (set) Token: 0x06001DB6 RID: 7606 RVA: 0x000A56A5 File Offset: 0x000A38A5
		public TMP_FontAsset font
		{
			get
			{
				return this.m_fontAsset;
			}
			set
			{
				if (this.m_fontAsset == value)
				{
					return;
				}
				this.m_fontAsset = value;
				this.LoadFontAsset();
				this.m_havePropertiesChanged = true;
				this.m_isCalculateSizeRequired = true;
				this.m_isInputParsingRequired = true;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x06001DB7 RID: 7607 RVA: 0x000A56E4 File Offset: 0x000A38E4
		// (set) Token: 0x06001DB8 RID: 7608 RVA: 0x000A56EC File Offset: 0x000A38EC
		public virtual Material fontSharedMaterial
		{
			get
			{
				return this.m_sharedMaterial;
			}
			set
			{
				if (this.m_sharedMaterial == value)
				{
					return;
				}
				this.SetSharedMaterial(value);
				this.m_havePropertiesChanged = true;
				this.m_isInputParsingRequired = true;
				this.SetVerticesDirty();
				this.SetMaterialDirty();
			}
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06001DB9 RID: 7609 RVA: 0x000A571E File Offset: 0x000A391E
		// (set) Token: 0x06001DBA RID: 7610 RVA: 0x000A5726 File Offset: 0x000A3926
		public virtual Material[] fontSharedMaterials
		{
			get
			{
				return this.GetSharedMaterials();
			}
			set
			{
				this.SetSharedMaterials(value);
				this.m_havePropertiesChanged = true;
				this.m_isInputParsingRequired = true;
				this.SetVerticesDirty();
				this.SetMaterialDirty();
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06001DBB RID: 7611 RVA: 0x000A5749 File Offset: 0x000A3949
		// (set) Token: 0x06001DBC RID: 7612 RVA: 0x000A5758 File Offset: 0x000A3958
		public Material fontMaterial
		{
			get
			{
				return this.GetMaterial(this.m_sharedMaterial);
			}
			set
			{
				if (this.m_sharedMaterial != null && this.m_sharedMaterial.GetInstanceID() == value.GetInstanceID())
				{
					return;
				}
				this.m_sharedMaterial = value;
				this.m_padding = this.GetPaddingForMaterial();
				this.m_havePropertiesChanged = true;
				this.m_isInputParsingRequired = true;
				this.SetVerticesDirty();
				this.SetMaterialDirty();
			}
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x06001DBD RID: 7613 RVA: 0x000A57B4 File Offset: 0x000A39B4
		// (set) Token: 0x06001DBE RID: 7614 RVA: 0x000A57C2 File Offset: 0x000A39C2
		public virtual Material[] fontMaterials
		{
			get
			{
				return this.GetMaterials(this.m_fontSharedMaterials);
			}
			set
			{
				this.SetSharedMaterials(value);
				this.m_havePropertiesChanged = true;
				this.m_isInputParsingRequired = true;
				this.SetVerticesDirty();
				this.SetMaterialDirty();
			}
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x06001DBF RID: 7615 RVA: 0x000A57E5 File Offset: 0x000A39E5
		// (set) Token: 0x06001DC0 RID: 7616 RVA: 0x000A57ED File Offset: 0x000A39ED
		public override Color color
		{
			get
			{
				return this.m_fontColor;
			}
			set
			{
				if (this.m_fontColor == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_fontColor = value;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06001DC1 RID: 7617 RVA: 0x000A5812 File Offset: 0x000A3A12
		// (set) Token: 0x06001DC2 RID: 7618 RVA: 0x000A581F File Offset: 0x000A3A1F
		public float alpha
		{
			get
			{
				return this.m_fontColor.a;
			}
			set
			{
				if (this.m_fontColor.a == value)
				{
					return;
				}
				this.m_fontColor.a = value;
				this.m_havePropertiesChanged = true;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06001DC3 RID: 7619 RVA: 0x000A5849 File Offset: 0x000A3A49
		// (set) Token: 0x06001DC4 RID: 7620 RVA: 0x000A5851 File Offset: 0x000A3A51
		public bool enableVertexGradient
		{
			get
			{
				return this.m_enableVertexGradient;
			}
			set
			{
				if (this.m_enableVertexGradient == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_enableVertexGradient = value;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06001DC5 RID: 7621 RVA: 0x000A5871 File Offset: 0x000A3A71
		// (set) Token: 0x06001DC6 RID: 7622 RVA: 0x000A5879 File Offset: 0x000A3A79
		public VertexGradient colorGradient
		{
			get
			{
				return this.m_fontColorGradient;
			}
			set
			{
				this.m_havePropertiesChanged = true;
				this.m_fontColorGradient = value;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06001DC7 RID: 7623 RVA: 0x000A588F File Offset: 0x000A3A8F
		// (set) Token: 0x06001DC8 RID: 7624 RVA: 0x000A5897 File Offset: 0x000A3A97
		public TMP_ColorGradient colorGradientPreset
		{
			get
			{
				return this.m_fontColorGradientPreset;
			}
			set
			{
				this.m_havePropertiesChanged = true;
				this.m_fontColorGradientPreset = value;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06001DC9 RID: 7625 RVA: 0x000A58AD File Offset: 0x000A3AAD
		// (set) Token: 0x06001DCA RID: 7626 RVA: 0x000A58B5 File Offset: 0x000A3AB5
		public TMP_SpriteAsset spriteAsset
		{
			get
			{
				return this.m_spriteAsset;
			}
			set
			{
				this.m_spriteAsset = value;
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06001DCB RID: 7627 RVA: 0x000A58BE File Offset: 0x000A3ABE
		// (set) Token: 0x06001DCC RID: 7628 RVA: 0x000A58C6 File Offset: 0x000A3AC6
		public bool tintAllSprites
		{
			get
			{
				return this.m_tintAllSprites;
			}
			set
			{
				if (this.m_tintAllSprites == value)
				{
					return;
				}
				this.m_tintAllSprites = value;
				this.m_havePropertiesChanged = true;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06001DCD RID: 7629 RVA: 0x000A58E6 File Offset: 0x000A3AE6
		// (set) Token: 0x06001DCE RID: 7630 RVA: 0x000A58EE File Offset: 0x000A3AEE
		public bool overrideColorTags
		{
			get
			{
				return this.m_overrideHtmlColors;
			}
			set
			{
				if (this.m_overrideHtmlColors == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_overrideHtmlColors = value;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06001DCF RID: 7631 RVA: 0x000A590E File Offset: 0x000A3B0E
		// (set) Token: 0x06001DD0 RID: 7632 RVA: 0x000A5946 File Offset: 0x000A3B46
		public Color32 faceColor
		{
			get
			{
				if (this.m_sharedMaterial == null)
				{
					return this.m_faceColor;
				}
				this.m_faceColor = this.m_sharedMaterial.GetColor(ShaderUtilities.ID_FaceColor);
				return this.m_faceColor;
			}
			set
			{
				if (this.m_faceColor.Compare(value))
				{
					return;
				}
				this.SetFaceColor(value);
				this.m_havePropertiesChanged = true;
				this.m_faceColor = value;
				this.SetVerticesDirty();
				this.SetMaterialDirty();
			}
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06001DD1 RID: 7633 RVA: 0x000A5978 File Offset: 0x000A3B78
		// (set) Token: 0x06001DD2 RID: 7634 RVA: 0x000A59B0 File Offset: 0x000A3BB0
		public Color32 outlineColor
		{
			get
			{
				if (this.m_sharedMaterial == null)
				{
					return this.m_outlineColor;
				}
				this.m_outlineColor = this.m_sharedMaterial.GetColor(ShaderUtilities.ID_OutlineColor);
				return this.m_outlineColor;
			}
			set
			{
				if (this.m_outlineColor.Compare(value))
				{
					return;
				}
				this.SetOutlineColor(value);
				this.m_havePropertiesChanged = true;
				this.m_outlineColor = value;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06001DD3 RID: 7635 RVA: 0x000A59DC File Offset: 0x000A3BDC
		// (set) Token: 0x06001DD4 RID: 7636 RVA: 0x000A5A0F File Offset: 0x000A3C0F
		public float outlineWidth
		{
			get
			{
				if (this.m_sharedMaterial == null)
				{
					return this.m_outlineWidth;
				}
				this.m_outlineWidth = this.m_sharedMaterial.GetFloat(ShaderUtilities.ID_OutlineWidth);
				return this.m_outlineWidth;
			}
			set
			{
				if (this.m_outlineWidth == value)
				{
					return;
				}
				this.SetOutlineThickness(value);
				this.m_havePropertiesChanged = true;
				this.m_outlineWidth = value;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06001DD5 RID: 7637 RVA: 0x000A5A36 File Offset: 0x000A3C36
		// (set) Token: 0x06001DD6 RID: 7638 RVA: 0x000A5A40 File Offset: 0x000A3C40
		public float fontSize
		{
			get
			{
				return this.m_fontSize;
			}
			set
			{
				if (this.m_fontSize == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_isCalculateSizeRequired = true;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
				this.m_fontSize = value;
				if (!this.m_enableAutoSizing)
				{
					this.m_fontSizeBase = this.m_fontSize;
				}
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06001DD7 RID: 7639 RVA: 0x000A5A8C File Offset: 0x000A3C8C
		public float fontScale
		{
			get
			{
				return this.m_fontScale;
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06001DD8 RID: 7640 RVA: 0x000A5A94 File Offset: 0x000A3C94
		// (set) Token: 0x06001DD9 RID: 7641 RVA: 0x000A5A9C File Offset: 0x000A3C9C
		public int fontWeight
		{
			get
			{
				return this.m_fontWeight;
			}
			set
			{
				if (this.m_fontWeight == value)
				{
					return;
				}
				this.m_fontWeight = value;
				this.m_isCalculateSizeRequired = true;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06001DDA RID: 7642 RVA: 0x000A5AC4 File Offset: 0x000A3CC4
		public float pixelsPerUnit
		{
			get
			{
				Canvas canvas = base.canvas;
				if (!canvas)
				{
					return 1f;
				}
				if (!this.font)
				{
					return canvas.scaleFactor;
				}
				if (this.m_currentFontAsset == null || this.m_currentFontAsset.fontInfo.PointSize <= 0f || this.m_fontSize <= 0f)
				{
					return 1f;
				}
				return this.m_fontSize / this.m_currentFontAsset.fontInfo.PointSize;
			}
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06001DDB RID: 7643 RVA: 0x000A5B49 File Offset: 0x000A3D49
		// (set) Token: 0x06001DDC RID: 7644 RVA: 0x000A5B51 File Offset: 0x000A3D51
		public bool enableAutoSizing
		{
			get
			{
				return this.m_enableAutoSizing;
			}
			set
			{
				if (this.m_enableAutoSizing == value)
				{
					return;
				}
				this.m_enableAutoSizing = value;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06001DDD RID: 7645 RVA: 0x000A5B70 File Offset: 0x000A3D70
		// (set) Token: 0x06001DDE RID: 7646 RVA: 0x000A5B78 File Offset: 0x000A3D78
		public float fontSizeMin
		{
			get
			{
				return this.m_fontSizeMin;
			}
			set
			{
				if (this.m_fontSizeMin == value)
				{
					return;
				}
				this.m_fontSizeMin = value;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06001DDF RID: 7647 RVA: 0x000A5B97 File Offset: 0x000A3D97
		// (set) Token: 0x06001DE0 RID: 7648 RVA: 0x000A5B9F File Offset: 0x000A3D9F
		public float fontSizeMax
		{
			get
			{
				return this.m_fontSizeMax;
			}
			set
			{
				if (this.m_fontSizeMax == value)
				{
					return;
				}
				this.m_fontSizeMax = value;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06001DE1 RID: 7649 RVA: 0x000A5BBE File Offset: 0x000A3DBE
		// (set) Token: 0x06001DE2 RID: 7650 RVA: 0x000A5BC6 File Offset: 0x000A3DC6
		public FontStyles fontStyle
		{
			get
			{
				return this.m_fontStyle;
			}
			set
			{
				if (this.m_fontStyle == value)
				{
					return;
				}
				this.m_fontStyle = value;
				this.m_havePropertiesChanged = true;
				this.checkPaddingRequired = true;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06001DE3 RID: 7651 RVA: 0x000A5BF3 File Offset: 0x000A3DF3
		public bool isUsingBold
		{
			get
			{
				return this.m_isUsingBold;
			}
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06001DE4 RID: 7652 RVA: 0x000A5BFB File Offset: 0x000A3DFB
		// (set) Token: 0x06001DE5 RID: 7653 RVA: 0x000A5C03 File Offset: 0x000A3E03
		public TextAlignmentOptions alignment
		{
			get
			{
				return this.m_textAlignment;
			}
			set
			{
				if (this.m_textAlignment == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_textAlignment = value;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06001DE6 RID: 7654 RVA: 0x000A5C23 File Offset: 0x000A3E23
		// (set) Token: 0x06001DE7 RID: 7655 RVA: 0x000A5C2B File Offset: 0x000A3E2B
		public float characterSpacing
		{
			get
			{
				return this.m_characterSpacing;
			}
			set
			{
				if (this.m_characterSpacing == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_isCalculateSizeRequired = true;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
				this.m_characterSpacing = value;
			}
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06001DE8 RID: 7656 RVA: 0x000A5C58 File Offset: 0x000A3E58
		// (set) Token: 0x06001DE9 RID: 7657 RVA: 0x000A5C60 File Offset: 0x000A3E60
		public float lineSpacing
		{
			get
			{
				return this.m_lineSpacing;
			}
			set
			{
				if (this.m_lineSpacing == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_isCalculateSizeRequired = true;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
				this.m_lineSpacing = value;
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06001DEA RID: 7658 RVA: 0x000A5C8D File Offset: 0x000A3E8D
		// (set) Token: 0x06001DEB RID: 7659 RVA: 0x000A5C95 File Offset: 0x000A3E95
		public float paragraphSpacing
		{
			get
			{
				return this.m_paragraphSpacing;
			}
			set
			{
				if (this.m_paragraphSpacing == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_isCalculateSizeRequired = true;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
				this.m_paragraphSpacing = value;
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06001DEC RID: 7660 RVA: 0x000A5CC2 File Offset: 0x000A3EC2
		// (set) Token: 0x06001DED RID: 7661 RVA: 0x000A5CCA File Offset: 0x000A3ECA
		public float characterWidthAdjustment
		{
			get
			{
				return this.m_charWidthMaxAdj;
			}
			set
			{
				if (this.m_charWidthMaxAdj == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_isCalculateSizeRequired = true;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
				this.m_charWidthMaxAdj = value;
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06001DEE RID: 7662 RVA: 0x000A5CF7 File Offset: 0x000A3EF7
		// (set) Token: 0x06001DEF RID: 7663 RVA: 0x000A5CFF File Offset: 0x000A3EFF
		public bool enableWordWrapping
		{
			get
			{
				return this.m_enableWordWrapping;
			}
			set
			{
				if (this.m_enableWordWrapping == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_isInputParsingRequired = true;
				this.m_isCalculateSizeRequired = true;
				this.m_enableWordWrapping = value;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06001DF0 RID: 7664 RVA: 0x000A5D33 File Offset: 0x000A3F33
		// (set) Token: 0x06001DF1 RID: 7665 RVA: 0x000A5D3B File Offset: 0x000A3F3B
		public float wordWrappingRatios
		{
			get
			{
				return this.m_wordWrappingRatios;
			}
			set
			{
				if (this.m_wordWrappingRatios == value)
				{
					return;
				}
				this.m_wordWrappingRatios = value;
				this.m_havePropertiesChanged = true;
				this.m_isCalculateSizeRequired = true;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06001DF2 RID: 7666 RVA: 0x000A5D68 File Offset: 0x000A3F68
		// (set) Token: 0x06001DF3 RID: 7667 RVA: 0x000A5D70 File Offset: 0x000A3F70
		public bool enableAdaptiveJustification
		{
			get
			{
				return this.m_enableAdaptiveJustification;
			}
			set
			{
				if (this.m_enableAdaptiveJustification == value)
				{
					return;
				}
				this.m_enableAdaptiveJustification = value;
				this.m_havePropertiesChanged = true;
				this.m_isCalculateSizeRequired = true;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06001DF4 RID: 7668 RVA: 0x000A5D9D File Offset: 0x000A3F9D
		// (set) Token: 0x06001DF5 RID: 7669 RVA: 0x000A5DA5 File Offset: 0x000A3FA5
		public TextOverflowModes OverflowMode
		{
			get
			{
				return this.m_overflowMode;
			}
			set
			{
				if (this.m_overflowMode == value)
				{
					return;
				}
				this.m_overflowMode = value;
				this.m_havePropertiesChanged = true;
				this.m_isCalculateSizeRequired = true;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06001DF6 RID: 7670 RVA: 0x000A5DD2 File Offset: 0x000A3FD2
		// (set) Token: 0x06001DF7 RID: 7671 RVA: 0x000A5DDA File Offset: 0x000A3FDA
		public bool enableKerning
		{
			get
			{
				return this.m_enableKerning;
			}
			set
			{
				if (this.m_enableKerning == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_isCalculateSizeRequired = true;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
				this.m_enableKerning = value;
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06001DF8 RID: 7672 RVA: 0x000A5E07 File Offset: 0x000A4007
		// (set) Token: 0x06001DF9 RID: 7673 RVA: 0x000A5E0F File Offset: 0x000A400F
		public bool extraPadding
		{
			get
			{
				return this.m_enableExtraPadding;
			}
			set
			{
				if (this.m_enableExtraPadding == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_enableExtraPadding = value;
				this.UpdateMeshPadding();
				this.SetVerticesDirty();
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06001DFA RID: 7674 RVA: 0x000A5E35 File Offset: 0x000A4035
		// (set) Token: 0x06001DFB RID: 7675 RVA: 0x000A5E3D File Offset: 0x000A403D
		public bool richText
		{
			get
			{
				return this.m_isRichText;
			}
			set
			{
				if (this.m_isRichText == value)
				{
					return;
				}
				this.m_isRichText = value;
				this.m_havePropertiesChanged = true;
				this.m_isCalculateSizeRequired = true;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
				this.m_isInputParsingRequired = true;
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06001DFC RID: 7676 RVA: 0x000A5E71 File Offset: 0x000A4071
		// (set) Token: 0x06001DFD RID: 7677 RVA: 0x000A5E79 File Offset: 0x000A4079
		public bool parseCtrlCharacters
		{
			get
			{
				return this.m_parseCtrlCharacters;
			}
			set
			{
				if (this.m_parseCtrlCharacters == value)
				{
					return;
				}
				this.m_parseCtrlCharacters = value;
				this.m_havePropertiesChanged = true;
				this.m_isCalculateSizeRequired = true;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
				this.m_isInputParsingRequired = true;
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06001DFE RID: 7678 RVA: 0x000A5EAD File Offset: 0x000A40AD
		// (set) Token: 0x06001DFF RID: 7679 RVA: 0x000A5EB5 File Offset: 0x000A40B5
		public bool isOverlay
		{
			get
			{
				return this.m_isOverlay;
			}
			set
			{
				if (this.m_isOverlay == value)
				{
					return;
				}
				this.m_isOverlay = value;
				this.SetShaderDepth();
				this.m_havePropertiesChanged = true;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06001E00 RID: 7680 RVA: 0x000A5EDB File Offset: 0x000A40DB
		// (set) Token: 0x06001E01 RID: 7681 RVA: 0x000A5EE3 File Offset: 0x000A40E3
		public bool isOrthographic
		{
			get
			{
				return this.m_isOrthographic;
			}
			set
			{
				if (this.m_isOrthographic == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_isOrthographic = value;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06001E02 RID: 7682 RVA: 0x000A5F03 File Offset: 0x000A4103
		// (set) Token: 0x06001E03 RID: 7683 RVA: 0x000A5F0B File Offset: 0x000A410B
		public bool enableCulling
		{
			get
			{
				return this.m_isCullingEnabled;
			}
			set
			{
				if (this.m_isCullingEnabled == value)
				{
					return;
				}
				this.m_isCullingEnabled = value;
				this.SetCulling();
				this.m_havePropertiesChanged = true;
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06001E04 RID: 7684 RVA: 0x000A5F2B File Offset: 0x000A412B
		// (set) Token: 0x06001E05 RID: 7685 RVA: 0x000A5F33 File Offset: 0x000A4133
		public bool ignoreVisibility
		{
			get
			{
				return this.m_ignoreCulling;
			}
			set
			{
				if (this.m_ignoreCulling == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_ignoreCulling = value;
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06001E06 RID: 7686 RVA: 0x000A5F4D File Offset: 0x000A414D
		// (set) Token: 0x06001E07 RID: 7687 RVA: 0x000A5F55 File Offset: 0x000A4155
		public TextureMappingOptions horizontalMapping
		{
			get
			{
				return this.m_horizontalMapping;
			}
			set
			{
				if (this.m_horizontalMapping == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_horizontalMapping = value;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06001E08 RID: 7688 RVA: 0x000A5F75 File Offset: 0x000A4175
		// (set) Token: 0x06001E09 RID: 7689 RVA: 0x000A5F7D File Offset: 0x000A417D
		public TextureMappingOptions verticalMapping
		{
			get
			{
				return this.m_verticalMapping;
			}
			set
			{
				if (this.m_verticalMapping == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_verticalMapping = value;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06001E0A RID: 7690 RVA: 0x000A5F9D File Offset: 0x000A419D
		// (set) Token: 0x06001E0B RID: 7691 RVA: 0x000A5FA5 File Offset: 0x000A41A5
		public TextRenderFlags renderMode
		{
			get
			{
				return this.m_renderMode;
			}
			set
			{
				if (this.m_renderMode == value)
				{
					return;
				}
				this.m_renderMode = value;
				this.m_havePropertiesChanged = true;
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06001E0C RID: 7692 RVA: 0x000A5FBF File Offset: 0x000A41BF
		// (set) Token: 0x06001E0D RID: 7693 RVA: 0x000A5FC7 File Offset: 0x000A41C7
		public int maxVisibleCharacters
		{
			get
			{
				return this.m_maxVisibleCharacters;
			}
			set
			{
				if (this.m_maxVisibleCharacters == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_maxVisibleCharacters = value;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x06001E0E RID: 7694 RVA: 0x000A5FE7 File Offset: 0x000A41E7
		// (set) Token: 0x06001E0F RID: 7695 RVA: 0x000A5FEF File Offset: 0x000A41EF
		public int maxVisibleWords
		{
			get
			{
				return this.m_maxVisibleWords;
			}
			set
			{
				if (this.m_maxVisibleWords == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_maxVisibleWords = value;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06001E10 RID: 7696 RVA: 0x000A600F File Offset: 0x000A420F
		// (set) Token: 0x06001E11 RID: 7697 RVA: 0x000A6017 File Offset: 0x000A4217
		public int maxVisibleLines
		{
			get
			{
				return this.m_maxVisibleLines;
			}
			set
			{
				if (this.m_maxVisibleLines == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_isInputParsingRequired = true;
				this.m_maxVisibleLines = value;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06001E12 RID: 7698 RVA: 0x000A603E File Offset: 0x000A423E
		// (set) Token: 0x06001E13 RID: 7699 RVA: 0x000A6046 File Offset: 0x000A4246
		public bool useMaxVisibleDescender
		{
			get
			{
				return this.m_useMaxVisibleDescender;
			}
			set
			{
				if (this.m_useMaxVisibleDescender == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_isInputParsingRequired = true;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06001E14 RID: 7700 RVA: 0x000A6066 File Offset: 0x000A4266
		// (set) Token: 0x06001E15 RID: 7701 RVA: 0x000A606E File Offset: 0x000A426E
		public int pageToDisplay
		{
			get
			{
				return this.m_pageToDisplay;
			}
			set
			{
				if (this.m_pageToDisplay == value)
				{
					return;
				}
				this.m_havePropertiesChanged = true;
				this.m_pageToDisplay = value;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06001E16 RID: 7702 RVA: 0x000A608E File Offset: 0x000A428E
		// (set) Token: 0x06001E17 RID: 7703 RVA: 0x000A6096 File Offset: 0x000A4296
		public virtual Vector4 margin
		{
			get
			{
				return this.m_margin;
			}
			set
			{
				if (this.m_margin == value)
				{
					return;
				}
				this.m_margin = value;
				this.ComputeMarginSize();
				this.m_havePropertiesChanged = true;
				this.SetVerticesDirty();
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06001E18 RID: 7704 RVA: 0x000A60C1 File Offset: 0x000A42C1
		public TMP_TextInfo textInfo
		{
			get
			{
				return this.m_textInfo;
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06001E19 RID: 7705 RVA: 0x000A60C9 File Offset: 0x000A42C9
		// (set) Token: 0x06001E1A RID: 7706 RVA: 0x000A60D1 File Offset: 0x000A42D1
		public bool havePropertiesChanged
		{
			get
			{
				return this.m_havePropertiesChanged;
			}
			set
			{
				if (this.m_havePropertiesChanged == value)
				{
					return;
				}
				this.m_havePropertiesChanged = value;
				this.m_isInputParsingRequired = true;
				this.SetAllDirty();
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06001E1B RID: 7707 RVA: 0x000A60F1 File Offset: 0x000A42F1
		// (set) Token: 0x06001E1C RID: 7708 RVA: 0x000A60F9 File Offset: 0x000A42F9
		public bool isUsingLegacyAnimationComponent
		{
			get
			{
				return this.m_isUsingLegacyAnimationComponent;
			}
			set
			{
				this.m_isUsingLegacyAnimationComponent = value;
			}
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06001E1D RID: 7709 RVA: 0x000A6102 File Offset: 0x000A4302
		public new Transform transform
		{
			get
			{
				if (this.m_transform == null)
				{
					this.m_transform = base.GetComponent<Transform>();
				}
				return this.m_transform;
			}
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06001E1E RID: 7710 RVA: 0x000A6124 File Offset: 0x000A4324
		public new RectTransform rectTransform
		{
			get
			{
				if (this.m_rectTransform == null)
				{
					this.m_rectTransform = base.GetComponent<RectTransform>();
				}
				return this.m_rectTransform;
			}
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06001E1F RID: 7711 RVA: 0x000A6146 File Offset: 0x000A4346
		// (set) Token: 0x06001E20 RID: 7712 RVA: 0x000A614E File Offset: 0x000A434E
		public virtual bool autoSizeTextContainer { get; set; }

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06001E21 RID: 7713 RVA: 0x000A6157 File Offset: 0x000A4357
		public virtual Mesh mesh
		{
			get
			{
				return this.m_mesh;
			}
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06001E22 RID: 7714 RVA: 0x000A615F File Offset: 0x000A435F
		// (set) Token: 0x06001E23 RID: 7715 RVA: 0x000A6167 File Offset: 0x000A4367
		public bool isVolumetricText
		{
			get
			{
				return this.m_isVolumetricText;
			}
			set
			{
				if (this.m_isVolumetricText == value)
				{
					return;
				}
				this.m_havePropertiesChanged = value;
				this.m_textInfo.ResetVertexLayout(value);
				this.m_isInputParsingRequired = true;
				this.SetVerticesDirty();
				this.SetLayoutDirty();
			}
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06001E24 RID: 7716 RVA: 0x000A619C File Offset: 0x000A439C
		public Bounds bounds
		{
			get
			{
				if (this.m_mesh == null)
				{
					return default(Bounds);
				}
				return this.GetCompoundBounds();
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06001E25 RID: 7717 RVA: 0x000A61C8 File Offset: 0x000A43C8
		public Bounds textBounds
		{
			get
			{
				if (this.m_textInfo == null)
				{
					return default(Bounds);
				}
				return this.GetTextBounds();
			}
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06001E26 RID: 7718 RVA: 0x000A61ED File Offset: 0x000A43ED
		public float flexibleHeight
		{
			get
			{
				return this.m_flexibleHeight;
			}
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06001E27 RID: 7719 RVA: 0x000A61F5 File Offset: 0x000A43F5
		public float flexibleWidth
		{
			get
			{
				return this.m_flexibleWidth;
			}
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06001E28 RID: 7720 RVA: 0x000A61FD File Offset: 0x000A43FD
		public float minHeight
		{
			get
			{
				return this.m_minHeight;
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06001E29 RID: 7721 RVA: 0x000A6205 File Offset: 0x000A4405
		public float minWidth
		{
			get
			{
				return this.m_minWidth;
			}
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06001E2A RID: 7722 RVA: 0x000A620D File Offset: 0x000A440D
		public virtual float preferredWidth
		{
			get
			{
				if (!this.m_isPreferredWidthDirty)
				{
					return this.m_preferredWidth;
				}
				this.m_preferredWidth = this.GetPreferredWidth();
				return this.m_preferredWidth;
			}
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06001E2B RID: 7723 RVA: 0x000A6230 File Offset: 0x000A4430
		public virtual float preferredHeight
		{
			get
			{
				if (!this.m_isPreferredHeightDirty)
				{
					return this.m_preferredHeight;
				}
				this.m_preferredHeight = this.GetPreferredHeight();
				return this.m_preferredHeight;
			}
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06001E2C RID: 7724 RVA: 0x000A6253 File Offset: 0x000A4453
		public virtual float renderedWidth
		{
			get
			{
				return this.GetRenderedWidth();
			}
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06001E2D RID: 7725 RVA: 0x000A625B File Offset: 0x000A445B
		public virtual float renderedHeight
		{
			get
			{
				return this.GetRenderedHeight();
			}
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06001E2E RID: 7726 RVA: 0x000A6263 File Offset: 0x000A4463
		public int layoutPriority
		{
			get
			{
				return this.m_layoutPriority;
			}
		}

		// Token: 0x06001E2F RID: 7727 RVA: 0x000A626B File Offset: 0x000A446B
		protected virtual void LoadFontAsset()
		{
		}

		// Token: 0x06001E30 RID: 7728 RVA: 0x000A626D File Offset: 0x000A446D
		protected virtual void SetSharedMaterial(Material mat)
		{
		}

		// Token: 0x06001E31 RID: 7729 RVA: 0x000A626F File Offset: 0x000A446F
		protected virtual Material GetMaterial(Material mat)
		{
			return null;
		}

		// Token: 0x06001E32 RID: 7730 RVA: 0x000A6272 File Offset: 0x000A4472
		protected virtual void SetFontBaseMaterial(Material mat)
		{
		}

		// Token: 0x06001E33 RID: 7731 RVA: 0x000A6274 File Offset: 0x000A4474
		protected virtual Material[] GetSharedMaterials()
		{
			return null;
		}

		// Token: 0x06001E34 RID: 7732 RVA: 0x000A6277 File Offset: 0x000A4477
		protected virtual void SetSharedMaterials(Material[] materials)
		{
		}

		// Token: 0x06001E35 RID: 7733 RVA: 0x000A6279 File Offset: 0x000A4479
		protected virtual Material[] GetMaterials(Material[] mats)
		{
			return null;
		}

		// Token: 0x06001E36 RID: 7734 RVA: 0x000A627C File Offset: 0x000A447C
		protected virtual Material CreateMaterialInstance(Material source)
		{
			Material material = new Material(source);
			material.shaderKeywords = source.shaderKeywords;
			material.name += " (Instance)";
			return material;
		}

		// Token: 0x06001E37 RID: 7735 RVA: 0x000A62A8 File Offset: 0x000A44A8
		protected void SetVertexColorGradient(TMP_ColorGradient gradient)
		{
			if (gradient == null)
			{
				return;
			}
			this.m_fontColorGradient.bottomLeft = gradient.bottomLeft;
			this.m_fontColorGradient.bottomRight = gradient.bottomRight;
			this.m_fontColorGradient.topLeft = gradient.topLeft;
			this.m_fontColorGradient.topRight = gradient.topRight;
			this.SetVerticesDirty();
		}

		// Token: 0x06001E38 RID: 7736 RVA: 0x000A6309 File Offset: 0x000A4509
		protected virtual void SetFaceColor(Color32 color)
		{
		}

		// Token: 0x06001E39 RID: 7737 RVA: 0x000A630B File Offset: 0x000A450B
		protected virtual void SetOutlineColor(Color32 color)
		{
		}

		// Token: 0x06001E3A RID: 7738 RVA: 0x000A630D File Offset: 0x000A450D
		protected virtual void SetOutlineThickness(float thickness)
		{
		}

		// Token: 0x06001E3B RID: 7739 RVA: 0x000A630F File Offset: 0x000A450F
		protected virtual void SetShaderDepth()
		{
		}

		// Token: 0x06001E3C RID: 7740 RVA: 0x000A6311 File Offset: 0x000A4511
		protected virtual void SetCulling()
		{
		}

		// Token: 0x06001E3D RID: 7741 RVA: 0x000A6313 File Offset: 0x000A4513
		protected virtual float GetPaddingForMaterial()
		{
			return 0f;
		}

		// Token: 0x06001E3E RID: 7742 RVA: 0x000A631A File Offset: 0x000A451A
		protected virtual float GetPaddingForMaterial(Material mat)
		{
			return 0f;
		}

		// Token: 0x06001E3F RID: 7743 RVA: 0x000A6321 File Offset: 0x000A4521
		protected virtual Vector3[] GetTextContainerLocalCorners()
		{
			return null;
		}

		// Token: 0x06001E40 RID: 7744 RVA: 0x000A6324 File Offset: 0x000A4524
		public virtual void ForceMeshUpdate()
		{
		}

		// Token: 0x06001E41 RID: 7745 RVA: 0x000A6326 File Offset: 0x000A4526
		public virtual void ForceMeshUpdate(bool ignoreActiveState)
		{
		}

		// Token: 0x06001E42 RID: 7746 RVA: 0x000A6328 File Offset: 0x000A4528
		internal void SetTextInternal(string text)
		{
			this.m_text = text;
			this.m_renderMode = TextRenderFlags.DontRender;
			this.m_isInputParsingRequired = true;
			this.ForceMeshUpdate();
			this.m_renderMode = TextRenderFlags.Render;
		}

		// Token: 0x06001E43 RID: 7747 RVA: 0x000A6350 File Offset: 0x000A4550
		public virtual void UpdateGeometry(Mesh mesh, int index)
		{
		}

		// Token: 0x06001E44 RID: 7748 RVA: 0x000A6352 File Offset: 0x000A4552
		public virtual void UpdateVertexData(TMP_VertexDataUpdateFlags flags)
		{
		}

		// Token: 0x06001E45 RID: 7749 RVA: 0x000A6354 File Offset: 0x000A4554
		public virtual void UpdateVertexData()
		{
		}

		// Token: 0x06001E46 RID: 7750 RVA: 0x000A6356 File Offset: 0x000A4556
		public virtual void SetVertices(Vector3[] vertices)
		{
		}

		// Token: 0x06001E47 RID: 7751 RVA: 0x000A6358 File Offset: 0x000A4558
		public virtual void UpdateMeshPadding()
		{
		}

		// Token: 0x06001E48 RID: 7752 RVA: 0x000A635A File Offset: 0x000A455A
		public new void CrossFadeColor(Color targetColor, float duration, bool ignoreTimeScale, bool useAlpha)
		{
			base.CrossFadeColor(targetColor, duration, ignoreTimeScale, useAlpha);
			this.InternalCrossFadeColor(targetColor, duration, ignoreTimeScale, useAlpha);
		}

		// Token: 0x06001E49 RID: 7753 RVA: 0x000A6372 File Offset: 0x000A4572
		public new void CrossFadeAlpha(float alpha, float duration, bool ignoreTimeScale)
		{
			base.CrossFadeAlpha(alpha, duration, ignoreTimeScale);
			this.InternalCrossFadeAlpha(alpha, duration, ignoreTimeScale);
		}

		// Token: 0x06001E4A RID: 7754 RVA: 0x000A6386 File Offset: 0x000A4586
		protected virtual void InternalCrossFadeColor(Color targetColor, float duration, bool ignoreTimeScale, bool useAlpha)
		{
		}

		// Token: 0x06001E4B RID: 7755 RVA: 0x000A6388 File Offset: 0x000A4588
		protected virtual void InternalCrossFadeAlpha(float alpha, float duration, bool ignoreTimeScale)
		{
		}

		// Token: 0x06001E4C RID: 7756 RVA: 0x000A638C File Offset: 0x000A458C
		protected void ParseInputText()
		{
			this.m_isInputParsingRequired = false;
			switch (this.m_inputSource)
			{
			case TMP_Text.TextInputSources.Text:
			case TMP_Text.TextInputSources.String:
				this.StringToCharArray(this.m_text, ref this.m_char_buffer);
				break;
			case TMP_Text.TextInputSources.SetText:
				this.SetTextArrayToCharArray(this.m_input_CharArray, ref this.m_char_buffer);
				break;
			}
			this.SetArraySizes(this.m_char_buffer);
		}

		// Token: 0x06001E4D RID: 7757 RVA: 0x000A63F2 File Offset: 0x000A45F2
		public void SetText(string text)
		{
			this.m_inputSource = TMP_Text.TextInputSources.SetCharArray;
			this.StringToCharArray(text, ref this.m_char_buffer);
			this.m_isInputParsingRequired = true;
			this.m_havePropertiesChanged = true;
			this.m_isCalculateSizeRequired = true;
			this.SetVerticesDirty();
			this.SetLayoutDirty();
		}

		// Token: 0x06001E4E RID: 7758 RVA: 0x000A6429 File Offset: 0x000A4629
		public void SetText(string text, float arg0)
		{
			this.SetText(text, arg0, 255f, 255f);
		}

		// Token: 0x06001E4F RID: 7759 RVA: 0x000A643D File Offset: 0x000A463D
		public void SetText(string text, float arg0, float arg1)
		{
			this.SetText(text, arg0, arg1, 255f);
		}

		// Token: 0x06001E50 RID: 7760 RVA: 0x000A6450 File Offset: 0x000A4650
		public void SetText(string text, float arg0, float arg1, float arg2)
		{
			if (text == this.old_text && arg0 == this.old_arg0 && arg1 == this.old_arg1 && arg2 == this.old_arg2)
			{
				return;
			}
			this.old_text = text;
			this.old_arg1 = 255f;
			this.old_arg2 = 255f;
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < text.Length; i++)
			{
				char c = text[i];
				if (c == '{')
				{
					if (text[i + 2] == ':')
					{
						num = (int)(text[i + 3] - '0');
					}
					switch (text[i + 1])
					{
					case '0':
						this.old_arg0 = arg0;
						this.AddFloatToCharArray(arg0, ref num2, num);
						break;
					case '1':
						this.old_arg1 = arg1;
						this.AddFloatToCharArray(arg1, ref num2, num);
						break;
					case '2':
						this.old_arg2 = arg2;
						this.AddFloatToCharArray(arg2, ref num2, num);
						break;
					}
					if (text[i + 2] == ':')
					{
						i += 4;
					}
					else
					{
						i += 2;
					}
				}
				else
				{
					this.m_input_CharArray[num2] = c;
					num2++;
				}
			}
			this.m_input_CharArray[num2] = '\0';
			this.m_charArray_Length = num2;
			this.m_inputSource = TMP_Text.TextInputSources.SetText;
			this.m_isInputParsingRequired = true;
			this.m_havePropertiesChanged = true;
			this.m_isCalculateSizeRequired = true;
			this.SetVerticesDirty();
			this.SetLayoutDirty();
		}

		// Token: 0x06001E51 RID: 7761 RVA: 0x000A65A4 File Offset: 0x000A47A4
		public void SetText(StringBuilder text)
		{
			this.m_inputSource = TMP_Text.TextInputSources.SetCharArray;
			this.StringBuilderToIntArray(text, ref this.m_char_buffer);
			this.m_isInputParsingRequired = true;
			this.m_havePropertiesChanged = true;
			this.m_isCalculateSizeRequired = true;
			this.SetVerticesDirty();
			this.SetLayoutDirty();
		}

		// Token: 0x06001E52 RID: 7762 RVA: 0x000A65DC File Offset: 0x000A47DC
		public void SetCharArray(char[] charArray)
		{
			if (charArray == null || charArray.Length == 0)
			{
				return;
			}
			if (this.m_char_buffer.Length <= charArray.Length)
			{
				int num = Mathf.NextPowerOfTwo(charArray.Length + 1);
				this.m_char_buffer = new int[num];
			}
			int num2 = 0;
			int i = 0;
			while (i < charArray.Length)
			{
				if (charArray[i] != '\\' || i >= charArray.Length - 1)
				{
					goto IL_0094;
				}
				int num3 = (int)charArray[i + 1];
				if (num3 != 110)
				{
					if (num3 != 114)
					{
						if (num3 != 116)
						{
							goto IL_0094;
						}
						this.m_char_buffer[num2] = 9;
						i++;
						num2++;
					}
					else
					{
						this.m_char_buffer[num2] = 13;
						i++;
						num2++;
					}
				}
				else
				{
					this.m_char_buffer[num2] = 10;
					i++;
					num2++;
				}
				IL_00A3:
				i++;
				continue;
				IL_0094:
				this.m_char_buffer[num2] = (int)charArray[i];
				num2++;
				goto IL_00A3;
			}
			this.m_char_buffer[num2] = 0;
			this.m_inputSource = TMP_Text.TextInputSources.SetCharArray;
			this.m_havePropertiesChanged = true;
			this.m_isInputParsingRequired = true;
		}

		// Token: 0x06001E53 RID: 7763 RVA: 0x000A66B4 File Offset: 0x000A48B4
		protected void SetTextArrayToCharArray(char[] charArray, ref int[] charBuffer)
		{
			if (charArray == null || this.m_charArray_Length == 0)
			{
				return;
			}
			if (charBuffer.Length <= this.m_charArray_Length)
			{
				int num = ((this.m_charArray_Length > 1024) ? (this.m_charArray_Length + 256) : Mathf.NextPowerOfTwo(this.m_charArray_Length + 1));
				charBuffer = new int[num];
			}
			int num2 = 0;
			for (int i = 0; i < this.m_charArray_Length; i++)
			{
				if (char.IsHighSurrogate(charArray[i]) && char.IsLowSurrogate(charArray[i + 1]))
				{
					charBuffer[num2] = char.ConvertToUtf32(charArray[i], charArray[i + 1]);
					i++;
					num2++;
				}
				else
				{
					charBuffer[num2] = (int)charArray[i];
					num2++;
				}
			}
			charBuffer[num2] = 0;
		}

		// Token: 0x06001E54 RID: 7764 RVA: 0x000A6760 File Offset: 0x000A4960
		protected void StringToCharArray(string text, ref int[] chars)
		{
			if (text == null)
			{
				chars[0] = 0;
				return;
			}
			if (chars == null || chars.Length <= text.Length)
			{
				int num = ((text.Length > 1024) ? (text.Length + 256) : Mathf.NextPowerOfTwo(text.Length + 1));
				chars = new int[num];
			}
			int num2 = 0;
			int i = 0;
			while (i < text.Length)
			{
				if (this.m_inputSource != TMP_Text.TextInputSources.Text || text[i] != '\\' || text.Length <= i + 1)
				{
					goto IL_019B;
				}
				int num3 = (int)text[i + 1];
				if (num3 <= 92)
				{
					if (num3 != 85)
					{
						if (num3 != 92)
						{
							goto IL_019B;
						}
						if (!this.m_parseCtrlCharacters || text.Length <= i + 2)
						{
							goto IL_019B;
						}
						chars[num2] = (int)text[i + 1];
						chars[num2 + 1] = (int)text[i + 2];
						i += 2;
						num2 += 2;
					}
					else
					{
						if (text.Length <= i + 9)
						{
							goto IL_019B;
						}
						chars[num2] = this.GetUTF32(i + 2);
						i += 9;
						num2++;
					}
				}
				else if (num3 != 110)
				{
					switch (num3)
					{
					case 114:
						if (!this.m_parseCtrlCharacters)
						{
							goto IL_019B;
						}
						chars[num2] = 13;
						i++;
						num2++;
						break;
					case 115:
						goto IL_019B;
					case 116:
						if (!this.m_parseCtrlCharacters)
						{
							goto IL_019B;
						}
						chars[num2] = 9;
						i++;
						num2++;
						break;
					case 117:
						if (text.Length <= i + 5)
						{
							goto IL_019B;
						}
						chars[num2] = (int)((ushort)this.GetUTF16(i + 2));
						i += 5;
						num2++;
						break;
					default:
						goto IL_019B;
					}
				}
				else
				{
					if (!this.m_parseCtrlCharacters)
					{
						goto IL_019B;
					}
					chars[num2] = 10;
					i++;
					num2++;
				}
				IL_01EB:
				i++;
				continue;
				IL_019B:
				if (char.IsHighSurrogate(text[i]) && char.IsLowSurrogate(text[i + 1]))
				{
					chars[num2] = char.ConvertToUtf32(text[i], text[i + 1]);
					i++;
					num2++;
					goto IL_01EB;
				}
				chars[num2] = (int)text[i];
				num2++;
				goto IL_01EB;
			}
			chars[num2] = 0;
		}

		// Token: 0x06001E55 RID: 7765 RVA: 0x000A6970 File Offset: 0x000A4B70
		protected void StringBuilderToIntArray(StringBuilder text, ref int[] chars)
		{
			if (text == null)
			{
				chars[0] = 0;
				return;
			}
			if (chars == null || chars.Length <= text.Length)
			{
				int num = ((text.Length > 1024) ? (text.Length + 256) : Mathf.NextPowerOfTwo(text.Length + 1));
				chars = new int[num];
			}
			int num2 = 0;
			int i = 0;
			while (i < text.Length)
			{
				if (!this.m_parseCtrlCharacters || text[i] != '\\' || text.Length <= i + 1)
				{
					goto IL_0175;
				}
				int num3 = (int)text[i + 1];
				if (num3 <= 92)
				{
					if (num3 != 85)
					{
						if (num3 != 92)
						{
							goto IL_0175;
						}
						if (text.Length <= i + 2)
						{
							goto IL_0175;
						}
						chars[num2] = (int)text[i + 1];
						chars[num2 + 1] = (int)text[i + 2];
						i += 2;
						num2 += 2;
					}
					else
					{
						if (text.Length <= i + 9)
						{
							goto IL_0175;
						}
						chars[num2] = this.GetUTF32(i + 2);
						i += 9;
						num2++;
					}
				}
				else if (num3 != 110)
				{
					switch (num3)
					{
					case 114:
						chars[num2] = 13;
						i++;
						num2++;
						break;
					case 115:
						goto IL_0175;
					case 116:
						chars[num2] = 9;
						i++;
						num2++;
						break;
					case 117:
						if (text.Length <= i + 5)
						{
							goto IL_0175;
						}
						chars[num2] = (int)((ushort)this.GetUTF16(i + 2));
						i += 5;
						num2++;
						break;
					default:
						goto IL_0175;
					}
				}
				else
				{
					chars[num2] = 10;
					i++;
					num2++;
				}
				IL_01C5:
				i++;
				continue;
				IL_0175:
				if (char.IsHighSurrogate(text[i]) && char.IsLowSurrogate(text[i + 1]))
				{
					chars[num2] = char.ConvertToUtf32(text[i], text[i + 1]);
					i++;
					num2++;
					goto IL_01C5;
				}
				chars[num2] = (int)text[i];
				num2++;
				goto IL_01C5;
			}
			chars[num2] = 0;
		}

		// Token: 0x06001E56 RID: 7766 RVA: 0x000A6B58 File Offset: 0x000A4D58
		protected void AddFloatToCharArray(float number, ref int index, int precision)
		{
			if (number < 0f)
			{
				char[] input_CharArray = this.m_input_CharArray;
				int num = index;
				index = num + 1;
				input_CharArray[num] = 45;
				number = -number;
			}
			number += this.k_Power[Mathf.Min(9, precision)];
			int num2 = (int)number;
			this.AddIntToCharArray(num2, ref index, precision);
			if (precision > 0)
			{
				char[] input_CharArray2 = this.m_input_CharArray;
				int num = index;
				index = num + 1;
				input_CharArray2[num] = 46;
				number -= (float)num2;
				for (int i = 0; i < precision; i++)
				{
					number *= 10f;
					int num3 = (int)number;
					char[] input_CharArray3 = this.m_input_CharArray;
					num = index;
					index = num + 1;
					input_CharArray3[num] = (ushort)(num3 + 48);
					number -= (float)num3;
				}
			}
		}

		// Token: 0x06001E57 RID: 7767 RVA: 0x000A6BF4 File Offset: 0x000A4DF4
		protected void AddIntToCharArray(int number, ref int index, int precision)
		{
			if (number < 0)
			{
				char[] input_CharArray = this.m_input_CharArray;
				int num = index;
				index = num + 1;
				input_CharArray[num] = 45;
				number = -number;
			}
			int num2 = index;
			do
			{
				this.m_input_CharArray[num2++] = (char)(number % 10 + 48);
				number /= 10;
			}
			while (number > 0);
			int num3 = num2;
			while (index + 1 < num2)
			{
				num2--;
				char c = this.m_input_CharArray[index];
				this.m_input_CharArray[index] = this.m_input_CharArray[num2];
				this.m_input_CharArray[num2] = c;
				index++;
			}
			index = num3;
		}

		// Token: 0x06001E58 RID: 7768 RVA: 0x000A6C78 File Offset: 0x000A4E78
		protected virtual int SetArraySizes(int[] chars)
		{
			return 0;
		}

		// Token: 0x06001E59 RID: 7769 RVA: 0x000A6C7B File Offset: 0x000A4E7B
		protected virtual void GenerateTextMesh()
		{
		}

		// Token: 0x06001E5A RID: 7770 RVA: 0x000A6C80 File Offset: 0x000A4E80
		public Vector2 GetPreferredValues()
		{
			if (this.m_isInputParsingRequired || this.m_isTextTruncated)
			{
				this.m_isCalculatingPreferredValues = true;
				this.ParseInputText();
			}
			float preferredWidth = this.GetPreferredWidth();
			float preferredHeight = this.GetPreferredHeight();
			return new Vector2(preferredWidth, preferredHeight);
		}

		// Token: 0x06001E5B RID: 7771 RVA: 0x000A6CC0 File Offset: 0x000A4EC0
		public Vector2 GetPreferredValues(float width, float height)
		{
			if (this.m_isInputParsingRequired || this.m_isTextTruncated)
			{
				this.m_isCalculatingPreferredValues = true;
				this.ParseInputText();
			}
			Vector2 vector = new Vector2(width, height);
			float preferredWidth = this.GetPreferredWidth(vector);
			float preferredHeight = this.GetPreferredHeight(vector);
			return new Vector2(preferredWidth, preferredHeight);
		}

		// Token: 0x06001E5C RID: 7772 RVA: 0x000A6D08 File Offset: 0x000A4F08
		public Vector2 GetPreferredValues(string text)
		{
			this.m_isCalculatingPreferredValues = true;
			this.StringToCharArray(text, ref this.m_char_buffer);
			this.SetArraySizes(this.m_char_buffer);
			Vector2 vector = TMP_Text.k_LargePositiveVector2;
			float preferredWidth = this.GetPreferredWidth(vector);
			float preferredHeight = this.GetPreferredHeight(vector);
			return new Vector2(preferredWidth, preferredHeight);
		}

		// Token: 0x06001E5D RID: 7773 RVA: 0x000A6D54 File Offset: 0x000A4F54
		public Vector2 GetPreferredValues(string text, float width, float height)
		{
			this.m_isCalculatingPreferredValues = true;
			this.StringToCharArray(text, ref this.m_char_buffer);
			this.SetArraySizes(this.m_char_buffer);
			Vector2 vector = new Vector2(width, height);
			float preferredWidth = this.GetPreferredWidth(vector);
			float preferredHeight = this.GetPreferredHeight(vector);
			return new Vector2(preferredWidth, preferredHeight);
		}

		// Token: 0x06001E5E RID: 7774 RVA: 0x000A6DA0 File Offset: 0x000A4FA0
		protected float GetPreferredWidth()
		{
			float num = (this.m_enableAutoSizing ? this.m_fontSizeMax : this.m_fontSize);
			Vector2 vector = TMP_Text.k_LargePositiveVector2;
			if (this.m_isInputParsingRequired || this.m_isTextTruncated)
			{
				this.m_isCalculatingPreferredValues = true;
				this.ParseInputText();
			}
			float x = this.CalculatePreferredValues(num, vector).x;
			this.m_isPreferredWidthDirty = false;
			return x;
		}

		// Token: 0x06001E5F RID: 7775 RVA: 0x000A6DFC File Offset: 0x000A4FFC
		protected float GetPreferredWidth(Vector2 margin)
		{
			float num = (this.m_enableAutoSizing ? this.m_fontSizeMax : this.m_fontSize);
			return this.CalculatePreferredValues(num, margin).x;
		}

		// Token: 0x06001E60 RID: 7776 RVA: 0x000A6E30 File Offset: 0x000A5030
		protected float GetPreferredHeight()
		{
			float num = (this.m_enableAutoSizing ? this.m_fontSizeMax : this.m_fontSize);
			Vector2 vector = new Vector2((this.m_marginWidth != 0f) ? this.m_marginWidth : TMP_Text.k_LargePositiveFloat, TMP_Text.k_LargePositiveFloat);
			if (this.m_isInputParsingRequired || this.m_isTextTruncated)
			{
				this.m_isCalculatingPreferredValues = true;
				this.ParseInputText();
			}
			float y = this.CalculatePreferredValues(num, vector).y;
			this.m_isPreferredHeightDirty = false;
			return y;
		}

		// Token: 0x06001E61 RID: 7777 RVA: 0x000A6EAC File Offset: 0x000A50AC
		protected float GetPreferredHeight(Vector2 margin)
		{
			float num = (this.m_enableAutoSizing ? this.m_fontSizeMax : this.m_fontSize);
			return this.CalculatePreferredValues(num, margin).y;
		}

		// Token: 0x06001E62 RID: 7778 RVA: 0x000A6EE0 File Offset: 0x000A50E0
		public Vector2 GetRenderedValues()
		{
			return this.GetTextBounds().size;
		}

		// Token: 0x06001E63 RID: 7779 RVA: 0x000A6F00 File Offset: 0x000A5100
		protected float GetRenderedWidth()
		{
			return this.GetRenderedValues().x;
		}

		// Token: 0x06001E64 RID: 7780 RVA: 0x000A6F0D File Offset: 0x000A510D
		protected float GetRenderedHeight()
		{
			return this.GetRenderedValues().y;
		}

		// Token: 0x06001E65 RID: 7781 RVA: 0x000A6F1C File Offset: 0x000A511C
		protected virtual Vector2 CalculatePreferredValues(float defaultFontSize, Vector2 marginSize)
		{
			if (this.m_fontAsset == null || this.m_fontAsset.characterDictionary == null)
			{
				Debug.LogWarning("Can't Generate Mesh! No Font Asset has been assigned to Object ID: " + base.GetInstanceID().ToString());
				return Vector2.zero;
			}
			if (this.m_char_buffer == null || this.m_char_buffer.Length == 0 || this.m_char_buffer[0] == 0)
			{
				return Vector2.zero;
			}
			this.m_currentFontAsset = this.m_fontAsset;
			this.m_currentMaterial = this.m_sharedMaterial;
			this.m_currentMaterialIndex = 0;
			this.m_materialReferenceStack.SetDefault(new MaterialReference(0, this.m_currentFontAsset, null, this.m_currentMaterial, this.m_padding));
			int totalCharacterCount = this.m_totalCharacterCount;
			if (this.m_internalCharacterInfo == null || totalCharacterCount > this.m_internalCharacterInfo.Length)
			{
				this.m_internalCharacterInfo = new TMP_CharacterInfo[(totalCharacterCount > 1024) ? (totalCharacterCount + 256) : Mathf.NextPowerOfTwo(totalCharacterCount)];
			}
			this.m_fontScale = defaultFontSize / this.m_currentFontAsset.fontInfo.PointSize * (this.m_isOrthographic ? 1f : 0.1f);
			this.m_fontScaleMultiplier = 1f;
			float num = defaultFontSize / this.m_fontAsset.fontInfo.PointSize * this.m_fontAsset.fontInfo.Scale * (this.m_isOrthographic ? 1f : 0.1f);
			float num2 = this.m_fontScale;
			this.m_currentFontSize = defaultFontSize;
			this.m_sizeStack.SetDefault(this.m_currentFontSize);
			this.m_style = this.m_fontStyle;
			this.m_baselineOffset = 0f;
			this.m_styleStack.Clear();
			this.m_lineOffset = 0f;
			this.m_lineHeight = 0f;
			float num3 = this.m_currentFontAsset.fontInfo.LineHeight - (this.m_currentFontAsset.fontInfo.Ascender - this.m_currentFontAsset.fontInfo.Descender);
			this.m_cSpacing = 0f;
			this.m_monoSpacing = 0f;
			this.m_xAdvance = 0f;
			float num4 = 0f;
			this.tag_LineIndent = 0f;
			this.tag_Indent = 0f;
			this.m_indentStack.SetDefault(0f);
			this.tag_NoParsing = false;
			this.m_characterCount = 0;
			this.m_firstCharacterOfLine = 0;
			this.m_maxLineAscender = TMP_Text.k_LargeNegativeFloat;
			this.m_maxLineDescender = TMP_Text.k_LargePositiveFloat;
			this.m_lineNumber = 0;
			float x = marginSize.x;
			this.m_marginLeft = 0f;
			this.m_marginRight = 0f;
			this.m_width = -1f;
			float num5 = 0f;
			float num6 = 0f;
			float num7 = 0f;
			this.m_maxAscender = 0f;
			this.m_maxDescender = 0f;
			bool flag = true;
			bool flag2 = false;
			WordWrapState wordWrapState = default(WordWrapState);
			this.SaveWordWrappingState(ref wordWrapState, 0, 0);
			WordWrapState wordWrapState2 = default(WordWrapState);
			int num8 = 0;
			int num9 = 0;
			int num10 = 0;
			while (this.m_char_buffer[num10] != 0)
			{
				int num11 = this.m_char_buffer[num10];
				this.m_textElementType = TMP_TextElementType.Character;
				this.m_currentMaterialIndex = this.m_textInfo.characterInfo[this.m_characterCount].materialReferenceIndex;
				this.m_currentFontAsset = this.m_materialReferences[this.m_currentMaterialIndex].fontAsset;
				int currentMaterialIndex = this.m_currentMaterialIndex;
				if (!this.m_isRichText || num11 != 60)
				{
					goto IL_037A;
				}
				this.m_isParsingText = true;
				if (!this.ValidateHtmlTag(this.m_char_buffer, num10 + 1, out num9))
				{
					goto IL_037A;
				}
				num10 = num9;
				if (this.m_textElementType != TMP_TextElementType.Character)
				{
					goto IL_037A;
				}
				IL_1039:
				num10++;
				continue;
				IL_037A:
				this.m_isParsingText = false;
				bool isUsingAlternateTypeface = this.m_textInfo.characterInfo[this.m_characterCount].isUsingAlternateTypeface;
				float num12 = 1f;
				if (this.m_textElementType == TMP_TextElementType.Character)
				{
					if ((this.m_style & FontStyles.UpperCase) == FontStyles.UpperCase)
					{
						if (char.IsLower((char)num11))
						{
							num11 = (int)char.ToUpper((char)num11);
						}
					}
					else if ((this.m_style & FontStyles.LowerCase) == FontStyles.LowerCase)
					{
						if (char.IsUpper((char)num11))
						{
							num11 = (int)char.ToLower((char)num11);
						}
					}
					else if (((this.m_fontStyle & FontStyles.SmallCaps) == FontStyles.SmallCaps || (this.m_style & FontStyles.SmallCaps) == FontStyles.SmallCaps) && char.IsLower((char)num11))
					{
						num12 = 0.8f;
						num11 = (int)char.ToUpper((char)num11);
					}
				}
				if (this.m_textElementType == TMP_TextElementType.Sprite)
				{
					TMP_Sprite tmp_Sprite = this.m_currentSpriteAsset.spriteInfoList[this.m_spriteIndex];
					if (tmp_Sprite == null)
					{
						goto IL_1039;
					}
					num11 = 57344 + this.m_spriteIndex;
					this.m_currentFontAsset = this.m_fontAsset;
					float num13 = this.m_currentFontSize / this.m_fontAsset.fontInfo.PointSize * this.m_fontAsset.fontInfo.Scale * (this.m_isOrthographic ? 1f : 0.1f);
					num2 = this.m_fontAsset.fontInfo.Ascender / tmp_Sprite.height * tmp_Sprite.scale * num13;
					this.m_cached_TextElement = tmp_Sprite;
					this.m_internalCharacterInfo[this.m_characterCount].elementType = TMP_TextElementType.Sprite;
					this.m_currentMaterialIndex = currentMaterialIndex;
				}
				else if (this.m_textElementType == TMP_TextElementType.Character)
				{
					this.m_cached_TextElement = this.m_textInfo.characterInfo[this.m_characterCount].textElement;
					if (this.m_cached_TextElement == null)
					{
						goto IL_1039;
					}
					this.m_currentMaterialIndex = this.m_textInfo.characterInfo[this.m_characterCount].materialReferenceIndex;
					this.m_fontScale = this.m_currentFontSize * num12 / this.m_currentFontAsset.fontInfo.PointSize * this.m_currentFontAsset.fontInfo.Scale * (this.m_isOrthographic ? 1f : 0.1f);
					num2 = this.m_fontScale * this.m_fontScaleMultiplier * this.m_cached_TextElement.scale;
					this.m_internalCharacterInfo[this.m_characterCount].elementType = TMP_TextElementType.Character;
				}
				float num14 = num2;
				if (num11 == 173)
				{
					num2 = 0f;
				}
				this.m_internalCharacterInfo[this.m_characterCount].character = (char)num11;
				if (this.m_enableKerning && this.m_characterCount >= 1)
				{
					int character = (int)this.m_internalCharacterInfo[this.m_characterCount - 1].character;
					KerningPairKey kerningPairKey = new KerningPairKey(character, num11);
					KerningPair kerningPair;
					this.m_currentFontAsset.kerningDictionary.TryGetValue(kerningPairKey.key, out kerningPair);
					if (kerningPair != null)
					{
						this.m_xAdvance += kerningPair.XadvanceOffset * num2;
					}
				}
				float num15 = 0f;
				if (this.m_monoSpacing != 0f)
				{
					num15 = this.m_monoSpacing / 2f - (this.m_cached_TextElement.width / 2f + this.m_cached_TextElement.xOffset) * num2;
					this.m_xAdvance += num15;
				}
				float num16;
				if (this.m_textElementType == TMP_TextElementType.Character && !isUsingAlternateTypeface && ((this.m_style & FontStyles.Bold) == FontStyles.Bold || (this.m_fontStyle & FontStyles.Bold) == FontStyles.Bold))
				{
					num16 = 1f + this.m_currentFontAsset.boldSpacing * 0.01f;
				}
				else
				{
					num16 = 1f;
				}
				this.m_internalCharacterInfo[this.m_characterCount].baseLine = 0f - this.m_lineOffset + this.m_baselineOffset;
				float num17 = this.m_currentFontAsset.fontInfo.Ascender * ((this.m_textElementType == TMP_TextElementType.Character) ? num2 : this.m_internalCharacterInfo[this.m_characterCount].scale) + this.m_baselineOffset;
				this.m_internalCharacterInfo[this.m_characterCount].ascender = num17 - this.m_lineOffset;
				this.m_maxLineAscender = ((num17 > this.m_maxLineAscender) ? num17 : this.m_maxLineAscender);
				float num18 = this.m_currentFontAsset.fontInfo.Descender * ((this.m_textElementType == TMP_TextElementType.Character) ? num2 : this.m_internalCharacterInfo[this.m_characterCount].scale) + this.m_baselineOffset;
				float num19 = (this.m_internalCharacterInfo[this.m_characterCount].descender = num18 - this.m_lineOffset);
				this.m_maxLineDescender = ((num18 < this.m_maxLineDescender) ? num18 : this.m_maxLineDescender);
				if ((this.m_style & FontStyles.Subscript) == FontStyles.Subscript || (this.m_style & FontStyles.Superscript) == FontStyles.Superscript)
				{
					float num20 = (num17 - this.m_baselineOffset) / this.m_currentFontAsset.fontInfo.SubSize;
					num17 = this.m_maxLineAscender;
					this.m_maxLineAscender = ((num20 > this.m_maxLineAscender) ? num20 : this.m_maxLineAscender);
					float num21 = (num18 - this.m_baselineOffset) / this.m_currentFontAsset.fontInfo.SubSize;
					num18 = this.m_maxLineDescender;
					this.m_maxLineDescender = ((num21 < this.m_maxLineDescender) ? num21 : this.m_maxLineDescender);
				}
				if (this.m_lineNumber == 0)
				{
					this.m_maxAscender = ((this.m_maxAscender > num17) ? this.m_maxAscender : num17);
				}
				if (num11 == 9 || !char.IsWhiteSpace((char)num11) || this.m_textElementType == TMP_TextElementType.Sprite)
				{
					float num22 = ((this.m_width != -1f) ? Mathf.Min(x + 0.0001f - this.m_marginLeft - this.m_marginRight, this.m_width) : (x + 0.0001f - this.m_marginLeft - this.m_marginRight));
					num7 = this.m_xAdvance + this.m_cached_TextElement.xAdvance * ((num11 != 173) ? num2 : num14);
					if (num7 > num22 && this.enableWordWrapping && this.m_characterCount != this.m_firstCharacterOfLine)
					{
						if (num8 == wordWrapState2.previous_WordBreak || flag)
						{
							if (!this.m_isCharacterWrappingEnabled)
							{
								this.m_isCharacterWrappingEnabled = true;
							}
							else
							{
								flag2 = true;
							}
						}
						num10 = this.RestoreWordWrappingState(ref wordWrapState2);
						num8 = num10;
						if (this.m_char_buffer[num10] == 173)
						{
							this.m_isTextTruncated = true;
							this.m_char_buffer[num10] = 45;
							this.CalculatePreferredValues(defaultFontSize, marginSize);
							return Vector2.zero;
						}
						if (this.m_lineNumber > 0 && !TMP_Math.Approximately(this.m_maxLineAscender, this.m_startOfLineAscender) && this.m_lineHeight == 0f)
						{
							float num23 = this.m_maxLineAscender - this.m_startOfLineAscender;
							this.m_lineOffset += num23;
							wordWrapState2.lineOffset = this.m_lineOffset;
							wordWrapState2.previousLineAscender = this.m_maxLineAscender;
						}
						float num24 = this.m_maxLineAscender - this.m_lineOffset;
						float num25 = this.m_maxLineDescender - this.m_lineOffset;
						this.m_maxDescender = ((this.m_maxDescender < num25) ? this.m_maxDescender : num25);
						this.m_firstCharacterOfLine = this.m_characterCount;
						num5 += this.m_xAdvance;
						if (this.m_enableWordWrapping)
						{
							num6 = this.m_maxAscender - this.m_maxDescender;
						}
						else
						{
							num6 = Mathf.Max(num6, num24 - num25);
						}
						this.SaveWordWrappingState(ref wordWrapState, num10, this.m_characterCount - 1);
						this.m_lineNumber++;
						if (this.m_lineHeight == 0f)
						{
							float num26 = this.m_internalCharacterInfo[this.m_characterCount].ascender - this.m_internalCharacterInfo[this.m_characterCount].baseLine;
							float num27 = 0f - this.m_maxLineDescender + num26 + (num3 + this.m_lineSpacing + this.m_lineSpacingDelta) * num;
							this.m_lineOffset += num27;
							this.m_startOfLineAscender = num26;
						}
						else
						{
							this.m_lineOffset += this.m_lineHeight + this.m_lineSpacing * num;
						}
						this.m_maxLineAscender = TMP_Text.k_LargeNegativeFloat;
						this.m_maxLineDescender = TMP_Text.k_LargePositiveFloat;
						this.m_xAdvance = 0f + this.tag_Indent;
						goto IL_1039;
					}
				}
				if (this.m_lineNumber > 0 && !TMP_Math.Approximately(this.m_maxLineAscender, this.m_startOfLineAscender) && this.m_lineHeight == 0f && !this.m_isNewPage)
				{
					float num28 = this.m_maxLineAscender - this.m_startOfLineAscender;
					num19 -= num28;
					this.m_lineOffset += num28;
					this.m_startOfLineAscender += num28;
					wordWrapState2.lineOffset = this.m_lineOffset;
					wordWrapState2.previousLineAscender = this.m_startOfLineAscender;
				}
				if (num11 == 9)
				{
					float num29 = this.m_currentFontAsset.fontInfo.TabWidth * num2;
					float num30 = Mathf.Ceil(this.m_xAdvance / num29) * num29;
					this.m_xAdvance = ((num30 > this.m_xAdvance) ? num30 : (this.m_xAdvance + num29));
				}
				else if (this.m_monoSpacing != 0f)
				{
					this.m_xAdvance += this.m_monoSpacing - num15 + (this.m_characterSpacing + this.m_currentFontAsset.normalSpacingOffset) * num2 + this.m_cSpacing;
				}
				else
				{
					this.m_xAdvance += (this.m_cached_TextElement.xAdvance * num16 + this.m_characterSpacing + this.m_currentFontAsset.normalSpacingOffset) * num2 + this.m_cSpacing;
				}
				if (num11 == 13)
				{
					num4 = Mathf.Max(num4, num5 + this.m_xAdvance);
					num5 = 0f;
					this.m_xAdvance = 0f + this.tag_Indent;
				}
				if (num11 == 10 || this.m_characterCount == totalCharacterCount - 1)
				{
					if (this.m_lineNumber > 0 && !TMP_Math.Approximately(this.m_maxLineAscender, this.m_startOfLineAscender) && this.m_lineHeight == 0f)
					{
						float num31 = this.m_maxLineAscender - this.m_startOfLineAscender;
						num19 -= num31;
						this.m_lineOffset += num31;
					}
					float num32 = this.m_maxLineDescender - this.m_lineOffset;
					this.m_maxDescender = ((this.m_maxDescender < num32) ? this.m_maxDescender : num32);
					this.m_firstCharacterOfLine = this.m_characterCount + 1;
					if (num11 == 10 && this.m_characterCount != totalCharacterCount - 1)
					{
						num4 = Mathf.Max(num4, num5 + num7);
						num5 = 0f;
					}
					else
					{
						num5 = Mathf.Max(num4, num5 + num7);
					}
					num6 = this.m_maxAscender - this.m_maxDescender;
					if (num11 == 10)
					{
						this.SaveWordWrappingState(ref wordWrapState, num10, this.m_characterCount);
						this.SaveWordWrappingState(ref wordWrapState2, num10, this.m_characterCount);
						this.m_lineNumber++;
						if (this.m_lineHeight == 0f)
						{
							float num27 = 0f - this.m_maxLineDescender + num17 + (num3 + this.m_lineSpacing + this.m_paragraphSpacing + this.m_lineSpacingDelta) * num;
							this.m_lineOffset += num27;
						}
						else
						{
							this.m_lineOffset += this.m_lineHeight + (this.m_lineSpacing + this.m_paragraphSpacing) * num;
						}
						this.m_maxLineAscender = TMP_Text.k_LargeNegativeFloat;
						this.m_maxLineDescender = TMP_Text.k_LargePositiveFloat;
						this.m_startOfLineAscender = num17;
						this.m_xAdvance = 0f + this.tag_LineIndent + this.tag_Indent;
					}
				}
				if (this.m_enableWordWrapping || this.m_overflowMode == TextOverflowModes.Truncate || this.m_overflowMode == TextOverflowModes.Ellipsis)
				{
					if ((char.IsWhiteSpace((char)num11) || num11 == 45 || num11 == 173) && !this.m_isNonBreakingSpace && num11 != 160 && num11 != 8209 && num11 != 8239 && num11 != 8288)
					{
						this.SaveWordWrappingState(ref wordWrapState2, num10, this.m_characterCount);
						this.m_isCharacterWrappingEnabled = false;
						flag = false;
					}
					else if (((num11 > 4352 && num11 < 4607) || (num11 > 11904 && num11 < 40959) || (num11 > 43360 && num11 < 43391) || (num11 > 44032 && num11 < 55295) || (num11 > 63744 && num11 < 64255) || (num11 > 65072 && num11 < 65103) || (num11 > 65280 && num11 < 65519)) && !this.m_isNonBreakingSpace)
					{
						if (flag || flag2 || (!TMP_Settings.linebreakingRules.leadingCharacters.ContainsKey(num11) && this.m_characterCount < totalCharacterCount - 1 && !TMP_Settings.linebreakingRules.followingCharacters.ContainsKey((int)this.m_internalCharacterInfo[this.m_characterCount + 1].character)))
						{
							this.SaveWordWrappingState(ref wordWrapState2, num10, this.m_characterCount);
							this.m_isCharacterWrappingEnabled = false;
							flag = false;
						}
					}
					else if (flag || this.m_isCharacterWrappingEnabled || flag2)
					{
						this.SaveWordWrappingState(ref wordWrapState2, num10, this.m_characterCount);
					}
				}
				this.m_characterCount++;
				goto IL_1039;
			}
			this.m_isCharacterWrappingEnabled = false;
			num5 += ((this.m_margin.x > 0f) ? this.m_margin.x : 0f);
			num5 += ((this.m_margin.z > 0f) ? this.m_margin.z : 0f);
			num6 += ((this.m_margin.y > 0f) ? this.m_margin.y : 0f);
			num6 += ((this.m_margin.w > 0f) ? this.m_margin.w : 0f);
			num5 = (float)((int)(num5 * 100f + 1f)) / 100f;
			num6 = (float)((int)(num6 * 100f + 1f)) / 100f;
			return new Vector2(num5, num6);
		}

		// Token: 0x06001E66 RID: 7782 RVA: 0x000A805C File Offset: 0x000A625C
		protected virtual Bounds GetCompoundBounds()
		{
			return default(Bounds);
		}

		// Token: 0x06001E67 RID: 7783 RVA: 0x000A8074 File Offset: 0x000A6274
		protected Bounds GetTextBounds()
		{
			if (this.m_textInfo == null)
			{
				return default(Bounds);
			}
			Extents extents = new Extents(TMP_Text.k_LargePositiveVector2, TMP_Text.k_LargeNegativeVector2);
			for (int i = 0; i < this.m_textInfo.characterCount; i++)
			{
				if (this.m_textInfo.characterInfo[i].isVisible)
				{
					extents.min.x = Mathf.Min(extents.min.x, this.m_textInfo.characterInfo[i].bottomLeft.x);
					extents.min.y = Mathf.Min(extents.min.y, this.m_textInfo.characterInfo[i].descender);
					extents.max.x = Mathf.Max(extents.max.x, this.m_textInfo.characterInfo[i].xAdvance);
					extents.max.y = Mathf.Max(extents.max.y, this.m_textInfo.characterInfo[i].ascender);
				}
			}
			Vector2 vector;
			vector.x = extents.max.x - extents.min.x;
			vector.y = extents.max.y - extents.min.y;
			return new Bounds((extents.min + extents.max) / 2f, vector);
		}

		// Token: 0x06001E68 RID: 7784 RVA: 0x000A820F File Offset: 0x000A640F
		protected virtual void AdjustLineOffset(int startIndex, int endIndex, float offset)
		{
		}

		// Token: 0x06001E69 RID: 7785 RVA: 0x000A8214 File Offset: 0x000A6414
		protected void ResizeLineExtents(int size)
		{
			size = ((size > 1024) ? (size + 256) : Mathf.NextPowerOfTwo(size + 1));
			TMP_LineInfo[] array = new TMP_LineInfo[size];
			for (int i = 0; i < size; i++)
			{
				if (i < this.m_textInfo.lineInfo.Length)
				{
					array[i] = this.m_textInfo.lineInfo[i];
				}
				else
				{
					array[i].lineExtents.min = TMP_Text.k_LargePositiveVector2;
					array[i].lineExtents.max = TMP_Text.k_LargeNegativeVector2;
					array[i].ascender = TMP_Text.k_LargeNegativeFloat;
					array[i].descender = TMP_Text.k_LargePositiveFloat;
				}
			}
			this.m_textInfo.lineInfo = array;
		}

		// Token: 0x06001E6A RID: 7786 RVA: 0x000A82D3 File Offset: 0x000A64D3
		public virtual TMP_TextInfo GetTextInfo(string text)
		{
			return null;
		}

		// Token: 0x06001E6B RID: 7787 RVA: 0x000A82D6 File Offset: 0x000A64D6
		protected virtual void ComputeMarginSize()
		{
		}

		// Token: 0x06001E6C RID: 7788 RVA: 0x000A82D8 File Offset: 0x000A64D8
		protected int GetArraySizes(int[] chars)
		{
			int num = 0;
			this.m_totalCharacterCount = 0;
			this.m_isUsingBold = false;
			this.m_isParsingText = false;
			int num2 = 0;
			while (chars[num2] != 0)
			{
				int num3 = chars[num2];
				if (this.m_isRichText && num3 == 60 && this.ValidateHtmlTag(chars, num2 + 1, out num))
				{
					num2 = num;
					if ((this.m_style & FontStyles.Bold) == FontStyles.Bold)
					{
						this.m_isUsingBold = true;
					}
				}
				else
				{
					char.IsWhiteSpace((char)num3);
					this.m_totalCharacterCount++;
				}
				num2++;
			}
			return this.m_totalCharacterCount;
		}

		// Token: 0x06001E6D RID: 7789 RVA: 0x000A835C File Offset: 0x000A655C
		protected void SaveWordWrappingState(ref WordWrapState state, int index, int count)
		{
			state.currentFontAsset = this.m_currentFontAsset;
			state.currentSpriteAsset = this.m_currentSpriteAsset;
			state.currentMaterial = this.m_currentMaterial;
			state.currentMaterialIndex = this.m_currentMaterialIndex;
			state.previous_WordBreak = index;
			state.total_CharacterCount = count;
			state.visible_CharacterCount = this.m_lineVisibleCharacterCount;
			state.visible_LinkCount = this.m_textInfo.linkCount;
			state.firstCharacterIndex = this.m_firstCharacterOfLine;
			state.firstVisibleCharacterIndex = this.m_firstVisibleCharacterOfLine;
			state.lastVisibleCharIndex = this.m_lastVisibleCharacterOfLine;
			state.fontStyle = this.m_style;
			state.fontScale = this.m_fontScale;
			state.fontScaleMultiplier = this.m_fontScaleMultiplier;
			state.currentFontSize = this.m_currentFontSize;
			state.xAdvance = this.m_xAdvance;
			state.maxCapHeight = this.m_maxCapHeight;
			state.maxAscender = this.m_maxAscender;
			state.maxDescender = this.m_maxDescender;
			state.maxLineAscender = this.m_maxLineAscender;
			state.maxLineDescender = this.m_maxLineDescender;
			state.previousLineAscender = this.m_startOfLineAscender;
			state.preferredWidth = this.m_preferredWidth;
			state.preferredHeight = this.m_preferredHeight;
			state.meshExtents = this.m_meshExtents;
			state.lineNumber = this.m_lineNumber;
			state.lineOffset = this.m_lineOffset;
			state.baselineOffset = this.m_baselineOffset;
			state.vertexColor = this.m_htmlColor;
			state.tagNoParsing = this.tag_NoParsing;
			state.colorStack = this.m_colorStack;
			state.sizeStack = this.m_sizeStack;
			state.fontWeightStack = this.m_fontWeightStack;
			state.styleStack = this.m_styleStack;
			state.actionStack = this.m_actionStack;
			state.materialReferenceStack = this.m_materialReferenceStack;
			if (this.m_lineNumber < this.m_textInfo.lineInfo.Length)
			{
				state.lineInfo = this.m_textInfo.lineInfo[this.m_lineNumber];
			}
		}

		// Token: 0x06001E6E RID: 7790 RVA: 0x000A8548 File Offset: 0x000A6748
		protected int RestoreWordWrappingState(ref WordWrapState state)
		{
			int previous_WordBreak = state.previous_WordBreak;
			this.m_currentFontAsset = state.currentFontAsset;
			this.m_currentSpriteAsset = state.currentSpriteAsset;
			this.m_currentMaterial = state.currentMaterial;
			this.m_currentMaterialIndex = state.currentMaterialIndex;
			this.m_characterCount = state.total_CharacterCount + 1;
			this.m_lineVisibleCharacterCount = state.visible_CharacterCount;
			this.m_textInfo.linkCount = state.visible_LinkCount;
			this.m_firstCharacterOfLine = state.firstCharacterIndex;
			this.m_firstVisibleCharacterOfLine = state.firstVisibleCharacterIndex;
			this.m_lastVisibleCharacterOfLine = state.lastVisibleCharIndex;
			this.m_style = state.fontStyle;
			this.m_fontScale = state.fontScale;
			this.m_fontScaleMultiplier = state.fontScaleMultiplier;
			this.m_currentFontSize = state.currentFontSize;
			this.m_xAdvance = state.xAdvance;
			this.m_maxCapHeight = state.maxCapHeight;
			this.m_maxAscender = state.maxAscender;
			this.m_maxDescender = state.maxDescender;
			this.m_maxLineAscender = state.maxLineAscender;
			this.m_maxLineDescender = state.maxLineDescender;
			this.m_startOfLineAscender = state.previousLineAscender;
			this.m_preferredWidth = state.preferredWidth;
			this.m_preferredHeight = state.preferredHeight;
			this.m_meshExtents = state.meshExtents;
			this.m_lineNumber = state.lineNumber;
			this.m_lineOffset = state.lineOffset;
			this.m_baselineOffset = state.baselineOffset;
			this.m_htmlColor = state.vertexColor;
			this.tag_NoParsing = state.tagNoParsing;
			this.m_colorStack = state.colorStack;
			this.m_sizeStack = state.sizeStack;
			this.m_fontWeightStack = state.fontWeightStack;
			this.m_styleStack = state.styleStack;
			this.m_actionStack = state.actionStack;
			this.m_materialReferenceStack = state.materialReferenceStack;
			if (this.m_lineNumber < this.m_textInfo.lineInfo.Length)
			{
				this.m_textInfo.lineInfo[this.m_lineNumber] = state.lineInfo;
			}
			return previous_WordBreak;
		}

		// Token: 0x06001E6F RID: 7791 RVA: 0x000A8738 File Offset: 0x000A6938
		protected virtual void SaveGlyphVertexInfo(float padding, float style_padding, Color32 vertexColor)
		{
			this.m_textInfo.characterInfo[this.m_characterCount].vertex_BL.position = this.m_textInfo.characterInfo[this.m_characterCount].bottomLeft;
			this.m_textInfo.characterInfo[this.m_characterCount].vertex_TL.position = this.m_textInfo.characterInfo[this.m_characterCount].topLeft;
			this.m_textInfo.characterInfo[this.m_characterCount].vertex_TR.position = this.m_textInfo.characterInfo[this.m_characterCount].topRight;
			this.m_textInfo.characterInfo[this.m_characterCount].vertex_BR.position = this.m_textInfo.characterInfo[this.m_characterCount].bottomRight;
			vertexColor.a = ((this.m_fontColor32.a < vertexColor.a) ? this.m_fontColor32.a : vertexColor.a);
			if (!this.m_enableVertexGradient)
			{
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_BL.color = vertexColor;
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_TL.color = vertexColor;
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_TR.color = vertexColor;
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_BR.color = vertexColor;
			}
			else if (!this.m_overrideHtmlColors && !this.m_htmlColor.CompareRGB(this.m_fontColor32))
			{
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_BL.color = vertexColor;
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_TL.color = vertexColor;
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_TR.color = vertexColor;
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_BR.color = vertexColor;
			}
			else if (this.m_fontColorGradientPreset != null)
			{
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_BL.color = this.m_fontColorGradientPreset.bottomLeft * vertexColor;
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_TL.color = this.m_fontColorGradientPreset.topLeft * vertexColor;
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_TR.color = this.m_fontColorGradientPreset.topRight * vertexColor;
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_BR.color = this.m_fontColorGradientPreset.bottomRight * vertexColor;
			}
			else
			{
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_BL.color = this.m_fontColorGradient.bottomLeft * vertexColor;
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_TL.color = this.m_fontColorGradient.topLeft * vertexColor;
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_TR.color = this.m_fontColorGradient.topRight * vertexColor;
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_BR.color = this.m_fontColorGradient.bottomRight * vertexColor;
			}
			if (!this.m_isSDFShader)
			{
				style_padding = 0f;
			}
			FaceInfo fontInfo = this.m_currentFontAsset.fontInfo;
			Vector2 vector;
			vector.x = (this.m_cached_TextElement.x - padding - style_padding) / fontInfo.AtlasWidth;
			vector.y = 1f - (this.m_cached_TextElement.y + padding + style_padding + this.m_cached_TextElement.height) / fontInfo.AtlasHeight;
			Vector2 vector2;
			vector2.x = vector.x;
			vector2.y = 1f - (this.m_cached_TextElement.y - padding - style_padding) / fontInfo.AtlasHeight;
			Vector2 vector3;
			vector3.x = (this.m_cached_TextElement.x + padding + style_padding + this.m_cached_TextElement.width) / fontInfo.AtlasWidth;
			vector3.y = vector2.y;
			Vector2 vector4;
			vector4.x = vector3.x;
			vector4.y = vector.y;
			this.m_textInfo.characterInfo[this.m_characterCount].vertex_BL.uv = vector;
			this.m_textInfo.characterInfo[this.m_characterCount].vertex_TL.uv = vector2;
			this.m_textInfo.characterInfo[this.m_characterCount].vertex_TR.uv = vector3;
			this.m_textInfo.characterInfo[this.m_characterCount].vertex_BR.uv = vector4;
		}

		// Token: 0x06001E70 RID: 7792 RVA: 0x000A8CF8 File Offset: 0x000A6EF8
		protected virtual void SaveSpriteVertexInfo(Color32 vertexColor)
		{
			this.m_textInfo.characterInfo[this.m_characterCount].vertex_BL.position = this.m_textInfo.characterInfo[this.m_characterCount].bottomLeft;
			this.m_textInfo.characterInfo[this.m_characterCount].vertex_TL.position = this.m_textInfo.characterInfo[this.m_characterCount].topLeft;
			this.m_textInfo.characterInfo[this.m_characterCount].vertex_TR.position = this.m_textInfo.characterInfo[this.m_characterCount].topRight;
			this.m_textInfo.characterInfo[this.m_characterCount].vertex_BR.position = this.m_textInfo.characterInfo[this.m_characterCount].bottomRight;
			if (this.m_tintAllSprites)
			{
				this.m_tintSprite = true;
			}
			Color32 color = (this.m_tintSprite ? this.m_spriteColor.Multiply(vertexColor) : this.m_spriteColor);
			color.a = ((color.a < this.m_fontColor32.a) ? (color.a = ((color.a < vertexColor.a) ? color.a : vertexColor.a)) : this.m_fontColor32.a);
			if (!this.m_enableVertexGradient)
			{
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_BL.color = color;
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_TL.color = color;
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_TR.color = color;
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_BR.color = color;
			}
			else if (!this.m_overrideHtmlColors && !this.m_htmlColor.CompareRGB(this.m_fontColor32))
			{
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_BL.color = color;
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_TL.color = color;
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_TR.color = color;
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_BR.color = color;
			}
			else if (this.m_fontColorGradientPreset != null)
			{
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_BL.color = (this.m_tintSprite ? color.Multiply(this.m_fontColorGradientPreset.bottomLeft) : color);
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_TL.color = (this.m_tintSprite ? color.Multiply(this.m_fontColorGradientPreset.topLeft) : color);
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_TR.color = (this.m_tintSprite ? color.Multiply(this.m_fontColorGradientPreset.topRight) : color);
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_BR.color = (this.m_tintSprite ? color.Multiply(this.m_fontColorGradientPreset.bottomRight) : color);
			}
			else
			{
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_BL.color = (this.m_tintSprite ? color.Multiply(this.m_fontColorGradient.bottomLeft) : color);
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_TL.color = (this.m_tintSprite ? color.Multiply(this.m_fontColorGradient.topLeft) : color);
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_TR.color = (this.m_tintSprite ? color.Multiply(this.m_fontColorGradient.topRight) : color);
				this.m_textInfo.characterInfo[this.m_characterCount].vertex_BR.color = (this.m_tintSprite ? color.Multiply(this.m_fontColorGradient.bottomRight) : color);
			}
			Vector2 vector = new Vector2(this.m_cached_TextElement.x / (float)this.m_currentSpriteAsset.spriteSheet.width, this.m_cached_TextElement.y / (float)this.m_currentSpriteAsset.spriteSheet.height);
			Vector2 vector2 = new Vector2(vector.x, (this.m_cached_TextElement.y + this.m_cached_TextElement.height) / (float)this.m_currentSpriteAsset.spriteSheet.height);
			Vector2 vector3 = new Vector2((this.m_cached_TextElement.x + this.m_cached_TextElement.width) / (float)this.m_currentSpriteAsset.spriteSheet.width, vector2.y);
			Vector2 vector4 = new Vector2(vector3.x, vector.y);
			this.m_textInfo.characterInfo[this.m_characterCount].vertex_BL.uv = vector;
			this.m_textInfo.characterInfo[this.m_characterCount].vertex_TL.uv = vector2;
			this.m_textInfo.characterInfo[this.m_characterCount].vertex_TR.uv = vector3;
			this.m_textInfo.characterInfo[this.m_characterCount].vertex_BR.uv = vector4;
		}

		// Token: 0x06001E71 RID: 7793 RVA: 0x000A9310 File Offset: 0x000A7510
		protected virtual void FillCharacterVertexBuffers(int i, int index_X4)
		{
			int materialReferenceIndex = this.m_textInfo.characterInfo[i].materialReferenceIndex;
			index_X4 = this.m_textInfo.meshInfo[materialReferenceIndex].vertexCount;
			TMP_CharacterInfo[] characterInfo = this.m_textInfo.characterInfo;
			this.m_textInfo.characterInfo[i].vertexIndex = index_X4;
			this.m_textInfo.meshInfo[materialReferenceIndex].vertices[index_X4] = characterInfo[i].vertex_BL.position;
			this.m_textInfo.meshInfo[materialReferenceIndex].vertices[1 + index_X4] = characterInfo[i].vertex_TL.position;
			this.m_textInfo.meshInfo[materialReferenceIndex].vertices[2 + index_X4] = characterInfo[i].vertex_TR.position;
			this.m_textInfo.meshInfo[materialReferenceIndex].vertices[3 + index_X4] = characterInfo[i].vertex_BR.position;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[index_X4] = characterInfo[i].vertex_BL.uv;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[1 + index_X4] = characterInfo[i].vertex_TL.uv;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[2 + index_X4] = characterInfo[i].vertex_TR.uv;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[3 + index_X4] = characterInfo[i].vertex_BR.uv;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[index_X4] = characterInfo[i].vertex_BL.uv2;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[1 + index_X4] = characterInfo[i].vertex_TL.uv2;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[2 + index_X4] = characterInfo[i].vertex_TR.uv2;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[3 + index_X4] = characterInfo[i].vertex_BR.uv2;
			this.m_textInfo.meshInfo[materialReferenceIndex].colors32[index_X4] = characterInfo[i].vertex_BL.color;
			this.m_textInfo.meshInfo[materialReferenceIndex].colors32[1 + index_X4] = characterInfo[i].vertex_TL.color;
			this.m_textInfo.meshInfo[materialReferenceIndex].colors32[2 + index_X4] = characterInfo[i].vertex_TR.color;
			this.m_textInfo.meshInfo[materialReferenceIndex].colors32[3 + index_X4] = characterInfo[i].vertex_BR.color;
			this.m_textInfo.meshInfo[materialReferenceIndex].vertexCount = index_X4 + 4;
		}

		// Token: 0x06001E72 RID: 7794 RVA: 0x000A9670 File Offset: 0x000A7870
		protected virtual void FillCharacterVertexBuffers(int i, int index_X4, bool isVolumetric)
		{
			int materialReferenceIndex = this.m_textInfo.characterInfo[i].materialReferenceIndex;
			index_X4 = this.m_textInfo.meshInfo[materialReferenceIndex].vertexCount;
			TMP_CharacterInfo[] characterInfo = this.m_textInfo.characterInfo;
			this.m_textInfo.characterInfo[i].vertexIndex = index_X4;
			this.m_textInfo.meshInfo[materialReferenceIndex].vertices[index_X4] = characterInfo[i].vertex_BL.position;
			this.m_textInfo.meshInfo[materialReferenceIndex].vertices[1 + index_X4] = characterInfo[i].vertex_TL.position;
			this.m_textInfo.meshInfo[materialReferenceIndex].vertices[2 + index_X4] = characterInfo[i].vertex_TR.position;
			this.m_textInfo.meshInfo[materialReferenceIndex].vertices[3 + index_X4] = characterInfo[i].vertex_BR.position;
			if (isVolumetric)
			{
				Vector3 vector = new Vector3(0f, 0f, this.m_fontSize * this.m_fontScale);
				this.m_textInfo.meshInfo[materialReferenceIndex].vertices[4 + index_X4] = characterInfo[i].vertex_BL.position + vector;
				this.m_textInfo.meshInfo[materialReferenceIndex].vertices[5 + index_X4] = characterInfo[i].vertex_TL.position + vector;
				this.m_textInfo.meshInfo[materialReferenceIndex].vertices[6 + index_X4] = characterInfo[i].vertex_TR.position + vector;
				this.m_textInfo.meshInfo[materialReferenceIndex].vertices[7 + index_X4] = characterInfo[i].vertex_BR.position + vector;
			}
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[index_X4] = characterInfo[i].vertex_BL.uv;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[1 + index_X4] = characterInfo[i].vertex_TL.uv;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[2 + index_X4] = characterInfo[i].vertex_TR.uv;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[3 + index_X4] = characterInfo[i].vertex_BR.uv;
			if (isVolumetric)
			{
				this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[4 + index_X4] = characterInfo[i].vertex_BL.uv;
				this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[5 + index_X4] = characterInfo[i].vertex_TL.uv;
				this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[6 + index_X4] = characterInfo[i].vertex_TR.uv;
				this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[7 + index_X4] = characterInfo[i].vertex_BR.uv;
			}
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[index_X4] = characterInfo[i].vertex_BL.uv2;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[1 + index_X4] = characterInfo[i].vertex_TL.uv2;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[2 + index_X4] = characterInfo[i].vertex_TR.uv2;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[3 + index_X4] = characterInfo[i].vertex_BR.uv2;
			if (isVolumetric)
			{
				this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[4 + index_X4] = characterInfo[i].vertex_BL.uv2;
				this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[5 + index_X4] = characterInfo[i].vertex_TL.uv2;
				this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[6 + index_X4] = characterInfo[i].vertex_TR.uv2;
				this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[7 + index_X4] = characterInfo[i].vertex_BR.uv2;
			}
			this.m_textInfo.meshInfo[materialReferenceIndex].colors32[index_X4] = characterInfo[i].vertex_BL.color;
			this.m_textInfo.meshInfo[materialReferenceIndex].colors32[1 + index_X4] = characterInfo[i].vertex_TL.color;
			this.m_textInfo.meshInfo[materialReferenceIndex].colors32[2 + index_X4] = characterInfo[i].vertex_TR.color;
			this.m_textInfo.meshInfo[materialReferenceIndex].colors32[3 + index_X4] = characterInfo[i].vertex_BR.color;
			if (isVolumetric)
			{
				Color32 color = new Color32(byte.MaxValue, byte.MaxValue, 128, byte.MaxValue);
				this.m_textInfo.meshInfo[materialReferenceIndex].colors32[4 + index_X4] = color;
				this.m_textInfo.meshInfo[materialReferenceIndex].colors32[5 + index_X4] = color;
				this.m_textInfo.meshInfo[materialReferenceIndex].colors32[6 + index_X4] = color;
				this.m_textInfo.meshInfo[materialReferenceIndex].colors32[7 + index_X4] = color;
			}
			this.m_textInfo.meshInfo[materialReferenceIndex].vertexCount = index_X4 + ((!isVolumetric) ? 4 : 8);
		}

		// Token: 0x06001E73 RID: 7795 RVA: 0x000A9CF0 File Offset: 0x000A7EF0
		protected virtual void FillSpriteVertexBuffers(int i, int index_X4)
		{
			int materialReferenceIndex = this.m_textInfo.characterInfo[i].materialReferenceIndex;
			index_X4 = this.m_textInfo.meshInfo[materialReferenceIndex].vertexCount;
			TMP_CharacterInfo[] characterInfo = this.m_textInfo.characterInfo;
			this.m_textInfo.characterInfo[i].vertexIndex = index_X4;
			this.m_textInfo.meshInfo[materialReferenceIndex].vertices[index_X4] = characterInfo[i].vertex_BL.position;
			this.m_textInfo.meshInfo[materialReferenceIndex].vertices[1 + index_X4] = characterInfo[i].vertex_TL.position;
			this.m_textInfo.meshInfo[materialReferenceIndex].vertices[2 + index_X4] = characterInfo[i].vertex_TR.position;
			this.m_textInfo.meshInfo[materialReferenceIndex].vertices[3 + index_X4] = characterInfo[i].vertex_BR.position;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[index_X4] = characterInfo[i].vertex_BL.uv;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[1 + index_X4] = characterInfo[i].vertex_TL.uv;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[2 + index_X4] = characterInfo[i].vertex_TR.uv;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs0[3 + index_X4] = characterInfo[i].vertex_BR.uv;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[index_X4] = characterInfo[i].vertex_BL.uv2;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[1 + index_X4] = characterInfo[i].vertex_TL.uv2;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[2 + index_X4] = characterInfo[i].vertex_TR.uv2;
			this.m_textInfo.meshInfo[materialReferenceIndex].uvs2[3 + index_X4] = characterInfo[i].vertex_BR.uv2;
			this.m_textInfo.meshInfo[materialReferenceIndex].colors32[index_X4] = characterInfo[i].vertex_BL.color;
			this.m_textInfo.meshInfo[materialReferenceIndex].colors32[1 + index_X4] = characterInfo[i].vertex_TL.color;
			this.m_textInfo.meshInfo[materialReferenceIndex].colors32[2 + index_X4] = characterInfo[i].vertex_TR.color;
			this.m_textInfo.meshInfo[materialReferenceIndex].colors32[3 + index_X4] = characterInfo[i].vertex_BR.color;
			this.m_textInfo.meshInfo[materialReferenceIndex].vertexCount = index_X4 + 4;
		}

		// Token: 0x06001E74 RID: 7796 RVA: 0x000AA050 File Offset: 0x000A8250
		protected virtual void DrawUnderlineMesh(Vector3 start, Vector3 end, ref int index, float startScale, float endScale, float maxScale, float sdfScale, Color32 underlineColor)
		{
			if (this.m_cached_Underline_GlyphInfo == null)
			{
				if (!TMP_Settings.warningsDisabled)
				{
					Debug.LogWarning("Unable to add underline since the Font Asset doesn't contain the underline character.", this);
				}
				return;
			}
			int num = index + 12;
			if (num > this.m_textInfo.meshInfo[0].vertices.Length)
			{
				this.m_textInfo.meshInfo[0].ResizeMeshInfo(num / 4);
			}
			start.y = Mathf.Min(start.y, end.y);
			end.y = Mathf.Min(start.y, end.y);
			float num2 = this.m_cached_Underline_GlyphInfo.width / 2f * maxScale;
			if (end.x - start.x < this.m_cached_Underline_GlyphInfo.width * maxScale)
			{
				num2 = (end.x - start.x) / 2f;
			}
			float num3 = this.m_padding * startScale / maxScale;
			float num4 = this.m_padding * endScale / maxScale;
			float height = this.m_cached_Underline_GlyphInfo.height;
			Vector3[] vertices = this.m_textInfo.meshInfo[0].vertices;
			vertices[index] = start + new Vector3(0f, 0f - (height + this.m_padding) * maxScale, 0f);
			vertices[index + 1] = start + new Vector3(0f, this.m_padding * maxScale, 0f);
			vertices[index + 2] = vertices[index + 1] + new Vector3(num2, 0f, 0f);
			vertices[index + 3] = vertices[index] + new Vector3(num2, 0f, 0f);
			vertices[index + 4] = vertices[index + 3];
			vertices[index + 5] = vertices[index + 2];
			vertices[index + 6] = end + new Vector3(-num2, this.m_padding * maxScale, 0f);
			vertices[index + 7] = end + new Vector3(-num2, -(height + this.m_padding) * maxScale, 0f);
			vertices[index + 8] = vertices[index + 7];
			vertices[index + 9] = vertices[index + 6];
			vertices[index + 10] = end + new Vector3(0f, this.m_padding * maxScale, 0f);
			vertices[index + 11] = end + new Vector3(0f, -(height + this.m_padding) * maxScale, 0f);
			Vector2[] uvs = this.m_textInfo.meshInfo[0].uvs0;
			Vector2 vector = new Vector2((this.m_cached_Underline_GlyphInfo.x - num3) / this.m_fontAsset.fontInfo.AtlasWidth, 1f - (this.m_cached_Underline_GlyphInfo.y + this.m_padding + this.m_cached_Underline_GlyphInfo.height) / this.m_fontAsset.fontInfo.AtlasHeight);
			Vector2 vector2 = new Vector2(vector.x, 1f - (this.m_cached_Underline_GlyphInfo.y - this.m_padding) / this.m_fontAsset.fontInfo.AtlasHeight);
			Vector2 vector3 = new Vector2((this.m_cached_Underline_GlyphInfo.x - num3 + this.m_cached_Underline_GlyphInfo.width / 2f) / this.m_fontAsset.fontInfo.AtlasWidth, vector2.y);
			Vector2 vector4 = new Vector2(vector3.x, vector.y);
			Vector2 vector5 = new Vector2((this.m_cached_Underline_GlyphInfo.x + num4 + this.m_cached_Underline_GlyphInfo.width / 2f) / this.m_fontAsset.fontInfo.AtlasWidth, vector2.y);
			Vector2 vector6 = new Vector2(vector5.x, vector.y);
			Vector2 vector7 = new Vector2((this.m_cached_Underline_GlyphInfo.x + num4 + this.m_cached_Underline_GlyphInfo.width) / this.m_fontAsset.fontInfo.AtlasWidth, vector2.y);
			Vector2 vector8 = new Vector2(vector7.x, vector.y);
			uvs[index] = vector;
			uvs[1 + index] = vector2;
			uvs[2 + index] = vector3;
			uvs[3 + index] = vector4;
			uvs[4 + index] = new Vector2(vector3.x - vector3.x * 0.001f, vector.y);
			uvs[5 + index] = new Vector2(vector3.x - vector3.x * 0.001f, vector2.y);
			uvs[6 + index] = new Vector2(vector3.x + vector3.x * 0.001f, vector2.y);
			uvs[7 + index] = new Vector2(vector3.x + vector3.x * 0.001f, vector.y);
			uvs[8 + index] = vector6;
			uvs[9 + index] = vector5;
			uvs[10 + index] = vector7;
			uvs[11 + index] = vector8;
			float num5 = (vertices[index + 2].x - start.x) / (end.x - start.x);
			float num6 = Mathf.Abs(sdfScale);
			Vector2[] uvs2 = this.m_textInfo.meshInfo[0].uvs2;
			uvs2[index] = this.PackUV(0f, 0f, num6);
			uvs2[1 + index] = this.PackUV(0f, 1f, num6);
			uvs2[2 + index] = this.PackUV(num5, 1f, num6);
			uvs2[3 + index] = this.PackUV(num5, 0f, num6);
			float num7 = (vertices[index + 4].x - start.x) / (end.x - start.x);
			num5 = (vertices[index + 6].x - start.x) / (end.x - start.x);
			uvs2[4 + index] = this.PackUV(num7, 0f, num6);
			uvs2[5 + index] = this.PackUV(num7, 1f, num6);
			uvs2[6 + index] = this.PackUV(num5, 1f, num6);
			uvs2[7 + index] = this.PackUV(num5, 0f, num6);
			num7 = (vertices[index + 8].x - start.x) / (end.x - start.x);
			num5 = (vertices[index + 6].x - start.x) / (end.x - start.x);
			uvs2[8 + index] = this.PackUV(num7, 0f, num6);
			uvs2[9 + index] = this.PackUV(num7, 1f, num6);
			uvs2[10 + index] = this.PackUV(1f, 1f, num6);
			uvs2[11 + index] = this.PackUV(1f, 0f, num6);
			Color32[] colors = this.m_textInfo.meshInfo[0].colors32;
			colors[index] = underlineColor;
			colors[1 + index] = underlineColor;
			colors[2 + index] = underlineColor;
			colors[3 + index] = underlineColor;
			colors[4 + index] = underlineColor;
			colors[5 + index] = underlineColor;
			colors[6 + index] = underlineColor;
			colors[7 + index] = underlineColor;
			colors[8 + index] = underlineColor;
			colors[9 + index] = underlineColor;
			colors[10 + index] = underlineColor;
			colors[11 + index] = underlineColor;
			index += 12;
		}

		// Token: 0x06001E75 RID: 7797 RVA: 0x000AA889 File Offset: 0x000A8A89
		protected void GetSpecialCharacters(TMP_FontAsset fontAsset)
		{
			fontAsset.characterDictionary.TryGetValue(95, out this.m_cached_Underline_GlyphInfo);
			fontAsset.characterDictionary.TryGetValue(8230, out this.m_cached_Ellipsis_GlyphInfo);
		}

		// Token: 0x06001E76 RID: 7798 RVA: 0x000AA8B8 File Offset: 0x000A8AB8
		protected TMP_FontAsset GetFontAssetForWeight(int fontWeight)
		{
			bool flag = (this.m_style & FontStyles.Italic) == FontStyles.Italic || (this.m_fontStyle & FontStyles.Italic) == FontStyles.Italic;
			int num = fontWeight / 100;
			TMP_FontAsset tmp_FontAsset;
			if (flag)
			{
				tmp_FontAsset = this.m_currentFontAsset.fontWeights[num].italicTypeface;
			}
			else
			{
				tmp_FontAsset = this.m_currentFontAsset.fontWeights[num].regularTypeface;
			}
			return tmp_FontAsset;
		}

		// Token: 0x06001E77 RID: 7799 RVA: 0x000AA918 File Offset: 0x000A8B18
		protected virtual void SetActiveSubMeshes(bool state)
		{
		}

		// Token: 0x06001E78 RID: 7800 RVA: 0x000AA91C File Offset: 0x000A8B1C
		protected Vector2 PackUV(float x, float y, float scale)
		{
			Vector2 vector;
			vector.x = Mathf.Floor(x * 511f);
			vector.y = Mathf.Floor(y * 511f);
			vector.x = vector.x * 4096f + vector.y;
			vector.y = scale;
			return vector;
		}

		// Token: 0x06001E79 RID: 7801 RVA: 0x000AA974 File Offset: 0x000A8B74
		protected float PackUV(float x, float y)
		{
			float num = (float)Math.Floor((double)(x * 511f));
			double num2 = Math.Floor((double)(y * 511f));
			return (float)((double)num * 4096.0 + num2);
		}

		// Token: 0x06001E7A RID: 7802 RVA: 0x000AA9AC File Offset: 0x000A8BAC
		protected int HexToInt(char hex)
		{
			switch (hex)
			{
			case '0':
				return 0;
			case '1':
				return 1;
			case '2':
				return 2;
			case '3':
				return 3;
			case '4':
				return 4;
			case '5':
				return 5;
			case '6':
				return 6;
			case '7':
				return 7;
			case '8':
				return 8;
			case '9':
				return 9;
			case ':':
			case ';':
			case '<':
			case '=':
			case '>':
			case '?':
			case '@':
				break;
			case 'A':
				return 10;
			case 'B':
				return 11;
			case 'C':
				return 12;
			case 'D':
				return 13;
			case 'E':
				return 14;
			case 'F':
				return 15;
			default:
				switch (hex)
				{
				case 'a':
					return 10;
				case 'b':
					return 11;
				case 'c':
					return 12;
				case 'd':
					return 13;
				case 'e':
					return 14;
				case 'f':
					return 15;
				}
				break;
			}
			return 15;
		}

		// Token: 0x06001E7B RID: 7803 RVA: 0x000AAA7C File Offset: 0x000A8C7C
		protected int GetUTF16(int i)
		{
			return this.HexToInt(this.m_text[i]) * 4096 + this.HexToInt(this.m_text[i + 1]) * 256 + this.HexToInt(this.m_text[i + 2]) * 16 + this.HexToInt(this.m_text[i + 3]);
		}

		// Token: 0x06001E7C RID: 7804 RVA: 0x000AAAEC File Offset: 0x000A8CEC
		protected int GetUTF32(int i)
		{
			return 0 + this.HexToInt(this.m_text[i]) * 268435456 + this.HexToInt(this.m_text[i + 1]) * 16777216 + this.HexToInt(this.m_text[i + 2]) * 1048576 + this.HexToInt(this.m_text[i + 3]) * 65536 + this.HexToInt(this.m_text[i + 4]) * 4096 + this.HexToInt(this.m_text[i + 5]) * 256 + this.HexToInt(this.m_text[i + 6]) * 16 + this.HexToInt(this.m_text[i + 7]);
		}

		// Token: 0x06001E7D RID: 7805 RVA: 0x000AABC8 File Offset: 0x000A8DC8
		protected Color32 HexCharsToColor(char[] hexChars, int tagCount)
		{
			if (tagCount == 7)
			{
				byte b = (byte)(this.HexToInt(hexChars[1]) * 16 + this.HexToInt(hexChars[2]));
				byte b2 = (byte)(this.HexToInt(hexChars[3]) * 16 + this.HexToInt(hexChars[4]));
				byte b3 = (byte)(this.HexToInt(hexChars[5]) * 16 + this.HexToInt(hexChars[6]));
				return new Color32(b, b2, b3, byte.MaxValue);
			}
			if (tagCount == 9)
			{
				byte b4 = (byte)(this.HexToInt(hexChars[1]) * 16 + this.HexToInt(hexChars[2]));
				byte b5 = (byte)(this.HexToInt(hexChars[3]) * 16 + this.HexToInt(hexChars[4]));
				byte b6 = (byte)(this.HexToInt(hexChars[5]) * 16 + this.HexToInt(hexChars[6]));
				byte b7 = (byte)(this.HexToInt(hexChars[7]) * 16 + this.HexToInt(hexChars[8]));
				return new Color32(b4, b5, b6, b7);
			}
			if (tagCount == 13)
			{
				byte b8 = (byte)(this.HexToInt(hexChars[7]) * 16 + this.HexToInt(hexChars[8]));
				byte b9 = (byte)(this.HexToInt(hexChars[9]) * 16 + this.HexToInt(hexChars[10]));
				byte b10 = (byte)(this.HexToInt(hexChars[11]) * 16 + this.HexToInt(hexChars[12]));
				return new Color32(b8, b9, b10, byte.MaxValue);
			}
			if (tagCount == 15)
			{
				byte b11 = (byte)(this.HexToInt(hexChars[7]) * 16 + this.HexToInt(hexChars[8]));
				byte b12 = (byte)(this.HexToInt(hexChars[9]) * 16 + this.HexToInt(hexChars[10]));
				byte b13 = (byte)(this.HexToInt(hexChars[11]) * 16 + this.HexToInt(hexChars[12]));
				byte b14 = (byte)(this.HexToInt(hexChars[13]) * 16 + this.HexToInt(hexChars[14]));
				return new Color32(b11, b12, b13, b14);
			}
			return new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		}

		// Token: 0x06001E7E RID: 7806 RVA: 0x000AAD90 File Offset: 0x000A8F90
		protected Color32 HexCharsToColor(char[] hexChars, int startIndex, int length)
		{
			if (length == 7)
			{
				byte b = (byte)(this.HexToInt(hexChars[startIndex + 1]) * 16 + this.HexToInt(hexChars[startIndex + 2]));
				byte b2 = (byte)(this.HexToInt(hexChars[startIndex + 3]) * 16 + this.HexToInt(hexChars[startIndex + 4]));
				byte b3 = (byte)(this.HexToInt(hexChars[startIndex + 5]) * 16 + this.HexToInt(hexChars[startIndex + 6]));
				return new Color32(b, b2, b3, byte.MaxValue);
			}
			if (length == 9)
			{
				byte b4 = (byte)(this.HexToInt(hexChars[startIndex + 1]) * 16 + this.HexToInt(hexChars[startIndex + 2]));
				byte b5 = (byte)(this.HexToInt(hexChars[startIndex + 3]) * 16 + this.HexToInt(hexChars[startIndex + 4]));
				byte b6 = (byte)(this.HexToInt(hexChars[startIndex + 5]) * 16 + this.HexToInt(hexChars[startIndex + 6]));
				byte b7 = (byte)(this.HexToInt(hexChars[startIndex + 7]) * 16 + this.HexToInt(hexChars[startIndex + 8]));
				return new Color32(b4, b5, b6, b7);
			}
			return new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		}

		// Token: 0x06001E7F RID: 7807 RVA: 0x000AAE9C File Offset: 0x000A909C
		protected float ConvertToFloat(char[] chars, int startIndex, int length, int decimalPointIndex)
		{
			if (startIndex == 0)
			{
				return -9999f;
			}
			int num = startIndex + length - 1;
			float num2 = 0f;
			float num3 = 1f;
			decimalPointIndex = ((decimalPointIndex > 0) ? decimalPointIndex : (num + 1));
			if (chars[startIndex] == '-')
			{
				startIndex++;
				num3 = -1f;
			}
			if (chars[startIndex] == '+' || chars[startIndex] == '%')
			{
				startIndex++;
			}
			for (int i = startIndex; i < num + 1; i++)
			{
				if (!char.IsDigit(chars[i]) && chars[i] != '.')
				{
					return -9999f;
				}
				switch (decimalPointIndex - i)
				{
				case -3:
					num2 += (float)(chars[i] - '0') * 0.001f;
					break;
				case -2:
					num2 += (float)(chars[i] - '0') * 0.01f;
					break;
				case -1:
					num2 += (float)(chars[i] - '0') * 0.1f;
					break;
				case 1:
					num2 += (float)(chars[i] - '0');
					break;
				case 2:
					num2 += (float)((chars[i] - '0') * '\n');
					break;
				case 3:
					num2 += (float)((chars[i] - '0') * 'd');
					break;
				case 4:
					num2 += (float)((chars[i] - '0') * 'Ϩ');
					break;
				}
			}
			return num2 * num3;
		}

		// Token: 0x06001E80 RID: 7808 RVA: 0x000AAFC8 File Offset: 0x000A91C8
		protected bool ValidateHtmlTag(int[] chars, int startIndex, out int endIndex)
		{
			int num = 0;
			byte b = 0;
			TagUnits tagUnits = TagUnits.Pixels;
			TagType tagType = TagType.None;
			int num2 = 0;
			this.m_xmlAttribute[num2].nameHashCode = 0;
			this.m_xmlAttribute[num2].valueType = TagType.None;
			this.m_xmlAttribute[num2].valueHashCode = 0;
			this.m_xmlAttribute[num2].valueStartIndex = 0;
			this.m_xmlAttribute[num2].valueLength = 0;
			this.m_xmlAttribute[num2].valueDecimalIndex = 0;
			endIndex = startIndex;
			bool flag = false;
			bool flag2 = false;
			int num3 = startIndex;
			while (num3 < chars.Length && chars[num3] != 0 && num < this.m_htmlTag.Length && chars[num3] != 60)
			{
				if (chars[num3] == 62)
				{
					flag2 = true;
					endIndex = num3;
					this.m_htmlTag[num] = '\0';
					break;
				}
				this.m_htmlTag[num] = (char)chars[num3];
				num++;
				if (b == 1)
				{
					if (tagType == TagType.None)
					{
						if (chars[num3] == 43 || chars[num3] == 45 || char.IsDigit((char)chars[num3]))
						{
							tagType = TagType.NumericalValue;
							this.m_xmlAttribute[num2].valueType = TagType.NumericalValue;
							this.m_xmlAttribute[num2].valueStartIndex = num - 1;
							XML_TagAttribute[] xmlAttribute = this.m_xmlAttribute;
							int num4 = num2;
							xmlAttribute[num4].valueLength = xmlAttribute[num4].valueLength + 1;
						}
						else if (chars[num3] == 35)
						{
							tagType = TagType.ColorValue;
							this.m_xmlAttribute[num2].valueType = TagType.ColorValue;
							this.m_xmlAttribute[num2].valueStartIndex = num - 1;
							XML_TagAttribute[] xmlAttribute2 = this.m_xmlAttribute;
							int num5 = num2;
							xmlAttribute2[num5].valueLength = xmlAttribute2[num5].valueLength + 1;
						}
						else if (chars[num3] == 34)
						{
							tagType = TagType.StringValue;
							this.m_xmlAttribute[num2].valueType = TagType.StringValue;
							this.m_xmlAttribute[num2].valueStartIndex = num;
						}
						else
						{
							tagType = TagType.StringValue;
							this.m_xmlAttribute[num2].valueType = TagType.StringValue;
							this.m_xmlAttribute[num2].valueStartIndex = num - 1;
							this.m_xmlAttribute[num2].valueHashCode = ((this.m_xmlAttribute[num2].valueHashCode << 5) + this.m_xmlAttribute[num2].valueHashCode) ^ chars[num3];
							XML_TagAttribute[] xmlAttribute3 = this.m_xmlAttribute;
							int num6 = num2;
							xmlAttribute3[num6].valueLength = xmlAttribute3[num6].valueLength + 1;
						}
					}
					else if (tagType == TagType.NumericalValue)
					{
						if (chars[num3] == 46)
						{
							this.m_xmlAttribute[num2].valueDecimalIndex = num - 1;
						}
						if (chars[num3] == 112 || chars[num3] == 101 || chars[num3] == 37 || chars[num3] == 32)
						{
							b = 2;
							tagType = TagType.None;
							num2++;
							this.m_xmlAttribute[num2].nameHashCode = 0;
							this.m_xmlAttribute[num2].valueType = TagType.None;
							this.m_xmlAttribute[num2].valueHashCode = 0;
							this.m_xmlAttribute[num2].valueStartIndex = 0;
							this.m_xmlAttribute[num2].valueLength = 0;
							this.m_xmlAttribute[num2].valueDecimalIndex = 0;
							if (chars[num3] == 101)
							{
								tagUnits = TagUnits.FontUnits;
							}
							else if (chars[num3] == 37)
							{
								tagUnits = TagUnits.Percentage;
							}
						}
						else if (b != 2)
						{
							XML_TagAttribute[] xmlAttribute4 = this.m_xmlAttribute;
							int num7 = num2;
							xmlAttribute4[num7].valueLength = xmlAttribute4[num7].valueLength + 1;
						}
					}
					else if (tagType == TagType.ColorValue)
					{
						if (chars[num3] != 32)
						{
							XML_TagAttribute[] xmlAttribute5 = this.m_xmlAttribute;
							int num8 = num2;
							xmlAttribute5[num8].valueLength = xmlAttribute5[num8].valueLength + 1;
						}
						else
						{
							b = 2;
							tagType = TagType.None;
							num2++;
							this.m_xmlAttribute[num2].nameHashCode = 0;
							this.m_xmlAttribute[num2].valueType = TagType.None;
							this.m_xmlAttribute[num2].valueHashCode = 0;
							this.m_xmlAttribute[num2].valueStartIndex = 0;
							this.m_xmlAttribute[num2].valueLength = 0;
							this.m_xmlAttribute[num2].valueDecimalIndex = 0;
						}
					}
					else if (tagType == TagType.StringValue)
					{
						if (chars[num3] != 34)
						{
							this.m_xmlAttribute[num2].valueHashCode = ((this.m_xmlAttribute[num2].valueHashCode << 5) + this.m_xmlAttribute[num2].valueHashCode) ^ chars[num3];
							XML_TagAttribute[] xmlAttribute6 = this.m_xmlAttribute;
							int num9 = num2;
							xmlAttribute6[num9].valueLength = xmlAttribute6[num9].valueLength + 1;
						}
						else
						{
							b = 2;
							tagType = TagType.None;
							num2++;
							this.m_xmlAttribute[num2].nameHashCode = 0;
							this.m_xmlAttribute[num2].valueType = TagType.None;
							this.m_xmlAttribute[num2].valueHashCode = 0;
							this.m_xmlAttribute[num2].valueStartIndex = 0;
							this.m_xmlAttribute[num2].valueLength = 0;
							this.m_xmlAttribute[num2].valueDecimalIndex = 0;
						}
					}
				}
				if (chars[num3] == 61)
				{
					b = 1;
				}
				if (b == 0 && chars[num3] == 32)
				{
					if (flag)
					{
						return false;
					}
					flag = true;
					b = 2;
					tagType = TagType.None;
					num2++;
					this.m_xmlAttribute[num2].nameHashCode = 0;
					this.m_xmlAttribute[num2].valueType = TagType.None;
					this.m_xmlAttribute[num2].valueHashCode = 0;
					this.m_xmlAttribute[num2].valueStartIndex = 0;
					this.m_xmlAttribute[num2].valueLength = 0;
					this.m_xmlAttribute[num2].valueDecimalIndex = 0;
				}
				if (b == 0)
				{
					this.m_xmlAttribute[num2].nameHashCode = (this.m_xmlAttribute[num2].nameHashCode << 3) - this.m_xmlAttribute[num2].nameHashCode + chars[num3];
				}
				if (b == 2 && chars[num3] == 32)
				{
					b = 0;
				}
				num3++;
			}
			if (!flag2)
			{
				return false;
			}
			if (this.tag_NoParsing && this.m_xmlAttribute[0].nameHashCode != 53822163 && this.m_xmlAttribute[0].nameHashCode != 49429939)
			{
				return false;
			}
			if (this.m_xmlAttribute[0].nameHashCode == 53822163 || this.m_xmlAttribute[0].nameHashCode == 49429939)
			{
				this.tag_NoParsing = false;
				return true;
			}
			if (this.m_htmlTag[0] == '#' && num == 7)
			{
				this.m_htmlColor = this.HexCharsToColor(this.m_htmlTag, num);
				this.m_colorStack.Add(this.m_htmlColor);
				return true;
			}
			if (this.m_htmlTag[0] == '#' && num == 9)
			{
				this.m_htmlColor = this.HexCharsToColor(this.m_htmlTag, num);
				this.m_colorStack.Add(this.m_htmlColor);
				return true;
			}
			int nameHashCode = this.m_xmlAttribute[0].nameHashCode;
			float num10;
			int num13;
			if (nameHashCode > 230446)
			{
				if (nameHashCode <= 6971027)
				{
					if (nameHashCode > 1112618)
					{
						if (nameHashCode <= 1750458)
						{
							if (nameHashCode <= 1441524)
							{
								if (nameHashCode <= 1286342)
								{
									if (nameHashCode == 1117479)
									{
										goto IL_22E7;
									}
									if (nameHashCode != 1286342)
									{
										return false;
									}
									goto IL_3296;
								}
								else if (nameHashCode != 1356515)
								{
									if (nameHashCode != 1441524)
									{
										return false;
									}
									goto IL_27AA;
								}
							}
							else if (nameHashCode <= 1524585)
							{
								if (nameHashCode == 1482398)
								{
									goto IL_2EAB;
								}
								if (nameHashCode != 1524585)
								{
									return false;
								}
								goto IL_26D6;
							}
							else
							{
								if (nameHashCode == 1619421)
								{
									goto IL_2984;
								}
								if (nameHashCode != 1750458)
								{
									return false;
								}
								return false;
							}
						}
						else if (nameHashCode <= 2109854)
						{
							if (nameHashCode <= 1983971)
							{
								if (nameHashCode == 1913798)
								{
									goto IL_3296;
								}
								if (nameHashCode != 1983971)
								{
									return false;
								}
							}
							else
							{
								if (nameHashCode == 2068980)
								{
									goto IL_27AA;
								}
								if (nameHashCode != 2109854)
								{
									return false;
								}
								goto IL_2EAB;
							}
						}
						else if (nameHashCode <= 2246877)
						{
							if (nameHashCode == 2152041)
							{
								goto IL_26D6;
							}
							if (nameHashCode != 2246877)
							{
								return false;
							}
							goto IL_2984;
						}
						else
						{
							if (nameHashCode == 6815845)
							{
								goto IL_32E6;
							}
							if (nameHashCode == 6886018)
							{
								goto IL_26C9;
							}
							if (nameHashCode != 6971027)
							{
								return false;
							}
							goto IL_288C;
						}
						num10 = this.ConvertToFloat(this.m_htmlTag, this.m_xmlAttribute[0].valueStartIndex, this.m_xmlAttribute[0].valueLength, this.m_xmlAttribute[0].valueDecimalIndex);
						if (num10 == -9999f || num10 == 0f)
						{
							return false;
						}
						switch (tagUnits)
						{
						case TagUnits.Pixels:
							this.m_cSpacing = num10;
							break;
						case TagUnits.FontUnits:
							this.m_cSpacing = num10;
							this.m_cSpacing *= this.m_fontScale * this.m_fontAsset.fontInfo.TabWidth / (float)this.m_fontAsset.tabSize;
							break;
						case TagUnits.Percentage:
							return false;
						}
						return true;
						IL_26D6:
						num10 = this.ConvertToFloat(this.m_htmlTag, this.m_xmlAttribute[0].valueStartIndex, this.m_xmlAttribute[0].valueLength, this.m_xmlAttribute[0].valueDecimalIndex);
						if (num10 == -9999f || num10 == 0f)
						{
							return false;
						}
						switch (tagUnits)
						{
						case TagUnits.Pixels:
							this.m_monoSpacing = num10;
							break;
						case TagUnits.FontUnits:
							this.m_monoSpacing = num10;
							this.m_monoSpacing *= this.m_fontScale * this.m_fontAsset.fontInfo.TabWidth / (float)this.m_fontAsset.tabSize;
							break;
						case TagUnits.Percentage:
							return false;
						}
						return true;
						IL_27AA:
						num10 = this.ConvertToFloat(this.m_htmlTag, this.m_xmlAttribute[0].valueStartIndex, this.m_xmlAttribute[0].valueLength, this.m_xmlAttribute[0].valueDecimalIndex);
						if (num10 == -9999f || num10 == 0f)
						{
							return false;
						}
						switch (tagUnits)
						{
						case TagUnits.Pixels:
							this.tag_Indent = num10;
							break;
						case TagUnits.FontUnits:
							this.tag_Indent = num10;
							this.tag_Indent *= this.m_fontScale * this.m_fontAsset.fontInfo.TabWidth / (float)this.m_fontAsset.tabSize;
							break;
						case TagUnits.Percentage:
							this.tag_Indent = this.m_marginWidth * num10 / 100f;
							break;
						}
						this.m_indentStack.Add(this.tag_Indent);
						this.m_xAdvance = this.tag_Indent;
						return true;
						IL_2984:
						int valueHashCode = this.m_xmlAttribute[0].valueHashCode;
						TMP_SpriteAsset tmp_SpriteAsset;
						if (this.m_xmlAttribute[0].valueType == TagType.None || this.m_xmlAttribute[0].valueType == TagType.NumericalValue)
						{
							if (this.m_defaultSpriteAsset == null)
							{
								if (TMP_Settings.defaultSpriteAsset != null)
								{
									this.m_defaultSpriteAsset = TMP_Settings.defaultSpriteAsset;
								}
								else
								{
									this.m_defaultSpriteAsset = Resources.Load<TMP_SpriteAsset>("Sprite Assets/Default Sprite Asset");
								}
							}
							this.m_currentSpriteAsset = this.m_defaultSpriteAsset;
							if (this.m_currentSpriteAsset == null)
							{
								return false;
							}
						}
						else if (MaterialReferenceManager.TryGetSpriteAsset(valueHashCode, out tmp_SpriteAsset))
						{
							this.m_currentSpriteAsset = tmp_SpriteAsset;
						}
						else
						{
							if (tmp_SpriteAsset == null)
							{
								tmp_SpriteAsset = Resources.Load<TMP_SpriteAsset>(TMP_Settings.defaultSpriteAssetPath + new string(this.m_htmlTag, this.m_xmlAttribute[0].valueStartIndex, this.m_xmlAttribute[0].valueLength));
							}
							if (tmp_SpriteAsset == null)
							{
								return false;
							}
							MaterialReferenceManager.AddSpriteAsset(valueHashCode, tmp_SpriteAsset);
							this.m_currentSpriteAsset = tmp_SpriteAsset;
						}
						if (this.m_xmlAttribute[0].valueType == TagType.NumericalValue)
						{
							int num11 = (int)this.ConvertToFloat(this.m_htmlTag, this.m_xmlAttribute[0].valueStartIndex, this.m_xmlAttribute[0].valueLength, this.m_xmlAttribute[0].valueDecimalIndex);
							if (num11 == -9999)
							{
								return false;
							}
							if (num11 > this.m_currentSpriteAsset.spriteInfoList.Count - 1)
							{
								return false;
							}
							this.m_spriteIndex = num11;
						}
						else if (this.m_xmlAttribute[1].nameHashCode == 43347 || this.m_xmlAttribute[1].nameHashCode == 30547)
						{
							int spriteIndex = this.m_currentSpriteAsset.GetSpriteIndex(this.m_xmlAttribute[1].valueHashCode);
							if (spriteIndex == -1)
							{
								return false;
							}
							this.m_spriteIndex = spriteIndex;
						}
						else
						{
							if (this.m_xmlAttribute[1].nameHashCode != 295562 && this.m_xmlAttribute[1].nameHashCode != 205930)
							{
								return false;
							}
							int num12 = (int)this.ConvertToFloat(this.m_htmlTag, this.m_xmlAttribute[1].valueStartIndex, this.m_xmlAttribute[1].valueLength, this.m_xmlAttribute[1].valueDecimalIndex);
							if (num12 == -9999)
							{
								return false;
							}
							if (num12 > this.m_currentSpriteAsset.spriteInfoList.Count - 1)
							{
								return false;
							}
							this.m_spriteIndex = num12;
						}
						this.m_currentMaterialIndex = MaterialReference.AddMaterialReference(this.m_currentSpriteAsset.material, this.m_currentSpriteAsset, this.m_materialReferences, this.m_materialReferenceIndexLookup);
						this.m_spriteColor = TMP_Text.s_colorWhite;
						this.m_tintSprite = false;
						if (this.m_xmlAttribute[1].nameHashCode == 45819 || this.m_xmlAttribute[1].nameHashCode == 33019)
						{
							this.m_tintSprite = this.ConvertToFloat(this.m_htmlTag, this.m_xmlAttribute[1].valueStartIndex, this.m_xmlAttribute[1].valueLength, this.m_xmlAttribute[1].valueDecimalIndex) != 0f;
						}
						else if (this.m_xmlAttribute[2].nameHashCode == 45819 || this.m_xmlAttribute[2].nameHashCode == 33019)
						{
							this.m_tintSprite = this.ConvertToFloat(this.m_htmlTag, this.m_xmlAttribute[2].valueStartIndex, this.m_xmlAttribute[2].valueLength, this.m_xmlAttribute[2].valueDecimalIndex) != 0f;
						}
						if (this.m_xmlAttribute[1].nameHashCode == 281955 || this.m_xmlAttribute[1].nameHashCode == 192323)
						{
							this.m_spriteColor = this.HexCharsToColor(this.m_htmlTag, this.m_xmlAttribute[1].valueStartIndex, this.m_xmlAttribute[1].valueLength);
						}
						else if (this.m_xmlAttribute[2].nameHashCode == 281955 || this.m_xmlAttribute[2].nameHashCode == 192323)
						{
							this.m_spriteColor = this.HexCharsToColor(this.m_htmlTag, this.m_xmlAttribute[2].valueStartIndex, this.m_xmlAttribute[2].valueLength);
						}
						this.m_xmlAttribute[1].nameHashCode = 0;
						this.m_xmlAttribute[2].nameHashCode = 0;
						this.m_textElementType = TMP_TextElementType.Sprite;
						return true;
						IL_2EAB:
						num10 = this.ConvertToFloat(this.m_htmlTag, this.m_xmlAttribute[0].valueStartIndex, this.m_xmlAttribute[0].valueLength, this.m_xmlAttribute[0].valueDecimalIndex);
						if (num10 == -9999f || num10 == 0f)
						{
							return false;
						}
						this.m_marginLeft = num10;
						switch (tagUnits)
						{
						case TagUnits.FontUnits:
							this.m_marginLeft *= this.m_fontScale * this.m_fontAsset.fontInfo.TabWidth / (float)this.m_fontAsset.tabSize;
							break;
						case TagUnits.Percentage:
							this.m_marginLeft = (this.m_marginWidth - ((this.m_width != -1f) ? this.m_width : 0f)) * this.m_marginLeft / 100f;
							break;
						}
						this.m_marginLeft = ((this.m_marginLeft >= 0f) ? this.m_marginLeft : 0f);
						this.m_marginRight = this.m_marginLeft;
						return true;
						IL_3296:
						int valueHashCode2 = this.m_xmlAttribute[0].valueHashCode;
						if (this.m_isParsingText)
						{
							this.m_actionStack.Add(valueHashCode2);
							Debug.Log("Action ID: [" + valueHashCode2.ToString() + "] First character index: " + this.m_characterCount.ToString());
						}
						return true;
					}
					TMP_Style tmp_Style;
					if (nameHashCode > 322689)
					{
						if (nameHashCode <= 1022986)
						{
							if (nameHashCode <= 976214)
							{
								if (nameHashCode == 327550)
								{
									goto IL_225B;
								}
								if (nameHashCode != 976214)
								{
									return false;
								}
							}
							else
							{
								if (nameHashCode == 982252)
								{
									goto IL_2797;
								}
								if (nameHashCode != 1022986)
								{
									return false;
								}
								goto IL_2363;
							}
						}
						else if (nameHashCode <= 1065846)
						{
							if (nameHashCode == 1027847)
							{
								goto IL_22E7;
							}
							if (nameHashCode != 1065846)
							{
								return false;
							}
						}
						else
						{
							if (nameHashCode == 1071884)
							{
								goto IL_2797;
							}
							if (nameHashCode != 1112618)
							{
								return false;
							}
							goto IL_2363;
						}
						this.m_lineJustification = this.m_textAlignment;
						return true;
						IL_2363:
						tmp_Style = TMP_StyleSheet.GetStyle(this.m_xmlAttribute[0].valueHashCode);
						if (tmp_Style == null)
						{
							tmp_Style = TMP_StyleSheet.GetStyle(this.m_styleStack.CurrentItem());
							this.m_styleStack.Remove();
						}
						if (tmp_Style == null)
						{
							return false;
						}
						for (int i = 0; i < tmp_Style.styleClosingTagArray.Length; i++)
						{
							if (tmp_Style.styleClosingTagArray[i] == 60)
							{
								this.ValidateHtmlTag(tmp_Style.styleClosingTagArray, i + 1, out i);
							}
						}
						return true;
						IL_2797:
						this.m_htmlColor = this.m_colorStack.Remove();
						return true;
					}
					if (nameHashCode <= 276254)
					{
						if (nameHashCode <= 237918)
						{
							if (nameHashCode != 233057)
							{
								if (nameHashCode != 237918)
								{
									return false;
								}
								goto IL_225B;
							}
						}
						else
						{
							if (nameHashCode == 275917)
							{
								goto IL_21E3;
							}
							if (nameHashCode != 276254)
							{
								return false;
							}
							goto IL_2008;
						}
					}
					else if (nameHashCode <= 281955)
					{
						if (nameHashCode == 280416)
						{
							return false;
						}
						if (nameHashCode != 281955)
						{
							return false;
						}
						goto IL_23DF;
					}
					else
					{
						if (nameHashCode == 320078)
						{
							goto IL_1F54;
						}
						if (nameHashCode != 322689)
						{
							return false;
						}
					}
					tmp_Style = TMP_StyleSheet.GetStyle(this.m_xmlAttribute[0].valueHashCode);
					if (tmp_Style == null)
					{
						return false;
					}
					this.m_styleStack.Add(tmp_Style.hashCode);
					for (int j = 0; j < tmp_Style.styleOpeningTagArray.Length; j++)
					{
						if (tmp_Style.styleOpeningTagArray[j] == 60 && !this.ValidateHtmlTag(tmp_Style.styleOpeningTagArray, j + 1, out j))
						{
							return false;
						}
					}
					return true;
					IL_225B:
					num10 = this.ConvertToFloat(this.m_htmlTag, this.m_xmlAttribute[0].valueStartIndex, this.m_xmlAttribute[0].valueLength, this.m_xmlAttribute[0].valueDecimalIndex);
					if (num10 == -9999f || num10 == 0f)
					{
						return false;
					}
					switch (tagUnits)
					{
					case TagUnits.Pixels:
						this.m_width = num10;
						break;
					case TagUnits.FontUnits:
						return false;
					case TagUnits.Percentage:
						this.m_width = this.m_marginWidth * num10 / 100f;
						break;
					}
					return true;
					IL_22E7:
					this.m_width = -1f;
					return true;
				}
				if (nameHashCode > 54741026)
				{
					if (nameHashCode <= 566686826)
					{
						if (nameHashCode <= 374360934)
						{
							if (nameHashCode <= 103415287)
							{
								if (nameHashCode != 72669687 && nameHashCode != 103415287)
								{
									return false;
								}
								num13 = this.m_xmlAttribute[0].valueHashCode;
								if (num13 != 764638571 && num13 != 523367755)
								{
									Material material;
									if (MaterialReferenceManager.TryGetMaterial(num13, out material))
									{
										if (this.m_currentFontAsset.atlas.GetInstanceID() != material.GetTexture(ShaderUtilities.ID_MainTex).GetInstanceID())
										{
											return false;
										}
										this.m_currentMaterial = material;
										this.m_currentMaterialIndex = MaterialReference.AddMaterialReference(this.m_currentMaterial, this.m_currentFontAsset, this.m_materialReferences, this.m_materialReferenceIndexLookup);
										this.m_materialReferenceStack.Add(this.m_materialReferences[this.m_currentMaterialIndex]);
									}
									else
									{
										material = Resources.Load<Material>(TMP_Settings.defaultFontAssetPath + new string(this.m_htmlTag, this.m_xmlAttribute[0].valueStartIndex, this.m_xmlAttribute[0].valueLength));
										if (material == null)
										{
											return false;
										}
										if (this.m_currentFontAsset.atlas.GetInstanceID() != material.GetTexture(ShaderUtilities.ID_MainTex).GetInstanceID())
										{
											return false;
										}
										MaterialReferenceManager.AddFontMaterial(num13, material);
										this.m_currentMaterial = material;
										this.m_currentMaterialIndex = MaterialReference.AddMaterialReference(this.m_currentMaterial, this.m_currentFontAsset, this.m_materialReferences, this.m_materialReferenceIndexLookup);
										this.m_materialReferenceStack.Add(this.m_materialReferences[this.m_currentMaterialIndex]);
									}
									return true;
								}
								if (this.m_currentFontAsset.atlas.GetInstanceID() != this.m_currentMaterial.GetTexture(ShaderUtilities.ID_MainTex).GetInstanceID())
								{
									return false;
								}
								this.m_currentMaterial = this.m_materialReferences[0].material;
								this.m_currentMaterialIndex = 0;
								this.m_materialReferenceStack.Add(this.m_materialReferences[0]);
								return true;
							}
							else
							{
								if (nameHashCode != 343615334 && nameHashCode != 374360934)
								{
									return false;
								}
								if (this.m_currentMaterial.GetTexture(ShaderUtilities.ID_MainTex).GetInstanceID() != this.m_materialReferenceStack.PreviousItem().material.GetTexture(ShaderUtilities.ID_MainTex).GetInstanceID())
								{
									return false;
								}
								MaterialReference materialReference = this.m_materialReferenceStack.Remove();
								this.m_currentMaterial = materialReference.material;
								this.m_currentMaterialIndex = materialReference.index;
								return true;
							}
						}
						else if (nameHashCode <= 514803617)
						{
							if (nameHashCode == 457225591)
							{
								goto IL_151F;
							}
							if (nameHashCode != 514803617)
							{
								return false;
							}
						}
						else
						{
							if (nameHashCode == 551025096)
							{
								goto IL_2E89;
							}
							if (nameHashCode != 566686826)
							{
								return false;
							}
							goto IL_2E67;
						}
					}
					else if (nameHashCode <= 1100728678)
					{
						if (nameHashCode <= 766244328)
						{
							if (nameHashCode != 730022849)
							{
								if (nameHashCode != 766244328)
								{
									return false;
								}
								goto IL_2E89;
							}
						}
						else
						{
							if (nameHashCode == 781906058)
							{
								goto IL_2E67;
							}
							if (nameHashCode != 1100728678)
							{
								return false;
							}
							goto IL_2FC9;
						}
					}
					else if (nameHashCode <= 1109386397)
					{
						if (nameHashCode == 1109349752)
						{
							goto IL_31BD;
						}
						if (nameHashCode != 1109386397)
						{
							return false;
						}
						goto IL_289F;
					}
					else
					{
						if (nameHashCode == 1897350193)
						{
							goto IL_3280;
						}
						if (nameHashCode == 1897386838)
						{
							goto IL_2977;
						}
						if (nameHashCode != 2012149182)
						{
							return false;
						}
						goto IL_139E;
					}
					this.m_style |= FontStyles.LowerCase;
					return true;
					IL_2E89:
					this.m_style |= FontStyles.SmallCaps;
					return true;
				}
				if (nameHashCode <= 9133802)
				{
					if (nameHashCode <= 7513474)
					{
						if (nameHashCode <= 7054088)
						{
							if (nameHashCode == 7011901)
							{
								goto IL_2FB1;
							}
							if (nameHashCode != 7054088)
							{
								return false;
							}
						}
						else
						{
							if (nameHashCode == 7443301)
							{
								goto IL_32E6;
							}
							if (nameHashCode != 7513474)
							{
								return false;
							}
							goto IL_26C9;
						}
					}
					else if (nameHashCode <= 7639357)
					{
						if (nameHashCode == 7598483)
						{
							goto IL_288C;
						}
						if (nameHashCode != 7639357)
						{
							return false;
						}
						goto IL_2FB1;
					}
					else if (nameHashCode != 7681544)
					{
						if (nameHashCode != 9133802)
						{
							return false;
						}
						goto IL_2E67;
					}
					this.m_monoSpacing = 0f;
					return true;
					IL_2FB1:
					this.m_marginLeft = 0f;
					this.m_marginRight = 0f;
					return true;
				}
				if (nameHashCode <= 15115642)
				{
					if (nameHashCode <= 11642281)
					{
						if (nameHashCode != 10723418)
						{
							if (nameHashCode != 11642281)
							{
								return false;
							}
							goto IL_1609;
						}
					}
					else
					{
						if (nameHashCode == 13526026)
						{
							goto IL_2E67;
						}
						if (nameHashCode != 15115642)
						{
							return false;
						}
					}
					this.tag_NoParsing = true;
					return true;
				}
				if (nameHashCode > 47840323)
				{
					if (nameHashCode != 50348802)
					{
						if (nameHashCode == 52232547)
						{
							goto IL_2E78;
						}
						if (nameHashCode != 54741026)
						{
							return false;
						}
					}
					this.m_baselineOffset = 0f;
					return true;
				}
				if (nameHashCode != 16034505)
				{
					if (nameHashCode != 47840323)
					{
						return false;
					}
					goto IL_2E78;
				}
				IL_1609:
				num10 = this.ConvertToFloat(this.m_htmlTag, this.m_xmlAttribute[0].valueStartIndex, this.m_xmlAttribute[0].valueLength, this.m_xmlAttribute[0].valueDecimalIndex);
				if (num10 == -9999f || num10 == 0f)
				{
					return false;
				}
				switch (tagUnits)
				{
				case TagUnits.Pixels:
					this.m_baselineOffset = num10;
					return true;
				case TagUnits.FontUnits:
					this.m_baselineOffset = num10 * this.m_fontScale * this.m_fontAsset.fontInfo.Ascender;
					return true;
				case TagUnits.Percentage:
					return false;
				default:
					return false;
				}
				IL_2E67:
				this.m_style |= FontStyles.UpperCase;
				return true;
				IL_26C9:
				this.m_cSpacing = 0f;
				return true;
				IL_288C:
				this.tag_Indent = this.m_indentStack.Remove();
				return true;
				IL_32E6:
				if (this.m_isParsingText)
				{
					Debug.Log("Action ID: [" + this.m_actionStack.CurrentItem().ToString() + "] Last character index: " + (this.m_characterCount - 1).ToString());
				}
				this.m_actionStack.Remove();
				return true;
			}
			if (nameHashCode <= 4556)
			{
				if (nameHashCode > 66)
				{
					if (nameHashCode <= 395)
					{
						if (nameHashCode <= 98)
						{
							if (nameHashCode <= 83)
							{
								if (nameHashCode != 73)
								{
									if (nameHashCode != 83)
									{
										return false;
									}
									goto IL_1111;
								}
							}
							else
							{
								if (nameHashCode == 85)
								{
									goto IL_1140;
								}
								if (nameHashCode != 98)
								{
									return false;
								}
								goto IL_1098;
							}
						}
						else if (nameHashCode <= 115)
						{
							if (nameHashCode != 105)
							{
								if (nameHashCode != 115)
								{
									return false;
								}
								goto IL_1111;
							}
						}
						else
						{
							if (nameHashCode == 117)
							{
								goto IL_1140;
							}
							if (nameHashCode != 395)
							{
								return false;
							}
							goto IL_10C3;
						}
						this.m_style |= FontStyles.Italic;
						return true;
						IL_1111:
						this.m_style |= FontStyles.Strikethrough;
						return true;
						IL_1140:
						this.m_style |= FontStyles.Underline;
						return true;
					}
					if (nameHashCode <= 426)
					{
						if (nameHashCode <= 412)
						{
							if (nameHashCode != 402)
							{
								if (nameHashCode != 412)
								{
									return false;
								}
								goto IL_1122;
							}
						}
						else
						{
							if (nameHashCode == 414)
							{
								goto IL_1150;
							}
							if (nameHashCode != 426)
							{
								return false;
							}
							return true;
						}
					}
					else if (nameHashCode <= 434)
					{
						if (nameHashCode == 427)
						{
							goto IL_10C3;
						}
						if (nameHashCode != 434)
						{
							return false;
						}
					}
					else
					{
						if (nameHashCode == 444)
						{
							goto IL_1122;
						}
						if (nameHashCode == 446)
						{
							goto IL_1150;
						}
						if (nameHashCode != 4556)
						{
							return false;
						}
						goto IL_154E;
					}
					this.m_style &= (FontStyles)(-3);
					return true;
					IL_1122:
					if ((this.m_fontStyle & FontStyles.Strikethrough) != FontStyles.Strikethrough)
					{
						this.m_style &= (FontStyles)(-65);
					}
					return true;
					IL_1150:
					if ((this.m_fontStyle & FontStyles.Underline) != FontStyles.Underline)
					{
						this.m_style &= (FontStyles)(-5);
					}
					return true;
					IL_10C3:
					if ((this.m_fontStyle & FontStyles.Bold) != FontStyles.Bold)
					{
						this.m_style &= (FontStyles)(-2);
						this.m_fontWeightInternal = this.m_fontWeightStack.Remove();
					}
					return true;
				}
				if (nameHashCode <= -1616441709)
				{
					if (nameHashCode <= -1831660941)
					{
						if (nameHashCode <= -1883544150)
						{
							if (nameHashCode == -1885698441)
							{
								goto IL_151F;
							}
							if (nameHashCode != -1883544150)
							{
								return false;
							}
						}
						else
						{
							if (nameHashCode == -1847322671)
							{
								goto IL_2E9A;
							}
							if (nameHashCode != -1831660941)
							{
								return false;
							}
							goto IL_2E78;
						}
					}
					else if (nameHashCode <= -1668324918)
					{
						if (nameHashCode == -1690034531)
						{
							goto IL_30C3;
						}
						if (nameHashCode != -1668324918)
						{
							return false;
						}
					}
					else
					{
						if (nameHashCode == -1632103439)
						{
							goto IL_2E9A;
						}
						if (nameHashCode != -1616441709)
						{
							return false;
						}
						goto IL_2E78;
					}
					this.m_style &= (FontStyles)(-9);
					return true;
					IL_2E9A:
					this.m_style &= (FontStyles)(-33);
					return true;
				}
				if (nameHashCode <= -842656867)
				{
					if (nameHashCode <= -855002522)
					{
						if (nameHashCode != -884817987)
						{
							if (nameHashCode != -855002522)
							{
								return false;
							}
							goto IL_2FC9;
						}
					}
					else
					{
						if (nameHashCode == -842693512)
						{
							goto IL_31BD;
						}
						if (nameHashCode != -842656867)
						{
							return false;
						}
						goto IL_289F;
					}
				}
				else if (nameHashCode <= -445537194)
				{
					if (nameHashCode == -445573839)
					{
						goto IL_3280;
					}
					if (nameHashCode != -445537194)
					{
						return false;
					}
					goto IL_2977;
				}
				else
				{
					if (nameHashCode == -330774850)
					{
						goto IL_139E;
					}
					if (nameHashCode != 66)
					{
						return false;
					}
					goto IL_1098;
				}
				IL_30C3:
				num10 = this.ConvertToFloat(this.m_htmlTag, this.m_xmlAttribute[0].valueStartIndex, this.m_xmlAttribute[0].valueLength, this.m_xmlAttribute[0].valueDecimalIndex);
				if (num10 == -9999f || num10 == 0f)
				{
					return false;
				}
				this.m_marginRight = num10;
				switch (tagUnits)
				{
				case TagUnits.FontUnits:
					this.m_marginRight *= this.m_fontScale * this.m_fontAsset.fontInfo.TabWidth / (float)this.m_fontAsset.tabSize;
					break;
				case TagUnits.Percentage:
					this.m_marginRight = (this.m_marginWidth - ((this.m_width != -1f) ? this.m_width : 0f)) * this.m_marginRight / 100f;
					break;
				}
				this.m_marginRight = ((this.m_marginRight >= 0f) ? this.m_marginRight : 0f);
				return true;
				IL_1098:
				this.m_style |= FontStyles.Bold;
				this.m_fontWeightInternal = 700;
				this.m_fontWeightStack.Add(700);
				return true;
			}
			if (nameHashCode <= 32745)
			{
				if (nameHashCode <= 20863)
				{
					if (nameHashCode <= 6552)
					{
						if (nameHashCode <= 4742)
						{
							if (nameHashCode != 4728)
							{
								if (nameHashCode != 4742)
								{
									return false;
								}
								goto IL_1285;
							}
						}
						else
						{
							if (nameHashCode == 6380)
							{
								goto IL_154E;
							}
							if (nameHashCode != 6552)
							{
								return false;
							}
						}
						this.m_fontScaleMultiplier = ((this.m_currentFontAsset.fontInfo.SubSize > 0f) ? this.m_currentFontAsset.fontInfo.SubSize : 1f);
						this.m_baselineOffset = this.m_currentFontAsset.fontInfo.SubscriptOffset * this.m_fontScale * this.m_fontScaleMultiplier;
						this.m_style |= FontStyles.Subscript;
						return true;
					}
					if (nameHashCode <= 20677)
					{
						if (nameHashCode != 6566)
						{
							if (nameHashCode != 20677)
							{
								return false;
							}
							goto IL_1600;
						}
					}
					else
					{
						if (nameHashCode == 20849)
						{
							goto IL_11D8;
						}
						if (nameHashCode != 20863)
						{
							return false;
						}
						goto IL_12F1;
					}
					IL_1285:
					this.m_fontScaleMultiplier = ((this.m_currentFontAsset.fontInfo.SubSize > 0f) ? this.m_currentFontAsset.fontInfo.SubSize : 1f);
					this.m_baselineOffset = this.m_currentFontAsset.fontInfo.SuperscriptOffset * this.m_fontScale * this.m_fontScaleMultiplier;
					this.m_style |= FontStyles.Superscript;
					return true;
				}
				if (nameHashCode <= 28511)
				{
					if (nameHashCode <= 22673)
					{
						if (nameHashCode == 22501)
						{
							goto IL_1600;
						}
						if (nameHashCode != 22673)
						{
							return false;
						}
					}
					else
					{
						if (nameHashCode == 22687)
						{
							goto IL_12F1;
						}
						if (nameHashCode != 28511)
						{
							return false;
						}
						goto IL_19D9;
					}
				}
				else if (nameHashCode <= 31169)
				{
					if (nameHashCode == 30266)
					{
						goto IL_2050;
					}
					if (nameHashCode != 31169)
					{
						return false;
					}
					goto IL_16F3;
				}
				else
				{
					if (nameHashCode == 31191)
					{
						goto IL_16AF;
					}
					if (nameHashCode != 32745)
					{
						return false;
					}
					goto IL_1705;
				}
				IL_11D8:
				if ((this.m_style & FontStyles.Subscript) == FontStyles.Subscript)
				{
					if ((this.m_style & FontStyles.Superscript) == FontStyles.Superscript)
					{
						this.m_fontScaleMultiplier = ((this.m_currentFontAsset.fontInfo.SubSize > 0f) ? this.m_currentFontAsset.fontInfo.SubSize : 1f);
						this.m_baselineOffset = this.m_currentFontAsset.fontInfo.SuperscriptOffset * this.m_fontScale * this.m_fontScaleMultiplier;
					}
					else
					{
						this.m_baselineOffset = 0f;
						this.m_fontScaleMultiplier = 1f;
					}
					this.m_style &= (FontStyles)(-257);
				}
				return true;
				IL_12F1:
				if ((this.m_style & FontStyles.Superscript) == FontStyles.Superscript)
				{
					if ((this.m_style & FontStyles.Subscript) == FontStyles.Subscript)
					{
						this.m_fontScaleMultiplier = ((this.m_currentFontAsset.fontInfo.SubSize > 0f) ? this.m_currentFontAsset.fontInfo.SubSize : 1f);
						this.m_baselineOffset = this.m_currentFontAsset.fontInfo.SubscriptOffset * this.m_fontScale * this.m_fontScaleMultiplier;
					}
					else
					{
						this.m_baselineOffset = 0f;
						this.m_fontScaleMultiplier = 1f;
					}
					this.m_style &= (FontStyles)(-129);
				}
				return true;
				IL_1600:
				this.m_isIgnoringAlignment = false;
				return true;
			}
			if (nameHashCode > 144016)
			{
				if (nameHashCode <= 156816)
				{
					if (nameHashCode <= 154158)
					{
						if (nameHashCode != 145592)
						{
							if (nameHashCode != 154158)
							{
								return false;
							}
							goto IL_1CB8;
						}
					}
					else
					{
						if (nameHashCode == 155913)
						{
							goto IL_217F;
						}
						if (nameHashCode != 156816)
						{
							return false;
						}
						goto IL_16FC;
					}
				}
				else if (nameHashCode <= 186285)
				{
					if (nameHashCode != 158392)
					{
						if (nameHashCode != 186285)
						{
							return false;
						}
						goto IL_21E3;
					}
				}
				else
				{
					if (nameHashCode == 186622)
					{
						goto IL_2008;
					}
					if (nameHashCode == 192323)
					{
						goto IL_23DF;
					}
					if (nameHashCode != 230446)
					{
						return false;
					}
					goto IL_1F54;
				}
				this.m_currentFontSize = this.m_sizeStack.Remove();
				this.m_fontScale = this.m_currentFontSize / this.m_currentFontAsset.fontInfo.PointSize * this.m_currentFontAsset.fontInfo.Scale * (this.m_isOrthographic ? 1f : 0.1f);
				return true;
			}
			if (nameHashCode <= 43991)
			{
				if (nameHashCode <= 43066)
				{
					if (nameHashCode == 41311)
					{
						goto IL_19D9;
					}
					if (nameHashCode != 43066)
					{
						return false;
					}
					goto IL_2050;
				}
				else
				{
					if (nameHashCode == 43969)
					{
						goto IL_16F3;
					}
					if (nameHashCode != 43991)
					{
						return false;
					}
					goto IL_16AF;
				}
			}
			else if (nameHashCode <= 141358)
			{
				if (nameHashCode == 45545)
				{
					goto IL_1705;
				}
				if (nameHashCode != 141358)
				{
					return false;
				}
				goto IL_1CB8;
			}
			else
			{
				if (nameHashCode == 143113)
				{
					goto IL_217F;
				}
				if (nameHashCode != 144016)
				{
					return false;
				}
			}
			IL_16FC:
			this.m_isNonBreakingSpace = false;
			return true;
			IL_1CB8:
			MaterialReference materialReference2 = this.m_materialReferenceStack.Remove();
			this.m_currentFontAsset = materialReference2.fontAsset;
			this.m_currentMaterial = materialReference2.material;
			this.m_currentMaterialIndex = materialReference2.index;
			this.m_fontScale = this.m_currentFontSize / this.m_currentFontAsset.fontInfo.PointSize * this.m_currentFontAsset.fontInfo.Scale * (this.m_isOrthographic ? 1f : 0.1f);
			return true;
			IL_217F:
			if (this.m_isParsingText)
			{
				this.m_textInfo.linkInfo[this.m_textInfo.linkCount].linkTextLength = this.m_characterCount - this.m_textInfo.linkInfo[this.m_textInfo.linkCount].linkTextfirstCharacterIndex;
				this.m_textInfo.linkCount++;
			}
			return true;
			IL_16AF:
			if (this.m_overflowMode == TextOverflowModes.Page)
			{
				this.m_xAdvance = 0f + this.tag_LineIndent + this.tag_Indent;
				this.m_lineOffset = 0f;
				this.m_pageNumber++;
				this.m_isNewPage = true;
			}
			return true;
			IL_16F3:
			this.m_isNonBreakingSpace = true;
			return true;
			IL_1705:
			num10 = this.ConvertToFloat(this.m_htmlTag, this.m_xmlAttribute[0].valueStartIndex, this.m_xmlAttribute[0].valueLength, this.m_xmlAttribute[0].valueDecimalIndex);
			if (num10 == -9999f || num10 == 0f)
			{
				return false;
			}
			switch (tagUnits)
			{
			case TagUnits.Pixels:
				if (this.m_htmlTag[5] == '+')
				{
					this.m_currentFontSize = this.m_fontSize + num10;
					this.m_sizeStack.Add(this.m_currentFontSize);
					this.m_fontScale = this.m_currentFontSize / this.m_currentFontAsset.fontInfo.PointSize * this.m_currentFontAsset.fontInfo.Scale * (this.m_isOrthographic ? 1f : 0.1f);
					return true;
				}
				if (this.m_htmlTag[5] == '-')
				{
					this.m_currentFontSize = this.m_fontSize + num10;
					this.m_sizeStack.Add(this.m_currentFontSize);
					this.m_fontScale = this.m_currentFontSize / this.m_currentFontAsset.fontInfo.PointSize * this.m_currentFontAsset.fontInfo.Scale * (this.m_isOrthographic ? 1f : 0.1f);
					return true;
				}
				this.m_currentFontSize = num10;
				this.m_sizeStack.Add(this.m_currentFontSize);
				this.m_fontScale = this.m_currentFontSize / this.m_currentFontAsset.fontInfo.PointSize * this.m_currentFontAsset.fontInfo.Scale * (this.m_isOrthographic ? 1f : 0.1f);
				return true;
			case TagUnits.FontUnits:
				this.m_currentFontSize = this.m_fontSize * num10;
				this.m_sizeStack.Add(this.m_currentFontSize);
				this.m_fontScale = this.m_currentFontSize / this.m_currentFontAsset.fontInfo.PointSize * this.m_currentFontAsset.fontInfo.Scale * (this.m_isOrthographic ? 1f : 0.1f);
				return true;
			case TagUnits.Percentage:
				this.m_currentFontSize = this.m_fontSize * num10 / 100f;
				this.m_sizeStack.Add(this.m_currentFontSize);
				this.m_fontScale = this.m_currentFontSize / this.m_currentFontAsset.fontInfo.PointSize * this.m_currentFontAsset.fontInfo.Scale * (this.m_isOrthographic ? 1f : 0.1f);
				return true;
			default:
				return false;
			}
			IL_19D9:
			int valueHashCode3 = this.m_xmlAttribute[0].valueHashCode;
			int nameHashCode2 = this.m_xmlAttribute[1].nameHashCode;
			num13 = this.m_xmlAttribute[1].valueHashCode;
			if (valueHashCode3 == 764638571 || valueHashCode3 == 523367755)
			{
				this.m_currentFontAsset = this.m_materialReferences[0].fontAsset;
				this.m_currentMaterial = this.m_materialReferences[0].material;
				this.m_currentMaterialIndex = 0;
				this.m_fontScale = this.m_currentFontSize / this.m_currentFontAsset.fontInfo.PointSize * this.m_currentFontAsset.fontInfo.Scale * (this.m_isOrthographic ? 1f : 0.1f);
				this.m_materialReferenceStack.Add(this.m_materialReferences[0]);
				return true;
			}
			TMP_FontAsset tmp_FontAsset;
			if (!MaterialReferenceManager.TryGetFontAsset(valueHashCode3, out tmp_FontAsset))
			{
				tmp_FontAsset = Resources.Load<TMP_FontAsset>(TMP_Settings.defaultFontAssetPath + new string(this.m_htmlTag, this.m_xmlAttribute[0].valueStartIndex, this.m_xmlAttribute[0].valueLength));
				if (tmp_FontAsset == null)
				{
					return false;
				}
				MaterialReferenceManager.AddFontAsset(tmp_FontAsset);
			}
			if (nameHashCode2 == 0 && num13 == 0)
			{
				this.m_currentMaterial = tmp_FontAsset.material;
				this.m_currentMaterialIndex = MaterialReference.AddMaterialReference(this.m_currentMaterial, tmp_FontAsset, this.m_materialReferences, this.m_materialReferenceIndexLookup);
				this.m_materialReferenceStack.Add(this.m_materialReferences[this.m_currentMaterialIndex]);
			}
			else
			{
				if (nameHashCode2 != 103415287 && nameHashCode2 != 72669687)
				{
					return false;
				}
				Material material;
				if (MaterialReferenceManager.TryGetMaterial(num13, out material))
				{
					this.m_currentMaterial = material;
					this.m_currentMaterialIndex = MaterialReference.AddMaterialReference(this.m_currentMaterial, tmp_FontAsset, this.m_materialReferences, this.m_materialReferenceIndexLookup);
					this.m_materialReferenceStack.Add(this.m_materialReferences[this.m_currentMaterialIndex]);
				}
				else
				{
					material = Resources.Load<Material>(TMP_Settings.defaultFontAssetPath + new string(this.m_htmlTag, this.m_xmlAttribute[1].valueStartIndex, this.m_xmlAttribute[1].valueLength));
					if (material == null)
					{
						return false;
					}
					MaterialReferenceManager.AddFontMaterial(num13, material);
					this.m_currentMaterial = material;
					this.m_currentMaterialIndex = MaterialReference.AddMaterialReference(this.m_currentMaterial, tmp_FontAsset, this.m_materialReferences, this.m_materialReferenceIndexLookup);
					this.m_materialReferenceStack.Add(this.m_materialReferences[this.m_currentMaterialIndex]);
				}
			}
			this.m_currentFontAsset = tmp_FontAsset;
			this.m_fontScale = this.m_currentFontSize / this.m_currentFontAsset.fontInfo.PointSize * this.m_currentFontAsset.fontInfo.Scale * (this.m_isOrthographic ? 1f : 0.1f);
			return true;
			IL_2050:
			if (this.m_isParsingText)
			{
				int linkCount = this.m_textInfo.linkCount;
				if (linkCount + 1 > this.m_textInfo.linkInfo.Length)
				{
					TMP_TextInfo.Resize<TMP_LinkInfo>(ref this.m_textInfo.linkInfo, linkCount + 1);
				}
				this.m_textInfo.linkInfo[linkCount].textComponent = this;
				this.m_textInfo.linkInfo[linkCount].hashCode = this.m_xmlAttribute[0].valueHashCode;
				this.m_textInfo.linkInfo[linkCount].linkTextfirstCharacterIndex = this.m_characterCount;
				this.m_textInfo.linkInfo[linkCount].linkIdFirstCharacterIndex = startIndex + this.m_xmlAttribute[0].valueStartIndex;
				this.m_textInfo.linkInfo[linkCount].linkIdLength = this.m_xmlAttribute[0].valueLength;
				this.m_textInfo.linkInfo[linkCount].SetLinkID(this.m_htmlTag, this.m_xmlAttribute[0].valueStartIndex, this.m_xmlAttribute[0].valueLength);
			}
			return true;
			IL_154E:
			num10 = this.ConvertToFloat(this.m_htmlTag, this.m_xmlAttribute[0].valueStartIndex, this.m_xmlAttribute[0].valueLength, this.m_xmlAttribute[0].valueDecimalIndex);
			if (num10 == -9999f)
			{
				return false;
			}
			switch (tagUnits)
			{
			case TagUnits.Pixels:
				this.m_xAdvance = num10;
				return true;
			case TagUnits.FontUnits:
				this.m_xAdvance = num10 * this.m_fontScale * this.m_fontAsset.fontInfo.TabWidth / (float)this.m_fontAsset.tabSize;
				return true;
			case TagUnits.Percentage:
				this.m_xAdvance = this.m_marginWidth * num10 / 100f;
				return true;
			default:
				return false;
			}
			IL_139E:
			num10 = this.ConvertToFloat(this.m_htmlTag, this.m_xmlAttribute[0].valueStartIndex, this.m_xmlAttribute[0].valueLength, this.m_xmlAttribute[0].valueDecimalIndex);
			if (num10 == -9999f || num10 == 0f)
			{
				return false;
			}
			if ((this.m_fontStyle & FontStyles.Bold) == FontStyles.Bold)
			{
				return true;
			}
			this.m_style &= (FontStyles)(-2);
			int num14 = (int)num10;
			if (num14 <= 400)
			{
				if (num14 <= 200)
				{
					if (num14 != 100)
					{
						if (num14 == 200)
						{
							this.m_fontWeightInternal = 200;
						}
					}
					else
					{
						this.m_fontWeightInternal = 100;
					}
				}
				else if (num14 != 300)
				{
					if (num14 == 400)
					{
						this.m_fontWeightInternal = 400;
					}
				}
				else
				{
					this.m_fontWeightInternal = 300;
				}
			}
			else if (num14 <= 600)
			{
				if (num14 != 500)
				{
					if (num14 == 600)
					{
						this.m_fontWeightInternal = 600;
					}
				}
				else
				{
					this.m_fontWeightInternal = 500;
				}
			}
			else if (num14 != 700)
			{
				if (num14 != 800)
				{
					if (num14 == 900)
					{
						this.m_fontWeightInternal = 900;
					}
				}
				else
				{
					this.m_fontWeightInternal = 800;
				}
			}
			else
			{
				this.m_fontWeightInternal = 700;
				this.m_style |= FontStyles.Bold;
			}
			this.m_fontWeightStack.Add(this.m_fontWeightInternal);
			return true;
			IL_151F:
			this.m_fontWeightInternal = this.m_fontWeightStack.Remove();
			if (this.m_fontWeightInternal == 400)
			{
				this.m_style &= (FontStyles)(-2);
			}
			return true;
			IL_1F54:
			num10 = this.ConvertToFloat(this.m_htmlTag, this.m_xmlAttribute[0].valueStartIndex, this.m_xmlAttribute[0].valueLength, this.m_xmlAttribute[0].valueDecimalIndex);
			if (num10 == -9999f || num10 == 0f)
			{
				return false;
			}
			switch (tagUnits)
			{
			case TagUnits.Pixels:
				this.m_xAdvance += num10;
				return true;
			case TagUnits.FontUnits:
				this.m_xAdvance += num10 * this.m_fontScale * this.m_fontAsset.fontInfo.TabWidth / (float)this.m_fontAsset.tabSize;
				return true;
			case TagUnits.Percentage:
				return false;
			default:
				return false;
			}
			IL_2008:
			if (this.m_xmlAttribute[0].valueLength != 3)
			{
				return false;
			}
			this.m_htmlColor.a = (byte)(this.HexToInt(this.m_htmlTag[7]) * 16 + this.HexToInt(this.m_htmlTag[8]));
			return true;
			IL_21E3:
			num14 = this.m_xmlAttribute[0].valueHashCode;
			if (num14 <= -458210101)
			{
				if (num14 == -523808257)
				{
					this.m_lineJustification = TextAlignmentOptions.Justified;
					return true;
				}
				if (num14 == -458210101)
				{
					this.m_lineJustification = TextAlignmentOptions.Center;
					return true;
				}
			}
			else
			{
				if (num14 == 3774683)
				{
					this.m_lineJustification = TextAlignmentOptions.Left;
					return true;
				}
				if (num14 == 136703040)
				{
					this.m_lineJustification = TextAlignmentOptions.Right;
					return true;
				}
			}
			return false;
			IL_23DF:
			if (this.m_htmlTag[6] == '#' && num == 13)
			{
				this.m_htmlColor = this.HexCharsToColor(this.m_htmlTag, num);
				this.m_colorStack.Add(this.m_htmlColor);
				return true;
			}
			if (this.m_htmlTag[6] == '#' && num == 15)
			{
				this.m_htmlColor = this.HexCharsToColor(this.m_htmlTag, num);
				this.m_colorStack.Add(this.m_htmlColor);
				return true;
			}
			num14 = this.m_xmlAttribute[0].valueHashCode;
			if (num14 <= 26556144)
			{
				if (num14 <= 125395)
				{
					if (num14 == -36881330)
					{
						this.m_htmlColor = new Color32(160, 32, 240, byte.MaxValue);
						this.m_colorStack.Add(this.m_htmlColor);
						return true;
					}
					if (num14 == 125395)
					{
						this.m_htmlColor = Color.red;
						this.m_colorStack.Add(this.m_htmlColor);
						return true;
					}
				}
				else
				{
					if (num14 == 3573310)
					{
						this.m_htmlColor = Color.blue;
						this.m_colorStack.Add(this.m_htmlColor);
						return true;
					}
					if (num14 == 26556144)
					{
						this.m_htmlColor = new Color32(byte.MaxValue, 128, 0, byte.MaxValue);
						this.m_colorStack.Add(this.m_htmlColor);
						return true;
					}
				}
			}
			else if (num14 <= 121463835)
			{
				if (num14 == 117905991)
				{
					this.m_htmlColor = Color.black;
					this.m_colorStack.Add(this.m_htmlColor);
					return true;
				}
				if (num14 == 121463835)
				{
					this.m_htmlColor = Color.green;
					this.m_colorStack.Add(this.m_htmlColor);
					return true;
				}
			}
			else
			{
				if (num14 == 140357351)
				{
					this.m_htmlColor = Color.white;
					this.m_colorStack.Add(this.m_htmlColor);
					return true;
				}
				if (num14 == 554054276)
				{
					this.m_htmlColor = Color.yellow;
					this.m_colorStack.Add(this.m_htmlColor);
					return true;
				}
			}
			return false;
			IL_289F:
			num10 = this.ConvertToFloat(this.m_htmlTag, this.m_xmlAttribute[0].valueStartIndex, this.m_xmlAttribute[0].valueLength, this.m_xmlAttribute[0].valueDecimalIndex);
			if (num10 == -9999f || num10 == 0f)
			{
				return false;
			}
			switch (tagUnits)
			{
			case TagUnits.Pixels:
				this.tag_LineIndent = num10;
				break;
			case TagUnits.FontUnits:
				this.tag_LineIndent = num10;
				this.tag_LineIndent *= this.m_fontScale * this.m_fontAsset.fontInfo.TabWidth / (float)this.m_fontAsset.tabSize;
				break;
			case TagUnits.Percentage:
				this.tag_LineIndent = this.m_marginWidth * num10 / 100f;
				break;
			}
			this.m_xAdvance += this.tag_LineIndent;
			return true;
			IL_2977:
			this.tag_LineIndent = 0f;
			return true;
			IL_2E78:
			this.m_style &= (FontStyles)(-17);
			return true;
			IL_2FC9:
			num10 = this.ConvertToFloat(this.m_htmlTag, this.m_xmlAttribute[0].valueStartIndex, this.m_xmlAttribute[0].valueLength, this.m_xmlAttribute[0].valueDecimalIndex);
			if (num10 == -9999f || num10 == 0f)
			{
				return false;
			}
			this.m_marginLeft = num10;
			switch (tagUnits)
			{
			case TagUnits.FontUnits:
				this.m_marginLeft *= this.m_fontScale * this.m_fontAsset.fontInfo.TabWidth / (float)this.m_fontAsset.tabSize;
				break;
			case TagUnits.Percentage:
				this.m_marginLeft = (this.m_marginWidth - ((this.m_width != -1f) ? this.m_width : 0f)) * this.m_marginLeft / 100f;
				break;
			}
			this.m_marginLeft = ((this.m_marginLeft >= 0f) ? this.m_marginLeft : 0f);
			return true;
			IL_31BD:
			num10 = this.ConvertToFloat(this.m_htmlTag, this.m_xmlAttribute[0].valueStartIndex, this.m_xmlAttribute[0].valueLength, this.m_xmlAttribute[0].valueDecimalIndex);
			if (num10 == -9999f || num10 == 0f)
			{
				return false;
			}
			this.m_lineHeight = num10;
			switch (tagUnits)
			{
			case TagUnits.FontUnits:
				this.m_lineHeight *= this.m_fontAsset.fontInfo.LineHeight * this.m_fontScale;
				break;
			case TagUnits.Percentage:
				this.m_lineHeight = this.m_fontAsset.fontInfo.LineHeight * this.m_lineHeight / 100f * this.m_fontScale;
				break;
			}
			return true;
			IL_3280:
			this.m_lineHeight = 0f;
			return true;
		}

		// Token: 0x0400196E RID: 6510
		[SerializeField]
		protected string m_text;

		// Token: 0x0400196F RID: 6511
		[SerializeField]
		protected bool m_isRightToLeft;

		// Token: 0x04001970 RID: 6512
		[SerializeField]
		protected TMP_FontAsset m_fontAsset;

		// Token: 0x04001971 RID: 6513
		protected TMP_FontAsset m_currentFontAsset;

		// Token: 0x04001972 RID: 6514
		protected bool m_isSDFShader;

		// Token: 0x04001973 RID: 6515
		[SerializeField]
		protected Material m_sharedMaterial;

		// Token: 0x04001974 RID: 6516
		protected Material m_currentMaterial;

		// Token: 0x04001975 RID: 6517
		protected MaterialReference[] m_materialReferences = new MaterialReference[32];

		// Token: 0x04001976 RID: 6518
		protected Dictionary<int, int> m_materialReferenceIndexLookup = new Dictionary<int, int>();

		// Token: 0x04001977 RID: 6519
		protected TMP_XmlTagStack<MaterialReference> m_materialReferenceStack = new TMP_XmlTagStack<MaterialReference>(new MaterialReference[16]);

		// Token: 0x04001978 RID: 6520
		protected int m_currentMaterialIndex;

		// Token: 0x04001979 RID: 6521
		[SerializeField]
		protected Material[] m_fontSharedMaterials;

		// Token: 0x0400197A RID: 6522
		[SerializeField]
		protected Material m_fontMaterial;

		// Token: 0x0400197B RID: 6523
		[SerializeField]
		protected Material[] m_fontMaterials;

		// Token: 0x0400197C RID: 6524
		protected bool m_isMaterialDirty;

		// Token: 0x0400197D RID: 6525
		[FormerlySerializedAs("m_fontColor")]
		[SerializeField]
		protected Color32 m_fontColor32 = Color.white;

		// Token: 0x0400197E RID: 6526
		[SerializeField]
		protected Color m_fontColor = Color.white;

		// Token: 0x0400197F RID: 6527
		protected static Color32 s_colorWhite = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

		// Token: 0x04001980 RID: 6528
		[SerializeField]
		protected bool m_enableVertexGradient;

		// Token: 0x04001981 RID: 6529
		[SerializeField]
		protected VertexGradient m_fontColorGradient = new VertexGradient(Color.white);

		// Token: 0x04001982 RID: 6530
		[SerializeField]
		protected TMP_ColorGradient m_fontColorGradientPreset;

		// Token: 0x04001983 RID: 6531
		protected TMP_SpriteAsset m_spriteAsset;

		// Token: 0x04001984 RID: 6532
		[SerializeField]
		protected bool m_tintAllSprites;

		// Token: 0x04001985 RID: 6533
		protected bool m_tintSprite;

		// Token: 0x04001986 RID: 6534
		protected Color32 m_spriteColor;

		// Token: 0x04001987 RID: 6535
		[SerializeField]
		protected bool m_overrideHtmlColors;

		// Token: 0x04001988 RID: 6536
		[SerializeField]
		protected Color32 m_faceColor = Color.white;

		// Token: 0x04001989 RID: 6537
		[SerializeField]
		protected Color32 m_outlineColor = Color.black;

		// Token: 0x0400198A RID: 6538
		protected float m_outlineWidth;

		// Token: 0x0400198B RID: 6539
		[SerializeField]
		protected float m_fontSize = 36f;

		// Token: 0x0400198C RID: 6540
		protected float m_currentFontSize;

		// Token: 0x0400198D RID: 6541
		[SerializeField]
		protected float m_fontSizeBase = 36f;

		// Token: 0x0400198E RID: 6542
		protected TMP_XmlTagStack<float> m_sizeStack = new TMP_XmlTagStack<float>(new float[16]);

		// Token: 0x0400198F RID: 6543
		[SerializeField]
		protected int m_fontWeight = 400;

		// Token: 0x04001990 RID: 6544
		protected int m_fontWeightInternal;

		// Token: 0x04001991 RID: 6545
		protected TMP_XmlTagStack<int> m_fontWeightStack = new TMP_XmlTagStack<int>(new int[16]);

		// Token: 0x04001992 RID: 6546
		[SerializeField]
		protected bool m_enableAutoSizing;

		// Token: 0x04001993 RID: 6547
		protected float m_maxFontSize;

		// Token: 0x04001994 RID: 6548
		protected float m_minFontSize;

		// Token: 0x04001995 RID: 6549
		[SerializeField]
		protected float m_fontSizeMin;

		// Token: 0x04001996 RID: 6550
		[SerializeField]
		protected float m_fontSizeMax;

		// Token: 0x04001997 RID: 6551
		[SerializeField]
		protected FontStyles m_fontStyle;

		// Token: 0x04001998 RID: 6552
		protected FontStyles m_style;

		// Token: 0x04001999 RID: 6553
		protected bool m_isUsingBold;

		// Token: 0x0400199A RID: 6554
		[SerializeField]
		[FormerlySerializedAs("m_lineJustification")]
		protected TextAlignmentOptions m_textAlignment;

		// Token: 0x0400199B RID: 6555
		protected TextAlignmentOptions m_lineJustification;

		// Token: 0x0400199C RID: 6556
		protected Vector3[] m_textContainerLocalCorners = new Vector3[4];

		// Token: 0x0400199D RID: 6557
		[SerializeField]
		protected float m_characterSpacing;

		// Token: 0x0400199E RID: 6558
		protected float m_cSpacing;

		// Token: 0x0400199F RID: 6559
		protected float m_monoSpacing;

		// Token: 0x040019A0 RID: 6560
		[SerializeField]
		protected float m_lineSpacing;

		// Token: 0x040019A1 RID: 6561
		protected float m_lineSpacingDelta;

		// Token: 0x040019A2 RID: 6562
		protected float m_lineHeight;

		// Token: 0x040019A3 RID: 6563
		[SerializeField]
		protected float m_lineSpacingMax;

		// Token: 0x040019A4 RID: 6564
		[SerializeField]
		protected float m_paragraphSpacing;

		// Token: 0x040019A5 RID: 6565
		[SerializeField]
		protected float m_charWidthMaxAdj;

		// Token: 0x040019A6 RID: 6566
		protected float m_charWidthAdjDelta;

		// Token: 0x040019A7 RID: 6567
		[SerializeField]
		protected bool m_enableWordWrapping;

		// Token: 0x040019A8 RID: 6568
		protected bool m_isCharacterWrappingEnabled;

		// Token: 0x040019A9 RID: 6569
		protected bool m_isNonBreakingSpace;

		// Token: 0x040019AA RID: 6570
		protected bool m_isIgnoringAlignment;

		// Token: 0x040019AB RID: 6571
		[SerializeField]
		protected float m_wordWrappingRatios = 0.4f;

		// Token: 0x040019AC RID: 6572
		[SerializeField]
		protected bool m_enableAdaptiveJustification;

		// Token: 0x040019AD RID: 6573
		protected float m_adaptiveJustificationThreshold = 10f;

		// Token: 0x040019AE RID: 6574
		[SerializeField]
		protected TextOverflowModes m_overflowMode;

		// Token: 0x040019AF RID: 6575
		protected bool m_isTextTruncated;

		// Token: 0x040019B0 RID: 6576
		[SerializeField]
		protected bool m_enableKerning;

		// Token: 0x040019B1 RID: 6577
		[SerializeField]
		protected bool m_enableExtraPadding;

		// Token: 0x040019B2 RID: 6578
		[SerializeField]
		protected bool checkPaddingRequired;

		// Token: 0x040019B3 RID: 6579
		[SerializeField]
		protected bool m_isRichText = true;

		// Token: 0x040019B4 RID: 6580
		[SerializeField]
		protected bool m_parseCtrlCharacters = true;

		// Token: 0x040019B5 RID: 6581
		protected bool m_isOverlay;

		// Token: 0x040019B6 RID: 6582
		[SerializeField]
		protected bool m_isOrthographic;

		// Token: 0x040019B7 RID: 6583
		[SerializeField]
		protected bool m_isCullingEnabled;

		// Token: 0x040019B8 RID: 6584
		[SerializeField]
		protected bool m_ignoreCulling = true;

		// Token: 0x040019B9 RID: 6585
		[SerializeField]
		protected TextureMappingOptions m_horizontalMapping;

		// Token: 0x040019BA RID: 6586
		[SerializeField]
		protected TextureMappingOptions m_verticalMapping;

		// Token: 0x040019BB RID: 6587
		protected TextRenderFlags m_renderMode = TextRenderFlags.Render;

		// Token: 0x040019BC RID: 6588
		protected int m_maxVisibleCharacters = 99999;

		// Token: 0x040019BD RID: 6589
		protected int m_maxVisibleWords = 99999;

		// Token: 0x040019BE RID: 6590
		protected int m_maxVisibleLines = 99999;

		// Token: 0x040019BF RID: 6591
		[SerializeField]
		protected bool m_useMaxVisibleDescender = true;

		// Token: 0x040019C0 RID: 6592
		[SerializeField]
		protected int m_pageToDisplay = 1;

		// Token: 0x040019C1 RID: 6593
		protected bool m_isNewPage;

		// Token: 0x040019C2 RID: 6594
		[SerializeField]
		protected Vector4 m_margin = new Vector4(0f, 0f, 0f, 0f);

		// Token: 0x040019C3 RID: 6595
		protected float m_marginLeft;

		// Token: 0x040019C4 RID: 6596
		protected float m_marginRight;

		// Token: 0x040019C5 RID: 6597
		protected float m_marginWidth;

		// Token: 0x040019C6 RID: 6598
		protected float m_marginHeight;

		// Token: 0x040019C7 RID: 6599
		protected float m_width = -1f;

		// Token: 0x040019C8 RID: 6600
		[SerializeField]
		protected TMP_TextInfo m_textInfo;

		// Token: 0x040019C9 RID: 6601
		[SerializeField]
		protected bool m_havePropertiesChanged;

		// Token: 0x040019CA RID: 6602
		[SerializeField]
		protected bool m_isUsingLegacyAnimationComponent;

		// Token: 0x040019CB RID: 6603
		protected Transform m_transform;

		// Token: 0x040019CC RID: 6604
		protected RectTransform m_rectTransform;

		// Token: 0x040019CE RID: 6606
		protected Mesh m_mesh;

		// Token: 0x040019CF RID: 6607
		[SerializeField]
		protected bool m_isVolumetricText;

		// Token: 0x040019D0 RID: 6608
		protected float m_flexibleHeight = -1f;

		// Token: 0x040019D1 RID: 6609
		protected float m_flexibleWidth = -1f;

		// Token: 0x040019D2 RID: 6610
		protected float m_minHeight;

		// Token: 0x040019D3 RID: 6611
		protected float m_minWidth;

		// Token: 0x040019D4 RID: 6612
		protected float m_preferredWidth;

		// Token: 0x040019D5 RID: 6613
		protected float m_renderedWidth;

		// Token: 0x040019D6 RID: 6614
		protected bool m_isPreferredWidthDirty;

		// Token: 0x040019D7 RID: 6615
		protected float m_preferredHeight;

		// Token: 0x040019D8 RID: 6616
		protected float m_renderedHeight;

		// Token: 0x040019D9 RID: 6617
		protected bool m_isPreferredHeightDirty;

		// Token: 0x040019DA RID: 6618
		protected bool m_isCalculatingPreferredValues;

		// Token: 0x040019DB RID: 6619
		protected int m_layoutPriority;

		// Token: 0x040019DC RID: 6620
		protected bool m_isCalculateSizeRequired;

		// Token: 0x040019DD RID: 6621
		protected bool m_isLayoutDirty;

		// Token: 0x040019DE RID: 6622
		protected bool m_verticesAlreadyDirty;

		// Token: 0x040019DF RID: 6623
		protected bool m_layoutAlreadyDirty;

		// Token: 0x040019E0 RID: 6624
		protected bool m_isAwake;

		// Token: 0x040019E1 RID: 6625
		[SerializeField]
		protected bool m_isInputParsingRequired;

		// Token: 0x040019E2 RID: 6626
		[SerializeField]
		protected TMP_Text.TextInputSources m_inputSource;

		// Token: 0x040019E3 RID: 6627
		protected string old_text;

		// Token: 0x040019E4 RID: 6628
		protected float old_arg0;

		// Token: 0x040019E5 RID: 6629
		protected float old_arg1;

		// Token: 0x040019E6 RID: 6630
		protected float old_arg2;

		// Token: 0x040019E7 RID: 6631
		protected float m_fontScale;

		// Token: 0x040019E8 RID: 6632
		protected float m_fontScaleMultiplier;

		// Token: 0x040019E9 RID: 6633
		protected char[] m_htmlTag = new char[128];

		// Token: 0x040019EA RID: 6634
		protected XML_TagAttribute[] m_xmlAttribute = new XML_TagAttribute[8];

		// Token: 0x040019EB RID: 6635
		protected float tag_LineIndent;

		// Token: 0x040019EC RID: 6636
		protected float tag_Indent;

		// Token: 0x040019ED RID: 6637
		protected TMP_XmlTagStack<float> m_indentStack = new TMP_XmlTagStack<float>(new float[16]);

		// Token: 0x040019EE RID: 6638
		protected bool tag_NoParsing;

		// Token: 0x040019EF RID: 6639
		protected bool m_isParsingText;

		// Token: 0x040019F0 RID: 6640
		protected int[] m_char_buffer;

		// Token: 0x040019F1 RID: 6641
		private TMP_CharacterInfo[] m_internalCharacterInfo;

		// Token: 0x040019F2 RID: 6642
		protected char[] m_input_CharArray = new char[256];

		// Token: 0x040019F3 RID: 6643
		private int m_charArray_Length;

		// Token: 0x040019F4 RID: 6644
		protected int m_totalCharacterCount;

		// Token: 0x040019F5 RID: 6645
		protected int m_characterCount;

		// Token: 0x040019F6 RID: 6646
		protected int m_firstCharacterOfLine;

		// Token: 0x040019F7 RID: 6647
		protected int m_firstVisibleCharacterOfLine;

		// Token: 0x040019F8 RID: 6648
		protected int m_lastCharacterOfLine;

		// Token: 0x040019F9 RID: 6649
		protected int m_lastVisibleCharacterOfLine;

		// Token: 0x040019FA RID: 6650
		protected int m_lineNumber;

		// Token: 0x040019FB RID: 6651
		protected int m_lineVisibleCharacterCount;

		// Token: 0x040019FC RID: 6652
		protected int m_pageNumber;

		// Token: 0x040019FD RID: 6653
		protected float m_maxAscender;

		// Token: 0x040019FE RID: 6654
		protected float m_maxCapHeight;

		// Token: 0x040019FF RID: 6655
		protected float m_maxDescender;

		// Token: 0x04001A00 RID: 6656
		protected float m_maxLineAscender;

		// Token: 0x04001A01 RID: 6657
		protected float m_maxLineDescender;

		// Token: 0x04001A02 RID: 6658
		protected float m_startOfLineAscender;

		// Token: 0x04001A03 RID: 6659
		protected float m_lineOffset;

		// Token: 0x04001A04 RID: 6660
		protected Extents m_meshExtents;

		// Token: 0x04001A05 RID: 6661
		protected Color32 m_htmlColor = new Color(255f, 255f, 255f, 128f);

		// Token: 0x04001A06 RID: 6662
		protected TMP_XmlTagStack<Color32> m_colorStack = new TMP_XmlTagStack<Color32>(new Color32[16]);

		// Token: 0x04001A07 RID: 6663
		protected float m_tabSpacing;

		// Token: 0x04001A08 RID: 6664
		protected float m_spacing;

		// Token: 0x04001A09 RID: 6665
		protected TMP_XmlTagStack<int> m_styleStack = new TMP_XmlTagStack<int>(new int[16]);

		// Token: 0x04001A0A RID: 6666
		protected TMP_XmlTagStack<int> m_actionStack = new TMP_XmlTagStack<int>(new int[16]);

		// Token: 0x04001A0B RID: 6667
		protected float m_padding;

		// Token: 0x04001A0C RID: 6668
		protected float m_baselineOffset;

		// Token: 0x04001A0D RID: 6669
		protected float m_xAdvance;

		// Token: 0x04001A0E RID: 6670
		protected TMP_TextElementType m_textElementType;

		// Token: 0x04001A0F RID: 6671
		protected TMP_TextElement m_cached_TextElement;

		// Token: 0x04001A10 RID: 6672
		protected TMP_Glyph m_cached_Underline_GlyphInfo;

		// Token: 0x04001A11 RID: 6673
		protected TMP_Glyph m_cached_Ellipsis_GlyphInfo;

		// Token: 0x04001A12 RID: 6674
		protected TMP_SpriteAsset m_defaultSpriteAsset;

		// Token: 0x04001A13 RID: 6675
		protected TMP_SpriteAsset m_currentSpriteAsset;

		// Token: 0x04001A14 RID: 6676
		protected int m_spriteCount;

		// Token: 0x04001A15 RID: 6677
		protected int m_spriteIndex;

		// Token: 0x04001A16 RID: 6678
		protected InlineGraphicManager m_inlineGraphics;

		// Token: 0x04001A17 RID: 6679
		protected bool m_ignoreActiveState;

		// Token: 0x04001A18 RID: 6680
		private readonly float[] k_Power = new float[] { 0.5f, 0.05f, 0.005f, 0.0005f, 5E-05f, 5E-06f, 5E-07f, 5E-08f, 5E-09f, 5E-10f };

		// Token: 0x04001A19 RID: 6681
		protected static Vector2 k_LargePositiveVector2 = new Vector2(2.1474836E+09f, 2.1474836E+09f);

		// Token: 0x04001A1A RID: 6682
		protected static Vector2 k_LargeNegativeVector2 = new Vector2(-2.1474836E+09f, -2.1474836E+09f);

		// Token: 0x04001A1B RID: 6683
		protected static float k_LargePositiveFloat = 32768f;

		// Token: 0x04001A1C RID: 6684
		protected static float k_LargeNegativeFloat = -32768f;

		// Token: 0x04001A1D RID: 6685
		protected static int k_LargePositiveInt = int.MaxValue;

		// Token: 0x04001A1E RID: 6686
		protected static int k_LargeNegativeInt = -2147483647;

		// Token: 0x02000604 RID: 1540
		protected enum TextInputSources
		{
			// Token: 0x040023C5 RID: 9157
			Text,
			// Token: 0x040023C6 RID: 9158
			SetText,
			// Token: 0x040023C7 RID: 9159
			SetCharArray,
			// Token: 0x040023C8 RID: 9160
			String
		}
	}
}
