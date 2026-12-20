using System;
using UnityEngine;

// Token: 0x02000030 RID: 48
[RequireComponent(typeof(Stereo3D))]
public class Stereo3DGUI : MonoBehaviour
{
	// Token: 0x06000156 RID: 342 RVA: 0x0000B855 File Offset: 0x00009A55
	private void Awake()
	{
		this._s3d = base.GetComponent<Stereo3D>();
	}

	// Token: 0x06000157 RID: 343 RVA: 0x0000B863 File Offset: 0x00009A63
	private void Start()
	{
		this.b = new bool[Enum.GetNames(typeof(StereoState)).Length];
	}

	// Token: 0x06000158 RID: 344 RVA: 0x0000B881 File Offset: 0x00009A81
	private void Update()
	{
		this.on ^= Input.GetKeyDown(KeyCode.U);
	}

	// Token: 0x06000159 RID: 345 RVA: 0x0000B897 File Offset: 0x00009A97
	private void OnGUI()
	{
		if (this.on)
		{
			this.DrawGUI();
		}
	}

	// Token: 0x0600015A RID: 346 RVA: 0x0000B8A8 File Offset: 0x00009AA8
	private void DrawGUI()
	{
		int num = 50;
		GUI.Label(new Rect((float)(Screen.width / 2), (float)(Screen.height - num - 40), 90f, 20f), "Convergence");
		this._s3d.Convergence = GUI.HorizontalSlider(new Rect((float)(Screen.width / 2 + 90), (float)(Screen.height - num - 35), 80f, 20f), this._s3d.Convergence, this._s3d.MinConvergence, this._s3d.MaxConvergence);
		GUI.Label(new Rect((float)(Screen.width / 2), (float)(Screen.height - num - 20), 90f, 20f), "Interaxial");
		this._s3d.Interaxial = GUI.HorizontalSlider(new Rect((float)(Screen.width / 2 + 90), (float)(Screen.height - num - 15), 80f, 20f), this._s3d.Interaxial, this._s3d.MinInteraxial, this._s3d.MaxInteraxial);
		for (int i = 0; i < this.b.Length; i++)
		{
			bool flag = this.b[i];
			if (this.b[i])
			{
				GUI.Toggle(new Rect((float)(Screen.width / 2 + 220), (float)(Screen.height - num - 60 + 20 * i), 100f, 20f), this.b[i], Enum.GetNames(typeof(StereoState))[i]);
			}
			else
			{
				this.b[i] = GUI.Toggle(new Rect((float)(Screen.width / 2 + 220), (float)(Screen.height - num - 60 + 20 * i), 100f, 20f), this.b[i], Enum.GetNames(typeof(StereoState))[i]);
			}
			if (this.b[i] && !flag)
			{
				this.b = new bool[Enum.GetNames(typeof(StereoState)).Length];
				this.b[i] = true;
				this._s3d.SetMode((StereoState)i);
			}
		}
	}

	// Token: 0x0400012C RID: 300
	private Stereo3D _s3d;

	// Token: 0x0400012D RID: 301
	private bool[] b;

	// Token: 0x0400012E RID: 302
	private bool on = true;
}
