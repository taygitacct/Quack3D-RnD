using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000704 RID: 1796
[AddComponentMenu("Utilities/HUDFPS")]
public class HUDFPS : MonoBehaviour
{
	// Token: 0x06003433 RID: 13363 RVA: 0x0016E6BA File Offset: 0x0016C8BA
	private void Start()
	{
		base.StartCoroutine(this.FPS());
	}

	// Token: 0x06003434 RID: 13364 RVA: 0x0016E6C9 File Offset: 0x0016C8C9
	private void Update()
	{
		this.accum += Time.timeScale / Time.deltaTime;
		this.frames++;
	}

	// Token: 0x06003435 RID: 13365 RVA: 0x0016E6F1 File Offset: 0x0016C8F1
	private IEnumerator FPS()
	{
		for (;;)
		{
			float num = this.accum / (float)this.frames;
			this.sFPS = string.Format("{0:F2} FPS", num);
			this.color = ((num >= 30f) ? Color.green : ((num > 10f) ? Color.yellow : Color.red));
			this.accum = 0f;
			this.frames = 0;
			yield return new WaitForSeconds(this.frequency);
		}
		yield break;
	}

	// Token: 0x06003436 RID: 13366 RVA: 0x0016E700 File Offset: 0x0016C900
	private void OnGUI()
	{
		if (this.style == null)
		{
			this.style = new GUIStyle(GUI.skin.label);
			this.style.normal.textColor = Color.white;
			this.style.alignment = TextAnchor.MiddleCenter;
		}
		GUI.color = (this.updateColor ? this.color : Color.white);
		this.startRect = GUI.Window(0, this.startRect, new GUI.WindowFunction(this.DoMyWindow), "");
	}

	// Token: 0x06003437 RID: 13367 RVA: 0x0016E788 File Offset: 0x0016C988
	private void DoMyWindow(int windowID)
	{
		GUI.Label(new Rect(0f, 0f, this.startRect.width, this.startRect.height), this.sFPS, this.style);
		if (this.allowDrag)
		{
			GUI.DragWindow(new Rect(0f, 0f, (float)Screen.width, (float)Screen.height));
		}
	}

	// Token: 0x040031FD RID: 12797
	public Rect startRect = new Rect(10f, 10f, 75f, 50f);

	// Token: 0x040031FE RID: 12798
	public bool updateColor = true;

	// Token: 0x040031FF RID: 12799
	public bool allowDrag = true;

	// Token: 0x04003200 RID: 12800
	public float frequency = 0.5f;

	// Token: 0x04003201 RID: 12801
	public int nbDecimal = 1;

	// Token: 0x04003202 RID: 12802
	private float accum;

	// Token: 0x04003203 RID: 12803
	private int frames;

	// Token: 0x04003204 RID: 12804
	private Color color = Color.white;

	// Token: 0x04003205 RID: 12805
	private string sFPS = "";

	// Token: 0x04003206 RID: 12806
	private GUIStyle style;
}
