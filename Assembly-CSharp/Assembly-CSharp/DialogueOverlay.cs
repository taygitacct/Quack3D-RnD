using System;
using System.Collections;
using System.Collections.Generic;
using AQ3D.DialogueSystem;
using UnityEngine;

// Token: 0x0200029F RID: 671
public class DialogueOverlay : MonoBehaviour
{
	// Token: 0x06001345 RID: 4933 RVA: 0x00070F40 File Offset: 0x0006F140
	private void Awake()
	{
		DialogueOverlay.mInstance = this;
		UISprite uisprite = (this.DialogueFadePanel != null) ? this.DialogueFadePanel.GetComponentInChildren<UISprite>(true) : null;
		if (uisprite != null)
		{
			uisprite.SetAnchor(base.gameObject, -60, -60, 60, 60);
		}
	}

	// Token: 0x06001346 RID: 4934 RVA: 0x00070F8E File Offset: 0x0006F18E
	private void OnDestroy()
	{
		DialogueOverlay.mInstance = null;
	}

	// Token: 0x06001347 RID: 4935 RVA: 0x00070F98 File Offset: 0x0006F198
	private void SetDialogueType(int dtype)
	{
		bool flag = dtype < 2;
		this.DialogueName.gameObject.SetActive(flag);
		this.DialogueText.gameObject.SetActive(flag);
		this.DialogueTitle.gameObject.SetActive(flag);
		this.Dongle.SetActive(flag);
		if (!flag)
		{
			this.HideSkins();
		}
		if (flag)
		{
			this.SkipSeer.SetActive(false);
		}
		else if (!this.Skipper.activeSelf)
		{
			this.SkipSeer.SetActive(true);
		}
		GameObject[] otherStuff = this.OtherStuff;
		for (int i = 0; i < otherStuff.Length; i++)
		{
			otherStuff[i].gameObject.SetActive(flag);
		}
		this.cinematicOnly = (dtype == 2);
		if (this.cinematicOnly)
		{
			Transform transform = base.transform.Find("ButtonContinue");
			if (transform != null)
			{
				transform.gameObject.SetActive(true);
			}
		}
	}

	// Token: 0x06001348 RID: 4936 RVA: 0x00071078 File Offset: 0x0006F278
	public static void SetText(string name, string txt, int _dialogType = 0, int alignment = 0, string title = "")
	{
		DialogueOverlay.mInstance.SetDialogueType(_dialogType);
		DialogueOverlay.mInstance.DialogueName.text = name;
		DialogueOverlay.mInstance.DialogueText.text = txt;
		DialogueOverlay.mInstance.DialogueTitle.text = title;
		DialogueOverlay.mInstance.SetDongle(alignment);
	}

	// Token: 0x06001349 RID: 4937 RVA: 0x000710CC File Offset: 0x0006F2CC
	private void SetDongle(int alignment)
	{
		this.pointerAlignment = alignment;
		if (alignment == 11)
		{
			this.Dongle.SetActive(false);
			return;
		}
		float x = (alignment >= 0 && alignment <= 10) ? ((float)(alignment - 5) * 75f) : 0f;
		this.Dongle.SetActive(true);
		this.Dongle.transform.localPosition = new Vector3(x, this.Dongle.transform.localPosition.y, this.Dongle.transform.localPosition.z);
	}

	// Token: 0x0600134A RID: 4938 RVA: 0x00071159 File Offset: 0x0006F359
	public static void SetLayout(bool textOnly, bool hideAll, int bubblePosition, int textAlignment)
	{
		if (DialogueOverlay.mInstance != null)
		{
			DialogueOverlay.mInstance.ApplyLayout(textOnly, hideAll, bubblePosition, textAlignment);
		}
	}

	// Token: 0x0600134B RID: 4939 RVA: 0x00071178 File Offset: 0x0006F378
	public static void SetFadeTextInFront(bool inFront)
	{
		if (DialogueOverlay.mInstance == null || DialogueOverlay.mInstance.DialogueFadePanel == null)
		{
			return;
		}
		UIPanel dialogueFadePanel = DialogueOverlay.mInstance.DialogueFadePanel;
		if (DialogueOverlay.mInstance.fadeDepth == -2147483648)
		{
			DialogueOverlay.mInstance.fadeDepth = dialogueFadePanel.depth;
		}
		UIPanel component = DialogueOverlay.mInstance.GetComponent<UIPanel>();
		int num = (inFront && component != null) ? (component.depth - 1) : DialogueOverlay.mInstance.fadeDepth;
		if (dialogueFadePanel.depth != num)
		{
			dialogueFadePanel.depth = num;
		}
	}

	// Token: 0x0600134C RID: 4940 RVA: 0x0007120D File Offset: 0x0006F40D
	public static void SetStill(Texture texture, float alpha, DialogueStillData placement)
	{
		if (DialogueOverlay.mInstance != null)
		{
			DialogueOverlay.mInstance.ApplyStill(texture, alpha, placement);
		}
	}

	// Token: 0x0600134D RID: 4941 RVA: 0x0007122C File Offset: 0x0006F42C
	private void ApplyStill(Texture texture, float alpha, DialogueStillData placement)
	{
		if (texture == null || alpha <= 0.001f)
		{
			if (this.stillFrame != null && this.stillFrame.gameObject.activeSelf)
			{
				this.stillFrame.gameObject.SetActive(false);
			}
			return;
		}
		if (this.stillFrame == null)
		{
			UIPanel component = base.GetComponent<UIPanel>();
			GameObject gameObject = new GameObject("Still");
			gameObject.layer = base.gameObject.layer;
			gameObject.transform.SetParent(base.transform, false);
			gameObject.AddComponent<UIPanel>().depth = ((component != null) ? component.depth : 0) - 3;
			this.stillFrame = gameObject.AddWidget(int.MaxValue);
			this.stillFrame.pivot = UIWidget.Pivot.Center;
			this.stillFrame.SetAnchor(base.gameObject, 0, 0, 0, 0);
			this.stillBackdrop = this.stillFrame.gameObject.AddWidget(int.MaxValue);
			this.stillBackdrop.shader = Shader.Find("Unlit/Transparent Colored");
			this.stillBackdrop.mainTexture = Texture2D.whiteTexture;
			this.stillBackdrop.pivot = UIWidget.Pivot.Center;
			this.stillBackdrop.SetAnchor(this.stillFrame.gameObject, 0, 0, 0, 0);
			this.stillBackdrop.depth = 0;
			this.still = this.stillFrame.gameObject.AddWidget(int.MaxValue);
			this.still.shader = Shader.Find("Unlit/Transparent Colored");
			this.still.pivot = UIWidget.Pivot.Center;
			this.still.depth = 1;
		}
		if (!this.stillFrame.gameObject.activeSelf)
		{
			this.stillFrame.gameObject.SetActive(true);
		}
		if (this.still.mainTexture != texture)
		{
			this.still.mainTexture = texture;
		}
		Color clear = Color.clear;
		if (placement != null && !string.IsNullOrEmpty(placement.Backdrop) && ColorUtility.TryParseHtmlString("#" + placement.Backdrop.TrimStart('#'), out clear))
		{
			clear.a = Mathf.Clamp01(placement.BackdropOpacity);
		}
		this.stillBackdrop.color = new Color(clear.r, clear.g, clear.b, clear.a * Mathf.Clamp01(alpha));
		Vector2 vector = new Vector2((float)Mathf.Max(2, this.stillFrame.width), (float)Mathf.Max(2, this.stillFrame.height));
		int num = (placement != null) ? placement.Fit : 0;
		float d = (placement != null && placement.Scale > 0f) ? placement.Scale : 1f;
		float num2 = (float)Mathf.Max(1, texture.width);
		float num3 = (float)Mathf.Max(1, texture.height);
		Vector2 vector2;
		if (num == 2)
		{
			vector2 = vector;
		}
		else
		{
			float num4 = (num == 1) ? Mathf.Min(vector.x / num2, vector.y / num3) : Mathf.Max(vector.x / num2, vector.y / num3);
			vector2 = new Vector2(num2 * num4, num3 * num4);
		}
		vector2 *= d;
		int num5 = Mathf.Max(2, Mathf.RoundToInt(vector2.x));
		int num6 = Mathf.Max(2, Mathf.RoundToInt(vector2.y));
		if (this.still.width != num5 || this.still.height != num6)
		{
			this.still.SetDimensions(num5, num6);
		}
		Vector3 vector3 = (placement != null) ? new Vector3(placement.OffsetX * vector.x, placement.OffsetY * vector.y, 0f) : Vector3.zero;
		if (this.still.transform.localPosition != vector3)
		{
			this.still.transform.localPosition = vector3;
		}
		this.still.alpha = Mathf.Clamp01(alpha);
	}

	// Token: 0x0600134E RID: 4942 RVA: 0x0007161D File Offset: 0x0006F81D
	public static void SetVignette(float amount)
	{
		if (DialogueOverlay.mInstance != null)
		{
			DialogueOverlay.mInstance.ApplyVignette(amount);
		}
	}

	// Token: 0x0600134F RID: 4943 RVA: 0x00071638 File Offset: 0x0006F838
	private void ApplyVignette(float amount)
	{
		if (amount <= 0.001f)
		{
			if (this.vignette != null && this.vignette.gameObject.activeSelf)
			{
				this.vignette.gameObject.SetActive(false);
			}
			return;
		}
		if (this.vignette == null)
		{
			UIPanel component = base.GetComponent<UIPanel>();
			GameObject gameObject = new GameObject("Vignette");
			gameObject.layer = base.gameObject.layer;
			gameObject.transform.SetParent(base.transform, false);
			gameObject.AddComponent<UIPanel>().depth = ((component != null) ? component.depth : 0) - 2;
			this.vignette = gameObject.AddWidget(int.MaxValue);
			this.vignette.shader = Shader.Find("Unlit/Transparent Colored");
			this.vignette.mainTexture = DialogueOverlay.VignetteTexture();
			this.vignette.color = Color.black;
			this.vignette.SetAnchor(base.gameObject, 0, 0, 0, 0);
		}
		if (!this.vignette.gameObject.activeSelf)
		{
			this.vignette.gameObject.SetActive(true);
		}
		this.vignette.alpha = Mathf.Clamp01(amount);
	}

	// Token: 0x06001350 RID: 4944 RVA: 0x00071774 File Offset: 0x0006F974
	private static Texture2D VignetteTexture()
	{
		if (DialogueOverlay.vignetteTexture != null)
		{
			return DialogueOverlay.vignetteTexture;
		}
		DialogueOverlay.vignetteTexture = new Texture2D(128, 128, TextureFormat.RGBA32, false)
		{
			wrapMode = TextureWrapMode.Clamp,
			name = "DialogueVignette"
		};
		Color32[] array = new Color32[16384];
		for (int i = 0; i < 128; i++)
		{
			for (int j = 0; j < 128; j++)
			{
				float num = Mathf.Clamp01(((new Vector2(((float)j + 0.5f) / 128f - 0.5f, ((float)i + 0.5f) / 128f - 0.5f) * 2f).magnitude - 0.55f) / 0.85f);
				byte a = (byte)(255f * num * num * (3f - 2f * num));
				array[i * 128 + j] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, a);
			}
		}
		DialogueOverlay.vignetteTexture.SetPixels32(array);
		DialogueOverlay.vignetteTexture.Apply(false, true);
		return DialogueOverlay.vignetteTexture;
	}

	// Token: 0x06001351 RID: 4945 RVA: 0x000718A4 File Offset: 0x0006FAA4
	public static Color OverlayColor(Color c)
	{
		if (!(c == default(Color)))
		{
			return c;
		}
		return Color.black;
	}

	// Token: 0x06001352 RID: 4946 RVA: 0x000718CC File Offset: 0x0006FACC
	private void ApplyLayout(bool textOnly, bool hideAll, int bubblePosition, int textAlignment)
	{
		if (this.bubble == null)
		{
			this.bubble = this.DialogueText.transform.parent.GetComponent<UIWidget>();
		}
		if (this.bubble == null)
		{
			return;
		}
		this.StopShout();
		this.HideSkins();
		this.lastHideAll = hideAll;
		this.bubble.gameObject.SetActive(!hideAll);
		this.ApplyEditorOverrides();
		if (hideAll)
		{
			return;
		}
		this.ApplyTextOnly(textOnly);
		if (!this.layoutSaved)
		{
			this.bottomRelative = this.bubble.bottomAnchor.relative;
			this.bottomAbsolute = (float)this.bubble.bottomAnchor.absolute;
			this.topRelative = this.bubble.topAnchor.relative;
			this.topAbsolute = (float)this.bubble.topAnchor.absolute;
			this.dongleY = this.Dongle.transform.localPosition.y;
			this.dongleScaleY = this.Dongle.transform.localScale.y;
			this.layoutSaved = true;
		}
		int num = (bubblePosition == 1) ? 1 : ((bubblePosition == 2 && textOnly) ? 2 : 0);
		bool flag = num == 1;
		if (num != this.bubblePlace)
		{
			float num2 = this.topAbsolute - this.bottomAbsolute;
			if (num == 1)
			{
				this.bubble.bottomAnchor.Set(1f, -num2);
				this.bubble.topAnchor.Set(1f, 0f);
			}
			else if (num == 2)
			{
				this.bubble.bottomAnchor.Set(0.5f, -num2 * 0.5f);
				this.bubble.topAnchor.Set(0.5f, num2 * 0.5f);
			}
			else
			{
				this.bubble.bottomAnchor.Set(this.bottomRelative, this.bottomAbsolute);
				this.bubble.topAnchor.Set(this.topRelative, this.topAbsolute);
			}
			this.bubble.ResetAndUpdateAnchors();
			this.bubblePlace = num;
			Vector3 localPosition = this.Dongle.transform.localPosition;
			this.Dongle.transform.localPosition = new Vector3(localPosition.x, flag ? (-this.dongleY) : this.dongleY, localPosition.z);
			Vector3 localScale = this.Dongle.transform.localScale;
			this.Dongle.transform.localScale = new Vector3(localScale.x, flag ? (-Mathf.Abs(this.dongleScaleY)) : this.dongleScaleY, localScale.z);
			this.bubbleOnTop = flag;
		}
		this.RefreshAnchors();
		switch (textAlignment)
		{
		case 1:
			this.DialogueText.alignment = NGUIText.Alignment.Center;
			return;
		case 2:
			this.DialogueText.alignment = NGUIText.Alignment.Right;
			return;
		case 3:
			this.DialogueText.alignment = NGUIText.Alignment.Justified;
			return;
		default:
			this.DialogueText.alignment = NGUIText.Alignment.Left;
			return;
		}
	}

	// Token: 0x06001353 RID: 4947 RVA: 0x00071BC8 File Offset: 0x0006FDC8
	private void RefreshAnchors()
	{
		SafeArea safeArea = (this.bubble.leftAnchor.target != null) ? this.bubble.leftAnchor.target.GetComponent<SafeArea>() : null;
		if (safeArea != null)
		{
			safeArea.UpdateAnchors();
		}
		UIRect[] componentsInChildren = this.bubble.GetComponentsInChildren<UIRect>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].ResetAndUpdateAnchors();
		}
	}

	// Token: 0x06001354 RID: 4948 RVA: 0x00071C38 File Offset: 0x0006FE38
	private void ApplyTextOnly(bool on)
	{
		UILabel[] array = new UILabel[]
		{
			this.DialogueName,
			this.DialogueTitle,
			this.DialogueText
		};
		if (!this.textStyleSaved)
		{
			this.savedEffects = new UILabel.Effect[array.Length];
			this.savedEffectColors = new Color[array.Length];
			this.savedEffectDistances = new Vector2[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				this.savedEffects[i] = array[i].effectStyle;
				this.savedEffectColors[i] = array[i].effectColor;
				this.savedEffectDistances[i] = array[i].effectDistance;
			}
			this.textStyleSaved = true;
		}
		foreach (UISprite uisprite in this.bubble.GetComponentsInChildren<UISprite>(true))
		{
			if (uisprite.spriteName == null || !uisprite.spriteName.Contains("arrow"))
			{
				uisprite.enabled = !on;
			}
		}
		for (int k = 0; k < array.Length; k++)
		{
			array[k].effectStyle = (on ? UILabel.Effect.Outline8 : this.savedEffects[k]);
			array[k].effectColor = (on ? Color.black : this.savedEffectColors[k]);
			array[k].effectDistance = (on ? new Vector2(2f, 2f) : this.savedEffectDistances[k]);
		}
	}

	// Token: 0x06001355 RID: 4949 RVA: 0x00071DA1 File Offset: 0x0006FFA1
	public static void SetStyle(int style, bool textOnly)
	{
		if (DialogueOverlay.mInstance != null)
		{
			DialogueOverlay.mInstance.ApplyStyle(style, textOnly);
		}
	}

	// Token: 0x06001356 RID: 4950 RVA: 0x00071DBC File Offset: 0x0006FFBC
	private void ApplyStyle(int style, bool textOnly)
	{
		this.StopShout();
		this.HideSkins();
		UISprite uisprite = this.bubble as UISprite;
		if (uisprite == null || !this.bubble.gameObject.activeSelf)
		{
			return;
		}
		if (!this.styleSaved)
		{
			this.defaultBubbleSprite = uisprite.spriteName;
			this.defaultBubbleColor = uisprite.color;
			this.defaultNameColor = this.DialogueName.color;
			this.defaultTitleColor = this.DialogueTitle.color;
			this.defaultTextColor = this.DialogueText.color;
			this.shoutSkin = this.FindSkin("SlicedSpriteShout");
			this.thoughtSkin = this.FindSkin("SlicedSpriteThought");
			this.narratorSkin = this.FindSkin("SlicedSpriteNarrative");
			this.styleSaved = true;
		}
		uisprite.spriteName = this.defaultBubbleSprite;
		uisprite.color = this.defaultBubbleColor;
		this.alphaFactors.Remove(this.bubble);
		this.DialogueName.color = this.defaultNameColor;
		this.DialogueTitle.color = this.defaultTitleColor;
		this.DialogueText.color = this.defaultTextColor;
		switch (style)
		{
		case 1:
			this.ShowSkin(this.narratorSkin, uisprite, textOnly);
			break;
		case 2:
			this.SetPanel(uisprite, "4x4_whiteBox", DialogueOverlay.SystemColor, textOnly, new Color(0.55f, 0.85f, 1f), new Color(0.75f, 0.85f, 0.95f), new Color(0.92f, 0.96f, 1f));
			break;
		case 3:
			this.ShowSkin(this.shoutSkin, uisprite, textOnly);
			this.shoutRoutine = base.StartCoroutine(this.Shout());
			break;
		case 4:
			uisprite.alpha = this.defaultBubbleColor.a * 0.7f;
			break;
		case 5:
			this.ShowSkin(this.thoughtSkin, uisprite, textOnly);
			break;
		}
		this.ApplyEditorOverrides();
	}

	// Token: 0x06001357 RID: 4951 RVA: 0x00071FBF File Offset: 0x000701BF
	public static void ApplyEditorBubble()
	{
		if (DialogueOverlay.mInstance != null)
		{
			DialogueOverlay.mInstance.ApplyEditorOverrides();
		}
	}

	// Token: 0x06001358 RID: 4952 RVA: 0x00071FD8 File Offset: 0x000701D8
	private void ApplyEditorOverrides()
	{
		if (this.bubble == null)
		{
			return;
		}
		bool flag = DialogueOverlay.EditorBubbleMode != 1 && (DialogueOverlay.EditorBubbleMode == 2 || !this.lastHideAll);
		if (this.bubble.gameObject.activeSelf != flag)
		{
			this.bubble.gameObject.SetActive(flag);
		}
		float f = Mathf.Clamp(DialogueOverlay.EditorBubbleAlpha, 0.05f, 1f);
		this.ScaleAlpha(this.bubble, f);
		foreach (DialogueOverlay.BubbleSkin bubbleSkin in new DialogueOverlay.BubbleSkin[]
		{
			this.shoutSkin,
			this.thoughtSkin,
			this.narratorSkin
		})
		{
			if (bubbleSkin != null)
			{
				this.ScaleAlpha(bubbleSkin.Background, f);
			}
		}
	}

	// Token: 0x06001359 RID: 4953 RVA: 0x000720A4 File Offset: 0x000702A4
	private void ScaleAlpha(UIWidget w, float f)
	{
		if (w == null)
		{
			return;
		}
		float num;
		if (!this.alphaFactors.TryGetValue(w, out num))
		{
			num = 1f;
		}
		if (Mathf.Approximately(num, f))
		{
			return;
		}
		w.alpha = w.alpha / num * f;
		if (Mathf.Approximately(f, 1f))
		{
			this.alphaFactors.Remove(w);
			return;
		}
		this.alphaFactors[w] = f;
	}

	// Token: 0x0600135A RID: 4954 RVA: 0x00072114 File Offset: 0x00070314
	private DialogueOverlay.BubbleSkin FindSkin(string skinName)
	{
		Transform transform = (this.bubble.transform.parent != null) ? this.bubble.transform.parent.Find(skinName) : null;
		UIWidget uiwidget = (transform != null) ? transform.GetComponent<UIWidget>() : null;
		if (uiwidget == null)
		{
			Debug.LogWarning("DialogueOverlay: no " + skinName + " in the prefab; that style shows the normal bubble.");
			return null;
		}
		DialogueOverlay.BubbleSkin bubbleSkin = new DialogueOverlay.BubbleSkin
		{
			Background = uiwidget
		};
		foreach (UISprite uisprite in transform.GetComponentsInChildren<UISprite>(true))
		{
			if (uisprite.transform != transform)
			{
				bubbleSkin.Pointer = uisprite.gameObject;
				bubbleSkin.PointerY = uisprite.transform.localPosition.y;
				bubbleSkin.PointerScaleY = uisprite.transform.localScale.y;
				break;
			}
		}
		uiwidget.SetAnchor(this.bubble.gameObject, 0, 0, 0, 0);
		uiwidget.updateAnchors = UIRect.AnchorUpdate.OnEnable;
		return bubbleSkin;
	}

	// Token: 0x0600135B RID: 4955 RVA: 0x0007221C File Offset: 0x0007041C
	private void ShowSkin(DialogueOverlay.BubbleSkin skin, UISprite bubbleSprite, bool textOnly)
	{
		if (skin == null || textOnly)
		{
			return;
		}
		bubbleSprite.enabled = false;
		this.Dongle.SetActive(false);
		skin.Background.gameObject.SetActive(true);
		skin.Background.ResetAndUpdateAnchors();
		this.activeSkin = skin;
		if (skin.Pointer == null)
		{
			return;
		}
		bool flag = this.pointerAlignment != 11;
		skin.Pointer.SetActive(flag);
		if (!flag)
		{
			return;
		}
		Transform transform = skin.Pointer.transform;
		float x = (this.pointerAlignment >= 0 && this.pointerAlignment <= 10) ? ((float)(this.pointerAlignment - 5) * 75f) : 0f;
		transform.localPosition = new Vector3(x, this.bubbleOnTop ? (-skin.PointerY) : skin.PointerY, transform.localPosition.z);
		transform.localScale = new Vector3(transform.localScale.x, this.bubbleOnTop ? (-Mathf.Abs(skin.PointerScaleY)) : skin.PointerScaleY, transform.localScale.z);
	}

	// Token: 0x0600135C RID: 4956 RVA: 0x00072338 File Offset: 0x00070538
	private void HideSkins()
	{
		this.activeSkin = null;
		foreach (DialogueOverlay.BubbleSkin bubbleSkin in new DialogueOverlay.BubbleSkin[]
		{
			this.shoutSkin,
			this.thoughtSkin,
			this.narratorSkin
		})
		{
			if (bubbleSkin != null)
			{
				bubbleSkin.Background.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x0600135D RID: 4957 RVA: 0x00072394 File Offset: 0x00070594
	private void SetPanel(UISprite bubbleSprite, string sprite, Color tint, bool textOnly, Color name, Color title, Color text)
	{
		this.Dongle.SetActive(false);
		if (bubbleSprite.atlas != null && bubbleSprite.atlas.GetSprite(sprite) != null)
		{
			bubbleSprite.spriteName = sprite;
			bubbleSprite.color = new Color(tint.r, tint.g, tint.b, this.defaultBubbleColor.a);
		}
		if (textOnly)
		{
			return;
		}
		this.DialogueName.color = name;
		this.DialogueTitle.color = title;
		this.DialogueText.color = text;
	}

	// Token: 0x0600135E RID: 4958 RVA: 0x0007241E File Offset: 0x0007061E
	private IEnumerator Shout()
	{
		Transform[] array;
		if (this.activeSkin == null)
		{
			(array = new Transform[1])[0] = this.bubble.transform;
		}
		else
		{
			Transform[] array2 = new Transform[2];
			array2[0] = this.bubble.transform;
			array = array2;
			array2[1] = this.activeSkin.Background.transform;
		}
		this.shoutTargets = array;
		this.shoutBasePos = new Vector3[this.shoutTargets.Length];
		this.shoutBaseScale = new Vector3[this.shoutTargets.Length];
		for (int i = 0; i < this.shoutTargets.Length; i++)
		{
			this.shoutBasePos[i] = this.shoutTargets[i].localPosition;
			this.shoutBaseScale[i] = this.shoutTargets[i].localScale;
		}
		for (float time = 0f; time < 0.4f; time += Time.unscaledDeltaTime)
		{
			float num = 1f - time / 0.4f;
			Vector3 b = new Vector3(UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(-1f, 1f), 0f) * 10f * num;
			for (int j = 0; j < this.shoutTargets.Length; j++)
			{
				this.shoutTargets[j].localPosition = this.shoutBasePos[j] + b;
				this.shoutTargets[j].localScale = this.shoutBaseScale[j] * (1f + 0.06f * num);
			}
			yield return null;
		}
		this.ResetShoutTargets();
		this.shoutRoutine = null;
		yield break;
	}

	// Token: 0x0600135F RID: 4959 RVA: 0x0007242D File Offset: 0x0007062D
	private void StopShout()
	{
		if (this.shoutRoutine == null)
		{
			return;
		}
		base.StopCoroutine(this.shoutRoutine);
		this.shoutRoutine = null;
		this.ResetShoutTargets();
	}

	// Token: 0x06001360 RID: 4960 RVA: 0x00072454 File Offset: 0x00070654
	private void ResetShoutTargets()
	{
		for (int i = 0; i < this.shoutTargets.Length; i++)
		{
			this.shoutTargets[i].localPosition = this.shoutBasePos[i];
			this.shoutTargets[i].localScale = this.shoutBaseScale[i];
		}
	}

	// Token: 0x06001361 RID: 4961 RVA: 0x000724A6 File Offset: 0x000706A6
	public static void SetChoices(string[] choices, bool[] locked, Action<int> pick)
	{
		if (DialogueOverlay.mInstance != null)
		{
			DialogueOverlay.mInstance.ApplyChoices(choices, locked, pick);
		}
	}

	// Token: 0x1700026C RID: 620
	// (get) Token: 0x06001362 RID: 4962 RVA: 0x000724C2 File Offset: 0x000706C2
	private bool ChoicesActive
	{
		get
		{
			return this.pendingChoices != null || this.choiceButtons.Count > 0;
		}
	}

	// Token: 0x1700026D RID: 621
	// (get) Token: 0x06001363 RID: 4963 RVA: 0x000724DC File Offset: 0x000706DC
	public static int ChoiceButtonCount
	{
		get
		{
			if (!(DialogueOverlay.mInstance != null))
			{
				return 0;
			}
			return DialogueOverlay.mInstance.choiceButtons.Count;
		}
	}

	// Token: 0x06001364 RID: 4964 RVA: 0x000724FC File Offset: 0x000706FC
	public static UIWidget ChoiceWidget(int index)
	{
		if (DialogueOverlay.mInstance == null || index < 0 || index >= DialogueOverlay.mInstance.choiceButtons.Count || DialogueOverlay.mInstance.choiceButtons[index] == null)
		{
			return null;
		}
		return DialogueOverlay.mInstance.choiceButtons[index].GetComponent<UIWidget>();
	}

	// Token: 0x06001365 RID: 4965 RVA: 0x0007255B File Offset: 0x0007075B
	private void ApplyChoices(string[] choices, bool[] locked, Action<int> pick)
	{
		this.ClearChoices();
		if (choices == null || choices.Length == 0 || pick == null)
		{
			return;
		}
		this.pendingChoices = choices;
		this.pendingLocked = locked;
		this.onChoice = pick;
	}

	// Token: 0x06001366 RID: 4966 RVA: 0x00072584 File Offset: 0x00070784
	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.F8))
		{
			ChatCommands.DialogueEditorHotkey();
		}
		if (this.pendingChoices != null && !this.IsTyping)
		{
			this.BuildChoices(this.pendingChoices, this.pendingLocked);
			this.pendingChoices = null;
			this.pendingLocked = null;
		}
		int num = 0;
		while (num < this.choiceButtons.Count && num < 9)
		{
			if ((Input.GetKeyDown(KeyCode.Alpha1 + num) || Input.GetKeyDown(KeyCode.Keypad1 + num)) && !this.choiceLocked[num])
			{
				this.PickChoice(num);
				return;
			}
			num++;
		}
	}

	// Token: 0x06001367 RID: 4967 RVA: 0x0007261C File Offset: 0x0007081C
	private void BuildChoices(string[] choices, bool[] locked)
	{
		if (this.bubble == null)
		{
			this.bubble = this.DialogueText.transform.parent.GetComponent<UIWidget>();
		}
		GameObject gameObject = (this.bubble != null && this.bubble.transform.parent != null) ? this.bubble.transform.parent.gameObject : base.gameObject;
		if (this.choiceTemplate == null)
		{
			Transform transform = gameObject.transform.Find("ChoiceTemplate");
			this.choiceTemplate = ((transform != null) ? transform.gameObject : null);
		}
		UIWidget uiwidget = (this.choiceTemplate != null) ? this.choiceTemplate.GetComponent<UIWidget>() : null;
		if (uiwidget == null)
		{
			Debug.LogError("DialogueOverlay: the prefab has no ChoiceTemplate (a widget under " + gameObject.name + "); can't show choices.");
			this.onChoice = null;
			return;
		}
		Vector3 localScale = this.choiceTemplate.transform.localScale;
		float num = (float)uiwidget.width * localScale.x;
		float num2 = (float)uiwidget.height * localScale.y;
		float num3 = (float)choices.Length * num2 + (float)(choices.Length - 1) * 6f;
		float num4 = num3 * 0.5f;
		float x = 0f;
		if (this.bubble != null && this.bubble.gameObject.activeInHierarchy)
		{
			Vector3[] worldCorners = this.bubble.worldCorners;
			Vector3 vector = gameObject.transform.InverseTransformPoint(worldCorners[3]);
			Vector3 vector2 = gameObject.transform.InverseTransformPoint(worldCorners[2]);
			x = vector.x - num * 0.5f;
			num4 = ((this.bubbleOnTop || this.bubblePlace == 2) ? (vector.y - 8f) : (vector2.y + 8f + num3));
		}
		for (int i = 0; i < choices.Length; i++)
		{
			GameObject gameObject2 = gameObject.AddChild(this.choiceTemplate);
			gameObject2.name = "Choice" + (i + 1).ToString();
			gameObject2.transform.localPosition = new Vector3(x, num4 - (float)i * (num2 + 6f) - num2 * 0.5f, 0f);
			gameObject2.transform.localScale = localScale;
			gameObject2.SetActive(true);
			UILabel componentInChildren = gameObject2.GetComponentInChildren<UILabel>(true);
			if (componentInChildren != null)
			{
				componentInChildren.text = (i + 1).ToString() + ". " + choices[i];
			}
			bool flag = locked != null && i < locked.Length && locked[i];
			this.choiceButtons.Add(gameObject2);
			this.choiceLocked.Add(flag);
			if (flag)
			{
				UIWidget component = gameObject2.GetComponent<UIWidget>();
				component.color = new Color(component.color.r * 0.6f, component.color.g * 0.6f, component.color.b * 0.6f, component.color.a * 0.75f);
				if (componentInChildren != null)
				{
					componentInChildren.alpha = 0.6f;
				}
				UIButton[] components = gameObject2.GetComponents<UIButton>();
				for (int j = 0; j < components.Length; j++)
				{
					components[j].enabled = false;
				}
				Collider[] componentsInChildren = gameObject2.GetComponentsInChildren<Collider>(true);
				for (int j = 0; j < componentsInChildren.Length; j++)
				{
					componentsInChildren[j].enabled = false;
				}
				Collider2D[] componentsInChildren2 = gameObject2.GetComponentsInChildren<Collider2D>(true);
				for (int j = 0; j < componentsInChildren2.Length; j++)
				{
					componentsInChildren2[j].enabled = false;
				}
			}
			else
			{
				int index = i;
				UIEventListener.Get(gameObject2).onClick = delegate(GameObject go)
				{
					this.PickChoice(index);
				};
			}
		}
		this.SetContinueArrow(false);
	}

	// Token: 0x06001368 RID: 4968 RVA: 0x00072A24 File Offset: 0x00070C24
	private void PickChoice(int index)
	{
		Action<int> action = this.onChoice;
		this.ClearChoices();
		if (action != null)
		{
			action(index);
		}
	}

	// Token: 0x06001369 RID: 4969 RVA: 0x00072A48 File Offset: 0x00070C48
	private void ClearChoices()
	{
		foreach (GameObject gameObject in this.choiceButtons)
		{
			if (gameObject != null)
			{
				UnityEngine.Object.Destroy(gameObject);
			}
		}
		bool flag = this.choiceButtons.Count > 0;
		this.choiceButtons.Clear();
		this.choiceLocked.Clear();
		this.pendingChoices = null;
		this.pendingLocked = null;
		this.onChoice = null;
		if (flag)
		{
			this.SetContinueArrow(true);
		}
	}

	// Token: 0x0600136A RID: 4970 RVA: 0x00072AE8 File Offset: 0x00070CE8
	private void SetContinueArrow(bool on)
	{
		if (this.bubble == null)
		{
			return;
		}
		foreach (UISprite uisprite in this.bubble.GetComponentsInChildren<UISprite>(true))
		{
			if (uisprite.spriteName != null && uisprite.spriteName.Contains("arrow"))
			{
				uisprite.enabled = on;
			}
		}
	}

	// Token: 0x0600136B RID: 4971 RVA: 0x00072B44 File Offset: 0x00070D44
	public static void SetTyper(bool on, int charsPerSecond)
	{
		if (DialogueOverlay.mInstance != null)
		{
			DialogueOverlay.mInstance.ApplyTyper(on, charsPerSecond);
		}
	}

	// Token: 0x0600136C RID: 4972 RVA: 0x00072B60 File Offset: 0x00070D60
	private void ApplyTyper(bool on, int charsPerSecond)
	{
		if (!on)
		{
			if (this.typer != null)
			{
				this.typer.enabled = false;
			}
			return;
		}
		if (this.typer == null)
		{
			this.typer = this.DialogueText.gameObject.AddComponent<TypewriterEffect>();
		}
		this.typer.charsPerSecond = ((charsPerSecond > 0) ? charsPerSecond : 40);
		this.typer.enabled = true;
		this.typer.ResetToBeginning();
	}

	// Token: 0x1700026E RID: 622
	// (get) Token: 0x0600136D RID: 4973 RVA: 0x00072BDA File Offset: 0x00070DDA
	private bool IsTyping
	{
		get
		{
			return this.typer != null && this.typer.enabled && this.typer.isActive;
		}
	}

	// Token: 0x0600136E RID: 4974 RVA: 0x00072C04 File Offset: 0x00070E04
	public static void SetPreviewText(string text, int visibleChars)
	{
		if (DialogueOverlay.mInstance == null)
		{
			return;
		}
		DialogueOverlay.mInstance.ApplyTyper(false, 0);
		DialogueOverlay.mInstance.DialogueText.text = DialogueOverlay.VisiblePrefix(text, visibleChars);
	}

	// Token: 0x0600136F RID: 4975 RVA: 0x00072C38 File Offset: 0x00070E38
	private static string VisiblePrefix(string text, int visibleChars)
	{
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}
		int num = 0;
		int num2 = 0;
		while (num2 < text.Length && num < visibleChars)
		{
			if (text[num2] != '[' || !NGUIText.ParseSymbol(text, ref num2))
			{
				num2++;
				num++;
			}
		}
		return text.Substring(0, num2);
	}

	// Token: 0x06001370 RID: 4976 RVA: 0x00072C88 File Offset: 0x00070E88
	public static void ShowCinematicText(string name, string title, string text, int alignment, int bubblePosition, int textAlignment, bool hide, bool typeText, bool textOnly = false, int bubbleStyle = 0)
	{
		if (DialogueOverlay.mInstance != null)
		{
			DialogueOverlay.mInstance.ApplyCinematicText(name, title, text, alignment, bubblePosition, textAlignment, hide, typeText, textOnly, bubbleStyle);
		}
	}

	// Token: 0x06001371 RID: 4977 RVA: 0x00072CBC File Offset: 0x00070EBC
	private void ApplyCinematicText(string name, string title, string text, int alignment, int bubblePosition, int textAlignment, bool hide, bool typeText, bool textOnly, int bubbleStyle)
	{
		if (hide)
		{
			this.ApplyTyper(false, 0);
			this.ApplyLayout(false, true, bubblePosition, textAlignment);
			return;
		}
		Player player = (Entities.Instance != null) ? Entities.Instance.me : null;
		this.DialogueName.gameObject.SetActive(true);
		this.DialogueText.gameObject.SetActive(true);
		this.DialogueTitle.gameObject.SetActive(true);
		this.DialogueName.text = ((player != null) ? DialogueSlotManager.ScrubDialogue(name) : name);
		this.DialogueTitle.text = ((player != null) ? DialogueSlotManager.ScrubDialogue(title) : title);
		this.DialogueText.text = ((player != null) ? DialogueSlotManager.ScrubDialogue(text) : text);
		this.ApplyLayout(textOnly, false, bubblePosition, textAlignment);
		if (this.bubble == null)
		{
			return;
		}
		foreach (GameObject gameObject in this.OtherStuff)
		{
			if (gameObject.transform.IsChildOf(this.bubble.transform))
			{
				UISprite component = gameObject.GetComponent<UISprite>();
				gameObject.SetActive(component == null || component.spriteName == null || !component.spriteName.Contains("arrow"));
			}
		}
		this.SetDongle(alignment);
		this.ApplyStyle(bubbleStyle, textOnly);
		this.ApplyTyper(typeText, 0);
	}

	// Token: 0x06001372 RID: 4978 RVA: 0x00072E0F File Offset: 0x0007100F
	public void Skip()
	{
		if (this.DialogType < 2)
		{
			this.dialogueSlotManager.SkipAction();
		}
	}

	// Token: 0x06001373 RID: 4979 RVA: 0x00072E28 File Offset: 0x00071028
	public void Continue()
	{
		if (this.cinematicOnly)
		{
			if (this.dialogueSlotManager != null)
			{
				this.dialogueSlotManager.JumpToNextMarker();
			}
			return;
		}
		if (this.ChoicesActive)
		{
			if (this.IsTyping)
			{
				this.typer.Finish();
			}
			else if (this.spamClick > Time.time - 0.5f)
			{
				this.skipOn();
			}
			this.spamClick = Time.time;
			return;
		}
		if (this.DialogType < 2)
		{
			if (this.IsTyping)
			{
				this.typer.Finish();
				return;
			}
			if (this.spamClick > Time.time - 0.5f)
			{
				this.skipOn();
			}
			this.dialogueSlotManager.ContinueAction();
			this.spamClick = Time.time;
		}
	}

	// Token: 0x06001374 RID: 4980 RVA: 0x00072EE6 File Offset: 0x000710E6
	public void close()
	{
		this.Destroy();
	}

	// Token: 0x06001375 RID: 4981 RVA: 0x00072EEE File Offset: 0x000710EE
	public static void Close()
	{
		if (DialogueOverlay.mInstance != null)
		{
			DialogueOverlay.mInstance.close();
		}
	}

	// Token: 0x06001376 RID: 4982 RVA: 0x00072F07 File Offset: 0x00071107
	public static void Show(int dtype = 0)
	{
		DialogueOverlay.mInstance.SetDialogueType(dtype);
	}

	// Token: 0x06001377 RID: 4983 RVA: 0x00072F14 File Offset: 0x00071114
	public static void Init(DialogueSlotManager dialogueSlotManager)
	{
		if (DialogueOverlay.mInstance == null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("DialogueOverlay"), UIManager.Instance.transform);
			gameObject.name = "DialogueOverlay";
			DialogueOverlay.mInstance = gameObject.GetComponent<DialogueOverlay>();
		}
		DialogueOverlay.mInstance.dialogueSlotManager = dialogueSlotManager;
	}

	// Token: 0x06001378 RID: 4984 RVA: 0x00072F67 File Offset: 0x00071167
	public void skipOn()
	{
		this.Skipper.SetActive(true);
		this.SkipSeer.SetActive(false);
	}

	// Token: 0x06001379 RID: 4985 RVA: 0x00072F81 File Offset: 0x00071181
	public virtual void Destroy()
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x04000E1A RID: 3610
	public static DialogueOverlay mInstance;

	// Token: 0x04000E1B RID: 3611
	public UILabel DialogueName;

	// Token: 0x04000E1C RID: 3612
	public UILabel DialogueTitle;

	// Token: 0x04000E1D RID: 3613
	public UILabel DialogueText;

	// Token: 0x04000E1E RID: 3614
	public UIPanel DialogueFadePanel;

	// Token: 0x04000E1F RID: 3615
	public GameObject Dongle;

	// Token: 0x04000E20 RID: 3616
	public GameObject[] OtherStuff;

	// Token: 0x04000E21 RID: 3617
	public GameObject Skipper;

	// Token: 0x04000E22 RID: 3618
	public GameObject SkipSeer;

	// Token: 0x04000E23 RID: 3619
	public int DialogType;

	// Token: 0x04000E24 RID: 3620
	private DialogueSlotManager dialogueSlotManager;

	// Token: 0x04000E25 RID: 3621
	public float spamClick;

	// Token: 0x04000E26 RID: 3622
	private bool cinematicOnly;

	// Token: 0x04000E27 RID: 3623
	private UIWidget bubble;

	// Token: 0x04000E28 RID: 3624
	private bool layoutSaved;

	// Token: 0x04000E29 RID: 3625
	private bool bubbleOnTop;

	// Token: 0x04000E2A RID: 3626
	private int bubblePlace;

	// Token: 0x04000E2B RID: 3627
	private float bottomRelative;

	// Token: 0x04000E2C RID: 3628
	private float bottomAbsolute;

	// Token: 0x04000E2D RID: 3629
	private float topRelative;

	// Token: 0x04000E2E RID: 3630
	private float topAbsolute;

	// Token: 0x04000E2F RID: 3631
	private float dongleY;

	// Token: 0x04000E30 RID: 3632
	private float dongleScaleY;

	// Token: 0x04000E31 RID: 3633
	private int fadeDepth = int.MinValue;

	// Token: 0x04000E32 RID: 3634
	private UITexture vignette;

	// Token: 0x04000E33 RID: 3635
	private static Texture2D vignetteTexture;

	// Token: 0x04000E34 RID: 3636
	private UIWidget stillFrame;

	// Token: 0x04000E35 RID: 3637
	private UITexture still;

	// Token: 0x04000E36 RID: 3638
	private UITexture stillBackdrop;

	// Token: 0x04000E37 RID: 3639
	private bool textStyleSaved;

	// Token: 0x04000E38 RID: 3640
	private UILabel.Effect[] savedEffects;

	// Token: 0x04000E39 RID: 3641
	private Color[] savedEffectColors;

	// Token: 0x04000E3A RID: 3642
	private Vector2[] savedEffectDistances;

	// Token: 0x04000E3B RID: 3643
	private const string SystemSprite = "4x4_whiteBox";

	// Token: 0x04000E3C RID: 3644
	private static readonly Color SystemColor = new Color(0.07f, 0.17f, 0.3f);

	// Token: 0x04000E3D RID: 3645
	private const float WhisperAlpha = 0.7f;

	// Token: 0x04000E3E RID: 3646
	private const float ShoutTime = 0.4f;

	// Token: 0x04000E3F RID: 3647
	private const float ShoutShake = 10f;

	// Token: 0x04000E40 RID: 3648
	private const float ShoutPunch = 0.06f;

	// Token: 0x04000E41 RID: 3649
	private bool styleSaved;

	// Token: 0x04000E42 RID: 3650
	private string defaultBubbleSprite;

	// Token: 0x04000E43 RID: 3651
	private Color defaultBubbleColor;

	// Token: 0x04000E44 RID: 3652
	private Color defaultNameColor;

	// Token: 0x04000E45 RID: 3653
	private Color defaultTitleColor;

	// Token: 0x04000E46 RID: 3654
	private Color defaultTextColor;

	// Token: 0x04000E47 RID: 3655
	private DialogueOverlay.BubbleSkin shoutSkin;

	// Token: 0x04000E48 RID: 3656
	private DialogueOverlay.BubbleSkin thoughtSkin;

	// Token: 0x04000E49 RID: 3657
	private DialogueOverlay.BubbleSkin narratorSkin;

	// Token: 0x04000E4A RID: 3658
	private DialogueOverlay.BubbleSkin activeSkin;

	// Token: 0x04000E4B RID: 3659
	private int pointerAlignment = 5;

	// Token: 0x04000E4C RID: 3660
	private Coroutine shoutRoutine;

	// Token: 0x04000E4D RID: 3661
	private Transform[] shoutTargets;

	// Token: 0x04000E4E RID: 3662
	private Vector3[] shoutBasePos;

	// Token: 0x04000E4F RID: 3663
	private Vector3[] shoutBaseScale;

	// Token: 0x04000E50 RID: 3664
	public static int EditorBubbleMode;

	// Token: 0x04000E51 RID: 3665
	public static float EditorBubbleAlpha = 1f;

	// Token: 0x04000E52 RID: 3666
	private bool lastHideAll;

	// Token: 0x04000E53 RID: 3667
	private readonly Dictionary<UIWidget, float> alphaFactors = new Dictionary<UIWidget, float>();

	// Token: 0x04000E54 RID: 3668
	private const float ChoiceGap = 6f;

	// Token: 0x04000E55 RID: 3669
	private const float ChoiceBubbleGap = 8f;

	// Token: 0x04000E56 RID: 3670
	private const string ChoiceTemplateName = "ChoiceTemplate";

	// Token: 0x04000E57 RID: 3671
	private GameObject choiceTemplate;

	// Token: 0x04000E58 RID: 3672
	private readonly List<GameObject> choiceButtons = new List<GameObject>();

	// Token: 0x04000E59 RID: 3673
	private string[] pendingChoices;

	// Token: 0x04000E5A RID: 3674
	private bool[] pendingLocked;

	// Token: 0x04000E5B RID: 3675
	private readonly List<bool> choiceLocked = new List<bool>();

	// Token: 0x04000E5C RID: 3676
	private Action<int> onChoice;

	// Token: 0x04000E5D RID: 3677
	private TypewriterEffect typer;

	// Token: 0x04000E5E RID: 3678
	public const int DefaultTyperSpeed = 40;

	// Token: 0x02000A19 RID: 2585
	public enum BubbleStyle
	{
		// Token: 0x04004039 RID: 16441
		Speech,
		// Token: 0x0400403A RID: 16442
		Narrator,
		// Token: 0x0400403B RID: 16443
		System,
		// Token: 0x0400403C RID: 16444
		Shout,
		// Token: 0x0400403D RID: 16445
		Whisper,
		// Token: 0x0400403E RID: 16446
		Thought
	}

	// Token: 0x02000A1A RID: 2586
	private class BubbleSkin
	{
		// Token: 0x0400403F RID: 16447
		public UIWidget Background;

		// Token: 0x04004040 RID: 16448
		public GameObject Pointer;

		// Token: 0x04004041 RID: 16449
		public float PointerY;

		// Token: 0x04004042 RID: 16450
		public float PointerScaleY;
	}
}
