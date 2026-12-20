using System;
using UnityEngine;

// Token: 0x0200060D RID: 1549
public class KeyBindCell : MonoBehaviour
{
	// Token: 0x0600271D RID: 10013 RVA: 0x000E6918 File Offset: 0x000E4B18
	public void Init(Keybind keymap)
	{
		this.keybind = new Keybind(keymap);
		this.KeyLabel.text = this.keybind.name;
		this.KeyInput.text = ArtixUnity.KeyCodeName(keymap.key);
	}

	// Token: 0x0600271E RID: 10014 RVA: 0x000E6952 File Offset: 0x000E4B52
	public void Reset()
	{
		this.KeyInput.text = ArtixUnity.KeyCodeName(this.keybind.key);
	}

	// Token: 0x0600271F RID: 10015 RVA: 0x000E696F File Offset: 0x000E4B6F
	public void SetKey(KeyCode k)
	{
		this.keybind.key = k;
		this.KeyInput.text = ArtixUnity.KeyCodeName(k);
	}

	// Token: 0x06002720 RID: 10016 RVA: 0x000E698E File Offset: 0x000E4B8E
	public void onclick()
	{
		this.KeyInput.text = "Press A Key";
		if (this.Clicked != null)
		{
			this.Clicked(this);
		}
	}

	// Token: 0x040024F6 RID: 9462
	public UILabel KeyLabel;

	// Token: 0x040024F7 RID: 9463
	public UILabel KeyInput;

	// Token: 0x040024F8 RID: 9464
	public Keybind keybind;

	// Token: 0x040024F9 RID: 9465
	public Action<KeyBindCell> Clicked;
}
