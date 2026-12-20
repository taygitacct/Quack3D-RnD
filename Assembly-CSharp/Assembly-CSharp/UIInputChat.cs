using System;
using UnityEngine;

// Token: 0x02000681 RID: 1665
[RequireComponent(typeof(UIInput))]
public class UIInputChat : MonoBehaviour
{
	// Token: 0x140000D9 RID: 217
	// (add) Token: 0x06002D58 RID: 11608 RVA: 0x00120078 File Offset: 0x0011E278
	// (remove) Token: 0x06002D59 RID: 11609 RVA: 0x001200B0 File Offset: 0x0011E2B0
	public event Action<bool> onFocus;

	// Token: 0x140000DA RID: 218
	// (add) Token: 0x06002D5A RID: 11610 RVA: 0x001200E8 File Offset: 0x0011E2E8
	// (remove) Token: 0x06002D5B RID: 11611 RVA: 0x00120120 File Offset: 0x0011E320
	public event Action<string> onChatSubmit;

	// Token: 0x140000DB RID: 219
	// (add) Token: 0x06002D5C RID: 11612 RVA: 0x00120158 File Offset: 0x0011E358
	// (remove) Token: 0x06002D5D RID: 11613 RVA: 0x00120190 File Offset: 0x0011E390
	public event Action<string> onInputChanged;

	// Token: 0x06002D5E RID: 11614 RVA: 0x001201C8 File Offset: 0x0011E3C8
	public void Update()
	{
		if (Game.Instance.isInputEnabled)
		{
			if (!UICamera.inputHasFocus && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) && !this.mInput.isSelected)
			{
				this.mInput.isSelected = true;
			}
			if (!UICamera.inputHasFocus && Input.GetKeyDown(KeyCode.Slash) && !this.mInput.isSelected)
			{
				this.mInput.selectAllTextOnFocus = false;
				this.mInput.isSelected = true;
				this.mInput.value = "/";
				if (this.onFocus != null)
				{
					this.onFocus(true);
				}
			}
			if (Input.GetKeyDown(KeyCode.Escape) && this.mInput.isSelected)
			{
				this.mInput.isSelected = false;
			}
		}
	}

	// Token: 0x170004B8 RID: 1208
	// (get) Token: 0x06002D5F RID: 11615 RVA: 0x00120294 File Offset: 0x0011E494
	public bool IsSelected
	{
		get
		{
			return this.mInput.isSelected;
		}
	}

	// Token: 0x06002D60 RID: 11616 RVA: 0x001202A1 File Offset: 0x0011E4A1
	private void OnClick()
	{
	}

	// Token: 0x06002D61 RID: 11617 RVA: 0x001202A3 File Offset: 0x0011E4A3
	public void OnSubmit(string text)
	{
		this.mInput.value = "";
		this.mInput.isSelected = false;
		if (this.onChatSubmit != null)
		{
			this.onChatSubmit(text);
		}
	}

	// Token: 0x06002D62 RID: 11618 RVA: 0x001202D5 File Offset: 0x0011E4D5
	public void OnInputChanged(UIInput input)
	{
		if (this.onInputChanged != null)
		{
			this.onInputChanged(input.value);
		}
	}

	// Token: 0x06002D63 RID: 11619 RVA: 0x001202F0 File Offset: 0x0011E4F0
	public void SetPositionX(int x)
	{
	}

	// Token: 0x06002D64 RID: 11620 RVA: 0x001202F4 File Offset: 0x0011E4F4
	private void OnSelect(bool selected)
	{
		Debug.Log("OnSelect: " + selected.ToString());
		this.onFocus(selected);
		this.btnBG.defaultColor = (selected ? UIInputChat.SelectedColor : UIInputChat.DefaultColor);
	}

	// Token: 0x06002D65 RID: 11621 RVA: 0x00120342 File Offset: 0x0011E542
	public void FocusInput()
	{
		if (!this.mInput.isSelected)
		{
			this.mInput.isSelected = true;
		}
	}

	// Token: 0x04002B5E RID: 11102
	public static Color32 DefaultColor = new Color32(128, 128, 128, 140);

	// Token: 0x04002B5F RID: 11103
	public static Color32 SelectedColor = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 200);

	// Token: 0x04002B60 RID: 11104
	public UIInput mInput;

	// Token: 0x04002B61 RID: 11105
	public UIButtonColor btnBG;
}
