using System;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using TMPro;
using UnityEngine;

namespace DG.Tweening
{
	// Token: 0x020004E1 RID: 1249
	public static class ShortcutExtensionsTMPText
	{
		// Token: 0x0600290F RID: 10511 RVA: 0x00101954 File Offset: 0x000FFB54
		public static Tweener DOColor(this TMP_Text target, Color endValue, float duration)
		{
			return DOTween.To(() => target.color, delegate(Color x)
			{
				target.color = x;
			}, endValue, duration).SetTarget(target);
		}

		// Token: 0x06002910 RID: 10512 RVA: 0x00101998 File Offset: 0x000FFB98
		public static Tweener DOFaceColor(this TMP_Text target, Color32 endValue, float duration)
		{
			return DOTween.To(() => target.faceColor, delegate(Color x)
			{
				target.faceColor = x;
			}, endValue, duration).SetTarget(target);
		}

		// Token: 0x06002911 RID: 10513 RVA: 0x001019E4 File Offset: 0x000FFBE4
		public static Tweener DOOutlineColor(this TMP_Text target, Color32 endValue, float duration)
		{
			return DOTween.To(() => target.outlineColor, delegate(Color x)
			{
				target.outlineColor = x;
			}, endValue, duration).SetTarget(target);
		}

		// Token: 0x06002912 RID: 10514 RVA: 0x00101A2D File Offset: 0x000FFC2D
		public static Tweener DOGlowColor(this TMP_Text target, Color endValue, float duration, bool useSharedMaterial = false)
		{
			if (!useSharedMaterial)
			{
				return target.fontMaterial.DOColor(endValue, "_GlowColor", duration).SetTarget(target);
			}
			return target.fontSharedMaterial.DOColor(endValue, "_GlowColor", duration).SetTarget(target);
		}

		// Token: 0x06002913 RID: 10515 RVA: 0x00101A64 File Offset: 0x000FFC64
		public static Tweener DOFade(this TMP_Text target, float endValue, float duration)
		{
			return DOTween.ToAlpha(() => target.color, delegate(Color x)
			{
				target.color = x;
			}, endValue, duration).SetTarget(target);
		}

		// Token: 0x06002914 RID: 10516 RVA: 0x00101AA8 File Offset: 0x000FFCA8
		public static Tweener DOFaceFade(this TMP_Text target, float endValue, float duration)
		{
			return DOTween.ToAlpha(() => target.faceColor, delegate(Color x)
			{
				target.faceColor = x;
			}, endValue, duration).SetTarget(target);
		}

		// Token: 0x06002915 RID: 10517 RVA: 0x00101AEC File Offset: 0x000FFCEC
		public static Tweener DOScale(this TMP_Text target, float endValue, float duration)
		{
			Transform t = target.transform;
			Vector3 vector = new Vector3(endValue, endValue, endValue);
			return DOTween.To(() => t.localScale, delegate(Vector3 x)
			{
				t.localScale = x;
			}, vector, duration).SetTarget(target);
		}

		// Token: 0x06002916 RID: 10518 RVA: 0x00101B3C File Offset: 0x000FFD3C
		public static Tweener DOFontSize(this TMP_Text target, float endValue, float duration)
		{
			return DOTween.To(() => target.fontSize, delegate(float x)
			{
				target.fontSize = x;
			}, endValue, duration).SetTarget(target);
		}

		// Token: 0x06002917 RID: 10519 RVA: 0x00101B80 File Offset: 0x000FFD80
		public static Tweener DOMaxVisibleCharacters(this TMP_Text target, int endValue, float duration)
		{
			return DOTween.To(() => target.maxVisibleCharacters, delegate(int x)
			{
				target.maxVisibleCharacters = x;
			}, endValue, duration).SetTarget(target);
		}

		// Token: 0x06002918 RID: 10520 RVA: 0x00101BC4 File Offset: 0x000FFDC4
		public static Tweener DOText(this TMP_Text target, string endValue, float duration, bool richTextEnabled = true, ScrambleMode scrambleMode = ScrambleMode.None, string scrambleChars = null)
		{
			return DOTween.To(() => target.text, delegate(string x)
			{
				target.text = x;
			}, endValue, duration).SetOptions(richTextEnabled, scrambleMode, scrambleChars).SetTarget(target);
		}
	}
}
