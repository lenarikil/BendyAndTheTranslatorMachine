using System;
using UnityEngine;

namespace InControl
{
	// Token: 0x0200032D RID: 813
	[Serializable]
	public class TouchSprite
	{
		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x060023A0 RID: 9120 RVA: 0x000BFE59 File Offset: 0x000BE059
		// (set) Token: 0x060023A1 RID: 9121 RVA: 0x000BFE61 File Offset: 0x000BE061
		public bool Dirty { get; set; }

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x060023A2 RID: 9122 RVA: 0x000BFE6A File Offset: 0x000BE06A
		// (set) Token: 0x060023A3 RID: 9123 RVA: 0x000BFE72 File Offset: 0x000BE072
		public bool Ready { get; set; }

		// Token: 0x060023A4 RID: 9124 RVA: 0x000BFE7C File Offset: 0x000BE07C
		public TouchSprite()
		{
		}

		// Token: 0x060023A5 RID: 9125 RVA: 0x000BFEEC File Offset: 0x000BE0EC
		public TouchSprite(float size)
		{
			this.size = Vector2.one * size;
		}

		// Token: 0x060023A6 RID: 9126 RVA: 0x000BFF6C File Offset: 0x000BE16C
		public void Create(string gameObjectName, Transform parentTransform, int sortingOrder)
		{
			this.spriteGameObject = this.CreateSpriteGameObject(gameObjectName, parentTransform);
			this.spriteRenderer = this.CreateSpriteRenderer(this.spriteGameObject, this.idleSprite, sortingOrder);
			this.spriteRenderer.color = this.idleColor;
			this.Ready = true;
		}

		// Token: 0x060023A7 RID: 9127 RVA: 0x000BFFB8 File Offset: 0x000BE1B8
		public void Delete()
		{
			this.Ready = false;
			Object.Destroy(this.spriteGameObject);
		}

		// Token: 0x060023A8 RID: 9128 RVA: 0x000BFFCC File Offset: 0x000BE1CC
		public void Update()
		{
			this.Update(false);
		}

		// Token: 0x060023A9 RID: 9129 RVA: 0x000BFFD8 File Offset: 0x000BE1D8
		public void Update(bool forceUpdate)
		{
			if (this.Dirty || forceUpdate)
			{
				if (this.spriteRenderer != null)
				{
					this.spriteRenderer.sprite = (this.State ? this.busySprite : this.idleSprite);
				}
				if (this.sizeUnitType == TouchUnitType.Pixels)
				{
					Vector2 vector = TouchUtility.RoundVector(this.size);
					this.ScaleSpriteInPixels(this.spriteGameObject, this.spriteRenderer, vector);
					this.worldSize = vector * TouchManager.PixelToWorld;
				}
				else
				{
					this.ScaleSpriteInPercent(this.spriteGameObject, this.spriteRenderer, this.size);
					if (this.lockAspectRatio)
					{
						this.worldSize = this.size * TouchManager.PercentToWorld;
					}
					else
					{
						this.worldSize = Vector2.Scale(this.size, TouchManager.ViewSize);
					}
				}
				this.Dirty = false;
			}
			if (this.spriteRenderer != null)
			{
				Color color = (this.State ? this.busyColor : this.idleColor);
				if (this.spriteRenderer.color != color)
				{
					this.spriteRenderer.color = Utility.MoveColorTowards(this.spriteRenderer.color, color, 5f * Time.deltaTime);
				}
			}
		}

		// Token: 0x060023AA RID: 9130 RVA: 0x000C0118 File Offset: 0x000BE318
		private GameObject CreateSpriteGameObject(string name, Transform parentTransform)
		{
			return new GameObject(name)
			{
				transform = 
				{
					parent = parentTransform,
					localPosition = Vector3.zero,
					localScale = Vector3.one
				},
				layer = parentTransform.gameObject.layer
			};
		}

		// Token: 0x060023AB RID: 9131 RVA: 0x000C0168 File Offset: 0x000BE368
		private SpriteRenderer CreateSpriteRenderer(GameObject spriteGameObject, Sprite sprite, int sortingOrder)
		{
			SpriteRenderer spriteRenderer = spriteGameObject.AddComponent<SpriteRenderer>();
			spriteRenderer.sprite = sprite;
			spriteRenderer.sortingOrder = sortingOrder;
			spriteRenderer.sharedMaterial = new Material(Shader.Find("Sprites/Default"));
			spriteRenderer.sharedMaterial.SetFloat("PixelSnap", 1f);
			return spriteRenderer;
		}

		// Token: 0x060023AC RID: 9132 RVA: 0x000C01A8 File Offset: 0x000BE3A8
		private void ScaleSpriteInPixels(GameObject spriteGameObject, SpriteRenderer spriteRenderer, Vector2 size)
		{
			if (spriteGameObject == null || spriteRenderer == null || spriteRenderer.sprite == null)
			{
				return;
			}
			float num = spriteRenderer.sprite.rect.width / spriteRenderer.sprite.bounds.size.x;
			float num2 = TouchManager.PixelToWorld * num;
			float num3 = num2 * size.x / spriteRenderer.sprite.rect.width;
			float num4 = num2 * size.y / spriteRenderer.sprite.rect.height;
			spriteGameObject.transform.localScale = new Vector3(num3, num4);
		}

		// Token: 0x060023AD RID: 9133 RVA: 0x000C0258 File Offset: 0x000BE458
		private void ScaleSpriteInPercent(GameObject spriteGameObject, SpriteRenderer spriteRenderer, Vector2 size)
		{
			if (spriteGameObject == null || spriteRenderer == null || spriteRenderer.sprite == null)
			{
				return;
			}
			if (this.lockAspectRatio)
			{
				float num = Mathf.Min(TouchManager.ViewSize.x, TouchManager.ViewSize.y);
				float num2 = num * size.x / spriteRenderer.sprite.bounds.size.x;
				float num3 = num * size.y / spriteRenderer.sprite.bounds.size.y;
				spriteGameObject.transform.localScale = new Vector3(num2, num3);
				return;
			}
			float num4 = TouchManager.ViewSize.x * size.x / spriteRenderer.sprite.bounds.size.x;
			float num5 = TouchManager.ViewSize.y * size.y / spriteRenderer.sprite.bounds.size.y;
			spriteGameObject.transform.localScale = new Vector3(num4, num5);
		}

		// Token: 0x060023AE RID: 9134 RVA: 0x000C0368 File Offset: 0x000BE568
		public bool Contains(Vector2 testWorldPoint)
		{
			if (this.shape == TouchSpriteShape.Oval)
			{
				float num = (testWorldPoint.x - this.Position.x) / this.worldSize.x;
				float num2 = (testWorldPoint.y - this.Position.y) / this.worldSize.y;
				return num * num + num2 * num2 < 0.25f;
			}
			float num3 = Utility.Abs(testWorldPoint.x - this.Position.x) * 2f;
			float num4 = Utility.Abs(testWorldPoint.y - this.Position.y) * 2f;
			return num3 <= this.worldSize.x && num4 <= this.worldSize.y;
		}

		// Token: 0x060023AF RID: 9135 RVA: 0x000C0423 File Offset: 0x000BE623
		public bool Contains(Touch touch)
		{
			return this.Contains(TouchManager.ScreenToWorldPoint(touch.position));
		}

		// Token: 0x060023B0 RID: 9136 RVA: 0x000C043B File Offset: 0x000BE63B
		public void DrawGizmos(Vector3 position, Color color)
		{
			if (this.shape == TouchSpriteShape.Oval)
			{
				Utility.DrawOvalGizmo(position, this.WorldSize, color);
				return;
			}
			Utility.DrawRectGizmo(position, this.WorldSize, color);
		}

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x060023B1 RID: 9137 RVA: 0x000C046A File Offset: 0x000BE66A
		// (set) Token: 0x060023B2 RID: 9138 RVA: 0x000C0472 File Offset: 0x000BE672
		public bool State
		{
			get
			{
				return this.state;
			}
			set
			{
				if (this.state != value)
				{
					this.state = value;
					this.Dirty = true;
				}
			}
		}

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x060023B3 RID: 9139 RVA: 0x000C048B File Offset: 0x000BE68B
		// (set) Token: 0x060023B4 RID: 9140 RVA: 0x000C0493 File Offset: 0x000BE693
		public Sprite BusySprite
		{
			get
			{
				return this.busySprite;
			}
			set
			{
				if (this.busySprite != value)
				{
					this.busySprite = value;
					this.Dirty = true;
				}
			}
		}

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x060023B5 RID: 9141 RVA: 0x000C04B1 File Offset: 0x000BE6B1
		// (set) Token: 0x060023B6 RID: 9142 RVA: 0x000C04B9 File Offset: 0x000BE6B9
		public Sprite IdleSprite
		{
			get
			{
				return this.idleSprite;
			}
			set
			{
				if (this.idleSprite != value)
				{
					this.idleSprite = value;
					this.Dirty = true;
				}
			}
		}

		// Token: 0x17000405 RID: 1029
		// (set) Token: 0x060023B7 RID: 9143 RVA: 0x000C04D7 File Offset: 0x000BE6D7
		public Sprite Sprite
		{
			set
			{
				if (this.idleSprite != value)
				{
					this.idleSprite = value;
					this.Dirty = true;
				}
				if (this.busySprite != value)
				{
					this.busySprite = value;
					this.Dirty = true;
				}
			}
		}

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x060023B8 RID: 9144 RVA: 0x000C0511 File Offset: 0x000BE711
		// (set) Token: 0x060023B9 RID: 9145 RVA: 0x000C0519 File Offset: 0x000BE719
		public Color BusyColor
		{
			get
			{
				return this.busyColor;
			}
			set
			{
				if (this.busyColor != value)
				{
					this.busyColor = value;
					this.Dirty = true;
				}
			}
		}

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x060023BA RID: 9146 RVA: 0x000C0537 File Offset: 0x000BE737
		// (set) Token: 0x060023BB RID: 9147 RVA: 0x000C053F File Offset: 0x000BE73F
		public Color IdleColor
		{
			get
			{
				return this.idleColor;
			}
			set
			{
				if (this.idleColor != value)
				{
					this.idleColor = value;
					this.Dirty = true;
				}
			}
		}

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x060023BC RID: 9148 RVA: 0x000C055D File Offset: 0x000BE75D
		// (set) Token: 0x060023BD RID: 9149 RVA: 0x000C0565 File Offset: 0x000BE765
		public TouchSpriteShape Shape
		{
			get
			{
				return this.shape;
			}
			set
			{
				if (this.shape != value)
				{
					this.shape = value;
					this.Dirty = true;
				}
			}
		}

		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x060023BE RID: 9150 RVA: 0x000C057E File Offset: 0x000BE77E
		// (set) Token: 0x060023BF RID: 9151 RVA: 0x000C0586 File Offset: 0x000BE786
		public TouchUnitType SizeUnitType
		{
			get
			{
				return this.sizeUnitType;
			}
			set
			{
				if (this.sizeUnitType != value)
				{
					this.sizeUnitType = value;
					this.Dirty = true;
				}
			}
		}

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x060023C0 RID: 9152 RVA: 0x000C059F File Offset: 0x000BE79F
		// (set) Token: 0x060023C1 RID: 9153 RVA: 0x000C05A7 File Offset: 0x000BE7A7
		public Vector2 Size
		{
			get
			{
				return this.size;
			}
			set
			{
				if (this.size != value)
				{
					this.size = value;
					this.Dirty = true;
				}
			}
		}

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x060023C2 RID: 9154 RVA: 0x000C05C5 File Offset: 0x000BE7C5
		public Vector2 WorldSize
		{
			get
			{
				return this.worldSize;
			}
		}

		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x060023C3 RID: 9155 RVA: 0x000C05CD File Offset: 0x000BE7CD
		// (set) Token: 0x060023C4 RID: 9156 RVA: 0x000C05F2 File Offset: 0x000BE7F2
		public Vector3 Position
		{
			get
			{
				if (!this.spriteGameObject)
				{
					return Vector3.zero;
				}
				return this.spriteGameObject.transform.position;
			}
			set
			{
				if (this.spriteGameObject)
				{
					this.spriteGameObject.transform.position = value;
				}
			}
		}

		// Token: 0x04001E23 RID: 7715
		[SerializeField]
		private Sprite idleSprite;

		// Token: 0x04001E24 RID: 7716
		[SerializeField]
		private Sprite busySprite;

		// Token: 0x04001E25 RID: 7717
		[SerializeField]
		private Color idleColor = new Color(1f, 1f, 1f, 0.5f);

		// Token: 0x04001E26 RID: 7718
		[SerializeField]
		private Color busyColor = new Color(1f, 1f, 1f, 1f);

		// Token: 0x04001E27 RID: 7719
		[SerializeField]
		private TouchSpriteShape shape;

		// Token: 0x04001E28 RID: 7720
		[SerializeField]
		private TouchUnitType sizeUnitType;

		// Token: 0x04001E29 RID: 7721
		[SerializeField]
		private Vector2 size = new Vector2(10f, 10f);

		// Token: 0x04001E2A RID: 7722
		[SerializeField]
		private bool lockAspectRatio = true;

		// Token: 0x04001E2B RID: 7723
		[SerializeField]
		[HideInInspector]
		private Vector2 worldSize;

		// Token: 0x04001E2C RID: 7724
		private Transform spriteParentTransform;

		// Token: 0x04001E2D RID: 7725
		private GameObject spriteGameObject;

		// Token: 0x04001E2E RID: 7726
		private SpriteRenderer spriteRenderer;

		// Token: 0x04001E2F RID: 7727
		private bool state;
	}
}
