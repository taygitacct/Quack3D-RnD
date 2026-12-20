using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000667 RID: 1639
public class UIEmoteButton : MonoBehaviour
{
	// Token: 0x140000D5 RID: 213
	// (add) Token: 0x06002C02 RID: 11266 RVA: 0x00117D3C File Offset: 0x00115F3C
	// (remove) Token: 0x06002C03 RID: 11267 RVA: 0x00117D74 File Offset: 0x00115F74
	public event Action<Emote> Clicked;

	// Token: 0x140000D6 RID: 214
	// (add) Token: 0x06002C04 RID: 11268 RVA: 0x00117DAC File Offset: 0x00115FAC
	// (remove) Token: 0x06002C05 RID: 11269 RVA: 0x00117DE4 File Offset: 0x00115FE4
	public event Action<UIEmoteButton> FaveClicked;

	// Token: 0x06002C06 RID: 11270 RVA: 0x00117E1C File Offset: 0x0011601C
	public void Load(Emote emote)
	{
		this.isLocked = false;
		this.Text.text = emote.Name;
		this.Emote = emote;
		if (!emote.HasCamera)
		{
			this.EmoteCameraIcon.gameObject.SetActive(false);
		}
		if (this.button == null)
		{
			this.button = base.GetComponent<UIButton>();
		}
		if (this.button != null)
		{
			this.button.defaultColor = Color.white;
		}
	}

	// Token: 0x06002C07 RID: 11271 RVA: 0x00117E99 File Offset: 0x00116099
	public void OnClick()
	{
		if (this.Clicked != null)
		{
			this.Clicked(this.Emote);
		}
	}

	// Token: 0x06002C08 RID: 11272 RVA: 0x00117EB4 File Offset: 0x001160B4
	public void OnFaveButtonClick()
	{
		if (this.FaveClicked != null)
		{
			this.FaveClicked(this);
		}
	}

	// Token: 0x06002C09 RID: 11273 RVA: 0x00117ECC File Offset: 0x001160CC
	public void FaveButtonToggle(bool toggle)
	{
		if (!this.faveButton.gameObject.activeSelf)
		{
			this.faveButton.gameObject.SetActive(true);
		}
		this.isFaved = toggle;
		this.faveButton.defaultColor = (toggle ? Color.white : new Color(0.15f, 0.15f, 0.15f, 1f));
		this.faveButton.UpdateColor(true);
	}

	// Token: 0x06002C0A RID: 11274 RVA: 0x00117F40 File Offset: 0x00116140
	public void OnTooltip(bool show)
	{
		if (show)
		{
			string text;
			if (this.Emote == null)
			{
				text = "[000000]Click the star icon on an emote to favorite it to these buttons.";
			}
			else
			{
				text = "[892800]" + this.Emote.Name + "[-]";
				text = text + "\n[000000]Command: /" + this.Emote.Command + "[-]";
				if (this.isLocked)
				{
					text = text + "\n \n[000000]Emote unlocks with the [u]" + Badges.Get(this.Emote.BadgeID).Name + "[/u][000000] badge.[-]";
				}
				else if (this.Emote.HasCamera)
				{
					if (SettingsManager.EmoteCameras)
					{
						text += "\n \n[000000]Emote camera enabled[-]";
					}
					else
					{
						text += "\n \n[000000]Emote camera disabled[-]";
					}
				}
			}
			Tooltip.ShowAtPosition(text, UIGame.Instance.MouseToolTipPosition, UIWidget.Pivot.TopRight);
			return;
		}
		Tooltip.Hide();
	}

	// Token: 0x06002C0B RID: 11275 RVA: 0x00118022 File Offset: 0x00116222
	private void OnEnable()
	{
		if (this.emotePanel.IsPCMode())
		{
			base.StartCoroutine(this.LoadPreviewPose());
		}
	}

	// Token: 0x06002C0C RID: 11276 RVA: 0x00118040 File Offset: 0x00116240
	public void LockEmote()
	{
		this.isLocked = true;
		if (this.button != null)
		{
			this.button.hover = this.button.disabledColor;
			this.button.pressed = this.button.disabledColor;
			this.button.defaultColor = this.button.disabledColor;
		}
	}

	// Token: 0x06002C0D RID: 11277 RVA: 0x001180A4 File Offset: 0x001162A4
	public void LoadPreviewPoseImmediately()
	{
		if (this.Emote == null)
		{
			return;
		}
		if (this.thumbnailPuppetContainer != null && this.thumbnailPuppet == null && this.thumbnailPuppetContainer.activeSelf)
		{
			this.thumbnailPuppet = UnityEngine.Object.Instantiate<SimplePoseObject>(Resources.Load<SimplePoseObject>("UIElements/Emotes/PreviewPolyGuy"), this.thumbnailPuppetContainer.transform, false);
			if (this.emotePanel != null && this.thumbnailPuppet != null)
			{
				this.emotePanel.SetPose(this.Emote.Name, this.thumbnailPuppet);
			}
		}
	}

	// Token: 0x06002C0E RID: 11278 RVA: 0x0011813C File Offset: 0x0011633C
	public IEnumerator LoadPreviewPose()
	{
		if (this.thumbnailPuppetContainer == null || !this.thumbnailPuppetContainer.activeSelf)
		{
			yield return null;
		}
		int lazyDelay = UnityEngine.Random.Range(0, 20);
		int num;
		for (int loops = 0; loops < lazyDelay; loops = num + 1)
		{
			yield return new WaitForEndOfFrame();
			num = loops;
		}
		if (this.thumbnailPuppet == null)
		{
			this.LoadPreviewPoseImmediately();
		}
		yield break;
	}

	// Token: 0x040029DB RID: 10715
	public Emote Emote;

	// Token: 0x040029DC RID: 10716
	public UIEmotes emotePanel;

	// Token: 0x040029DD RID: 10717
	public UILabel Text;

	// Token: 0x040029DE RID: 10718
	public GameObject thumbnailPuppetContainer;

	// Token: 0x040029DF RID: 10719
	public SimplePoseObject thumbnailPuppet;

	// Token: 0x040029E0 RID: 10720
	public UISprite EmoteCameraIcon;

	// Token: 0x040029E1 RID: 10721
	public const string thumbnailPuppetAsset = "UIElements/Emotes/PreviewPolyGuy";

	// Token: 0x040029E2 RID: 10722
	public UIWidget optionalSizeWidget;

	// Token: 0x040029E3 RID: 10723
	private bool isLocked;

	// Token: 0x040029E4 RID: 10724
	private UIButton button;

	// Token: 0x040029E5 RID: 10725
	public UIButton faveButton;

	// Token: 0x040029E6 RID: 10726
	public bool isFaved;

	// Token: 0x040029E7 RID: 10727
	public GameObject thumbnailVisibilityCollider;

	// Token: 0x040029E8 RID: 10728
	public GameObject travelformIcon;
}
