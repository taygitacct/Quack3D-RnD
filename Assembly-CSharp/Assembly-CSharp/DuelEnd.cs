using System;
using UnityEngine;

// Token: 0x020005D1 RID: 1489
public class DuelEnd : MonoBehaviour
{
	// Token: 0x0600252C RID: 9516 RVA: 0x000D9F25 File Offset: 0x000D8125
	public static void Show(bool won)
	{
		UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/DuelEnd"), UIManager.Instance.transform).GetComponent<DuelEnd>().won = won;
	}

	// Token: 0x0600252D RID: 9517 RVA: 0x000D9F4C File Offset: 0x000D814C
	private void Start()
	{
		this.Text.text = (this.won ? "Victory!" : "Defeat!");
		this.Win.SetActive(this.won);
		this.Lose.SetActive(!this.won);
	}

	// Token: 0x0600252E RID: 9518 RVA: 0x000D9F9D File Offset: 0x000D819D
	public void Remove()
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x0400232F RID: 9007
	private bool won;

	// Token: 0x04002330 RID: 9008
	public UILabel Text;

	// Token: 0x04002331 RID: 9009
	public GameObject Win;

	// Token: 0x04002332 RID: 9010
	public GameObject Lose;
}
