using System;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x0200065A RID: 1626
public class UIClassSpellsTab : MonoBehaviour, IRefreshable
{
	// Token: 0x06002A50 RID: 10832 RVA: 0x000F817C File Offset: 0x000F637C
	public void Refresh(CharClass charClass)
	{
		this.charClass = charClass;
		this.combatClass = charClass.ToCombatClass();
		this.PassiveSkillDetails.Init(this.combatClass.PassiveEffectID);
		int i = 1;
		int childCount = this.UIClassSkillsContainer.childCount;
		while (i < childCount)
		{
			this.UIClassSkillsContainer.GetChild(i).gameObject.SetActive(false);
			UnityEngine.Object.Destroy(this.UIClassSkillsContainer.GetChild(i).gameObject);
			i++;
		}
		int classRank = Session.MyPlayerData.GetClassRank(charClass.ClassID);
		for (int j = 0; j < this.combatClass.Spells.Count; j++)
		{
			SpellTemplate spellTemplate = SpellTemplates.Get(this.combatClass.Spells[j], null, classRank, charClass.ClassID, 0);
			if (spellTemplate.isUlt)
			{
				this.UltimateSkillDetails.Init(spellTemplate);
			}
			else if (this.combatClass.CrossSkillID == this.combatClass.Spells[j])
			{
				this.CrossSkillDetails.Init(spellTemplate);
			}
			else
			{
				GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.UIClassSkillPrefab, this.UIClassSkillsContainer);
				this.UIClassSkillPrefab.SetActive(false);
				gameObject.SetActive(true);
				gameObject.GetComponent<UIClassSkill>().Init(spellTemplate);
			}
		}
		this.SpellsTable.Reposition();
		this.AllSpellsTable.Reposition();
		this.ScrollView.ResetPosition();
	}

	// Token: 0x06002A51 RID: 10833 RVA: 0x000F82E0 File Offset: 0x000F64E0
	public void Refresh()
	{
		this.Refresh(this.charClass);
	}

	// Token: 0x17000499 RID: 1177
	// (get) Token: 0x06002A52 RID: 10834 RVA: 0x000F82EE File Offset: 0x000F64EE
	public int ClassID
	{
		get
		{
			return this.charClass.ClassID;
		}
	}

	// Token: 0x0400281B RID: 10267
	public UIScrollView ScrollView;

	// Token: 0x0400281C RID: 10268
	public UITable AllSpellsTable;

	// Token: 0x0400281D RID: 10269
	[FormerlySerializedAs("tblSpells")]
	public UITable SpellsTable;

	// Token: 0x0400281E RID: 10270
	public PassiveSkillDetails ResourceDetails;

	// Token: 0x0400281F RID: 10271
	public PassiveSkillDetails PassiveSkillDetails;

	// Token: 0x04002820 RID: 10272
	public UIClassSkill CrossSkillDetails;

	// Token: 0x04002821 RID: 10273
	public UIClassSkill UltimateSkillDetails;

	// Token: 0x04002822 RID: 10274
	public GameObject UIClassSkillPrefab;

	// Token: 0x04002823 RID: 10275
	public Transform UIClassSkillsContainer;

	// Token: 0x04002824 RID: 10276
	private CharClass charClass;

	// Token: 0x04002825 RID: 10277
	private CombatClass combatClass;
}
