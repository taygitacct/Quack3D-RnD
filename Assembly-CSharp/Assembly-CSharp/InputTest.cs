using System;
using UnityEngine;

// Token: 0x0200005E RID: 94
public class InputTest : MonoBehaviour
{
	// Token: 0x0600024F RID: 591 RVA: 0x0000F8C0 File Offset: 0x0000DAC0
	private void Start()
	{
	}

	// Token: 0x06000250 RID: 592 RVA: 0x0000F8C4 File Offset: 0x0000DAC4
	private void OnGUI()
	{
		if (this.SetButtons && Event.current != null && Event.current.isKey)
		{
			Debug.Log("event processed");
			if (this.count == -1)
			{
				this.count = 0;
			}
			switch (this.count)
			{
			case 0:
			{
				KeyCode keyCode = Event.current.keyCode;
				Debug.Log(keyCode);
				this.UpButton = (int)keyCode;
				this.count = 1;
				return;
			}
			case 1:
			{
				KeyCode keyCode2 = Event.current.keyCode;
				Debug.Log(keyCode2);
				this.DownButton = (int)keyCode2;
				this.count = 2;
				return;
			}
			case 2:
			{
				KeyCode keyCode3 = Event.current.keyCode;
				Debug.Log(keyCode3);
				this.AttackButton = (int)keyCode3;
				this.count = -1;
				this.SetButtons = false;
				break;
			}
			default:
				return;
			}
		}
	}

	// Token: 0x06000251 RID: 593 RVA: 0x0000F99E File Offset: 0x0000DB9E
	private void Update()
	{
	}

	// Token: 0x040001C1 RID: 449
	public int UpButton = 119;

	// Token: 0x040001C2 RID: 450
	public int DownButton = 100;

	// Token: 0x040001C3 RID: 451
	public int AttackButton = 49;

	// Token: 0x040001C4 RID: 452
	public bool SetButtons;

	// Token: 0x040001C5 RID: 453
	public int count = -1;
}
