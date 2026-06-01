using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TMPro
{
	// Token: 0x0200029D RID: 669
	[AddComponentMenu("UI/TMP Dropdown", 35)]
	[RequireComponent(typeof(RectTransform))]
	public class TMP_Dropdown : Selectable, IPointerClickHandler, IEventSystemHandler, ISubmitHandler, ICancelHandler
	{
		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06001C2D RID: 7213 RVA: 0x0009DFD5 File Offset: 0x0009C1D5
		// (set) Token: 0x06001C2E RID: 7214 RVA: 0x0009DFDD File Offset: 0x0009C1DD
		public RectTransform template
		{
			get
			{
				return this.m_Template;
			}
			set
			{
				this.m_Template = value;
				this.RefreshShownValue();
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06001C2F RID: 7215 RVA: 0x0009DFEC File Offset: 0x0009C1EC
		// (set) Token: 0x06001C30 RID: 7216 RVA: 0x0009DFF4 File Offset: 0x0009C1F4
		public TMP_Text captionText
		{
			get
			{
				return this.m_CaptionText;
			}
			set
			{
				this.m_CaptionText = value;
				this.RefreshShownValue();
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06001C31 RID: 7217 RVA: 0x0009E003 File Offset: 0x0009C203
		// (set) Token: 0x06001C32 RID: 7218 RVA: 0x0009E00B File Offset: 0x0009C20B
		public Image captionImage
		{
			get
			{
				return this.m_CaptionImage;
			}
			set
			{
				this.m_CaptionImage = value;
				this.RefreshShownValue();
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06001C33 RID: 7219 RVA: 0x0009E01A File Offset: 0x0009C21A
		// (set) Token: 0x06001C34 RID: 7220 RVA: 0x0009E022 File Offset: 0x0009C222
		public TMP_Text itemText
		{
			get
			{
				return this.m_ItemText;
			}
			set
			{
				this.m_ItemText = value;
				this.RefreshShownValue();
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06001C35 RID: 7221 RVA: 0x0009E031 File Offset: 0x0009C231
		// (set) Token: 0x06001C36 RID: 7222 RVA: 0x0009E039 File Offset: 0x0009C239
		public Image itemImage
		{
			get
			{
				return this.m_ItemImage;
			}
			set
			{
				this.m_ItemImage = value;
				this.RefreshShownValue();
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06001C37 RID: 7223 RVA: 0x0009E048 File Offset: 0x0009C248
		// (set) Token: 0x06001C38 RID: 7224 RVA: 0x0009E055 File Offset: 0x0009C255
		public List<TMP_Dropdown.OptionData> options
		{
			get
			{
				return this.m_Options.options;
			}
			set
			{
				this.m_Options.options = value;
				this.RefreshShownValue();
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x06001C39 RID: 7225 RVA: 0x0009E069 File Offset: 0x0009C269
		// (set) Token: 0x06001C3A RID: 7226 RVA: 0x0009E071 File Offset: 0x0009C271
		public TMP_Dropdown.DropdownEvent onValueChanged
		{
			get
			{
				return this.m_OnValueChanged;
			}
			set
			{
				this.m_OnValueChanged = value;
			}
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x06001C3B RID: 7227 RVA: 0x0009E07A File Offset: 0x0009C27A
		// (set) Token: 0x06001C3C RID: 7228 RVA: 0x0009E084 File Offset: 0x0009C284
		public int value
		{
			get
			{
				return this.m_Value;
			}
			set
			{
				if (Application.isPlaying && (value == this.m_Value || this.options.Count == 0))
				{
					return;
				}
				this.m_Value = Mathf.Clamp(value, 0, this.options.Count - 1);
				this.RefreshShownValue();
				this.m_OnValueChanged.Invoke(this.m_Value);
			}
		}

		// Token: 0x06001C3D RID: 7229 RVA: 0x0009E0E0 File Offset: 0x0009C2E0
		protected TMP_Dropdown()
		{
		}

		// Token: 0x06001C3E RID: 7230 RVA: 0x0009E10C File Offset: 0x0009C30C
		protected override void Awake()
		{
			this.m_AlphaTweenRunner = new TweenRunner<FloatTween>();
			this.m_AlphaTweenRunner.Init(this);
			if (this.m_CaptionImage)
			{
				this.m_CaptionImage.enabled = this.m_CaptionImage.sprite != null;
			}
			if (this.m_Template)
			{
				this.m_Template.gameObject.SetActive(false);
			}
		}

		// Token: 0x06001C3F RID: 7231 RVA: 0x0009E178 File Offset: 0x0009C378
		public void RefreshShownValue()
		{
			TMP_Dropdown.OptionData optionData = TMP_Dropdown.s_NoOptionData;
			if (this.options.Count > 0)
			{
				optionData = this.options[Mathf.Clamp(this.m_Value, 0, this.options.Count - 1)];
			}
			if (this.m_CaptionText)
			{
				if (optionData != null && optionData.text != null)
				{
					this.m_CaptionText.text = optionData.text;
				}
				else
				{
					this.m_CaptionText.text = "";
				}
			}
			if (this.m_CaptionImage)
			{
				if (optionData != null)
				{
					this.m_CaptionImage.sprite = optionData.image;
				}
				else
				{
					this.m_CaptionImage.sprite = null;
				}
				this.m_CaptionImage.enabled = this.m_CaptionImage.sprite != null;
			}
		}

		// Token: 0x06001C40 RID: 7232 RVA: 0x0009E244 File Offset: 0x0009C444
		public void AddOptions(List<TMP_Dropdown.OptionData> options)
		{
			this.options.AddRange(options);
			this.RefreshShownValue();
		}

		// Token: 0x06001C41 RID: 7233 RVA: 0x0009E258 File Offset: 0x0009C458
		public void AddOptions(List<string> options)
		{
			for (int i = 0; i < options.Count; i++)
			{
				this.options.Add(new TMP_Dropdown.OptionData(options[i]));
			}
			this.RefreshShownValue();
		}

		// Token: 0x06001C42 RID: 7234 RVA: 0x0009E294 File Offset: 0x0009C494
		public void AddOptions(List<Sprite> options)
		{
			for (int i = 0; i < options.Count; i++)
			{
				this.options.Add(new TMP_Dropdown.OptionData(options[i]));
			}
			this.RefreshShownValue();
		}

		// Token: 0x06001C43 RID: 7235 RVA: 0x0009E2CF File Offset: 0x0009C4CF
		public void ClearOptions()
		{
			this.options.Clear();
			this.RefreshShownValue();
		}

		// Token: 0x06001C44 RID: 7236 RVA: 0x0009E2E4 File Offset: 0x0009C4E4
		private void SetupTemplate()
		{
			this.validTemplate = false;
			if (!this.m_Template)
			{
				Debug.LogError("The dropdown template is not assigned. The template needs to be assigned and must have a child GameObject with a Toggle component serving as the item.", this);
				return;
			}
			GameObject gameObject = this.m_Template.gameObject;
			gameObject.SetActive(true);
			Toggle componentInChildren = this.m_Template.GetComponentInChildren<Toggle>();
			this.validTemplate = true;
			if (!componentInChildren || componentInChildren.transform == this.template)
			{
				this.validTemplate = false;
				Debug.LogError("The dropdown template is not valid. The template must have a child GameObject with a Toggle component serving as the item.", this.template);
			}
			else if (!(componentInChildren.transform.parent is RectTransform))
			{
				this.validTemplate = false;
				Debug.LogError("The dropdown template is not valid. The child GameObject with a Toggle component (the item) must have a RectTransform on its parent.", this.template);
			}
			else if (this.itemText != null && !this.itemText.transform.IsChildOf(componentInChildren.transform))
			{
				this.validTemplate = false;
				Debug.LogError("The dropdown template is not valid. The Item Text must be on the item GameObject or children of it.", this.template);
			}
			else if (this.itemImage != null && !this.itemImage.transform.IsChildOf(componentInChildren.transform))
			{
				this.validTemplate = false;
				Debug.LogError("The dropdown template is not valid. The Item Image must be on the item GameObject or children of it.", this.template);
			}
			if (!this.validTemplate)
			{
				gameObject.SetActive(false);
				return;
			}
			TMP_Dropdown.DropdownItem dropdownItem = componentInChildren.gameObject.AddComponent<TMP_Dropdown.DropdownItem>();
			dropdownItem.text = this.m_ItemText;
			dropdownItem.image = this.m_ItemImage;
			dropdownItem.toggle = componentInChildren;
			dropdownItem.rectTransform = (RectTransform)componentInChildren.transform;
			Canvas orAddComponent = TMP_Dropdown.GetOrAddComponent<Canvas>(gameObject);
			orAddComponent.overrideSorting = true;
			orAddComponent.sortingOrder = 30000;
			TMP_Dropdown.GetOrAddComponent<GraphicRaycaster>(gameObject);
			TMP_Dropdown.GetOrAddComponent<CanvasGroup>(gameObject);
			gameObject.SetActive(false);
			this.validTemplate = true;
		}

		// Token: 0x06001C45 RID: 7237 RVA: 0x0009E494 File Offset: 0x0009C694
		private static T GetOrAddComponent<T>(GameObject go) where T : Component
		{
			T t = go.GetComponent<T>();
			if (!t)
			{
				t = go.AddComponent<T>();
			}
			return t;
		}

		// Token: 0x06001C46 RID: 7238 RVA: 0x0009E4BD File Offset: 0x0009C6BD
		public virtual void OnPointerClick(PointerEventData eventData)
		{
			this.Show();
		}

		// Token: 0x06001C47 RID: 7239 RVA: 0x0009E4C5 File Offset: 0x0009C6C5
		public virtual void OnSubmit(BaseEventData eventData)
		{
			this.Show();
		}

		// Token: 0x06001C48 RID: 7240 RVA: 0x0009E4CD File Offset: 0x0009C6CD
		public virtual void OnCancel(BaseEventData eventData)
		{
			this.Hide();
		}

		// Token: 0x06001C49 RID: 7241 RVA: 0x0009E4D8 File Offset: 0x0009C6D8
		public void Show()
		{
			if (!this.IsActive() || !this.IsInteractable() || this.m_Dropdown != null)
			{
				return;
			}
			if (!this.validTemplate)
			{
				this.SetupTemplate();
				if (!this.validTemplate)
				{
					return;
				}
			}
			List<Canvas> list = TMP_ListPool<Canvas>.Get();
			base.gameObject.GetComponentsInParent<Canvas>(false, list);
			if (list.Count == 0)
			{
				return;
			}
			Canvas canvas = list[0];
			TMP_ListPool<Canvas>.Release(list);
			this.m_Template.gameObject.SetActive(true);
			this.m_Dropdown = this.CreateDropdownList(this.m_Template.gameObject);
			this.m_Dropdown.name = "Dropdown List";
			this.m_Dropdown.SetActive(true);
			RectTransform rectTransform = this.m_Dropdown.transform as RectTransform;
			rectTransform.SetParent(this.m_Template.transform.parent, false);
			TMP_Dropdown.DropdownItem componentInChildren = this.m_Dropdown.GetComponentInChildren<TMP_Dropdown.DropdownItem>();
			RectTransform rectTransform2 = componentInChildren.rectTransform.parent.gameObject.transform as RectTransform;
			componentInChildren.rectTransform.gameObject.SetActive(true);
			Rect rect = rectTransform2.rect;
			Rect rect2 = componentInChildren.rectTransform.rect;
			Vector2 vector = rect2.min - rect.min + componentInChildren.rectTransform.localPosition;
			Vector2 vector2 = rect2.max - rect.max + componentInChildren.rectTransform.localPosition;
			Vector2 size = rect2.size;
			this.m_Items.Clear();
			Toggle toggle = null;
			for (int i = 0; i < this.options.Count; i++)
			{
				TMP_Dropdown.OptionData optionData = this.options[i];
				TMP_Dropdown.DropdownItem item = this.AddItem(optionData, this.value == i, componentInChildren, this.m_Items);
				if (!(item == null))
				{
					item.toggle.isOn = this.value == i;
					item.toggle.onValueChanged.AddListener(delegate(bool x)
					{
						this.OnSelectItem(item.toggle);
					});
					if (item.toggle.isOn)
					{
						item.toggle.Select();
					}
					if (toggle != null)
					{
						Navigation navigation = toggle.navigation;
						Navigation navigation2 = item.toggle.navigation;
						navigation.mode = Navigation.Mode.Explicit;
						navigation2.mode = Navigation.Mode.Explicit;
						navigation.selectOnDown = item.toggle;
						navigation.selectOnRight = item.toggle;
						navigation2.selectOnLeft = toggle;
						navigation2.selectOnUp = toggle;
						toggle.navigation = navigation;
						item.toggle.navigation = navigation2;
					}
					toggle = item.toggle;
				}
			}
			Vector2 sizeDelta = rectTransform2.sizeDelta;
			sizeDelta.y = size.y * (float)this.m_Items.Count + vector.y - vector2.y;
			rectTransform2.sizeDelta = sizeDelta;
			float num = rectTransform.rect.height - rectTransform2.rect.height;
			if (num > 0f)
			{
				rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x, rectTransform.sizeDelta.y - num);
			}
			Vector3[] array = new Vector3[4];
			rectTransform.GetWorldCorners(array);
			RectTransform rectTransform3 = canvas.transform as RectTransform;
			Rect rect3 = rectTransform3.rect;
			for (int j = 0; j < 2; j++)
			{
				bool flag = false;
				for (int k = 0; k < 4; k++)
				{
					Vector3 vector3 = rectTransform3.InverseTransformPoint(array[k]);
					if (vector3[j] < rect3.min[j] || vector3[j] > rect3.max[j])
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					RectTransformUtility.FlipLayoutOnAxis(rectTransform, j, false, false);
				}
			}
			for (int l = 0; l < this.m_Items.Count; l++)
			{
				RectTransform rectTransform4 = this.m_Items[l].rectTransform;
				rectTransform4.anchorMin = new Vector2(rectTransform4.anchorMin.x, 0f);
				rectTransform4.anchorMax = new Vector2(rectTransform4.anchorMax.x, 0f);
				rectTransform4.anchoredPosition = new Vector2(rectTransform4.anchoredPosition.x, vector.y + size.y * (float)(this.m_Items.Count - 1 - l) + size.y * rectTransform4.pivot.y);
				rectTransform4.sizeDelta = new Vector2(rectTransform4.sizeDelta.x, size.y);
			}
			this.AlphaFadeList(0.15f, 0f, 1f);
			this.m_Template.gameObject.SetActive(false);
			componentInChildren.gameObject.SetActive(false);
			this.m_Blocker = this.CreateBlocker(canvas);
		}

		// Token: 0x06001C4A RID: 7242 RVA: 0x0009EA28 File Offset: 0x0009CC28
		protected virtual GameObject CreateBlocker(Canvas rootCanvas)
		{
			GameObject gameObject = new GameObject("Blocker");
			RectTransform rectTransform = gameObject.AddComponent<RectTransform>();
			rectTransform.SetParent(rootCanvas.transform, false);
			rectTransform.anchorMin = Vector3.zero;
			rectTransform.anchorMax = Vector3.one;
			rectTransform.sizeDelta = Vector2.zero;
			Canvas canvas = gameObject.AddComponent<Canvas>();
			canvas.overrideSorting = true;
			Canvas component = this.m_Dropdown.GetComponent<Canvas>();
			canvas.sortingLayerID = component.sortingLayerID;
			canvas.sortingOrder = component.sortingOrder - 1;
			gameObject.AddComponent<GraphicRaycaster>();
			gameObject.AddComponent<Image>().color = Color.clear;
			gameObject.AddComponent<Button>().onClick.AddListener(new UnityAction(this.Hide));
			return gameObject;
		}

		// Token: 0x06001C4B RID: 7243 RVA: 0x0009EAE1 File Offset: 0x0009CCE1
		protected virtual void DestroyBlocker(GameObject blocker)
		{
			Object.Destroy(blocker);
		}

		// Token: 0x06001C4C RID: 7244 RVA: 0x0009EAE9 File Offset: 0x0009CCE9
		protected virtual GameObject CreateDropdownList(GameObject template)
		{
			return Object.Instantiate<GameObject>(template);
		}

		// Token: 0x06001C4D RID: 7245 RVA: 0x0009EAF1 File Offset: 0x0009CCF1
		protected virtual void DestroyDropdownList(GameObject dropdownList)
		{
			Object.Destroy(dropdownList);
		}

		// Token: 0x06001C4E RID: 7246 RVA: 0x0009EAF9 File Offset: 0x0009CCF9
		protected virtual TMP_Dropdown.DropdownItem CreateItem(TMP_Dropdown.DropdownItem itemTemplate)
		{
			return Object.Instantiate<TMP_Dropdown.DropdownItem>(itemTemplate);
		}

		// Token: 0x06001C4F RID: 7247 RVA: 0x0009EB01 File Offset: 0x0009CD01
		protected virtual void DestroyItem(TMP_Dropdown.DropdownItem item)
		{
		}

		// Token: 0x06001C50 RID: 7248 RVA: 0x0009EB04 File Offset: 0x0009CD04
		private TMP_Dropdown.DropdownItem AddItem(TMP_Dropdown.OptionData data, bool selected, TMP_Dropdown.DropdownItem itemTemplate, List<TMP_Dropdown.DropdownItem> items)
		{
			TMP_Dropdown.DropdownItem dropdownItem = this.CreateItem(itemTemplate);
			dropdownItem.rectTransform.SetParent(itemTemplate.rectTransform.parent, false);
			dropdownItem.gameObject.SetActive(true);
			dropdownItem.gameObject.name = "Item " + items.Count.ToString() + ((data.text != null) ? (": " + data.text) : "");
			if (dropdownItem.toggle != null)
			{
				dropdownItem.toggle.isOn = false;
			}
			if (dropdownItem.text)
			{
				dropdownItem.text.text = data.text;
			}
			if (dropdownItem.image)
			{
				dropdownItem.image.sprite = data.image;
				dropdownItem.image.enabled = dropdownItem.image.sprite != null;
			}
			items.Add(dropdownItem);
			return dropdownItem;
		}

		// Token: 0x06001C51 RID: 7249 RVA: 0x0009EBFC File Offset: 0x0009CDFC
		private void AlphaFadeList(float duration, float alpha)
		{
			CanvasGroup component = this.m_Dropdown.GetComponent<CanvasGroup>();
			this.AlphaFadeList(duration, component.alpha, alpha);
		}

		// Token: 0x06001C52 RID: 7250 RVA: 0x0009EC24 File Offset: 0x0009CE24
		private void AlphaFadeList(float duration, float start, float end)
		{
			if (end.Equals(start))
			{
				return;
			}
			FloatTween floatTween = new FloatTween
			{
				duration = duration,
				startValue = start,
				targetValue = end
			};
			floatTween.AddOnChangedCallback(new UnityAction<float>(this.SetAlpha));
			floatTween.ignoreTimeScale = true;
			this.m_AlphaTweenRunner.StartTween(floatTween);
		}

		// Token: 0x06001C53 RID: 7251 RVA: 0x0009EC85 File Offset: 0x0009CE85
		private void SetAlpha(float alpha)
		{
			if (!this.m_Dropdown)
			{
				return;
			}
			this.m_Dropdown.GetComponent<CanvasGroup>().alpha = alpha;
		}

		// Token: 0x06001C54 RID: 7252 RVA: 0x0009ECA8 File Offset: 0x0009CEA8
		public void Hide()
		{
			if (this.m_Dropdown != null)
			{
				this.AlphaFadeList(0.15f, 0f);
				if (this.IsActive())
				{
					base.StartCoroutine(this.DelayedDestroyDropdownList(0.15f));
				}
			}
			if (this.m_Blocker != null)
			{
				this.DestroyBlocker(this.m_Blocker);
			}
			this.m_Blocker = null;
			this.Select();
		}

		// Token: 0x06001C55 RID: 7253 RVA: 0x0009ED14 File Offset: 0x0009CF14
		private IEnumerator DelayedDestroyDropdownList(float delay)
		{
			yield return new WaitForSeconds(delay);
			for (int i = 0; i < this.m_Items.Count; i++)
			{
				if (this.m_Items[i] != null)
				{
					this.DestroyItem(this.m_Items[i]);
				}
				this.m_Items.Clear();
			}
			if (this.m_Dropdown != null)
			{
				this.DestroyDropdownList(this.m_Dropdown);
			}
			this.m_Dropdown = null;
			yield break;
		}

		// Token: 0x06001C56 RID: 7254 RVA: 0x0009ED2C File Offset: 0x0009CF2C
		private void OnSelectItem(Toggle toggle)
		{
			if (!toggle.isOn)
			{
				toggle.isOn = true;
			}
			int num = -1;
			Transform transform = toggle.transform;
			Transform parent = transform.parent;
			for (int i = 0; i < parent.childCount; i++)
			{
				if (parent.GetChild(i) == transform)
				{
					num = i - 1;
					break;
				}
			}
			if (num < 0)
			{
				return;
			}
			this.value = num;
			this.Hide();
		}

		// Token: 0x04001856 RID: 6230
		[SerializeField]
		private RectTransform m_Template;

		// Token: 0x04001857 RID: 6231
		[SerializeField]
		private TMP_Text m_CaptionText;

		// Token: 0x04001858 RID: 6232
		[SerializeField]
		private Image m_CaptionImage;

		// Token: 0x04001859 RID: 6233
		[Space]
		[SerializeField]
		private TMP_Text m_ItemText;

		// Token: 0x0400185A RID: 6234
		[SerializeField]
		private Image m_ItemImage;

		// Token: 0x0400185B RID: 6235
		[Space]
		[SerializeField]
		private int m_Value;

		// Token: 0x0400185C RID: 6236
		[Space]
		[SerializeField]
		private TMP_Dropdown.OptionDataList m_Options = new TMP_Dropdown.OptionDataList();

		// Token: 0x0400185D RID: 6237
		[Space]
		[SerializeField]
		private TMP_Dropdown.DropdownEvent m_OnValueChanged = new TMP_Dropdown.DropdownEvent();

		// Token: 0x0400185E RID: 6238
		private GameObject m_Dropdown;

		// Token: 0x0400185F RID: 6239
		private GameObject m_Blocker;

		// Token: 0x04001860 RID: 6240
		private List<TMP_Dropdown.DropdownItem> m_Items = new List<TMP_Dropdown.DropdownItem>();

		// Token: 0x04001861 RID: 6241
		private TweenRunner<FloatTween> m_AlphaTweenRunner;

		// Token: 0x04001862 RID: 6242
		private bool validTemplate;

		// Token: 0x04001863 RID: 6243
		private static TMP_Dropdown.OptionData s_NoOptionData = new TMP_Dropdown.OptionData();

		// Token: 0x020005EA RID: 1514
		protected internal class DropdownItem : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, ICancelHandler
		{
			// Token: 0x170004C4 RID: 1220
			// (get) Token: 0x06002C39 RID: 11321 RVA: 0x00107D8A File Offset: 0x00105F8A
			// (set) Token: 0x06002C3A RID: 11322 RVA: 0x00107D92 File Offset: 0x00105F92
			public TMP_Text text
			{
				get
				{
					return this.m_Text;
				}
				set
				{
					this.m_Text = value;
				}
			}

			// Token: 0x170004C5 RID: 1221
			// (get) Token: 0x06002C3B RID: 11323 RVA: 0x00107D9B File Offset: 0x00105F9B
			// (set) Token: 0x06002C3C RID: 11324 RVA: 0x00107DA3 File Offset: 0x00105FA3
			public Image image
			{
				get
				{
					return this.m_Image;
				}
				set
				{
					this.m_Image = value;
				}
			}

			// Token: 0x170004C6 RID: 1222
			// (get) Token: 0x06002C3D RID: 11325 RVA: 0x00107DAC File Offset: 0x00105FAC
			// (set) Token: 0x06002C3E RID: 11326 RVA: 0x00107DB4 File Offset: 0x00105FB4
			public RectTransform rectTransform
			{
				get
				{
					return this.m_RectTransform;
				}
				set
				{
					this.m_RectTransform = value;
				}
			}

			// Token: 0x170004C7 RID: 1223
			// (get) Token: 0x06002C3F RID: 11327 RVA: 0x00107DBD File Offset: 0x00105FBD
			// (set) Token: 0x06002C40 RID: 11328 RVA: 0x00107DC5 File Offset: 0x00105FC5
			public Toggle toggle
			{
				get
				{
					return this.m_Toggle;
				}
				set
				{
					this.m_Toggle = value;
				}
			}

			// Token: 0x06002C41 RID: 11329 RVA: 0x00107DCE File Offset: 0x00105FCE
			public virtual void OnPointerEnter(PointerEventData eventData)
			{
				EventSystem.current.SetSelectedGameObject(base.gameObject);
			}

			// Token: 0x06002C42 RID: 11330 RVA: 0x00107DE0 File Offset: 0x00105FE0
			public virtual void OnCancel(BaseEventData eventData)
			{
				TMP_Dropdown componentInParent = base.GetComponentInParent<TMP_Dropdown>();
				if (componentInParent)
				{
					componentInParent.Hide();
				}
			}

			// Token: 0x0400237E RID: 9086
			[SerializeField]
			private TMP_Text m_Text;

			// Token: 0x0400237F RID: 9087
			[SerializeField]
			private Image m_Image;

			// Token: 0x04002380 RID: 9088
			[SerializeField]
			private RectTransform m_RectTransform;

			// Token: 0x04002381 RID: 9089
			[SerializeField]
			private Toggle m_Toggle;
		}

		// Token: 0x020005EB RID: 1515
		[Serializable]
		public class OptionData
		{
			// Token: 0x170004C8 RID: 1224
			// (get) Token: 0x06002C44 RID: 11332 RVA: 0x00107E0A File Offset: 0x0010600A
			// (set) Token: 0x06002C45 RID: 11333 RVA: 0x00107E12 File Offset: 0x00106012
			public string text
			{
				get
				{
					return this.m_Text;
				}
				set
				{
					this.m_Text = value;
				}
			}

			// Token: 0x170004C9 RID: 1225
			// (get) Token: 0x06002C46 RID: 11334 RVA: 0x00107E1B File Offset: 0x0010601B
			// (set) Token: 0x06002C47 RID: 11335 RVA: 0x00107E23 File Offset: 0x00106023
			public Sprite image
			{
				get
				{
					return this.m_Image;
				}
				set
				{
					this.m_Image = value;
				}
			}

			// Token: 0x06002C48 RID: 11336 RVA: 0x00107E2C File Offset: 0x0010602C
			public OptionData()
			{
			}

			// Token: 0x06002C49 RID: 11337 RVA: 0x00107E34 File Offset: 0x00106034
			public OptionData(string text)
			{
				this.text = text;
			}

			// Token: 0x06002C4A RID: 11338 RVA: 0x00107E43 File Offset: 0x00106043
			public OptionData(Sprite image)
			{
				this.image = image;
			}

			// Token: 0x06002C4B RID: 11339 RVA: 0x00107E52 File Offset: 0x00106052
			public OptionData(string text, Sprite image)
			{
				this.text = text;
				this.image = image;
			}

			// Token: 0x04002382 RID: 9090
			[SerializeField]
			private string m_Text;

			// Token: 0x04002383 RID: 9091
			[SerializeField]
			private Sprite m_Image;
		}

		// Token: 0x020005EC RID: 1516
		[Serializable]
		public class OptionDataList
		{
			// Token: 0x170004CA RID: 1226
			// (get) Token: 0x06002C4C RID: 11340 RVA: 0x00107E68 File Offset: 0x00106068
			// (set) Token: 0x06002C4D RID: 11341 RVA: 0x00107E70 File Offset: 0x00106070
			public List<TMP_Dropdown.OptionData> options
			{
				get
				{
					return this.m_Options;
				}
				set
				{
					this.m_Options = value;
				}
			}

			// Token: 0x06002C4E RID: 11342 RVA: 0x00107E79 File Offset: 0x00106079
			public OptionDataList()
			{
				this.options = new List<TMP_Dropdown.OptionData>();
			}

			// Token: 0x04002384 RID: 9092
			[SerializeField]
			private List<TMP_Dropdown.OptionData> m_Options;
		}

		// Token: 0x020005ED RID: 1517
		[Serializable]
		public class DropdownEvent : UnityEvent<int>
		{
		}
	}
}
