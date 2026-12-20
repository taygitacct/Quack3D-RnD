using System;
using UnityEngine;

// Token: 0x020002BE RID: 702
public class SM_effectCaster : MonoBehaviour
{
	// Token: 0x06001548 RID: 5448 RVA: 0x00080F98 File Offset: 0x0007F198
	public void Start()
	{
		this.selected = this.createThis.Length - 1;
	}

	// Token: 0x06001549 RID: 5449 RVA: 0x00080FAC File Offset: 0x0007F1AC
	public void Update()
	{
		if (this.cooldown > 0f)
		{
			this.cooldown -= Time.deltaTime;
		}
		if (this.changeCooldown > 0f)
		{
			this.changeCooldown -= Time.deltaTime;
		}
		if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out this.hit))
		{
			this.moveThis.transform.position = this.hit.point;
			if (Input.GetMouseButton(0) && this.cooldown <= 0f)
			{
				this.effect = UnityEngine.Object.Instantiate<GameObject>(this.createThis[this.selected], this.moveThis.transform.position, this.moveThis.transform.rotation);
				if (this.effect.tag == "raiseEffect")
				{
					Vector3 position = new Vector3(this.effect.transform.position.x, this.effect.transform.position.y + 1.5f, this.effect.transform.position.z);
					this.effect.transform.position = position;
				}
				this.cooldown = 0.15f;
			}
		}
		if (Input.GetKeyDown(KeyCode.UpArrow) && this.changeCooldown <= 0f)
		{
			this.selected++;
			if (this.selected > this.createThis.Length - 1)
			{
				this.selected = 0;
			}
			this.changeCooldown = 0.1f;
		}
		if (Input.GetKeyDown(KeyCode.DownArrow) && this.changeCooldown <= 0f)
		{
			this.selected--;
			if (this.selected < 0)
			{
				this.selected = this.createThis.Length - 1;
			}
			this.changeCooldown = 0.1f;
		}
	}

	// Token: 0x04000FA7 RID: 4007
	public GameObject moveThis;

	// Token: 0x04000FA8 RID: 4008
	public RaycastHit hit;

	// Token: 0x04000FA9 RID: 4009
	public GameObject[] createThis;

	// Token: 0x04000FAA RID: 4010
	public float cooldown;

	// Token: 0x04000FAB RID: 4011
	public float changeCooldown;

	// Token: 0x04000FAC RID: 4012
	public int selected;

	// Token: 0x04000FAD RID: 4013
	private float rndNr;

	// Token: 0x04000FAE RID: 4014
	private GameObject effect;
}
