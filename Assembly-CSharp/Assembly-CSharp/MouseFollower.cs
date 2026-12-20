using System;
using System.Collections.Generic;
using PigeonCoopToolkit.Effects.Trails;
using UnityEngine;

// Token: 0x02000244 RID: 580
public class MouseFollower : MonoBehaviour
{
	// Token: 0x06000FD6 RID: 4054 RVA: 0x0005CFE9 File Offset: 0x0005B1E9
	private void Start()
	{
	}

	// Token: 0x06000FD7 RID: 4055 RVA: 0x0005CFEC File Offset: 0x0005B1EC
	private void Update()
	{
		if (Input.GetMouseButton(0))
		{
			this.Trails.ForEach(delegate(TrailRenderer_Base a)
			{
				a.Emit = true;
			});
			base.transform.position = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, Camera.main.nearClipPlane + 0.01f));
			return;
		}
		this.Trails.ForEach(delegate(TrailRenderer_Base a)
		{
			a.Emit = false;
		});
	}

	// Token: 0x04000B9E RID: 2974
	public List<TrailRenderer_Base> Trails;
}
