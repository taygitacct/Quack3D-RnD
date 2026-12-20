using System;
using UnityEngine;

namespace AQ3D.DialogueSystem
{
	// Token: 0x02000813 RID: 2067
	public static class DialogueSpots
	{
		// Token: 0x060038F7 RID: 14583 RVA: 0x00186CBD File Offset: 0x00184EBD
		public static Transform Character(Transform slot)
		{
			if (!(slot != null) || slot.childCount <= 0)
			{
				return null;
			}
			return slot.GetChild(0);
		}

		// Token: 0x060038F8 RID: 14584 RVA: 0x00186CDC File Offset: 0x00184EDC
		public static Transform Spot(Transform slot, int spot)
		{
			Transform transform = DialogueSpots.Character(slot);
			if (transform == null)
			{
				return slot;
			}
			EntityAssetData componentInChildren = transform.GetComponentInChildren<EntityAssetData>();
			Transform transform2 = null;
			if (componentInChildren != null)
			{
				transform2 = ((spot == 1) ? componentInChildren.HeadSpot : ((spot == 2) ? componentInChildren.HitSpot : ((spot == 3) ? componentInChildren.CastSpot : null)));
			}
			if (transform2 == null && spot == 1)
			{
				transform2 = DialogueSpots.Head(transform);
			}
			if (!(transform2 != null))
			{
				return slot;
			}
			return transform2;
		}

		// Token: 0x060038F9 RID: 14585 RVA: 0x00186D54 File Offset: 0x00184F54
		public static Transform Head(Transform character)
		{
			if (character == null)
			{
				return null;
			}
			Animator componentInChildren = character.GetComponentInChildren<Animator>();
			if (componentInChildren != null && componentInChildren.isHuman)
			{
				Transform boneTransform = componentInChildren.GetBoneTransform(HumanBodyBones.Head);
				if (boneTransform != null)
				{
					return boneTransform;
				}
			}
			foreach (Transform transform in character.GetComponentsInChildren<Transform>())
			{
				string name = transform.name;
				if (string.Equals(name, "Head", StringComparison.OrdinalIgnoreCase) || name.EndsWith(" Head") || name.EndsWith(":Head") || name.EndsWith("_Head"))
				{
					return transform;
				}
			}
			return null;
		}
	}
}
