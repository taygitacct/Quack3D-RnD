using System;
using UnityEngine;

// Token: 0x02000694 RID: 1684
public class UIItemServerInfo : MonoBehaviour
{
	// Token: 0x140000DD RID: 221
	// (add) Token: 0x06002EA5 RID: 11941 RVA: 0x0012C904 File Offset: 0x0012AB04
	// (remove) Token: 0x06002EA6 RID: 11942 RVA: 0x0012C93C File Offset: 0x0012AB3C
	public event Action<UIItemServerInfo> Clicked;

	// Token: 0x06002EA7 RID: 11943 RVA: 0x0012C974 File Offset: 0x0012AB74
	public void Init(ServerInfo server)
	{
		this.server = server;
		this.Name.text = server.DisplayName;
		if (!server.State)
		{
			this.State.text = "Offline";
			this.State.color = UIItemServerInfo.ColorOffline;
			this.Button.isEnabled = false;
			return;
		}
		if (server.UserCount < server.MaxUsers)
		{
			this.State.text = "Online";
			this.State.color = UIItemServerInfo.ColorOnline;
			this.Button.isEnabled = true;
			return;
		}
		this.State.text = "Full";
		this.State.color = UIItemServerInfo.ColorFull;
		this.Button.isEnabled = false;
	}

	// Token: 0x06002EA8 RID: 11944 RVA: 0x0012CA44 File Offset: 0x0012AC44
	private void OnClick()
	{
		if (this.server.State && this.server.UserCount < this.server.MaxUsers)
		{
			this.OnClicked();
		}
	}

	// Token: 0x06002EA9 RID: 11945 RVA: 0x0012CA71 File Offset: 0x0012AC71
	protected void OnClicked()
	{
		if (this.Clicked != null)
		{
			this.Clicked(this);
		}
	}

	// Token: 0x04002CB8 RID: 11448
	private static Color32 ColorOnline = new Color32(0, 160, 0, byte.MaxValue);

	// Token: 0x04002CB9 RID: 11449
	private static Color32 ColorOffline = new Color32(byte.MaxValue, 0, 0, byte.MaxValue);

	// Token: 0x04002CBA RID: 11450
	private static Color32 ColorFull = new Color32(160, 136, 0, byte.MaxValue);

	// Token: 0x04002CBB RID: 11451
	public ServerInfo server;

	// Token: 0x04002CBC RID: 11452
	public UILabel Name;

	// Token: 0x04002CBD RID: 11453
	public UILabel State;

	// Token: 0x04002CBE RID: 11454
	public UIButtonColor Button;
}
