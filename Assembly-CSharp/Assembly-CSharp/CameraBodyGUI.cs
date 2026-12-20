using System;
using UnityEngine;

// Token: 0x02000027 RID: 39
[RequireComponent(typeof(CameraBody))]
public class CameraBodyGUI : MonoBehaviour
{
	// Token: 0x06000115 RID: 277 RVA: 0x0000965B File Offset: 0x0000785B
	private void Awake()
	{
		this._cb = base.GetComponent<CameraBody>();
	}

	// Token: 0x06000116 RID: 278 RVA: 0x00009669 File Offset: 0x00007869
	private void Update()
	{
		this.on ^= Input.GetKeyDown(KeyCode.U);
	}

	// Token: 0x06000117 RID: 279 RVA: 0x0000967F File Offset: 0x0000787F
	private void OnGUI()
	{
		if (this.on)
		{
			this.DrawGUI();
		}
	}

	// Token: 0x06000118 RID: 280 RVA: 0x0000968F File Offset: 0x0000788F
	private void DrawGUI()
	{
		this.DrawFilmPlaneOffset();
		this.DrawFocusDistance();
		this.DrawFStop();
		this.DrawFocalLength();
	}

	// Token: 0x06000119 RID: 281 RVA: 0x000096AC File Offset: 0x000078AC
	private void DrawFilmPlaneOffset()
	{
		Vector3 filmPlaneOffset = this._cb.FilmPlaneOffset;
		GUI.Label(new Rect((float)this.wOffset, (float)(Screen.height - this.hOffset - 40), 50f, 20f), "fpo.x");
		GUI.Label(new Rect((float)this.wOffset, (float)(Screen.height - this.hOffset - 20), 50f, 20f), "fpo.y");
		GUI.Label(new Rect((float)this.wOffset, (float)(Screen.height - this.hOffset), 50f, 20f), "fpo.z");
		if (GUI.RepeatButton(new Rect((float)(50 + this.wOffset), (float)(Screen.height - this.hOffset - 40), 20f, 20f), "-"))
		{
			filmPlaneOffset.x -= 1f;
		}
		if (GUI.RepeatButton(new Rect((float)(50 + this.wOffset), (float)(Screen.height - this.hOffset - 20), 20f, 20f), "-"))
		{
			filmPlaneOffset.y -= 1f;
		}
		if (GUI.RepeatButton(new Rect((float)(50 + this.wOffset), (float)(Screen.height - this.hOffset), 20f, 20f), "-"))
		{
			filmPlaneOffset.z -= 1f;
		}
		if (GUI.RepeatButton(new Rect((float)(70 + this.wOffset), (float)(Screen.height - this.hOffset - 40), 20f, 20f), "+"))
		{
			filmPlaneOffset.x += 1f;
		}
		if (GUI.RepeatButton(new Rect((float)(70 + this.wOffset), (float)(Screen.height - this.hOffset - 20), 20f, 20f), "+"))
		{
			filmPlaneOffset.y += 1f;
		}
		if (GUI.RepeatButton(new Rect((float)(70 + this.wOffset), (float)(Screen.height - this.hOffset), 20f, 20f), "+"))
		{
			filmPlaneOffset.z += 1f;
		}
		this._cb.FilmPlaneOffset = filmPlaneOffset;
	}

	// Token: 0x0600011A RID: 282 RVA: 0x000098F8 File Offset: 0x00007AF8
	private void DrawFocusDistance()
	{
		GUI.Label(new Rect((float)(100 + this.wOffset), (float)(Screen.height - this.hOffset - 40), 50f, 20f), "f dist");
		if (GUI.RepeatButton(new Rect((float)(150 + this.wOffset), (float)(Screen.height - this.hOffset - 40), 20f, 20f), "-"))
		{
			CameraBody cb = this._cb;
			float focusDistance = cb.FocusDistance;
			cb.FocusDistance = focusDistance - 1f;
		}
		if (GUI.RepeatButton(new Rect((float)(170 + this.wOffset), (float)(Screen.height - this.hOffset - 40), 20f, 20f), "+"))
		{
			CameraBody cb2 = this._cb;
			float focusDistance = cb2.FocusDistance;
			cb2.FocusDistance = focusDistance + 1f;
		}
	}

	// Token: 0x0600011B RID: 283 RVA: 0x000099DC File Offset: 0x00007BDC
	private void DrawFStop()
	{
		GUI.Label(new Rect((float)(100 + this.wOffset), (float)(Screen.height - this.hOffset - 20), 50f, 20f), "fstop");
		if (GUI.Button(new Rect((float)(150 + this.wOffset), (float)(Screen.height - this.hOffset - 20), 20f, 20f), "-") && this._cb.IndexOfFStop > 0)
		{
			CameraBody cb = this._cb;
			int indexOfFStop = cb.IndexOfFStop;
			cb.IndexOfFStop = indexOfFStop - 1;
		}
		if (GUI.Button(new Rect((float)(170 + this.wOffset), (float)(Screen.height - this.hOffset - 20), 20f, 20f), "+") && this._cb.IndexOfFStop < FStop.list.Length)
		{
			CameraBody cb2 = this._cb;
			int indexOfFStop = cb2.IndexOfFStop;
			cb2.IndexOfFStop = indexOfFStop + 1;
		}
	}

	// Token: 0x0600011C RID: 284 RVA: 0x00009AD8 File Offset: 0x00007CD8
	private void DrawFocalLength()
	{
		GUI.Label(new Rect((float)(100 + this.wOffset), (float)(Screen.height - this.hOffset), 50f, 20f), "f length");
		if (GUI.Button(new Rect((float)(150 + this.wOffset), (float)(Screen.height - this.hOffset), 20f, 20f), "-"))
		{
			CameraBody cb = this._cb;
			int indexOfLens = cb.IndexOfLens;
			cb.IndexOfLens = indexOfLens - 1;
		}
		if (GUI.Button(new Rect((float)(170 + this.wOffset), (float)(Screen.height - this.hOffset), 20f, 20f), "+"))
		{
			CameraBody cb2 = this._cb;
			int indexOfLens = cb2.IndexOfLens;
			cb2.IndexOfLens = indexOfLens + 1;
		}
	}

	// Token: 0x04000102 RID: 258
	private CameraBody _cb;

	// Token: 0x04000103 RID: 259
	private bool on = true;

	// Token: 0x04000104 RID: 260
	private int hOffset = 50;

	// Token: 0x04000105 RID: 261
	private int wOffset = 100;
}
