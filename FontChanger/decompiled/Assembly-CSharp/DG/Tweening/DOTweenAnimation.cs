using System;
using System.Collections.Generic;
using DG.Tweening.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DG.Tweening
{
	// Token: 0x020004DE RID: 1246
	[AddComponentMenu("DOTween/DOTween Animation")]
	public class DOTweenAnimation : ABSAnimationComponent
	{
		// Token: 0x060028EB RID: 10475 RVA: 0x001004A6 File Offset: 0x000FE6A6
		private void Awake()
		{
			if (!this.isActive || !this.isValid)
			{
				return;
			}
			if (this.animationType != DOTweenAnimationType.Move || !this.useTargetAsV3)
			{
				this.CreateTween();
				this._tweenCreated = true;
			}
		}

		// Token: 0x060028EC RID: 10476 RVA: 0x001004D7 File Offset: 0x000FE6D7
		private void Start()
		{
			if (this._tweenCreated || !this.isActive || !this.isValid)
			{
				return;
			}
			this.CreateTween();
			this._tweenCreated = true;
		}

		// Token: 0x060028ED RID: 10477 RVA: 0x001004FF File Offset: 0x000FE6FF
		private void OnDestroy()
		{
			if (this.tween != null && this.tween.IsActive())
			{
				this.tween.Kill(false);
			}
			this.tween = null;
		}

		// Token: 0x060028EE RID: 10478 RVA: 0x0010052C File Offset: 0x000FE72C
		public void CreateTween()
		{
			GameObject tweenGO = this.GetTweenGO();
			if (this.target == null || tweenGO == null)
			{
				if (this.targetIsSelf && this.target == null)
				{
					Debug.LogWarning(string.Format("{0} :: This DOTweenAnimation's target is NULL, because the animation was created with a DOTween Pro version older than 0.9.255. To fix this, exit Play mode then simply select this object, and it will update automatically", base.gameObject.name), base.gameObject);
					return;
				}
				Debug.LogWarning(string.Format("{0} :: This DOTweenAnimation's target/GameObject is unset: the tween will not be created.", base.gameObject.name), base.gameObject);
				return;
			}
			else
			{
				if (this.forcedTargetType != TargetType.Unset)
				{
					this.targetType = this.forcedTargetType;
				}
				if (this.targetType == TargetType.Unset)
				{
					this.targetType = DOTweenAnimation.TypeToDOTargetType(this.target.GetType());
				}
				switch (this.animationType)
				{
				case DOTweenAnimationType.Move:
					if (this.useTargetAsV3)
					{
						this.isRelative = false;
						if (this.endValueTransform == null)
						{
							Debug.LogWarning(string.Format("{0} :: This tween's TO target is NULL, a Vector3 of (0,0,0) will be used instead", base.gameObject.name), base.gameObject);
							this.endValueV3 = Vector3.zero;
						}
						else if (this.targetType == TargetType.RectTransform)
						{
							RectTransform rectTransform = this.endValueTransform as RectTransform;
							if (rectTransform == null)
							{
								Debug.LogWarning(string.Format("{0} :: This tween's TO target should be a RectTransform, a Vector3 of (0,0,0) will be used instead", base.gameObject.name), base.gameObject);
								this.endValueV3 = Vector3.zero;
							}
							else
							{
								RectTransform rectTransform2 = this.target as RectTransform;
								if (rectTransform2 == null)
								{
									Debug.LogWarning(string.Format("{0} :: This tween's target and TO target are not of the same type. Please reassign the values", base.gameObject.name), base.gameObject);
								}
								else
								{
									this.endValueV3 = DOTweenModuleUI.Utils.SwitchToRectTransform(rectTransform, rectTransform2);
								}
							}
						}
						else
						{
							this.endValueV3 = this.endValueTransform.position;
						}
					}
					switch (this.targetType)
					{
					case TargetType.RectTransform:
						this.tween = ((RectTransform)this.target).DOAnchorPos3D(this.endValueV3, this.duration, this.optionalBool0);
						break;
					case TargetType.Rigidbody:
						this.tween = ((Rigidbody)this.target).DOMove(this.endValueV3, this.duration, this.optionalBool0);
						break;
					case TargetType.Rigidbody2D:
						this.tween = ((Rigidbody2D)this.target).DOMove(this.endValueV3, this.duration, this.optionalBool0);
						break;
					case TargetType.Transform:
						this.tween = ((Transform)this.target).DOMove(this.endValueV3, this.duration, this.optionalBool0);
						break;
					}
					break;
				case DOTweenAnimationType.LocalMove:
					this.tween = tweenGO.transform.DOLocalMove(this.endValueV3, this.duration, this.optionalBool0);
					break;
				case DOTweenAnimationType.Rotate:
					switch (this.targetType)
					{
					case TargetType.Rigidbody:
						this.tween = ((Rigidbody)this.target).DORotate(this.endValueV3, this.duration, this.optionalRotationMode);
						break;
					case TargetType.Rigidbody2D:
						this.tween = ((Rigidbody2D)this.target).DORotate(this.endValueFloat, this.duration);
						break;
					case TargetType.Transform:
						this.tween = ((Transform)this.target).DORotate(this.endValueV3, this.duration, this.optionalRotationMode);
						break;
					}
					break;
				case DOTweenAnimationType.LocalRotate:
					this.tween = tweenGO.transform.DOLocalRotate(this.endValueV3, this.duration, this.optionalRotationMode);
					break;
				case DOTweenAnimationType.Scale:
				{
					TargetType targetType = this.targetType;
					this.tween = tweenGO.transform.DOScale(this.optionalBool0 ? new Vector3(this.endValueFloat, this.endValueFloat, this.endValueFloat) : this.endValueV3, this.duration);
					break;
				}
				case DOTweenAnimationType.Color:
					this.isRelative = false;
					switch (this.targetType)
					{
					case TargetType.Image:
						this.tween = ((Image)this.target).DOColor(this.endValueColor, this.duration);
						break;
					case TargetType.Light:
						this.tween = ((Light)this.target).DOColor(this.endValueColor, this.duration);
						break;
					case TargetType.Renderer:
						this.tween = ((Renderer)this.target).material.DOColor(this.endValueColor, this.duration);
						break;
					case TargetType.SpriteRenderer:
						this.tween = ((SpriteRenderer)this.target).DOColor(this.endValueColor, this.duration);
						break;
					case TargetType.Text:
						this.tween = ((Text)this.target).DOColor(this.endValueColor, this.duration);
						break;
					case TargetType.TextMeshPro:
						this.tween = ((TextMeshPro)this.target).DOColor(this.endValueColor, this.duration);
						break;
					case TargetType.TextMeshProUGUI:
						this.tween = ((TextMeshProUGUI)this.target).DOColor(this.endValueColor, this.duration);
						break;
					}
					break;
				case DOTweenAnimationType.Fade:
					this.isRelative = false;
					switch (this.targetType)
					{
					case TargetType.CanvasGroup:
						this.tween = ((CanvasGroup)this.target).DOFade(this.endValueFloat, this.duration);
						break;
					case TargetType.Image:
						this.tween = ((Image)this.target).DOFade(this.endValueFloat, this.duration);
						break;
					case TargetType.Light:
						this.tween = ((Light)this.target).DOIntensity(this.endValueFloat, this.duration);
						break;
					case TargetType.Renderer:
						this.tween = ((Renderer)this.target).material.DOFade(this.endValueFloat, this.duration);
						break;
					case TargetType.SpriteRenderer:
						this.tween = ((SpriteRenderer)this.target).DOFade(this.endValueFloat, this.duration);
						break;
					case TargetType.Text:
						this.tween = ((Text)this.target).DOFade(this.endValueFloat, this.duration);
						break;
					case TargetType.TextMeshPro:
						this.tween = ((TextMeshPro)this.target).DOFade(this.endValueFloat, this.duration);
						break;
					case TargetType.TextMeshProUGUI:
						this.tween = ((TextMeshProUGUI)this.target).DOFade(this.endValueFloat, this.duration);
						break;
					}
					break;
				case DOTweenAnimationType.Text:
				{
					if (this.targetType == TargetType.Text)
					{
						this.tween = ((Text)this.target).DOText(this.endValueString, this.duration, this.optionalBool0, this.optionalScrambleMode, this.optionalString);
					}
					TargetType targetType2 = this.targetType;
					if (targetType2 != TargetType.TextMeshPro)
					{
						if (targetType2 == TargetType.TextMeshProUGUI)
						{
							this.tween = ((TextMeshProUGUI)this.target).DOText(this.endValueString, this.duration, this.optionalBool0, this.optionalScrambleMode, this.optionalString);
						}
					}
					else
					{
						this.tween = ((TextMeshPro)this.target).DOText(this.endValueString, this.duration, this.optionalBool0, this.optionalScrambleMode, this.optionalString);
					}
					break;
				}
				case DOTweenAnimationType.PunchPosition:
				{
					TargetType targetType2 = this.targetType;
					if (targetType2 != TargetType.RectTransform)
					{
						if (targetType2 == TargetType.Transform)
						{
							this.tween = ((Transform)this.target).DOPunchPosition(this.endValueV3, this.duration, this.optionalInt0, this.optionalFloat0, this.optionalBool0);
						}
					}
					else
					{
						this.tween = ((RectTransform)this.target).DOPunchAnchorPos(this.endValueV3, this.duration, this.optionalInt0, this.optionalFloat0, this.optionalBool0);
					}
					break;
				}
				case DOTweenAnimationType.PunchRotation:
					this.tween = tweenGO.transform.DOPunchRotation(this.endValueV3, this.duration, this.optionalInt0, this.optionalFloat0);
					break;
				case DOTweenAnimationType.PunchScale:
					this.tween = tweenGO.transform.DOPunchScale(this.endValueV3, this.duration, this.optionalInt0, this.optionalFloat0);
					break;
				case DOTweenAnimationType.ShakePosition:
				{
					TargetType targetType2 = this.targetType;
					if (targetType2 != TargetType.RectTransform)
					{
						if (targetType2 == TargetType.Transform)
						{
							this.tween = ((Transform)this.target).DOShakePosition(this.duration, this.endValueV3, this.optionalInt0, this.optionalFloat0, this.optionalBool0, true);
						}
					}
					else
					{
						this.tween = ((RectTransform)this.target).DOShakeAnchorPos(this.duration, this.endValueV3, this.optionalInt0, this.optionalFloat0, this.optionalBool0, true);
					}
					break;
				}
				case DOTweenAnimationType.ShakeRotation:
					this.tween = tweenGO.transform.DOShakeRotation(this.duration, this.endValueV3, this.optionalInt0, this.optionalFloat0, true);
					break;
				case DOTweenAnimationType.ShakeScale:
					this.tween = tweenGO.transform.DOShakeScale(this.duration, this.endValueV3, this.optionalInt0, this.optionalFloat0, true);
					break;
				case DOTweenAnimationType.CameraAspect:
					this.tween = ((Camera)this.target).DOAspect(this.endValueFloat, this.duration);
					break;
				case DOTweenAnimationType.CameraBackgroundColor:
					this.tween = ((Camera)this.target).DOColor(this.endValueColor, this.duration);
					break;
				case DOTweenAnimationType.CameraFieldOfView:
					this.tween = ((Camera)this.target).DOFieldOfView(this.endValueFloat, this.duration);
					break;
				case DOTweenAnimationType.CameraOrthoSize:
					this.tween = ((Camera)this.target).DOOrthoSize(this.endValueFloat, this.duration);
					break;
				case DOTweenAnimationType.CameraPixelRect:
					this.tween = ((Camera)this.target).DOPixelRect(this.endValueRect, this.duration);
					break;
				case DOTweenAnimationType.CameraRect:
					this.tween = ((Camera)this.target).DORect(this.endValueRect, this.duration);
					break;
				case DOTweenAnimationType.UIWidthHeight:
					this.tween = ((RectTransform)this.target).DOSizeDelta(this.optionalBool0 ? new Vector2(this.endValueFloat, this.endValueFloat) : this.endValueV2, this.duration, false);
					break;
				}
				if (this.tween == null)
				{
					return;
				}
				if (this.isFrom)
				{
					((Tweener)this.tween).From(this.isRelative);
				}
				else
				{
					this.tween.SetRelative(this.isRelative);
				}
				GameObject gameObject = ((this.targetIsSelf || !this.tweenTargetIsTargetGO) ? base.gameObject : this.targetGO);
				this.tween.SetTarget(gameObject).SetDelay(this.delay).SetLoops(this.loops, this.loopType)
					.SetAutoKill(this.autoKill)
					.OnKill(delegate
					{
						this.tween = null;
					});
				if (this.isSpeedBased)
				{
					this.tween.SetSpeedBased<Tween>();
				}
				if (this.easeType == Ease.INTERNAL_Custom)
				{
					this.tween.SetEase(this.easeCurve);
				}
				else
				{
					this.tween.SetEase(this.easeType);
				}
				if (!string.IsNullOrEmpty(this.id))
				{
					this.tween.SetId(this.id);
				}
				this.tween.SetUpdate(this.isIndependentUpdate);
				if (this.hasOnStart)
				{
					if (this.onStart != null)
					{
						this.tween.OnStart(new TweenCallback(this.onStart.Invoke));
					}
				}
				else
				{
					this.onStart = null;
				}
				if (this.hasOnPlay)
				{
					if (this.onPlay != null)
					{
						this.tween.OnPlay(new TweenCallback(this.onPlay.Invoke));
					}
				}
				else
				{
					this.onPlay = null;
				}
				if (this.hasOnUpdate)
				{
					if (this.onUpdate != null)
					{
						this.tween.OnUpdate(new TweenCallback(this.onUpdate.Invoke));
					}
				}
				else
				{
					this.onUpdate = null;
				}
				if (this.hasOnStepComplete)
				{
					if (this.onStepComplete != null)
					{
						this.tween.OnStepComplete(new TweenCallback(this.onStepComplete.Invoke));
					}
				}
				else
				{
					this.onStepComplete = null;
				}
				if (this.hasOnComplete)
				{
					if (this.onComplete != null)
					{
						this.tween.OnComplete(new TweenCallback(this.onComplete.Invoke));
					}
				}
				else
				{
					this.onComplete = null;
				}
				if (this.hasOnRewind)
				{
					if (this.onRewind != null)
					{
						this.tween.OnRewind(new TweenCallback(this.onRewind.Invoke));
					}
				}
				else
				{
					this.onRewind = null;
				}
				if (this.autoPlay)
				{
					this.tween.Play<Tween>();
				}
				else
				{
					this.tween.Pause<Tween>();
				}
				if (this.hasOnTweenCreated && this.onTweenCreated != null)
				{
					this.onTweenCreated.Invoke();
				}
				return;
			}
		}

		// Token: 0x060028EF RID: 10479 RVA: 0x001012BF File Offset: 0x000FF4BF
		public override void DOPlay()
		{
			DOTween.Play(base.gameObject);
		}

		// Token: 0x060028F0 RID: 10480 RVA: 0x001012CD File Offset: 0x000FF4CD
		public override void DOPlayBackwards()
		{
			DOTween.PlayBackwards(base.gameObject);
		}

		// Token: 0x060028F1 RID: 10481 RVA: 0x001012DB File Offset: 0x000FF4DB
		public override void DOPlayForward()
		{
			DOTween.PlayForward(base.gameObject);
		}

		// Token: 0x060028F2 RID: 10482 RVA: 0x001012E9 File Offset: 0x000FF4E9
		public override void DOPause()
		{
			DOTween.Pause(base.gameObject);
		}

		// Token: 0x060028F3 RID: 10483 RVA: 0x001012F7 File Offset: 0x000FF4F7
		public override void DOTogglePause()
		{
			DOTween.TogglePause(base.gameObject);
		}

		// Token: 0x060028F4 RID: 10484 RVA: 0x00101308 File Offset: 0x000FF508
		public override void DORewind()
		{
			this._playCount = -1;
			DOTweenAnimation[] components = base.gameObject.GetComponents<DOTweenAnimation>();
			for (int i = components.Length - 1; i > -1; i--)
			{
				Tween tween = components[i].tween;
				if (tween != null && tween.IsInitialized())
				{
					components[i].tween.Rewind(true);
				}
			}
		}

		// Token: 0x060028F5 RID: 10485 RVA: 0x0010135C File Offset: 0x000FF55C
		public override void DORestart(bool fromHere = false)
		{
			this._playCount = -1;
			if (this.tween == null)
			{
				if (Debugger.logPriority > 1)
				{
					Debugger.LogNullTween(this.tween);
				}
				return;
			}
			if (fromHere && this.isRelative)
			{
				this.ReEvaluateRelativeTween();
			}
			DOTween.Restart(base.gameObject, true, -1f);
		}

		// Token: 0x060028F6 RID: 10486 RVA: 0x001013AF File Offset: 0x000FF5AF
		public override void DOComplete()
		{
			DOTween.Complete(base.gameObject, false);
		}

		// Token: 0x060028F7 RID: 10487 RVA: 0x001013BE File Offset: 0x000FF5BE
		public override void DOKill()
		{
			DOTween.Kill(base.gameObject, false);
			this.tween = null;
		}

		// Token: 0x060028F8 RID: 10488 RVA: 0x001013D4 File Offset: 0x000FF5D4
		public void DOPlayById(string id)
		{
			DOTween.Play(base.gameObject, id);
		}

		// Token: 0x060028F9 RID: 10489 RVA: 0x001013E3 File Offset: 0x000FF5E3
		public void DOPlayAllById(string id)
		{
			DOTween.Play(id);
		}

		// Token: 0x060028FA RID: 10490 RVA: 0x001013EC File Offset: 0x000FF5EC
		public void DOPauseAllById(string id)
		{
			DOTween.Pause(id);
		}

		// Token: 0x060028FB RID: 10491 RVA: 0x001013F5 File Offset: 0x000FF5F5
		public void DOPlayBackwardsById(string id)
		{
			DOTween.PlayBackwards(base.gameObject, id);
		}

		// Token: 0x060028FC RID: 10492 RVA: 0x00101404 File Offset: 0x000FF604
		public void DOPlayBackwardsAllById(string id)
		{
			DOTween.PlayBackwards(id);
		}

		// Token: 0x060028FD RID: 10493 RVA: 0x0010140D File Offset: 0x000FF60D
		public void DOPlayForwardById(string id)
		{
			DOTween.PlayForward(base.gameObject, id);
		}

		// Token: 0x060028FE RID: 10494 RVA: 0x0010141C File Offset: 0x000FF61C
		public void DOPlayForwardAllById(string id)
		{
			DOTween.PlayForward(id);
		}

		// Token: 0x060028FF RID: 10495 RVA: 0x00101428 File Offset: 0x000FF628
		public void DOPlayNext()
		{
			DOTweenAnimation[] components = base.GetComponents<DOTweenAnimation>();
			while (this._playCount < components.Length - 1)
			{
				this._playCount++;
				DOTweenAnimation dotweenAnimation = components[this._playCount];
				if (dotweenAnimation != null && dotweenAnimation.tween != null && !dotweenAnimation.tween.IsPlaying() && !dotweenAnimation.tween.IsComplete())
				{
					dotweenAnimation.tween.Play<Tween>();
					return;
				}
			}
		}

		// Token: 0x06002900 RID: 10496 RVA: 0x0010149A File Offset: 0x000FF69A
		public void DORewindAndPlayNext()
		{
			this._playCount = -1;
			DOTween.Rewind(base.gameObject, true);
			this.DOPlayNext();
		}

		// Token: 0x06002901 RID: 10497 RVA: 0x001014B6 File Offset: 0x000FF6B6
		public void DORewindAllById(string id)
		{
			this._playCount = -1;
			DOTween.Rewind(id, true);
		}

		// Token: 0x06002902 RID: 10498 RVA: 0x001014C7 File Offset: 0x000FF6C7
		public void DORestartById(string id)
		{
			this._playCount = -1;
			DOTween.Restart(base.gameObject, id, true, -1f);
		}

		// Token: 0x06002903 RID: 10499 RVA: 0x001014E3 File Offset: 0x000FF6E3
		public void DORestartAllById(string id)
		{
			this._playCount = -1;
			DOTween.Restart(id, true, -1f);
		}

		// Token: 0x06002904 RID: 10500 RVA: 0x001014FC File Offset: 0x000FF6FC
		public List<Tween> GetTweens()
		{
			List<Tween> list = new List<Tween>();
			foreach (DOTweenAnimation dotweenAnimation in base.GetComponents<DOTweenAnimation>())
			{
				list.Add(dotweenAnimation.tween);
			}
			return list;
		}

		// Token: 0x06002905 RID: 10501 RVA: 0x00101538 File Offset: 0x000FF738
		public static TargetType TypeToDOTargetType(Type t)
		{
			string text = t.ToString();
			int num = text.LastIndexOf(".");
			if (num != -1)
			{
				text = text.Substring(num + 1);
			}
			if (text.IndexOf("Renderer") != -1 && text != "SpriteRenderer")
			{
				text = "Renderer";
			}
			return (TargetType)Enum.Parse(typeof(TargetType), text);
		}

		// Token: 0x06002906 RID: 10502 RVA: 0x0010159C File Offset: 0x000FF79C
		public Tween CreateEditorPreview()
		{
			if (Application.isPlaying)
			{
				return null;
			}
			this.CreateTween();
			return this.tween;
		}

		// Token: 0x06002907 RID: 10503 RVA: 0x001015B3 File Offset: 0x000FF7B3
		private GameObject GetTweenGO()
		{
			if (!this.targetIsSelf)
			{
				return this.targetGO;
			}
			return base.gameObject;
		}

		// Token: 0x06002908 RID: 10504 RVA: 0x001015CC File Offset: 0x000FF7CC
		private void ReEvaluateRelativeTween()
		{
			GameObject tweenGO = this.GetTweenGO();
			if (tweenGO == null)
			{
				Debug.LogWarning(string.Format("{0} :: This DOTweenAnimation's target/GameObject is unset: the tween will not be created.", base.gameObject.name), base.gameObject);
				return;
			}
			if (this.animationType == DOTweenAnimationType.Move)
			{
				((Tweener)this.tween).ChangeEndValue(tweenGO.transform.position + this.endValueV3, true);
				return;
			}
			if (this.animationType == DOTweenAnimationType.LocalMove)
			{
				((Tweener)this.tween).ChangeEndValue(tweenGO.transform.localPosition + this.endValueV3, true);
			}
		}

		// Token: 0x04001FFE RID: 8190
		public bool targetIsSelf = true;

		// Token: 0x04001FFF RID: 8191
		public GameObject targetGO;

		// Token: 0x04002000 RID: 8192
		public bool tweenTargetIsTargetGO = true;

		// Token: 0x04002001 RID: 8193
		public float delay;

		// Token: 0x04002002 RID: 8194
		public float duration = 1f;

		// Token: 0x04002003 RID: 8195
		public Ease easeType = Ease.OutQuad;

		// Token: 0x04002004 RID: 8196
		public AnimationCurve easeCurve = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, 0f),
			new Keyframe(1f, 1f)
		});

		// Token: 0x04002005 RID: 8197
		public LoopType loopType;

		// Token: 0x04002006 RID: 8198
		public int loops = 1;

		// Token: 0x04002007 RID: 8199
		public string id = "";

		// Token: 0x04002008 RID: 8200
		public bool isRelative;

		// Token: 0x04002009 RID: 8201
		public bool isFrom;

		// Token: 0x0400200A RID: 8202
		public bool isIndependentUpdate;

		// Token: 0x0400200B RID: 8203
		public bool autoKill = true;

		// Token: 0x0400200C RID: 8204
		public bool isActive = true;

		// Token: 0x0400200D RID: 8205
		public bool isValid;

		// Token: 0x0400200E RID: 8206
		public Component target;

		// Token: 0x0400200F RID: 8207
		public DOTweenAnimationType animationType;

		// Token: 0x04002010 RID: 8208
		public TargetType targetType;

		// Token: 0x04002011 RID: 8209
		public TargetType forcedTargetType;

		// Token: 0x04002012 RID: 8210
		public bool autoPlay = true;

		// Token: 0x04002013 RID: 8211
		public bool useTargetAsV3;

		// Token: 0x04002014 RID: 8212
		public float endValueFloat;

		// Token: 0x04002015 RID: 8213
		public Vector3 endValueV3;

		// Token: 0x04002016 RID: 8214
		public Vector2 endValueV2;

		// Token: 0x04002017 RID: 8215
		public Color endValueColor = new Color(1f, 1f, 1f, 1f);

		// Token: 0x04002018 RID: 8216
		public string endValueString = "";

		// Token: 0x04002019 RID: 8217
		public Rect endValueRect = new Rect(0f, 0f, 0f, 0f);

		// Token: 0x0400201A RID: 8218
		public Transform endValueTransform;

		// Token: 0x0400201B RID: 8219
		public bool optionalBool0;

		// Token: 0x0400201C RID: 8220
		public float optionalFloat0;

		// Token: 0x0400201D RID: 8221
		public int optionalInt0;

		// Token: 0x0400201E RID: 8222
		public RotateMode optionalRotationMode;

		// Token: 0x0400201F RID: 8223
		public ScrambleMode optionalScrambleMode;

		// Token: 0x04002020 RID: 8224
		public string optionalString;

		// Token: 0x04002021 RID: 8225
		private bool _tweenCreated;

		// Token: 0x04002022 RID: 8226
		private int _playCount = -1;
	}
}
