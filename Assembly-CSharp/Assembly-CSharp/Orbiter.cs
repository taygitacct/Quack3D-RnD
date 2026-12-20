using System;
using PigeonCoopToolkit.Effects.Trails;
using UnityEngine;

// Token: 0x02000245 RID: 581
public class Orbiter : MonoBehaviour
{
	// Token: 0x06000FD9 RID: 4057 RVA: 0x0005D09C File Offset: 0x0005B29C
	private void Start()
	{
		this._pos = Vector3.zero;
	}

	// Token: 0x06000FDA RID: 4058 RVA: 0x0005D0AC File Offset: 0x0005B2AC
	private void Update()
	{
		bool flag = false;
		Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
		TankController tankController = null;
		RaycastHit raycastHit;
		if (Physics.Raycast(ray, out raycastHit, 1000f))
		{
			tankController = raycastHit.collider.transform.root.GetComponent<TankController>();
			if (tankController == null)
			{
				this._pos = raycastHit.point;
			}
			else
			{
				flag = true;
				this._pos = tankController.transform.position;
			}
		}
		if (!flag)
		{
			this.Trail.Emit = false;
			return;
		}
		if (this._tankBeingController != tankController)
		{
			this.Trail.Emit = true;
			base.transform.localScale = Vector3.one * this.TankCollisionOrbitRadius;
			base.transform.Rotate(Vector3.up, this.TankCollisionRotationSpeed * Time.deltaTime);
			base.transform.position = this._pos;
		}
		if (Input.GetMouseButtonDown(0))
		{
			if (this._tankBeingController != null)
			{
				this._tankBeingController.InControl = false;
			}
			tankController.InControl = true;
			this._tankBeingController = tankController;
		}
	}

	// Token: 0x04000B9F RID: 2975
	public float TankCollisionOrbitRadius = 1.5f;

	// Token: 0x04000BA0 RID: 2976
	public float TankCollisionRotationSpeed = 1f;

	// Token: 0x04000BA1 RID: 2977
	public Trail Trail;

	// Token: 0x04000BA2 RID: 2978
	private TankController _tankBeingController;

	// Token: 0x04000BA3 RID: 2979
	private Vector3 _pos;
}
