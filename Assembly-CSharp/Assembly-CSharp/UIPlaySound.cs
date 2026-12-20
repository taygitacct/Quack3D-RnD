using System;
using UnityEngine;

// Token: 0x020001E5 RID: 485
[AddComponentMenu("NGUI/Interaction/Play Sound")]
public class UIPlaySound : MonoBehaviour
{
	// Token: 0x1700007E RID: 126
	// (get) Token: 0x060008D8 RID: 2264 RVA: 0x0002C684 File Offset: 0x0002A884
	private bool canPlay
	{
		get
		{
			if (!base.enabled)
			{
				return false;
			}
			UIButton component = base.GetComponent<UIButton>();
			return component == null || component.isEnabled;
		}
	}

	// Token: 0x060008D9 RID: 2265 RVA: 0x0002C6B3 File Offset: 0x0002A8B3
	private void OnEnable()
	{
		if (this.trigger == UIPlaySound.Trigger.OnEnable)
		{
			NGUITools.PlaySound(this.audioClip, this.volume, this.pitch);
		}
	}

	// Token: 0x060008DA RID: 2266 RVA: 0x0002C6D6 File Offset: 0x0002A8D6
	private void OnDisable()
	{
		if (this.trigger == UIPlaySound.Trigger.OnDisable)
		{
			NGUITools.PlaySound(this.audioClip, this.volume, this.pitch);
		}
	}

	// Token: 0x060008DB RID: 2267 RVA: 0x0002C6FC File Offset: 0x0002A8FC
	private void OnHover(bool isOver)
	{
		if (this.trigger == UIPlaySound.Trigger.OnMouseOver)
		{
			if (this.mIsOver == isOver)
			{
				return;
			}
			this.mIsOver = isOver;
		}
		if (this.canPlay && ((isOver && this.trigger == UIPlaySound.Trigger.OnMouseOver) || (!isOver && this.trigger == UIPlaySound.Trigger.OnMouseOut)))
		{
			NGUITools.PlaySound(this.audioClip, this.volume, this.pitch);
		}
	}

	// Token: 0x060008DC RID: 2268 RVA: 0x0002C75C File Offset: 0x0002A95C
	private void OnPress(bool isPressed)
	{
		if (this.trigger == UIPlaySound.Trigger.OnPress)
		{
			if (this.mIsOver == isPressed)
			{
				return;
			}
			this.mIsOver = isPressed;
		}
		if (this.canPlay && ((isPressed && this.trigger == UIPlaySound.Trigger.OnPress) || (!isPressed && this.trigger == UIPlaySound.Trigger.OnRelease)))
		{
			NGUITools.PlaySound(this.audioClip, this.volume, this.pitch);
		}
	}

	// Token: 0x060008DD RID: 2269 RVA: 0x0002C7BB File Offset: 0x0002A9BB
	private void OnClick()
	{
		if (this.canPlay && this.trigger == UIPlaySound.Trigger.OnClick)
		{
			NGUITools.PlaySound(this.audioClip, this.volume, this.pitch);
		}
	}

	// Token: 0x060008DE RID: 2270 RVA: 0x0002C7E5 File Offset: 0x0002A9E5
	private void OnSelect(bool isSelected)
	{
		if (this.canPlay && (!isSelected || UICamera.currentScheme == UICamera.ControlScheme.Controller))
		{
			this.OnHover(isSelected);
		}
	}

	// Token: 0x060008DF RID: 2271 RVA: 0x0002C801 File Offset: 0x0002AA01
	public void Play()
	{
		NGUITools.PlaySound(this.audioClip, this.volume, this.pitch);
	}

	// Token: 0x04000783 RID: 1923
	public AudioClip audioClip;

	// Token: 0x04000784 RID: 1924
	public UIPlaySound.Trigger trigger;

	// Token: 0x04000785 RID: 1925
	[Range(0f, 1f)]
	public float volume = 1f;

	// Token: 0x04000786 RID: 1926
	[Range(0f, 2f)]
	public float pitch = 1f;

	// Token: 0x04000787 RID: 1927
	private bool mIsOver;

	// Token: 0x02000940 RID: 2368
	[DoNotObfuscateNGUI]
	public enum Trigger
	{
		// Token: 0x04003CCA RID: 15562
		OnClick,
		// Token: 0x04003CCB RID: 15563
		OnMouseOver,
		// Token: 0x04003CCC RID: 15564
		OnMouseOut,
		// Token: 0x04003CCD RID: 15565
		OnPress,
		// Token: 0x04003CCE RID: 15566
		OnRelease,
		// Token: 0x04003CCF RID: 15567
		Custom,
		// Token: 0x04003CD0 RID: 15568
		OnEnable,
		// Token: 0x04003CD1 RID: 15569
		OnDisable
	}
}
