using System;
using UnityEngine;

// Token: 0x020005C2 RID: 1474
public class CharacterLevel : MonoBehaviour
{
	// Token: 0x060024C1 RID: 9409 RVA: 0x000D77E4 File Offset: 0x000D59E4
	private void Start()
	{
		this.LevelNumber.text = Entities.Instance.me.Level.ToString();
	}

	// Token: 0x040022E4 RID: 8932
	public UILabel LevelNumber;
}
