using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TMPro
{
	// Token: 0x020002A0 RID: 672
	[AddComponentMenu("UI/TextMeshPro - Input Field", 11)]
	public class TMP_InputField : Selectable, IUpdateSelectedHandler, IEventSystemHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler, ISubmitHandler, ICanvasElement
	{
		// Token: 0x06001C6A RID: 7274 RVA: 0x0009F744 File Offset: 0x0009D944
		protected TMP_InputField()
		{
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06001C6B RID: 7275 RVA: 0x0009F803 File Offset: 0x0009DA03
		protected Mesh mesh
		{
			get
			{
				if (this.m_Mesh == null)
				{
					this.m_Mesh = new Mesh();
				}
				return this.m_Mesh;
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06001C6D RID: 7277 RVA: 0x0009F834 File Offset: 0x0009DA34
		// (set) Token: 0x06001C6C RID: 7276 RVA: 0x0009F824 File Offset: 0x0009DA24
		public bool shouldHideMobileInput
		{
			get
			{
				RuntimePlatform platform = Application.platform;
				return (platform != RuntimePlatform.IPhonePlayer && platform != RuntimePlatform.Android) || this.m_HideMobileInput;
			}
			set
			{
				SetPropertyUtility.SetStruct<bool>(ref this.m_HideMobileInput, value);
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06001C6E RID: 7278 RVA: 0x0009F858 File Offset: 0x0009DA58
		// (set) Token: 0x06001C6F RID: 7279 RVA: 0x0009F860 File Offset: 0x0009DA60
		public string text
		{
			get
			{
				return this.m_Text;
			}
			set
			{
				if (this.text == value)
				{
					return;
				}
				this.m_Text = value;
				if (this.m_Keyboard != null)
				{
					this.m_Keyboard.text = this.m_Text;
				}
				if (this.m_StringPosition > this.m_Text.Length)
				{
					this.m_StringPosition = (this.m_StringSelectPosition = this.m_Text.Length);
				}
				this.SendOnValueChangedAndUpdateLabel();
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x06001C70 RID: 7280 RVA: 0x0009F8CF File Offset: 0x0009DACF
		public bool isFocused
		{
			get
			{
				return this.m_AllowInput;
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06001C71 RID: 7281 RVA: 0x0009F8D7 File Offset: 0x0009DAD7
		// (set) Token: 0x06001C72 RID: 7282 RVA: 0x0009F8DF File Offset: 0x0009DADF
		public float caretBlinkRate
		{
			get
			{
				return this.m_CaretBlinkRate;
			}
			set
			{
				if (SetPropertyUtility.SetStruct<float>(ref this.m_CaretBlinkRate, value) && this.m_AllowInput)
				{
					this.SetCaretActive();
				}
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06001C73 RID: 7283 RVA: 0x0009F8FD File Offset: 0x0009DAFD
		// (set) Token: 0x06001C74 RID: 7284 RVA: 0x0009F905 File Offset: 0x0009DB05
		public int caretWidth
		{
			get
			{
				return this.m_CaretWidth;
			}
			set
			{
				if (SetPropertyUtility.SetStruct<int>(ref this.m_CaretWidth, value))
				{
					this.MarkGeometryAsDirty();
				}
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06001C75 RID: 7285 RVA: 0x0009F91B File Offset: 0x0009DB1B
		// (set) Token: 0x06001C76 RID: 7286 RVA: 0x0009F923 File Offset: 0x0009DB23
		public RectTransform textViewport
		{
			get
			{
				return this.m_TextViewport;
			}
			set
			{
				SetPropertyUtility.SetClass<RectTransform>(ref this.m_TextViewport, value);
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06001C77 RID: 7287 RVA: 0x0009F932 File Offset: 0x0009DB32
		// (set) Token: 0x06001C78 RID: 7288 RVA: 0x0009F93A File Offset: 0x0009DB3A
		public TMP_Text textComponent
		{
			get
			{
				return this.m_TextComponent;
			}
			set
			{
				SetPropertyUtility.SetClass<TMP_Text>(ref this.m_TextComponent, value);
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06001C79 RID: 7289 RVA: 0x0009F949 File Offset: 0x0009DB49
		// (set) Token: 0x06001C7A RID: 7290 RVA: 0x0009F951 File Offset: 0x0009DB51
		public Graphic placeholder
		{
			get
			{
				return this.m_Placeholder;
			}
			set
			{
				SetPropertyUtility.SetClass<Graphic>(ref this.m_Placeholder, value);
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06001C7B RID: 7291 RVA: 0x0009F960 File Offset: 0x0009DB60
		// (set) Token: 0x06001C7C RID: 7292 RVA: 0x0009F97C File Offset: 0x0009DB7C
		public Color caretColor
		{
			get
			{
				if (!this.customCaretColor)
				{
					return this.textComponent.color;
				}
				return this.m_CaretColor;
			}
			set
			{
				if (SetPropertyUtility.SetColor(ref this.m_CaretColor, value))
				{
					this.MarkGeometryAsDirty();
				}
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06001C7D RID: 7293 RVA: 0x0009F992 File Offset: 0x0009DB92
		// (set) Token: 0x06001C7E RID: 7294 RVA: 0x0009F99A File Offset: 0x0009DB9A
		public bool customCaretColor
		{
			get
			{
				return this.m_CustomCaretColor;
			}
			set
			{
				if (this.m_CustomCaretColor != value)
				{
					this.m_CustomCaretColor = value;
					this.MarkGeometryAsDirty();
				}
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06001C7F RID: 7295 RVA: 0x0009F9B2 File Offset: 0x0009DBB2
		// (set) Token: 0x06001C80 RID: 7296 RVA: 0x0009F9BA File Offset: 0x0009DBBA
		public Color selectionColor
		{
			get
			{
				return this.m_SelectionColor;
			}
			set
			{
				if (SetPropertyUtility.SetColor(ref this.m_SelectionColor, value))
				{
					this.MarkGeometryAsDirty();
				}
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06001C81 RID: 7297 RVA: 0x0009F9D0 File Offset: 0x0009DBD0
		// (set) Token: 0x06001C82 RID: 7298 RVA: 0x0009F9D8 File Offset: 0x0009DBD8
		public TMP_InputField.SubmitEvent onEndEdit
		{
			get
			{
				return this.m_OnEndEdit;
			}
			set
			{
				SetPropertyUtility.SetClass<TMP_InputField.SubmitEvent>(ref this.m_OnEndEdit, value);
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06001C83 RID: 7299 RVA: 0x0009F9E7 File Offset: 0x0009DBE7
		// (set) Token: 0x06001C84 RID: 7300 RVA: 0x0009F9EF File Offset: 0x0009DBEF
		public TMP_InputField.SubmitEvent onSubmit
		{
			get
			{
				return this.m_OnSubmit;
			}
			set
			{
				SetPropertyUtility.SetClass<TMP_InputField.SubmitEvent>(ref this.m_OnSubmit, value);
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06001C85 RID: 7301 RVA: 0x0009F9FE File Offset: 0x0009DBFE
		// (set) Token: 0x06001C86 RID: 7302 RVA: 0x0009FA06 File Offset: 0x0009DC06
		public TMP_InputField.SubmitEvent onFocusLost
		{
			get
			{
				return this.m_OnFocusLost;
			}
			set
			{
				SetPropertyUtility.SetClass<TMP_InputField.SubmitEvent>(ref this.m_OnFocusLost, value);
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06001C87 RID: 7303 RVA: 0x0009FA15 File Offset: 0x0009DC15
		// (set) Token: 0x06001C88 RID: 7304 RVA: 0x0009FA1D File Offset: 0x0009DC1D
		public TMP_InputField.OnChangeEvent onValueChanged
		{
			get
			{
				return this.m_OnValueChanged;
			}
			set
			{
				SetPropertyUtility.SetClass<TMP_InputField.OnChangeEvent>(ref this.m_OnValueChanged, value);
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06001C89 RID: 7305 RVA: 0x0009FA2C File Offset: 0x0009DC2C
		// (set) Token: 0x06001C8A RID: 7306 RVA: 0x0009FA34 File Offset: 0x0009DC34
		public TMP_InputField.OnValidateInput onValidateInput
		{
			get
			{
				return this.m_OnValidateInput;
			}
			set
			{
				SetPropertyUtility.SetClass<TMP_InputField.OnValidateInput>(ref this.m_OnValidateInput, value);
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06001C8B RID: 7307 RVA: 0x0009FA43 File Offset: 0x0009DC43
		// (set) Token: 0x06001C8C RID: 7308 RVA: 0x0009FA4B File Offset: 0x0009DC4B
		public int characterLimit
		{
			get
			{
				return this.m_CharacterLimit;
			}
			set
			{
				if (SetPropertyUtility.SetStruct<int>(ref this.m_CharacterLimit, Math.Max(0, value)))
				{
					this.UpdateLabel();
				}
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06001C8D RID: 7309 RVA: 0x0009FA67 File Offset: 0x0009DC67
		// (set) Token: 0x06001C8E RID: 7310 RVA: 0x0009FA6F File Offset: 0x0009DC6F
		public TMP_InputField.ContentType contentType
		{
			get
			{
				return this.m_ContentType;
			}
			set
			{
				if (SetPropertyUtility.SetStruct<TMP_InputField.ContentType>(ref this.m_ContentType, value))
				{
					this.EnforceContentType();
				}
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06001C8F RID: 7311 RVA: 0x0009FA85 File Offset: 0x0009DC85
		// (set) Token: 0x06001C90 RID: 7312 RVA: 0x0009FA8D File Offset: 0x0009DC8D
		public TMP_InputField.LineType lineType
		{
			get
			{
				return this.m_LineType;
			}
			set
			{
				if (SetPropertyUtility.SetStruct<TMP_InputField.LineType>(ref this.m_LineType, value))
				{
					this.SetTextComponentWrapMode();
				}
				this.SetToCustomIfContentTypeIsNot(new TMP_InputField.ContentType[]
				{
					TMP_InputField.ContentType.Standard,
					TMP_InputField.ContentType.Autocorrected
				});
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06001C91 RID: 7313 RVA: 0x0009FAB3 File Offset: 0x0009DCB3
		// (set) Token: 0x06001C92 RID: 7314 RVA: 0x0009FABB File Offset: 0x0009DCBB
		public TMP_InputField.InputType inputType
		{
			get
			{
				return this.m_InputType;
			}
			set
			{
				if (SetPropertyUtility.SetStruct<TMP_InputField.InputType>(ref this.m_InputType, value))
				{
					this.SetToCustom();
				}
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06001C93 RID: 7315 RVA: 0x0009FAD1 File Offset: 0x0009DCD1
		// (set) Token: 0x06001C94 RID: 7316 RVA: 0x0009FAD9 File Offset: 0x0009DCD9
		public TouchScreenKeyboardType keyboardType
		{
			get
			{
				return this.m_KeyboardType;
			}
			set
			{
				if (SetPropertyUtility.SetStruct<TouchScreenKeyboardType>(ref this.m_KeyboardType, value))
				{
					this.SetToCustom();
				}
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06001C95 RID: 7317 RVA: 0x0009FAEF File Offset: 0x0009DCEF
		// (set) Token: 0x06001C96 RID: 7318 RVA: 0x0009FAF7 File Offset: 0x0009DCF7
		public TMP_InputField.CharacterValidation characterValidation
		{
			get
			{
				return this.m_CharacterValidation;
			}
			set
			{
				if (SetPropertyUtility.SetStruct<TMP_InputField.CharacterValidation>(ref this.m_CharacterValidation, value))
				{
					this.SetToCustom();
				}
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06001C97 RID: 7319 RVA: 0x0009FB0D File Offset: 0x0009DD0D
		// (set) Token: 0x06001C98 RID: 7320 RVA: 0x0009FB15 File Offset: 0x0009DD15
		public bool readOnly
		{
			get
			{
				return this.m_ReadOnly;
			}
			set
			{
				this.m_ReadOnly = value;
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06001C99 RID: 7321 RVA: 0x0009FB1E File Offset: 0x0009DD1E
		// (set) Token: 0x06001C9A RID: 7322 RVA: 0x0009FB26 File Offset: 0x0009DD26
		public bool richText
		{
			get
			{
				return this.m_RichText;
			}
			set
			{
				this.m_RichText = value;
				this.SetTextComponentRichTextMode();
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06001C9B RID: 7323 RVA: 0x0009FB35 File Offset: 0x0009DD35
		public bool multiLine
		{
			get
			{
				return this.m_LineType == TMP_InputField.LineType.MultiLineNewline || this.lineType == TMP_InputField.LineType.MultiLineSubmit;
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06001C9C RID: 7324 RVA: 0x0009FB4B File Offset: 0x0009DD4B
		// (set) Token: 0x06001C9D RID: 7325 RVA: 0x0009FB53 File Offset: 0x0009DD53
		public char asteriskChar
		{
			get
			{
				return this.m_AsteriskChar;
			}
			set
			{
				if (SetPropertyUtility.SetStruct<char>(ref this.m_AsteriskChar, value))
				{
					this.UpdateLabel();
				}
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06001C9E RID: 7326 RVA: 0x0009FB69 File Offset: 0x0009DD69
		public bool wasCanceled
		{
			get
			{
				return this.m_WasCanceled;
			}
		}

		// Token: 0x06001C9F RID: 7327 RVA: 0x0009FB71 File Offset: 0x0009DD71
		protected void ClampPos(ref int pos)
		{
			if (pos < 0)
			{
				pos = 0;
				return;
			}
			if (pos > this.text.Length)
			{
				pos = this.text.Length;
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06001CA0 RID: 7328 RVA: 0x0009FB98 File Offset: 0x0009DD98
		// (set) Token: 0x06001CA1 RID: 7329 RVA: 0x0009FBAB File Offset: 0x0009DDAB
		protected int caretPositionInternal
		{
			get
			{
				return this.m_CaretPosition + Input.compositionString.Length;
			}
			set
			{
				this.m_CaretPosition = value;
				this.ClampPos(ref this.m_CaretPosition);
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06001CA2 RID: 7330 RVA: 0x0009FBC0 File Offset: 0x0009DDC0
		// (set) Token: 0x06001CA3 RID: 7331 RVA: 0x0009FBD3 File Offset: 0x0009DDD3
		protected int stringPositionInternal
		{
			get
			{
				return this.m_StringPosition + Input.compositionString.Length;
			}
			set
			{
				this.m_StringPosition = value;
				this.ClampPos(ref this.m_StringPosition);
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06001CA4 RID: 7332 RVA: 0x0009FBE8 File Offset: 0x0009DDE8
		// (set) Token: 0x06001CA5 RID: 7333 RVA: 0x0009FBFB File Offset: 0x0009DDFB
		protected int caretSelectPositionInternal
		{
			get
			{
				return this.m_CaretSelectPosition + Input.compositionString.Length;
			}
			set
			{
				this.m_CaretSelectPosition = value;
				this.ClampPos(ref this.m_CaretSelectPosition);
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06001CA6 RID: 7334 RVA: 0x0009FC10 File Offset: 0x0009DE10
		// (set) Token: 0x06001CA7 RID: 7335 RVA: 0x0009FC23 File Offset: 0x0009DE23
		protected int stringSelectPositionInternal
		{
			get
			{
				return this.m_StringSelectPosition + Input.compositionString.Length;
			}
			set
			{
				this.m_StringSelectPosition = value;
				this.ClampPos(ref this.m_StringSelectPosition);
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06001CA8 RID: 7336 RVA: 0x0009FC38 File Offset: 0x0009DE38
		private bool hasSelection
		{
			get
			{
				return this.stringPositionInternal != this.stringSelectPositionInternal;
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06001CA9 RID: 7337 RVA: 0x0009FC4B File Offset: 0x0009DE4B
		// (set) Token: 0x06001CAA RID: 7338 RVA: 0x0009FC5E File Offset: 0x0009DE5E
		public int caretPosition
		{
			get
			{
				return this.m_StringSelectPosition + Input.compositionString.Length;
			}
			set
			{
				this.selectionAnchorPosition = value;
				this.selectionFocusPosition = value;
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06001CAB RID: 7339 RVA: 0x0009FC6E File Offset: 0x0009DE6E
		// (set) Token: 0x06001CAC RID: 7340 RVA: 0x0009FC93 File Offset: 0x0009DE93
		public int selectionAnchorPosition
		{
			get
			{
				this.m_StringPosition = this.GetStringIndexFromCaretPosition(this.m_CaretPosition);
				return this.m_StringPosition + Input.compositionString.Length;
			}
			set
			{
				if (Input.compositionString.Length != 0)
				{
					return;
				}
				this.m_CaretPosition = value;
				this.ClampPos(ref this.m_CaretPosition);
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06001CAD RID: 7341 RVA: 0x0009FCB5 File Offset: 0x0009DEB5
		// (set) Token: 0x06001CAE RID: 7342 RVA: 0x0009FCDA File Offset: 0x0009DEDA
		public int selectionFocusPosition
		{
			get
			{
				this.m_StringSelectPosition = this.GetStringIndexFromCaretPosition(this.m_CaretSelectPosition);
				return this.m_StringSelectPosition + Input.compositionString.Length;
			}
			set
			{
				if (Input.compositionString.Length != 0)
				{
					return;
				}
				this.m_CaretSelectPosition = value;
				this.ClampPos(ref this.m_CaretSelectPosition);
			}
		}

		// Token: 0x06001CAF RID: 7343 RVA: 0x0009FCFC File Offset: 0x0009DEFC
		protected override void OnEnable()
		{
			base.OnEnable();
			if (this.m_Text == null)
			{
				this.m_Text = string.Empty;
			}
			this.m_DrawStart = 0;
			this.m_DrawEnd = this.m_Text.Length;
			if (this.m_CachedInputRenderer != null)
			{
				this.m_CachedInputRenderer.SetMaterial(Graphic.defaultGraphicMaterial, Texture2D.whiteTexture);
			}
			if (this.m_TextComponent != null)
			{
				this.m_TextComponent.RegisterDirtyVerticesCallback(new UnityAction(this.MarkGeometryAsDirty));
				this.m_TextComponent.RegisterDirtyVerticesCallback(new UnityAction(this.UpdateLabel));
				this.UpdateLabel();
			}
		}

		// Token: 0x06001CB0 RID: 7344 RVA: 0x0009FDA0 File Offset: 0x0009DFA0
		protected override void OnDisable()
		{
			this.m_BlinkCoroutine = null;
			this.DeactivateInputField();
			if (this.m_TextComponent != null)
			{
				this.m_TextComponent.UnregisterDirtyVerticesCallback(new UnityAction(this.MarkGeometryAsDirty));
				this.m_TextComponent.UnregisterDirtyVerticesCallback(new UnityAction(this.UpdateLabel));
			}
			CanvasUpdateRegistry.UnRegisterCanvasElementForRebuild(this);
			if (this.m_CachedInputRenderer != null)
			{
				this.m_CachedInputRenderer.Clear();
			}
			if (this.m_Mesh != null)
			{
				Object.DestroyImmediate(this.m_Mesh);
			}
			this.m_Mesh = null;
			base.OnDisable();
		}

		// Token: 0x06001CB1 RID: 7345 RVA: 0x0009FE3B File Offset: 0x0009E03B
		private IEnumerator CaretBlink()
		{
			this.m_CaretVisible = true;
			yield return null;
			while (this.isFocused && this.m_CaretBlinkRate > 0f)
			{
				float num = 1f / this.m_CaretBlinkRate;
				bool flag = (Time.unscaledTime - this.m_BlinkStartTime) % num < num / 2f;
				if (this.m_CaretVisible != flag)
				{
					this.m_CaretVisible = flag;
					if (!this.hasSelection)
					{
						this.MarkGeometryAsDirty();
					}
				}
				yield return null;
			}
			this.m_BlinkCoroutine = null;
			yield break;
		}

		// Token: 0x06001CB2 RID: 7346 RVA: 0x0009FE4A File Offset: 0x0009E04A
		private void SetCaretVisible()
		{
			if (!this.m_AllowInput)
			{
				return;
			}
			this.m_CaretVisible = true;
			this.m_BlinkStartTime = Time.unscaledTime;
			this.SetCaretActive();
		}

		// Token: 0x06001CB3 RID: 7347 RVA: 0x0009FE6D File Offset: 0x0009E06D
		private void SetCaretActive()
		{
			if (!this.m_AllowInput)
			{
				return;
			}
			if (this.m_CaretBlinkRate > 0f)
			{
				if (this.m_BlinkCoroutine == null)
				{
					this.m_BlinkCoroutine = base.StartCoroutine(this.CaretBlink());
					return;
				}
			}
			else
			{
				this.m_CaretVisible = true;
			}
		}

		// Token: 0x06001CB4 RID: 7348 RVA: 0x0009FEA7 File Offset: 0x0009E0A7
		protected void OnFocus()
		{
			this.SelectAll();
		}

		// Token: 0x06001CB5 RID: 7349 RVA: 0x0009FEAF File Offset: 0x0009E0AF
		protected void SelectAll()
		{
			this.stringPositionInternal = this.text.Length;
			this.stringSelectPositionInternal = 0;
		}

		// Token: 0x06001CB6 RID: 7350 RVA: 0x0009FECC File Offset: 0x0009E0CC
		public void MoveTextEnd(bool shift)
		{
			int length = this.text.Length;
			if (shift)
			{
				this.stringSelectPositionInternal = length;
			}
			else
			{
				this.stringPositionInternal = length;
				this.stringSelectPositionInternal = this.stringPositionInternal;
			}
			this.UpdateLabel();
		}

		// Token: 0x06001CB7 RID: 7351 RVA: 0x0009FF0C File Offset: 0x0009E10C
		public void MoveTextStart(bool shift)
		{
			int num = 0;
			if (shift)
			{
				this.stringSelectPositionInternal = num;
			}
			else
			{
				this.stringPositionInternal = num;
				this.stringSelectPositionInternal = this.stringPositionInternal;
			}
			this.UpdateLabel();
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06001CB8 RID: 7352 RVA: 0x0009FF40 File Offset: 0x0009E140
		// (set) Token: 0x06001CB9 RID: 7353 RVA: 0x0009FF47 File Offset: 0x0009E147
		private static string clipboard
		{
			get
			{
				return GUIUtility.systemCopyBuffer;
			}
			set
			{
				GUIUtility.systemCopyBuffer = value;
			}
		}

		// Token: 0x06001CBA RID: 7354 RVA: 0x0009FF4F File Offset: 0x0009E14F
		private bool InPlaceEditing()
		{
			return !TouchScreenKeyboard.isSupported;
		}

		// Token: 0x06001CBB RID: 7355 RVA: 0x0009FF5C File Offset: 0x0009E15C
		protected virtual void LateUpdate()
		{
			if (this.m_ShouldActivateNextUpdate)
			{
				if (!this.isFocused)
				{
					this.ActivateInputFieldInternal();
					this.m_ShouldActivateNextUpdate = false;
					return;
				}
				this.m_ShouldActivateNextUpdate = false;
			}
			if (this.InPlaceEditing() || !this.isFocused)
			{
				return;
			}
			this.AssignPositioningIfNeeded();
			if (this.m_Keyboard == null || !this.m_Keyboard.active)
			{
				if (this.m_Keyboard != null)
				{
					if (!this.m_ReadOnly)
					{
						this.text = this.m_Keyboard.text;
					}
					if (this.m_Keyboard.status == TouchScreenKeyboard.Status.Canceled)
					{
						this.m_WasCanceled = true;
					}
				}
				this.OnDeselect(null);
				return;
			}
			string text = this.m_Keyboard.text;
			if (this.m_Text != text)
			{
				if (this.m_ReadOnly)
				{
					this.m_Keyboard.text = this.m_Text;
				}
				else
				{
					this.m_Text = "";
					foreach (char c in text)
					{
						if (c == '\r' || c == '\u0003')
						{
							c = '\n';
						}
						if (this.onValidateInput != null)
						{
							c = this.onValidateInput(this.m_Text, this.m_Text.Length, c);
						}
						else if (this.characterValidation != TMP_InputField.CharacterValidation.None)
						{
							c = this.Validate(this.m_Text, this.m_Text.Length, c);
						}
						if (this.lineType == TMP_InputField.LineType.MultiLineSubmit && c == '\n')
						{
							this.m_Keyboard.text = this.m_Text;
							this.OnDeselect(null);
							return;
						}
						if (c != '\0')
						{
							this.m_Text += c.ToString();
						}
					}
					if (this.characterLimit > 0 && this.m_Text.Length > this.characterLimit)
					{
						this.m_Text = this.m_Text.Substring(0, this.characterLimit);
					}
					this.stringPositionInternal = (this.stringSelectPositionInternal = this.m_Text.Length);
					if (this.m_Text != text)
					{
						this.m_Keyboard.text = this.m_Text;
					}
					this.SendOnValueChangedAndUpdateLabel();
				}
			}
			if (this.m_Keyboard.status == TouchScreenKeyboard.Status.Done)
			{
				if (this.m_Keyboard.status == TouchScreenKeyboard.Status.Canceled)
				{
					this.m_WasCanceled = true;
				}
				this.OnDeselect(null);
			}
		}

		// Token: 0x06001CBC RID: 7356 RVA: 0x000A0191 File Offset: 0x0009E391
		protected int GetCharacterIndexFromPosition(Vector2 pos)
		{
			return 0;
		}

		// Token: 0x06001CBD RID: 7357 RVA: 0x000A0194 File Offset: 0x0009E394
		private bool MayDrag(PointerEventData eventData)
		{
			return this.IsActive() && this.IsInteractable() && eventData.button == PointerEventData.InputButton.Left && this.m_TextComponent != null && this.m_Keyboard == null;
		}

		// Token: 0x06001CBE RID: 7358 RVA: 0x000A01C7 File Offset: 0x0009E3C7
		public virtual void OnBeginDrag(PointerEventData eventData)
		{
			if (!this.MayDrag(eventData))
			{
				return;
			}
			this.m_UpdateDrag = true;
		}

		// Token: 0x06001CBF RID: 7359 RVA: 0x000A01DC File Offset: 0x0009E3DC
		public virtual void OnDrag(PointerEventData eventData)
		{
			if (!this.MayDrag(eventData))
			{
				return;
			}
			CaretPosition caretPosition;
			int cursorIndexFromPosition = TMP_TextUtilities.GetCursorIndexFromPosition(this.m_TextComponent, eventData.position, eventData.pressEventCamera, out caretPosition);
			if (caretPosition == CaretPosition.Left)
			{
				this.stringSelectPositionInternal = this.GetStringIndexFromCaretPosition(cursorIndexFromPosition);
			}
			else if (caretPosition == CaretPosition.Right)
			{
				this.stringSelectPositionInternal = this.GetStringIndexFromCaretPosition(cursorIndexFromPosition) + 1;
			}
			this.caretSelectPositionInternal = this.GetCaretPositionFromStringIndex(this.stringSelectPositionInternal);
			this.MarkGeometryAsDirty();
			this.m_DragPositionOutOfBounds = !RectTransformUtility.RectangleContainsScreenPoint(this.textViewport, eventData.position, eventData.pressEventCamera);
			if (this.m_DragPositionOutOfBounds && this.m_DragCoroutine == null)
			{
				this.m_DragCoroutine = base.StartCoroutine(this.MouseDragOutsideRect(eventData));
			}
			eventData.Use();
		}

		// Token: 0x06001CC0 RID: 7360 RVA: 0x000A0299 File Offset: 0x0009E499
		private IEnumerator MouseDragOutsideRect(PointerEventData eventData)
		{
			while (this.m_UpdateDrag && this.m_DragPositionOutOfBounds)
			{
				Vector2 vector;
				RectTransformUtility.ScreenPointToLocalPointInRectangle(this.textViewport, eventData.position, eventData.pressEventCamera, out vector);
				Rect rect = this.textViewport.rect;
				if (this.multiLine)
				{
					if (vector.y > rect.yMax)
					{
						this.MoveUp(true, true);
					}
					else if (vector.y < rect.yMin)
					{
						this.MoveDown(true, true);
					}
				}
				else if (vector.x < rect.xMin)
				{
					this.MoveLeft(true, false);
				}
				else if (vector.x > rect.xMax)
				{
					this.MoveRight(true, false);
				}
				this.UpdateLabel();
				float num = (this.multiLine ? 0.1f : 0.05f);
				yield return new WaitForSeconds(num);
			}
			this.m_DragCoroutine = null;
			yield break;
		}

		// Token: 0x06001CC1 RID: 7361 RVA: 0x000A02AF File Offset: 0x0009E4AF
		public virtual void OnEndDrag(PointerEventData eventData)
		{
			if (!this.MayDrag(eventData))
			{
				return;
			}
			this.m_UpdateDrag = false;
		}

		// Token: 0x06001CC2 RID: 7362 RVA: 0x000A02C4 File Offset: 0x0009E4C4
		public override void OnPointerDown(PointerEventData eventData)
		{
			if (!this.MayDrag(eventData))
			{
				return;
			}
			EventSystem.current.SetSelectedGameObject(base.gameObject, eventData);
			bool allowInput = this.m_AllowInput;
			base.OnPointerDown(eventData);
			if (!this.InPlaceEditing() && (this.m_Keyboard == null || !this.m_Keyboard.active))
			{
				this.OnSelect(eventData);
				return;
			}
			if (allowInput)
			{
				CaretPosition caretPosition;
				int cursorIndexFromPosition = TMP_TextUtilities.GetCursorIndexFromPosition(this.m_TextComponent, eventData.position, eventData.pressEventCamera, out caretPosition);
				if (caretPosition == CaretPosition.Left)
				{
					this.stringPositionInternal = (this.stringSelectPositionInternal = this.GetStringIndexFromCaretPosition(cursorIndexFromPosition));
				}
				else if (caretPosition == CaretPosition.Right)
				{
					this.stringPositionInternal = (this.stringSelectPositionInternal = this.GetStringIndexFromCaretPosition(cursorIndexFromPosition) + 1);
				}
				this.caretPositionInternal = (this.caretSelectPositionInternal = this.GetCaretPositionFromStringIndex(this.stringPositionInternal));
			}
			this.UpdateLabel();
			eventData.Use();
		}

		// Token: 0x06001CC3 RID: 7363 RVA: 0x000A03A0 File Offset: 0x0009E5A0
		protected TMP_InputField.EditState KeyPressed(Event evt)
		{
			EventModifiers modifiers = evt.modifiers;
			RuntimePlatform platform = Application.platform;
			bool flag = ((platform == RuntimePlatform.OSXEditor || platform == RuntimePlatform.OSXPlayer) ? ((modifiers & EventModifiers.Command) > EventModifiers.None) : ((modifiers & EventModifiers.Control) > EventModifiers.None));
			bool flag2 = (modifiers & EventModifiers.Shift) > EventModifiers.None;
			bool flag3 = (modifiers & EventModifiers.Alt) > EventModifiers.None;
			bool flag4 = flag && !flag3 && !flag2;
			KeyCode keyCode = evt.keyCode;
			if (keyCode <= KeyCode.A)
			{
				if (keyCode <= KeyCode.Return)
				{
					if (keyCode == KeyCode.Backspace)
					{
						this.Backspace();
						return TMP_InputField.EditState.Continue;
					}
					if (keyCode != KeyCode.Return)
					{
						goto IL_01C1;
					}
				}
				else
				{
					if (keyCode == KeyCode.Escape)
					{
						this.m_WasCanceled = true;
						return TMP_InputField.EditState.Finish;
					}
					if (keyCode != KeyCode.A)
					{
						goto IL_01C1;
					}
					if (flag4)
					{
						this.SelectAll();
						return TMP_InputField.EditState.Continue;
					}
					goto IL_01C1;
				}
			}
			else if (keyCode <= KeyCode.V)
			{
				if (keyCode != KeyCode.C)
				{
					if (keyCode != KeyCode.V)
					{
						goto IL_01C1;
					}
					if (flag4)
					{
						this.Append(TMP_InputField.clipboard);
						return TMP_InputField.EditState.Continue;
					}
					goto IL_01C1;
				}
				else
				{
					if (flag4)
					{
						if (this.inputType != TMP_InputField.InputType.Password)
						{
							TMP_InputField.clipboard = this.GetSelectedString();
						}
						else
						{
							TMP_InputField.clipboard = "";
						}
						return TMP_InputField.EditState.Continue;
					}
					goto IL_01C1;
				}
			}
			else if (keyCode != KeyCode.X)
			{
				if (keyCode == KeyCode.Delete)
				{
					this.ForwardSpace();
					return TMP_InputField.EditState.Continue;
				}
				switch (keyCode)
				{
				case KeyCode.KeypadEnter:
					break;
				case KeyCode.KeypadEquals:
				case KeyCode.Insert:
					goto IL_01C1;
				case KeyCode.UpArrow:
					this.MoveUp(flag2);
					return TMP_InputField.EditState.Continue;
				case KeyCode.DownArrow:
					this.MoveDown(flag2);
					return TMP_InputField.EditState.Continue;
				case KeyCode.RightArrow:
					this.MoveRight(flag2, flag);
					return TMP_InputField.EditState.Continue;
				case KeyCode.LeftArrow:
					this.MoveLeft(flag2, flag);
					return TMP_InputField.EditState.Continue;
				case KeyCode.Home:
					this.MoveTextStart(flag2);
					return TMP_InputField.EditState.Continue;
				case KeyCode.End:
					this.MoveTextEnd(flag2);
					return TMP_InputField.EditState.Continue;
				default:
					goto IL_01C1;
				}
			}
			else
			{
				if (flag4)
				{
					if (this.inputType != TMP_InputField.InputType.Password)
					{
						TMP_InputField.clipboard = this.GetSelectedString();
					}
					else
					{
						TMP_InputField.clipboard = "";
					}
					this.Delete();
					this.SendOnValueChangedAndUpdateLabel();
					return TMP_InputField.EditState.Continue;
				}
				goto IL_01C1;
			}
			if (this.lineType != TMP_InputField.LineType.MultiLineNewline)
			{
				return TMP_InputField.EditState.Finish;
			}
			IL_01C1:
			char c = evt.character;
			if (!this.multiLine && (c == '\t' || c == '\r' || c == '\n'))
			{
				return TMP_InputField.EditState.Continue;
			}
			if (c == '\r' || c == '\u0003')
			{
				c = '\n';
			}
			if (this.IsValidChar(c))
			{
				this.Append(c);
			}
			if (c == '\0' && Input.compositionString.Length > 0)
			{
				this.UpdateLabel();
			}
			return TMP_InputField.EditState.Continue;
		}

		// Token: 0x06001CC4 RID: 7364 RVA: 0x000A05CB File Offset: 0x0009E7CB
		private bool IsValidChar(char c)
		{
			return c != '\u007f' && (c == '\t' || c == '\n' || this.m_TextComponent.font.HasCharacter(c, true));
		}

		// Token: 0x06001CC5 RID: 7365 RVA: 0x000A05F2 File Offset: 0x0009E7F2
		public void ProcessEvent(Event e)
		{
			this.KeyPressed(e);
		}

		// Token: 0x06001CC6 RID: 7366 RVA: 0x000A05FC File Offset: 0x0009E7FC
		public virtual void OnUpdateSelected(BaseEventData eventData)
		{
			if (!this.isFocused)
			{
				return;
			}
			bool flag = false;
			while (Event.PopEvent(this.m_ProcessingEvent))
			{
				if (this.m_ProcessingEvent.rawType == EventType.KeyDown)
				{
					flag = true;
					if (this.KeyPressed(this.m_ProcessingEvent) == TMP_InputField.EditState.Finish)
					{
						this.DeactivateInputField();
						break;
					}
				}
				EventType type = this.m_ProcessingEvent.type;
				if (type - EventType.ValidateCommand <= 1 && this.m_ProcessingEvent.commandName == "SelectAll")
				{
					this.SelectAll();
					flag = true;
				}
			}
			if (flag)
			{
				this.UpdateLabel();
			}
			eventData.Use();
		}

		// Token: 0x06001CC7 RID: 7367 RVA: 0x000A068C File Offset: 0x0009E88C
		private string GetSelectedString()
		{
			if (!this.hasSelection)
			{
				return "";
			}
			int num = this.stringPositionInternal;
			int num2 = this.stringSelectPositionInternal;
			if (num > num2)
			{
				int num3 = num;
				num = num2;
				num2 = num3;
			}
			return this.text.Substring(num, num2 - num);
		}

		// Token: 0x06001CC8 RID: 7368 RVA: 0x000A06CC File Offset: 0x0009E8CC
		private int FindtNextWordBegin()
		{
			if (this.stringSelectPositionInternal + 1 >= this.text.Length)
			{
				return this.text.Length;
			}
			int num = this.text.IndexOfAny(TMP_InputField.kSeparators, this.stringSelectPositionInternal + 1);
			if (num == -1)
			{
				num = this.text.Length;
			}
			else
			{
				num++;
			}
			return num;
		}

		// Token: 0x06001CC9 RID: 7369 RVA: 0x000A072C File Offset: 0x0009E92C
		private void MoveRight(bool shift, bool ctrl)
		{
			if (this.hasSelection && !shift)
			{
				this.stringPositionInternal = (this.stringSelectPositionInternal = Mathf.Max(this.stringPositionInternal, this.stringSelectPositionInternal));
				this.caretPositionInternal = (this.caretSelectPositionInternal = this.GetCaretPositionFromStringIndex(this.stringSelectPositionInternal));
				return;
			}
			int caretSelectPositionInternal = this.caretSelectPositionInternal;
			int num;
			if (ctrl)
			{
				num = this.FindtNextWordBegin();
			}
			else
			{
				num = this.stringSelectPositionInternal + 1;
			}
			if (shift)
			{
				this.stringSelectPositionInternal = num;
				this.caretSelectPositionInternal = this.GetCaretPositionFromStringIndex(this.stringSelectPositionInternal);
			}
			else
			{
				this.stringSelectPositionInternal = (this.stringPositionInternal = num);
				this.caretSelectPositionInternal = (this.caretPositionInternal = this.GetCaretPositionFromStringIndex(this.stringSelectPositionInternal));
			}
			this.isCaretInsideTag = caretSelectPositionInternal == this.caretSelectPositionInternal;
			Debug.Log("Caret is " + (this.isCaretInsideTag ? " [Inside Tag]" : " [Not Inside Tag]"));
		}

		// Token: 0x06001CCA RID: 7370 RVA: 0x000A0818 File Offset: 0x0009EA18
		private int FindtPrevWordBegin()
		{
			if (this.stringSelectPositionInternal - 2 < 0)
			{
				return 0;
			}
			int num = this.text.LastIndexOfAny(TMP_InputField.kSeparators, this.stringSelectPositionInternal - 2);
			if (num == -1)
			{
				num = 0;
			}
			else
			{
				num++;
			}
			return num;
		}

		// Token: 0x06001CCB RID: 7371 RVA: 0x000A0858 File Offset: 0x0009EA58
		private void MoveLeft(bool shift, bool ctrl)
		{
			if (this.hasSelection && !shift)
			{
				this.stringPositionInternal = (this.stringSelectPositionInternal = Mathf.Min(this.stringPositionInternal, this.stringSelectPositionInternal));
				this.caretPositionInternal = (this.caretSelectPositionInternal = this.GetCaretPositionFromStringIndex(this.stringSelectPositionInternal));
				return;
			}
			int caretSelectPositionInternal = this.caretSelectPositionInternal;
			int num;
			if (ctrl)
			{
				num = this.FindtPrevWordBegin();
			}
			else
			{
				num = this.stringSelectPositionInternal - 1;
			}
			if (shift)
			{
				this.stringSelectPositionInternal = num;
				this.caretSelectPositionInternal = this.GetCaretPositionFromStringIndex(this.stringSelectPositionInternal);
			}
			else
			{
				this.stringSelectPositionInternal = (this.stringPositionInternal = num);
				this.caretSelectPositionInternal = (this.caretPositionInternal = this.GetCaretPositionFromStringIndex(this.stringSelectPositionInternal));
			}
			this.isCaretInsideTag = caretSelectPositionInternal == this.caretSelectPositionInternal;
			Debug.Log("Caret is " + (this.isCaretInsideTag ? " [Inside Tag]" : " [Not Inside Tag]"));
		}

		// Token: 0x06001CCC RID: 7372 RVA: 0x000A0944 File Offset: 0x0009EB44
		private int LineUpCharacterPosition(int originalPos, bool goToFirstChar)
		{
			if (originalPos >= this.m_TextComponent.textInfo.characterCount)
			{
				originalPos--;
			}
			TMP_CharacterInfo tmp_CharacterInfo = this.m_TextComponent.textInfo.characterInfo[originalPos];
			int lineNumber = (int)tmp_CharacterInfo.lineNumber;
			if (lineNumber - 1 >= 0)
			{
				int num = this.m_TextComponent.textInfo.lineInfo[lineNumber].firstCharacterIndex - 1;
				int i = this.m_TextComponent.textInfo.lineInfo[lineNumber - 1].firstCharacterIndex;
				while (i < num)
				{
					TMP_CharacterInfo tmp_CharacterInfo2 = this.m_TextComponent.textInfo.characterInfo[i];
					float num2 = (tmp_CharacterInfo.origin - tmp_CharacterInfo2.origin) / (tmp_CharacterInfo2.xAdvance - tmp_CharacterInfo2.origin);
					if (num2 >= 0f && num2 <= 1f)
					{
						if (num2 < 0.5f)
						{
							return i;
						}
						return i + 1;
					}
					else
					{
						i++;
					}
				}
				return num;
			}
			if (!goToFirstChar)
			{
				return originalPos;
			}
			return 0;
		}

		// Token: 0x06001CCD RID: 7373 RVA: 0x000A0A34 File Offset: 0x0009EC34
		private int LineDownCharacterPosition(int originalPos, bool goToLastChar)
		{
			if (originalPos >= this.m_TextComponent.textInfo.characterCount)
			{
				return this.text.Length;
			}
			TMP_CharacterInfo tmp_CharacterInfo = this.m_TextComponent.textInfo.characterInfo[originalPos];
			int lineNumber = (int)tmp_CharacterInfo.lineNumber;
			if (lineNumber + 1 < this.m_TextComponent.textInfo.lineCount)
			{
				int lastCharacterIndex = this.m_TextComponent.textInfo.lineInfo[lineNumber + 1].lastCharacterIndex;
				int i = this.m_TextComponent.textInfo.lineInfo[lineNumber + 1].firstCharacterIndex;
				while (i < lastCharacterIndex)
				{
					TMP_CharacterInfo tmp_CharacterInfo2 = this.m_TextComponent.textInfo.characterInfo[i];
					float num = (tmp_CharacterInfo.origin - tmp_CharacterInfo2.origin) / (tmp_CharacterInfo2.xAdvance - tmp_CharacterInfo2.origin);
					if (num >= 0f && num <= 1f)
					{
						if (num < 0.5f)
						{
							return i;
						}
						return i + 1;
					}
					else
					{
						i++;
					}
				}
				return lastCharacterIndex;
			}
			if (!goToLastChar)
			{
				return originalPos;
			}
			return this.m_TextComponent.textInfo.characterCount - 1;
		}

		// Token: 0x06001CCE RID: 7374 RVA: 0x000A0B4B File Offset: 0x0009ED4B
		private void MoveDown(bool shift)
		{
			this.MoveDown(shift, true);
		}

		// Token: 0x06001CCF RID: 7375 RVA: 0x000A0B58 File Offset: 0x0009ED58
		private void MoveDown(bool shift, bool goToLastChar)
		{
			if (this.hasSelection && !shift)
			{
				this.caretPositionInternal = (this.caretSelectPositionInternal = Mathf.Max(this.caretPositionInternal, this.caretSelectPositionInternal));
			}
			int num = (this.multiLine ? this.LineDownCharacterPosition(this.caretSelectPositionInternal, goToLastChar) : this.text.Length);
			if (shift)
			{
				this.caretSelectPositionInternal = num;
				this.stringSelectPositionInternal = this.GetStringIndexFromCaretPosition(this.caretSelectPositionInternal);
				return;
			}
			this.caretSelectPositionInternal = (this.caretPositionInternal = num);
			this.stringSelectPositionInternal = (this.stringPositionInternal = this.GetStringIndexFromCaretPosition(this.caretSelectPositionInternal));
		}

		// Token: 0x06001CD0 RID: 7376 RVA: 0x000A0BFB File Offset: 0x0009EDFB
		private void MoveUp(bool shift)
		{
			this.MoveUp(shift, true);
		}

		// Token: 0x06001CD1 RID: 7377 RVA: 0x000A0C08 File Offset: 0x0009EE08
		private void MoveUp(bool shift, bool goToFirstChar)
		{
			if (this.hasSelection && !shift)
			{
				this.caretPositionInternal = (this.caretSelectPositionInternal = Mathf.Min(this.caretPositionInternal, this.caretSelectPositionInternal));
			}
			int num = (this.multiLine ? this.LineUpCharacterPosition(this.caretSelectPositionInternal, goToFirstChar) : 0);
			if (shift)
			{
				this.caretSelectPositionInternal = num;
				this.stringSelectPositionInternal = this.GetStringIndexFromCaretPosition(this.caretSelectPositionInternal);
				return;
			}
			this.caretSelectPositionInternal = (this.caretPositionInternal = num);
			this.stringSelectPositionInternal = (this.stringPositionInternal = this.GetStringIndexFromCaretPosition(this.caretSelectPositionInternal));
		}

		// Token: 0x06001CD2 RID: 7378 RVA: 0x000A0CA4 File Offset: 0x0009EEA4
		private void Delete()
		{
			if (this.m_ReadOnly)
			{
				return;
			}
			if (this.stringPositionInternal == this.stringSelectPositionInternal)
			{
				return;
			}
			if (this.stringPositionInternal < this.stringSelectPositionInternal)
			{
				this.m_Text = this.text.Substring(0, this.stringPositionInternal) + this.text.Substring(this.stringSelectPositionInternal, this.text.Length - this.stringSelectPositionInternal);
				this.stringSelectPositionInternal = this.stringPositionInternal;
				return;
			}
			this.m_Text = this.text.Substring(0, this.stringSelectPositionInternal) + this.text.Substring(this.stringPositionInternal, this.text.Length - this.stringPositionInternal);
			this.stringPositionInternal = this.stringSelectPositionInternal;
		}

		// Token: 0x06001CD3 RID: 7379 RVA: 0x000A0D70 File Offset: 0x0009EF70
		private void ForwardSpace()
		{
			if (this.m_ReadOnly)
			{
				return;
			}
			if (this.hasSelection)
			{
				this.Delete();
				this.SendOnValueChangedAndUpdateLabel();
				return;
			}
			if (this.stringPositionInternal < this.text.Length)
			{
				this.m_Text = this.text.Remove(this.stringPositionInternal, 1);
				this.SendOnValueChangedAndUpdateLabel();
			}
		}

		// Token: 0x06001CD4 RID: 7380 RVA: 0x000A0DCC File Offset: 0x0009EFCC
		private void Backspace()
		{
			if (this.m_ReadOnly)
			{
				return;
			}
			if (this.hasSelection)
			{
				this.Delete();
				this.SendOnValueChangedAndUpdateLabel();
				return;
			}
			if (this.stringPositionInternal > 0)
			{
				this.m_Text = this.text.Remove(this.stringPositionInternal - 1, 1);
				this.stringSelectPositionInternal = --this.stringPositionInternal;
				this.m_isLastKeyBackspace = true;
				this.SendOnValueChangedAndUpdateLabel();
			}
		}

		// Token: 0x06001CD5 RID: 7381 RVA: 0x000A0E40 File Offset: 0x0009F040
		private void Insert(char c)
		{
			if (this.m_ReadOnly)
			{
				return;
			}
			string text = c.ToString();
			this.Delete();
			if (this.characterLimit > 0 && this.text.Length >= this.characterLimit)
			{
				return;
			}
			this.m_Text = this.text.Insert(this.m_StringPosition, text);
			this.stringSelectPositionInternal = (this.stringPositionInternal += text.Length);
			this.SendOnValueChanged();
		}

		// Token: 0x06001CD6 RID: 7382 RVA: 0x000A0EBB File Offset: 0x0009F0BB
		private void SendOnValueChangedAndUpdateLabel()
		{
			this.SendOnValueChanged();
			this.UpdateLabel();
		}

		// Token: 0x06001CD7 RID: 7383 RVA: 0x000A0EC9 File Offset: 0x0009F0C9
		private void SendOnValueChanged()
		{
			if (this.onValueChanged != null)
			{
				this.onValueChanged.Invoke(this.text);
			}
		}

		// Token: 0x06001CD8 RID: 7384 RVA: 0x000A0EE4 File Offset: 0x0009F0E4
		protected void SendOnSubmit()
		{
			if (this.onEndEdit != null)
			{
				this.onEndEdit.Invoke(this.m_Text);
			}
		}

		// Token: 0x06001CD9 RID: 7385 RVA: 0x000A0EFF File Offset: 0x0009F0FF
		protected void SendOnFocusLost()
		{
			if (this.onFocusLost != null)
			{
				this.onFocusLost.Invoke(this.m_Text);
			}
		}

		// Token: 0x06001CDA RID: 7386 RVA: 0x000A0F1C File Offset: 0x0009F11C
		protected virtual void Append(string input)
		{
			if (this.m_ReadOnly)
			{
				return;
			}
			if (!this.InPlaceEditing())
			{
				return;
			}
			int i = 0;
			int length = input.Length;
			while (i < length)
			{
				char c = input[i];
				if (c >= ' ' || c == '\t' || c == '\r' || c == '\n' || c == '\n')
				{
					this.Append(c);
				}
				i++;
			}
		}

		// Token: 0x06001CDB RID: 7387 RVA: 0x000A0F78 File Offset: 0x0009F178
		protected virtual void Append(char input)
		{
			if (this.m_ReadOnly)
			{
				return;
			}
			if (!this.InPlaceEditing())
			{
				return;
			}
			if (this.onValidateInput != null)
			{
				input = this.onValidateInput(this.text, this.stringPositionInternal, input);
			}
			else if (this.characterValidation != TMP_InputField.CharacterValidation.None)
			{
				input = this.Validate(this.text, this.stringPositionInternal, input);
			}
			if (input == '\0')
			{
				return;
			}
			this.Insert(input);
		}

		// Token: 0x06001CDC RID: 7388 RVA: 0x000A0FE4 File Offset: 0x0009F1E4
		protected void UpdateLabel()
		{
			if (this.m_TextComponent != null && this.m_TextComponent.font != null)
			{
				string text;
				if (Input.compositionString.Length > 0)
				{
					text = this.text.Substring(0, this.m_StringPosition) + Input.compositionString + this.text.Substring(this.m_StringPosition);
				}
				else
				{
					text = this.text;
				}
				string text2;
				if (this.inputType == TMP_InputField.InputType.Password)
				{
					text2 = new string(this.asteriskChar, text.Length);
				}
				else
				{
					text2 = text;
				}
				bool flag = string.IsNullOrEmpty(text);
				if (this.m_Placeholder != null)
				{
					this.m_Placeholder.enabled = flag;
				}
				if (!this.m_AllowInput)
				{
					this.m_DrawStart = 0;
					this.m_DrawEnd = this.m_Text.Length;
				}
				if (!flag)
				{
					this.SetCaretVisible();
				}
				this.m_TextComponent.text = text2 + "\u200b";
				this.MarkGeometryAsDirty();
			}
		}

		// Token: 0x06001CDD RID: 7389 RVA: 0x000A10E4 File Offset: 0x0009F2E4
		private int GetCaretPositionFromStringIndex(int stringIndex)
		{
			int characterCount = this.m_TextComponent.textInfo.characterCount;
			for (int i = 0; i < characterCount; i++)
			{
				if ((int)this.m_TextComponent.textInfo.characterInfo[i].index >= stringIndex)
				{
					return i;
				}
			}
			return characterCount;
		}

		// Token: 0x06001CDE RID: 7390 RVA: 0x000A112F File Offset: 0x0009F32F
		private int GetStringIndexFromCaretPosition(int caretPosition)
		{
			return (int)this.m_TextComponent.textInfo.characterInfo[caretPosition].index;
		}

		// Token: 0x06001CDF RID: 7391 RVA: 0x000A114C File Offset: 0x0009F34C
		public void ForceLabelUpdate()
		{
			this.UpdateLabel();
		}

		// Token: 0x06001CE0 RID: 7392 RVA: 0x000A1154 File Offset: 0x0009F354
		private void MarkGeometryAsDirty()
		{
			CanvasUpdateRegistry.RegisterCanvasElementForGraphicRebuild(this);
		}

		// Token: 0x06001CE1 RID: 7393 RVA: 0x000A115C File Offset: 0x0009F35C
		public virtual void Rebuild(CanvasUpdate update)
		{
			if (update == CanvasUpdate.LatePreRender)
			{
				this.UpdateGeometry();
			}
		}

		// Token: 0x06001CE2 RID: 7394 RVA: 0x000A1168 File Offset: 0x0009F368
		public virtual void LayoutComplete()
		{
		}

		// Token: 0x06001CE3 RID: 7395 RVA: 0x000A116A File Offset: 0x0009F36A
		public virtual void GraphicUpdateComplete()
		{
		}

		// Token: 0x06001CE4 RID: 7396 RVA: 0x000A116C File Offset: 0x0009F36C
		private void UpdateGeometry()
		{
			if (!this.shouldHideMobileInput)
			{
				return;
			}
			if (this.m_CachedInputRenderer == null && this.m_TextComponent != null)
			{
				GameObject gameObject = new GameObject(base.transform.name + " Input Caret");
				gameObject.hideFlags = HideFlags.DontSave;
				gameObject.transform.SetParent(this.m_TextComponent.transform.parent);
				gameObject.transform.SetAsFirstSibling();
				gameObject.layer = base.gameObject.layer;
				this.caretRectTrans = gameObject.AddComponent<RectTransform>();
				this.m_CachedInputRenderer = gameObject.AddComponent<CanvasRenderer>();
				this.m_CachedInputRenderer.SetMaterial(Graphic.defaultGraphicMaterial, Texture2D.whiteTexture);
				gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
				this.AssignPositioningIfNeeded();
			}
			if (this.m_CachedInputRenderer == null)
			{
				return;
			}
			this.OnFillVBO(this.mesh);
			this.m_CachedInputRenderer.SetMesh(this.mesh);
		}

		// Token: 0x06001CE5 RID: 7397 RVA: 0x000A126C File Offset: 0x0009F46C
		private void AssignPositioningIfNeeded()
		{
			if (this.m_TextComponent != null && this.caretRectTrans != null && (this.caretRectTrans.localPosition != this.m_TextComponent.rectTransform.localPosition || this.caretRectTrans.localRotation != this.m_TextComponent.rectTransform.localRotation || this.caretRectTrans.localScale != this.m_TextComponent.rectTransform.localScale || this.caretRectTrans.anchorMin != this.m_TextComponent.rectTransform.anchorMin || this.caretRectTrans.anchorMax != this.m_TextComponent.rectTransform.anchorMax || this.caretRectTrans.anchoredPosition != this.m_TextComponent.rectTransform.anchoredPosition || this.caretRectTrans.sizeDelta != this.m_TextComponent.rectTransform.sizeDelta || this.caretRectTrans.pivot != this.m_TextComponent.rectTransform.pivot))
			{
				this.caretRectTrans.localPosition = this.m_TextComponent.rectTransform.localPosition;
				this.caretRectTrans.localRotation = this.m_TextComponent.rectTransform.localRotation;
				this.caretRectTrans.localScale = this.m_TextComponent.rectTransform.localScale;
				this.caretRectTrans.anchorMin = this.m_TextComponent.rectTransform.anchorMin;
				this.caretRectTrans.anchorMax = this.m_TextComponent.rectTransform.anchorMax;
				this.caretRectTrans.anchoredPosition = this.m_TextComponent.rectTransform.anchoredPosition;
				this.caretRectTrans.sizeDelta = this.m_TextComponent.rectTransform.sizeDelta;
				this.caretRectTrans.pivot = this.m_TextComponent.rectTransform.pivot;
			}
		}

		// Token: 0x06001CE6 RID: 7398 RVA: 0x000A1494 File Offset: 0x0009F694
		private void OnFillVBO(Mesh vbo)
		{
			using (VertexHelper vertexHelper = new VertexHelper())
			{
				if (!this.isFocused)
				{
					vertexHelper.FillMesh(vbo);
				}
				else
				{
					if (!this.hasSelection)
					{
						this.GenerateCaret(vertexHelper, Vector2.zero);
					}
					else
					{
						this.GenerateHightlight(vertexHelper, Vector2.zero);
					}
					vertexHelper.FillMesh(vbo);
				}
			}
		}

		// Token: 0x06001CE7 RID: 7399 RVA: 0x000A1500 File Offset: 0x0009F700
		private void GenerateCaret(VertexHelper vbo, Vector2 roundingOffset)
		{
			if (!this.m_CaretVisible)
			{
				return;
			}
			if (this.m_CursorVerts == null)
			{
				this.CreateCursorVerts();
			}
			float num = (float)this.m_CaretWidth;
			int characterCount = this.m_TextComponent.textInfo.characterCount;
			Vector2 zero = Vector2.zero;
			this.caretPositionInternal = this.GetCaretPositionFromStringIndex(this.stringPositionInternal);
			TMP_CharacterInfo tmp_CharacterInfo;
			float num2;
			if (this.caretPositionInternal == 0)
			{
				tmp_CharacterInfo = this.m_TextComponent.textInfo.characterInfo[0];
				zero = new Vector2(tmp_CharacterInfo.origin, tmp_CharacterInfo.descender);
				num2 = tmp_CharacterInfo.ascender - tmp_CharacterInfo.descender;
			}
			else if (this.caretPositionInternal < characterCount)
			{
				tmp_CharacterInfo = this.m_TextComponent.textInfo.characterInfo[this.caretPositionInternal];
				zero = new Vector2(tmp_CharacterInfo.origin, tmp_CharacterInfo.descender);
				num2 = tmp_CharacterInfo.ascender - tmp_CharacterInfo.descender;
			}
			else
			{
				tmp_CharacterInfo = this.m_TextComponent.textInfo.characterInfo[characterCount - 1];
				zero = new Vector2(tmp_CharacterInfo.xAdvance, tmp_CharacterInfo.descender);
				num2 = tmp_CharacterInfo.ascender - tmp_CharacterInfo.descender;
			}
			this.AdjustRectTransformRelativeToViewport(zero, num2, tmp_CharacterInfo.isVisible);
			float num3 = zero.y + num2;
			float num4 = num3 - Mathf.Min(num2, this.m_TextComponent.rectTransform.rect.height);
			this.m_CursorVerts[0].position = new Vector3(zero.x, num4, 0f);
			this.m_CursorVerts[1].position = new Vector3(zero.x, num3, 0f);
			this.m_CursorVerts[2].position = new Vector3(zero.x + num, num3, 0f);
			this.m_CursorVerts[3].position = new Vector3(zero.x + num, num4, 0f);
			this.m_CursorVerts[0].color = this.caretColor;
			this.m_CursorVerts[1].color = this.caretColor;
			this.m_CursorVerts[2].color = this.caretColor;
			this.m_CursorVerts[3].color = this.caretColor;
			vbo.AddUIVertexQuad(this.m_CursorVerts);
			int height = Screen.height;
			zero.y = (float)height - zero.y;
			Input.compositionCursorPos = zero;
		}

		// Token: 0x06001CE8 RID: 7400 RVA: 0x000A1798 File Offset: 0x0009F998
		private void CreateCursorVerts()
		{
			this.m_CursorVerts = new UIVertex[4];
			for (int i = 0; i < this.m_CursorVerts.Length; i++)
			{
				this.m_CursorVerts[i] = UIVertex.simpleVert;
				this.m_CursorVerts[i].uv0 = Vector2.zero;
			}
		}

		// Token: 0x06001CE9 RID: 7401 RVA: 0x000A17F0 File Offset: 0x0009F9F0
		private void GenerateHightlight(VertexHelper vbo, Vector2 roundingOffset)
		{
			TMP_TextInfo textInfo = this.m_TextComponent.textInfo;
			this.caretPositionInternal = this.GetCaretPositionFromStringIndex(this.stringPositionInternal);
			this.caretSelectPositionInternal = this.GetCaretPositionFromStringIndex(this.stringSelectPositionInternal);
			Debug.Log("StringPosition:" + this.stringPositionInternal.ToString() + "  StringSelectPosition:" + this.stringSelectPositionInternal.ToString());
			Vector2 vector;
			float num;
			if (this.caretSelectPositionInternal < textInfo.characterCount)
			{
				vector = new Vector2(textInfo.characterInfo[this.caretSelectPositionInternal].origin, textInfo.characterInfo[this.caretSelectPositionInternal].descender);
				num = textInfo.characterInfo[this.caretSelectPositionInternal].ascender - textInfo.characterInfo[this.caretSelectPositionInternal].descender;
			}
			else
			{
				vector = new Vector2(textInfo.characterInfo[this.caretSelectPositionInternal - 1].xAdvance, textInfo.characterInfo[this.caretSelectPositionInternal - 1].descender);
				num = textInfo.characterInfo[this.caretSelectPositionInternal - 1].ascender - textInfo.characterInfo[this.caretSelectPositionInternal - 1].descender;
			}
			this.AdjustRectTransformRelativeToViewport(vector, num, true);
			int num2 = Mathf.Max(0, this.caretPositionInternal);
			int num3 = Mathf.Max(0, this.caretSelectPositionInternal);
			if (num2 > num3)
			{
				int num4 = num2;
				num2 = num3;
				num3 = num4;
			}
			num3--;
			int num5 = (int)textInfo.characterInfo[num2].lineNumber;
			int num6 = textInfo.lineInfo[num5].lastCharacterIndex;
			UIVertex simpleVert = UIVertex.simpleVert;
			simpleVert.uv0 = Vector2.zero;
			simpleVert.color = this.selectionColor;
			int num7 = num2;
			while (num7 <= num3 && num7 < textInfo.characterCount)
			{
				if (num7 == num6 || num7 == num3)
				{
					TMP_CharacterInfo tmp_CharacterInfo = textInfo.characterInfo[num2];
					TMP_CharacterInfo tmp_CharacterInfo2 = textInfo.characterInfo[num7];
					Vector2 vector2 = new Vector2(tmp_CharacterInfo.origin, tmp_CharacterInfo.ascender);
					Vector2 vector3 = new Vector2(tmp_CharacterInfo2.xAdvance, tmp_CharacterInfo2.descender);
					Vector2 min = this.m_TextViewport.rect.min;
					Vector2 max = this.m_TextViewport.rect.max;
					float num8 = this.m_TextComponent.rectTransform.anchoredPosition.x + vector2.x - min.x;
					if (num8 < 0f)
					{
						vector2.x -= num8;
					}
					float num9 = this.m_TextComponent.rectTransform.anchoredPosition.y + vector3.y - min.y;
					if (num9 < 0f)
					{
						vector3.y -= num9;
					}
					float num10 = max.x - (this.m_TextComponent.rectTransform.anchoredPosition.x + vector3.x);
					if (num10 < 0f)
					{
						vector3.x += num10;
					}
					float num11 = max.y - (this.m_TextComponent.rectTransform.anchoredPosition.y + vector2.y);
					if (num11 < 0f)
					{
						vector2.y += num11;
					}
					if (this.m_TextComponent.rectTransform.anchoredPosition.y + vector2.y >= min.y && this.m_TextComponent.rectTransform.anchoredPosition.y + vector3.y <= max.y)
					{
						int currentVertCount = vbo.currentVertCount;
						simpleVert.position = new Vector3(vector2.x, vector3.y, 0f);
						vbo.AddVert(simpleVert);
						simpleVert.position = new Vector3(vector3.x, vector3.y, 0f);
						vbo.AddVert(simpleVert);
						simpleVert.position = new Vector3(vector3.x, vector2.y, 0f);
						vbo.AddVert(simpleVert);
						simpleVert.position = new Vector3(vector2.x, vector2.y, 0f);
						vbo.AddVert(simpleVert);
						vbo.AddTriangle(currentVertCount, currentVertCount + 1, currentVertCount + 2);
						vbo.AddTriangle(currentVertCount + 2, currentVertCount + 3, currentVertCount);
					}
					num2 = num7 + 1;
					num5++;
					if (num5 < textInfo.lineCount)
					{
						num6 = textInfo.lineInfo[num5].lastCharacterIndex;
					}
				}
				num7++;
			}
		}

		// Token: 0x06001CEA RID: 7402 RVA: 0x000A1C9C File Offset: 0x0009FE9C
		private void AdjustRectTransformRelativeToViewport(Vector2 startPosition, float height, bool isCharVisible)
		{
			float xMin = this.m_TextViewport.rect.xMin;
			float xMax = this.m_TextViewport.rect.xMax;
			float num = xMax - (this.m_TextComponent.rectTransform.anchoredPosition.x + startPosition.x + this.m_TextComponent.margin.z);
			if (num < 0f && (!this.multiLine || (this.multiLine && isCharVisible)))
			{
				this.m_TextComponent.rectTransform.anchoredPosition += new Vector2(num, 0f);
				this.AssignPositioningIfNeeded();
			}
			float num2 = this.m_TextComponent.rectTransform.anchoredPosition.x + startPosition.x - this.m_TextComponent.margin.x - xMin;
			if (num2 < 0f)
			{
				this.m_TextComponent.rectTransform.anchoredPosition += new Vector2(-num2, 0f);
				this.AssignPositioningIfNeeded();
			}
			if (this.m_LineType != TMP_InputField.LineType.SingleLine)
			{
				float num3 = this.m_TextViewport.rect.yMax - (this.m_TextComponent.rectTransform.anchoredPosition.y + startPosition.y + height);
				if (num3 < -0.0001f)
				{
					this.m_TextComponent.rectTransform.anchoredPosition += new Vector2(0f, num3);
					this.AssignPositioningIfNeeded();
				}
				float num4 = this.m_TextComponent.rectTransform.anchoredPosition.y + startPosition.y - this.m_TextViewport.rect.yMin;
				if (num4 < 0f)
				{
					this.m_TextComponent.rectTransform.anchoredPosition -= new Vector2(0f, num4);
					this.AssignPositioningIfNeeded();
				}
			}
			if (this.m_isLastKeyBackspace)
			{
				float num5 = this.m_TextComponent.rectTransform.anchoredPosition.x + this.m_TextComponent.textInfo.characterInfo[0].origin - this.m_TextComponent.margin.x;
				float num6 = this.m_TextComponent.rectTransform.anchoredPosition.x + this.m_TextComponent.textInfo.characterInfo[this.m_TextComponent.textInfo.characterCount - 1].origin + this.m_TextComponent.margin.z;
				if (this.m_TextComponent.rectTransform.anchoredPosition.x + startPosition.x <= xMin + 0.0001f)
				{
					if (num5 < xMin)
					{
						float num7 = Mathf.Min((xMax - xMin) / 2f, xMin - num5);
						this.m_TextComponent.rectTransform.anchoredPosition += new Vector2(num7, 0f);
						this.AssignPositioningIfNeeded();
					}
				}
				else if (num6 < xMax && num5 < xMin)
				{
					float num8 = Mathf.Min(xMax - num6, xMin - num5);
					this.m_TextComponent.rectTransform.anchoredPosition += new Vector2(num8, 0f);
					this.AssignPositioningIfNeeded();
				}
				this.m_isLastKeyBackspace = false;
			}
		}

		// Token: 0x06001CEB RID: 7403 RVA: 0x000A1FF0 File Offset: 0x000A01F0
		protected char Validate(string text, int pos, char ch)
		{
			if (this.characterValidation == TMP_InputField.CharacterValidation.None || !base.enabled)
			{
				return ch;
			}
			if (this.characterValidation == TMP_InputField.CharacterValidation.Integer || this.characterValidation == TMP_InputField.CharacterValidation.Decimal)
			{
				bool flag = pos == 0 && text.Length > 0 && text[0] == '-';
				bool flag2 = this.stringPositionInternal == 0 || this.stringSelectPositionInternal == 0;
				if (!flag)
				{
					if (ch >= '0' && ch <= '9')
					{
						return ch;
					}
					if (ch == '-' && (pos == 0 || flag2))
					{
						return ch;
					}
					if (ch == '.' && this.characterValidation == TMP_InputField.CharacterValidation.Decimal && !text.Contains("."))
					{
						return ch;
					}
				}
			}
			else if (this.characterValidation == TMP_InputField.CharacterValidation.Alphanumeric)
			{
				if (ch >= 'A' && ch <= 'Z')
				{
					return ch;
				}
				if (ch >= 'a' && ch <= 'z')
				{
					return ch;
				}
				if (ch >= '0' && ch <= '9')
				{
					return ch;
				}
			}
			else if (this.characterValidation == TMP_InputField.CharacterValidation.Name)
			{
				char c = ((text.Length > 0) ? text[Mathf.Clamp(pos, 0, text.Length - 1)] : ' ');
				char c2 = ((text.Length > 0) ? text[Mathf.Clamp(pos + 1, 0, text.Length - 1)] : '\n');
				if (char.IsLetter(ch))
				{
					if (char.IsLower(ch) && c == ' ')
					{
						return char.ToUpper(ch);
					}
					if (char.IsUpper(ch) && c != ' ' && c != '\'')
					{
						return char.ToLower(ch);
					}
					return ch;
				}
				else if (ch == '\'')
				{
					if (c != ' ' && c != '\'' && c2 != '\'' && !text.Contains("'"))
					{
						return ch;
					}
				}
				else if (ch == ' ' && c != ' ' && c != '\'' && c2 != ' ' && c2 != '\'')
				{
					return ch;
				}
			}
			else if (this.characterValidation == TMP_InputField.CharacterValidation.EmailAddress)
			{
				if (ch >= 'A' && ch <= 'Z')
				{
					return ch;
				}
				if (ch >= 'a' && ch <= 'z')
				{
					return ch;
				}
				if (ch >= '0' && ch <= '9')
				{
					return ch;
				}
				if (ch == '@' && text.IndexOf('@') == -1)
				{
					return ch;
				}
				if ("!#$%&'*+-/=?^_`{|}~".IndexOf(ch) != -1)
				{
					return ch;
				}
				if (ch == '.')
				{
					int num = (int)((text.Length > 0) ? text[Mathf.Clamp(pos, 0, text.Length - 1)] : ' ');
					char c3 = ((text.Length > 0) ? text[Mathf.Clamp(pos + 1, 0, text.Length - 1)] : '\n');
					if (num != 46 && c3 != '.')
					{
						return ch;
					}
				}
			}
			return '\0';
		}

		// Token: 0x06001CEC RID: 7404 RVA: 0x000A2258 File Offset: 0x000A0458
		public void ActivateInputField()
		{
			if (this.m_TextComponent == null || this.m_TextComponent.font == null || !this.IsActive() || !this.IsInteractable())
			{
				return;
			}
			if (this.isFocused && this.m_Keyboard != null && !this.m_Keyboard.active)
			{
				this.m_Keyboard.active = true;
				this.m_Keyboard.text = this.m_Text;
			}
			this.m_HasLostFocus = false;
			this.m_ShouldActivateNextUpdate = true;
		}

		// Token: 0x06001CED RID: 7405 RVA: 0x000A22E0 File Offset: 0x000A04E0
		private void ActivateInputFieldInternal()
		{
			if (EventSystem.current == null)
			{
				return;
			}
			if (EventSystem.current.currentSelectedGameObject != base.gameObject)
			{
				EventSystem.current.SetSelectedGameObject(base.gameObject);
			}
			if (TouchScreenKeyboard.isSupported)
			{
				if (Input.touchSupported)
				{
					TouchScreenKeyboard.hideInput = this.shouldHideMobileInput;
				}
				this.m_Keyboard = ((this.inputType == TMP_InputField.InputType.Password) ? TouchScreenKeyboard.Open(this.m_Text, this.keyboardType, false, this.multiLine, true) : TouchScreenKeyboard.Open(this.m_Text, this.keyboardType, this.inputType == TMP_InputField.InputType.AutoCorrect, this.multiLine));
				this.MoveTextEnd(false);
			}
			else
			{
				Input.imeCompositionMode = IMECompositionMode.On;
				this.OnFocus();
			}
			this.m_AllowInput = true;
			this.m_OriginalText = this.text;
			this.m_WasCanceled = false;
			this.SetCaretVisible();
			this.UpdateLabel();
		}

		// Token: 0x06001CEE RID: 7406 RVA: 0x000A23C0 File Offset: 0x000A05C0
		public override void OnSelect(BaseEventData eventData)
		{
			Debug.Log("OnSelect()");
			base.OnSelect(eventData);
			this.ActivateInputField();
		}

		// Token: 0x06001CEF RID: 7407 RVA: 0x000A23D9 File Offset: 0x000A05D9
		public virtual void OnPointerClick(PointerEventData eventData)
		{
			if (eventData.button != PointerEventData.InputButton.Left)
			{
				return;
			}
			this.ActivateInputField();
		}

		// Token: 0x06001CF0 RID: 7408 RVA: 0x000A23EC File Offset: 0x000A05EC
		public void DeactivateInputField()
		{
			if (!this.m_AllowInput)
			{
				return;
			}
			this.m_HasDoneFocusTransition = false;
			this.m_AllowInput = false;
			if (this.m_Placeholder != null)
			{
				this.m_Placeholder.enabled = string.IsNullOrEmpty(this.m_Text);
			}
			if (this.m_TextComponent != null && this.IsInteractable())
			{
				if (this.m_WasCanceled)
				{
					this.text = this.m_OriginalText;
				}
				if (this.m_Keyboard != null)
				{
					this.m_Keyboard.active = false;
					this.m_Keyboard = null;
				}
				this.m_StringPosition = (this.m_StringSelectPosition = 0);
				this.m_TextComponent.rectTransform.localPosition = Vector3.zero;
				if (this.caretRectTrans != null)
				{
					this.caretRectTrans.localPosition = Vector3.zero;
				}
				this.SendOnSubmit();
				if (this.m_HasLostFocus)
				{
					this.SendOnFocusLost();
				}
				Input.imeCompositionMode = IMECompositionMode.Auto;
			}
			this.MarkGeometryAsDirty();
		}

		// Token: 0x06001CF1 RID: 7409 RVA: 0x000A24E2 File Offset: 0x000A06E2
		public override void OnDeselect(BaseEventData eventData)
		{
			Debug.Log("OnDeselect()");
			this.m_HasLostFocus = true;
			this.DeactivateInputField();
			base.OnDeselect(eventData);
		}

		// Token: 0x06001CF2 RID: 7410 RVA: 0x000A2502 File Offset: 0x000A0702
		public virtual void OnSubmit(BaseEventData eventData)
		{
			Debug.Log("OnSubmit()");
			if (!this.IsActive() || !this.IsInteractable())
			{
				return;
			}
			if (!this.isFocused)
			{
				this.m_ShouldActivateNextUpdate = true;
			}
		}

		// Token: 0x06001CF3 RID: 7411 RVA: 0x000A2530 File Offset: 0x000A0730
		private void EnforceContentType()
		{
			switch (this.contentType)
			{
			case TMP_InputField.ContentType.Standard:
				this.m_InputType = TMP_InputField.InputType.Standard;
				this.m_KeyboardType = TouchScreenKeyboardType.Default;
				this.m_CharacterValidation = TMP_InputField.CharacterValidation.None;
				return;
			case TMP_InputField.ContentType.Autocorrected:
				this.m_InputType = TMP_InputField.InputType.AutoCorrect;
				this.m_KeyboardType = TouchScreenKeyboardType.Default;
				this.m_CharacterValidation = TMP_InputField.CharacterValidation.None;
				return;
			case TMP_InputField.ContentType.IntegerNumber:
				this.m_LineType = TMP_InputField.LineType.SingleLine;
				this.m_TextComponent.enableWordWrapping = false;
				this.m_InputType = TMP_InputField.InputType.Standard;
				this.m_KeyboardType = TouchScreenKeyboardType.NumberPad;
				this.m_CharacterValidation = TMP_InputField.CharacterValidation.Integer;
				return;
			case TMP_InputField.ContentType.DecimalNumber:
				this.m_LineType = TMP_InputField.LineType.SingleLine;
				this.m_TextComponent.enableWordWrapping = false;
				this.m_InputType = TMP_InputField.InputType.Standard;
				this.m_KeyboardType = TouchScreenKeyboardType.NumbersAndPunctuation;
				this.m_CharacterValidation = TMP_InputField.CharacterValidation.Decimal;
				return;
			case TMP_InputField.ContentType.Alphanumeric:
				this.m_LineType = TMP_InputField.LineType.SingleLine;
				this.m_TextComponent.enableWordWrapping = false;
				this.m_InputType = TMP_InputField.InputType.Standard;
				this.m_KeyboardType = TouchScreenKeyboardType.ASCIICapable;
				this.m_CharacterValidation = TMP_InputField.CharacterValidation.Alphanumeric;
				return;
			case TMP_InputField.ContentType.Name:
				this.m_LineType = TMP_InputField.LineType.SingleLine;
				this.m_TextComponent.enableWordWrapping = false;
				this.m_InputType = TMP_InputField.InputType.Standard;
				this.m_KeyboardType = TouchScreenKeyboardType.Default;
				this.m_CharacterValidation = TMP_InputField.CharacterValidation.Name;
				return;
			case TMP_InputField.ContentType.EmailAddress:
				this.m_LineType = TMP_InputField.LineType.SingleLine;
				this.m_TextComponent.enableWordWrapping = false;
				this.m_InputType = TMP_InputField.InputType.Standard;
				this.m_KeyboardType = TouchScreenKeyboardType.EmailAddress;
				this.m_CharacterValidation = TMP_InputField.CharacterValidation.EmailAddress;
				return;
			case TMP_InputField.ContentType.Password:
				this.m_LineType = TMP_InputField.LineType.SingleLine;
				this.m_TextComponent.enableWordWrapping = false;
				this.m_InputType = TMP_InputField.InputType.Password;
				this.m_KeyboardType = TouchScreenKeyboardType.Default;
				this.m_CharacterValidation = TMP_InputField.CharacterValidation.None;
				return;
			case TMP_InputField.ContentType.Pin:
				this.m_LineType = TMP_InputField.LineType.SingleLine;
				this.m_TextComponent.enableWordWrapping = false;
				this.m_InputType = TMP_InputField.InputType.Password;
				this.m_KeyboardType = TouchScreenKeyboardType.NumberPad;
				this.m_CharacterValidation = TMP_InputField.CharacterValidation.Integer;
				return;
			default:
				return;
			}
		}

		// Token: 0x06001CF4 RID: 7412 RVA: 0x000A26B9 File Offset: 0x000A08B9
		private void SetTextComponentWrapMode()
		{
			if (this.m_TextComponent == null)
			{
				return;
			}
			if (this.m_LineType == TMP_InputField.LineType.SingleLine)
			{
				this.m_TextComponent.enableWordWrapping = false;
				return;
			}
			this.m_TextComponent.enableWordWrapping = true;
		}

		// Token: 0x06001CF5 RID: 7413 RVA: 0x000A26EB File Offset: 0x000A08EB
		private void SetTextComponentRichTextMode()
		{
			if (this.m_TextComponent == null)
			{
				return;
			}
			this.m_TextComponent.richText = this.m_RichText;
		}

		// Token: 0x06001CF6 RID: 7414 RVA: 0x000A2710 File Offset: 0x000A0910
		private void SetToCustomIfContentTypeIsNot(params TMP_InputField.ContentType[] allowedContentTypes)
		{
			if (this.contentType == TMP_InputField.ContentType.Custom)
			{
				return;
			}
			for (int i = 0; i < allowedContentTypes.Length; i++)
			{
				if (this.contentType == allowedContentTypes[i])
				{
					return;
				}
			}
			this.contentType = TMP_InputField.ContentType.Custom;
		}

		// Token: 0x06001CF7 RID: 7415 RVA: 0x000A274A File Offset: 0x000A094A
		private void SetToCustom()
		{
			if (this.contentType == TMP_InputField.ContentType.Custom)
			{
				return;
			}
			this.contentType = TMP_InputField.ContentType.Custom;
		}

		// Token: 0x06001CF8 RID: 7416 RVA: 0x000A275F File Offset: 0x000A095F
		protected override void DoStateTransition(Selectable.SelectionState state, bool instant)
		{
			if (this.m_HasDoneFocusTransition)
			{
				state = Selectable.SelectionState.Highlighted;
			}
			else if (state == Selectable.SelectionState.Pressed)
			{
				this.m_HasDoneFocusTransition = true;
			}
			base.DoStateTransition(state, instant);
		}

		// Token: 0x06001CFA RID: 7418 RVA: 0x000A2799 File Offset: 0x000A0999
		Transform ICanvasElement.get_transform()
		{
			return base.transform;
		}

		// Token: 0x0400187A RID: 6266
		protected TouchScreenKeyboard m_Keyboard;

		// Token: 0x0400187B RID: 6267
		private static readonly char[] kSeparators = new char[] { ' ', '.', ',', '\t', '\r', '\n' };

		// Token: 0x0400187C RID: 6268
		[SerializeField]
		protected RectTransform m_TextViewport;

		// Token: 0x0400187D RID: 6269
		[SerializeField]
		protected TMP_Text m_TextComponent;

		// Token: 0x0400187E RID: 6270
		protected RectTransform m_TextComponentRectTransform;

		// Token: 0x0400187F RID: 6271
		[SerializeField]
		protected Graphic m_Placeholder;

		// Token: 0x04001880 RID: 6272
		[SerializeField]
		private TMP_InputField.ContentType m_ContentType;

		// Token: 0x04001881 RID: 6273
		[SerializeField]
		private TMP_InputField.InputType m_InputType;

		// Token: 0x04001882 RID: 6274
		[SerializeField]
		private char m_AsteriskChar = '*';

		// Token: 0x04001883 RID: 6275
		[SerializeField]
		private TouchScreenKeyboardType m_KeyboardType;

		// Token: 0x04001884 RID: 6276
		[SerializeField]
		private TMP_InputField.LineType m_LineType;

		// Token: 0x04001885 RID: 6277
		[SerializeField]
		private bool m_HideMobileInput;

		// Token: 0x04001886 RID: 6278
		[SerializeField]
		private TMP_InputField.CharacterValidation m_CharacterValidation;

		// Token: 0x04001887 RID: 6279
		[SerializeField]
		private int m_CharacterLimit;

		// Token: 0x04001888 RID: 6280
		[SerializeField]
		private TMP_InputField.SubmitEvent m_OnEndEdit = new TMP_InputField.SubmitEvent();

		// Token: 0x04001889 RID: 6281
		[SerializeField]
		private TMP_InputField.SubmitEvent m_OnSubmit = new TMP_InputField.SubmitEvent();

		// Token: 0x0400188A RID: 6282
		[SerializeField]
		private TMP_InputField.SubmitEvent m_OnFocusLost = new TMP_InputField.SubmitEvent();

		// Token: 0x0400188B RID: 6283
		[SerializeField]
		private TMP_InputField.OnChangeEvent m_OnValueChanged = new TMP_InputField.OnChangeEvent();

		// Token: 0x0400188C RID: 6284
		[SerializeField]
		private TMP_InputField.OnValidateInput m_OnValidateInput;

		// Token: 0x0400188D RID: 6285
		[SerializeField]
		private Color m_CaretColor = new Color(0.19607843f, 0.19607843f, 0.19607843f, 1f);

		// Token: 0x0400188E RID: 6286
		[SerializeField]
		private bool m_CustomCaretColor;

		// Token: 0x0400188F RID: 6287
		[SerializeField]
		private Color m_SelectionColor = new Color(0.65882355f, 0.80784315f, 1f, 0.7529412f);

		// Token: 0x04001890 RID: 6288
		[SerializeField]
		protected string m_Text = string.Empty;

		// Token: 0x04001891 RID: 6289
		[SerializeField]
		[Range(0f, 4f)]
		private float m_CaretBlinkRate = 0.85f;

		// Token: 0x04001892 RID: 6290
		[SerializeField]
		[Range(1f, 5f)]
		private int m_CaretWidth = 1;

		// Token: 0x04001893 RID: 6291
		[SerializeField]
		private bool m_ReadOnly;

		// Token: 0x04001894 RID: 6292
		[SerializeField]
		private bool m_RichText = true;

		// Token: 0x04001895 RID: 6293
		protected int m_StringPosition;

		// Token: 0x04001896 RID: 6294
		protected int m_StringSelectPosition;

		// Token: 0x04001897 RID: 6295
		protected int m_CaretPosition;

		// Token: 0x04001898 RID: 6296
		protected int m_CaretSelectPosition;

		// Token: 0x04001899 RID: 6297
		private RectTransform caretRectTrans;

		// Token: 0x0400189A RID: 6298
		protected UIVertex[] m_CursorVerts;

		// Token: 0x0400189B RID: 6299
		private CanvasRenderer m_CachedInputRenderer;

		// Token: 0x0400189C RID: 6300
		[NonSerialized]
		protected Mesh m_Mesh;

		// Token: 0x0400189D RID: 6301
		private bool m_AllowInput;

		// Token: 0x0400189E RID: 6302
		private bool m_HasLostFocus;

		// Token: 0x0400189F RID: 6303
		private bool m_ShouldActivateNextUpdate;

		// Token: 0x040018A0 RID: 6304
		private bool m_UpdateDrag;

		// Token: 0x040018A1 RID: 6305
		private bool m_DragPositionOutOfBounds;

		// Token: 0x040018A2 RID: 6306
		private const float kHScrollSpeed = 0.05f;

		// Token: 0x040018A3 RID: 6307
		private const float kVScrollSpeed = 0.1f;

		// Token: 0x040018A4 RID: 6308
		protected bool m_CaretVisible;

		// Token: 0x040018A5 RID: 6309
		private Coroutine m_BlinkCoroutine;

		// Token: 0x040018A6 RID: 6310
		private float m_BlinkStartTime;

		// Token: 0x040018A7 RID: 6311
		protected int m_DrawStart;

		// Token: 0x040018A8 RID: 6312
		protected int m_DrawEnd;

		// Token: 0x040018A9 RID: 6313
		private Coroutine m_DragCoroutine;

		// Token: 0x040018AA RID: 6314
		private string m_OriginalText = "";

		// Token: 0x040018AB RID: 6315
		private bool m_WasCanceled;

		// Token: 0x040018AC RID: 6316
		private bool m_HasDoneFocusTransition;

		// Token: 0x040018AD RID: 6317
		private bool m_isLastKeyBackspace;

		// Token: 0x040018AE RID: 6318
		private const string kEmailSpecialCharacters = "!#$%&'*+-/=?^_`{|}~";

		// Token: 0x040018AF RID: 6319
		private bool isCaretInsideTag;

		// Token: 0x040018B0 RID: 6320
		private Event m_ProcessingEvent = new Event();

		// Token: 0x020005F2 RID: 1522
		public enum ContentType
		{
			// Token: 0x04002392 RID: 9106
			Standard,
			// Token: 0x04002393 RID: 9107
			Autocorrected,
			// Token: 0x04002394 RID: 9108
			IntegerNumber,
			// Token: 0x04002395 RID: 9109
			DecimalNumber,
			// Token: 0x04002396 RID: 9110
			Alphanumeric,
			// Token: 0x04002397 RID: 9111
			Name,
			// Token: 0x04002398 RID: 9112
			EmailAddress,
			// Token: 0x04002399 RID: 9113
			Password,
			// Token: 0x0400239A RID: 9114
			Pin,
			// Token: 0x0400239B RID: 9115
			Custom
		}

		// Token: 0x020005F3 RID: 1523
		public enum InputType
		{
			// Token: 0x0400239D RID: 9117
			Standard,
			// Token: 0x0400239E RID: 9118
			AutoCorrect,
			// Token: 0x0400239F RID: 9119
			Password
		}

		// Token: 0x020005F4 RID: 1524
		public enum CharacterValidation
		{
			// Token: 0x040023A1 RID: 9121
			None,
			// Token: 0x040023A2 RID: 9122
			Integer,
			// Token: 0x040023A3 RID: 9123
			Decimal,
			// Token: 0x040023A4 RID: 9124
			Alphanumeric,
			// Token: 0x040023A5 RID: 9125
			Name,
			// Token: 0x040023A6 RID: 9126
			EmailAddress
		}

		// Token: 0x020005F5 RID: 1525
		public enum LineType
		{
			// Token: 0x040023A8 RID: 9128
			SingleLine,
			// Token: 0x040023A9 RID: 9129
			MultiLineSubmit,
			// Token: 0x040023AA RID: 9130
			MultiLineNewline
		}

		// Token: 0x020005F6 RID: 1526
		// (Invoke) Token: 0x06002C5C RID: 11356
		public delegate char OnValidateInput(string text, int charIndex, char addedChar);

		// Token: 0x020005F7 RID: 1527
		[Serializable]
		public class SubmitEvent : UnityEvent<string>
		{
		}

		// Token: 0x020005F8 RID: 1528
		[Serializable]
		public class OnChangeEvent : UnityEvent<string>
		{
		}

		// Token: 0x020005F9 RID: 1529
		protected enum EditState
		{
			// Token: 0x040023AC RID: 9132
			Continue,
			// Token: 0x040023AD RID: 9133
			Finish
		}
	}
}
