using System;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x0200068E RID: 1678
public class UIItem : MonoBehaviour
{
	// Token: 0x140000DC RID: 220
	// (add) Token: 0x06002DF3 RID: 11763 RVA: 0x001249E4 File Offset: 0x00122BE4
	// (remove) Token: 0x06002DF4 RID: 11764 RVA: 0x00124A1C File Offset: 0x00122C1C
	public event Action<UIItem> Clicked;

	// Token: 0x170004BF RID: 1215
	// (get) Token: 0x06002DF5 RID: 11765 RVA: 0x00124A51 File Offset: 0x00122C51
	// (set) Token: 0x06002DF6 RID: 11766 RVA: 0x00124A59 File Offset: 0x00122C59
	public bool IsPulsing
	{
		get
		{
			return this.isPulsing;
		}
		set
		{
			if (this.isPulsing != value)
			{
				this.isPulsing = value;
				this.bgPulse.enabled = this.isPulsing;
			}
		}
	}

	// Token: 0x06002DF7 RID: 11767 RVA: 0x00124A7C File Offset: 0x00122C7C
	public virtual void Init(Item item)
	{
		this.Item = item;
		this.NameLabel.text = string.Concat(new string[]
		{
			"[",
			item.RarityColor,
			"]",
			item.Name,
			"[-]"
		});
		InventoryItem inventoryItem = item as InventoryItem;
		if (inventoryItem != null)
		{
			this.modifier = inventoryItem.modifier;
		}
		this.Icon.spriteName = item.Icon;
		this.Icon.color = ((item.IsEquipType && !item.CanBeEquipped) ? new Color(0.5f, 0.5f, 0.5f, 0.8f) : Color.white);
		if (this.IconForeground != null)
		{
			this.IconForeground.gameObject.SetActive(!string.IsNullOrEmpty(item.IconFg));
			this.IconForeground.spriteName = item.IconFg;
		}
		if (item.MaxStack > 1 && item.Qty > 1)
		{
			UILabel nameLabel = this.NameLabel;
			nameLabel.text = nameLabel.text + " [000000]x" + item.Qty.ToString() + "[-]";
		}
		if ((item.HasStats && this.modifier != null) || this.modifierRarity != 0)
		{
			if (this.modifier != null)
			{
				this.modifierRarity = (int)this.modifier.rarity;
			}
			if (this.modifierRarity >= 2)
			{
				this.hasModifier = true;
			}
			else
			{
				this.hasModifier = false;
			}
		}
		if (!this.hasModifier)
		{
			this.ModifierSprite.gameObject.SetActive(false);
			this.ModifierLabel.gameObject.SetActive(false);
			this.InfoLabel.text = item.GetTagline(true);
			return;
		}
		this.ModifierLabel.text = item.GetTagline(true);
		this.ModifierSprite.spriteName = UIItem.setModifierIcon(this.modifierRarity);
		this.ModifierSprite.gameObject.SetActive(true);
		this.ModifierLabel.gameObject.SetActive(true);
		this.InfoLabel.gameObject.SetActive(false);
	}

	// Token: 0x06002DF8 RID: 11768 RVA: 0x00124C90 File Offset: 0x00122E90
	public static string setModifierIcon(int modifierRarity)
	{
		switch (modifierRarity)
		{
		case 2:
			return "Modifier_Rare_Icon_green";
		case 3:
			return "Modifier_Rare_Icon_blue";
		case 4:
			return "Modifier_Rare_Icon_purple";
		case 5:
			return "Modifier_Rare_Icon_red";
		case 6:
			return "Modifier_Rare_Icon_diamond";
		default:
			return "";
		}
	}

	// Token: 0x170004C0 RID: 1216
	// (get) Token: 0x06002DF9 RID: 11769 RVA: 0x00124CDE File Offset: 0x00122EDE
	// (set) Token: 0x06002DFA RID: 11770 RVA: 0x00124CE8 File Offset: 0x00122EE8
	public bool Selected
	{
		get
		{
			return this.isSelected;
		}
		set
		{
			if (value != this.isSelected)
			{
				this.isSelected = value;
				if (this.isSelected)
				{
					if (this.Highlight != null)
					{
						this.Highlight.enabled = true;
					}
					if (this.Background != null)
					{
						this.Background.color = UIItem.SelectedColor;
						this.Background.spriteName = "Highlight";
						return;
					}
				}
				else
				{
					if (this.Highlight != null)
					{
						this.Highlight.enabled = false;
					}
					if (this.Background != null)
					{
						this.Background.color = UIItem.DefaultColor;
						this.Background.spriteName = "TransparentSprite";
					}
				}
			}
		}
	}

	// Token: 0x06002DFB RID: 11771 RVA: 0x00124DA1 File Offset: 0x00122FA1
	protected virtual void OnClick()
	{
		AudioManager.PlaySfx("sfx_engine_btnpress");
		this.OnClicked();
	}

	// Token: 0x06002DFC RID: 11772 RVA: 0x00124DB3 File Offset: 0x00122FB3
	private void OnEnable()
	{
	}

	// Token: 0x06002DFD RID: 11773 RVA: 0x00124DB5 File Offset: 0x00122FB5
	protected void OnClicked()
	{
		if (this.Clicked != null)
		{
			this.Clicked(this);
		}
	}

	// Token: 0x06002DFE RID: 11774 RVA: 0x00124DCB File Offset: 0x00122FCB
	protected void OnHover(bool isOver)
	{
		if (!isOver)
		{
			bool selected = this.Selected;
		}
	}

	// Token: 0x170004C1 RID: 1217
	// (get) Token: 0x06002DFF RID: 11775 RVA: 0x00124DD7 File Offset: 0x00122FD7
	// (set) Token: 0x06002E00 RID: 11776 RVA: 0x00124DDF File Offset: 0x00122FDF
	public bool Enabled
	{
		get
		{
			return this.isEnabled;
		}
		set
		{
			this.isEnabled = value;
		}
	}

	// Token: 0x06002E01 RID: 11777 RVA: 0x00124DE8 File Offset: 0x00122FE8
	public virtual void OnTooltip(bool show)
	{
		if (this.Item == null)
		{
			return;
		}
		if (show)
		{
			Tooltip.ShowAtPosition(this.Item.GetToolTip(true), UIGame.Instance.MouseToolTipPosition, UIWidget.Pivot.TopRight);
			return;
		}
		Tooltip.Hide();
	}

	// Token: 0x04002BD7 RID: 11223
	public static Color DefaultColor = new Color(0f, 0.41960785f, 1f);

	// Token: 0x04002BD8 RID: 11224
	public static Color SelectedColor = new Color(1f, 1f, 1f);

	// Token: 0x04002BD9 RID: 11225
	public static Color ColorLabel2Default = new Color(1f, 0.53333336f, 0.14117648f);

	// Token: 0x04002BDA RID: 11226
	public static Color ColorLabel2Selected = new Color(0f, 0f, 0f);

	// Token: 0x04002BDB RID: 11227
	public const string DefaultSprite = "TransparentSprite";

	// Token: 0x04002BDC RID: 11228
	public const string SelectedSprite = "Highlight";

	// Token: 0x04002BDD RID: 11229
	[FormerlySerializedAs("item")]
	public Item Item;

	// Token: 0x04002BDE RID: 11230
	public UISprite Background;

	// Token: 0x04002BDF RID: 11231
	public UISprite Highlight;

	// Token: 0x04002BE0 RID: 11232
	public UISprite Icon;

	// Token: 0x04002BE1 RID: 11233
	[FormerlySerializedAs("IconFg")]
	public UISprite IconForeground;

	// Token: 0x04002BE2 RID: 11234
	public UISprite CheckIcon;

	// Token: 0x04002BE3 RID: 11235
	[FormerlySerializedAs("lblName")]
	public UILabel NameLabel;

	// Token: 0x04002BE4 RID: 11236
	[FormerlySerializedAs("lblInfo")]
	public UILabel InfoLabel;

	// Token: 0x04002BE5 RID: 11237
	public UISprite ModifierSprite;

	// Token: 0x04002BE6 RID: 11238
	public UILabel ModifierLabel;

	// Token: 0x04002BE7 RID: 11239
	public PulseColor bgPulse;

	// Token: 0x04002BE8 RID: 11240
	private bool isSelected;

	// Token: 0x04002BE9 RID: 11241
	private bool isEnabled;

	// Token: 0x04002BEA RID: 11242
	public int CategoryNumber;

	// Token: 0x04002BEC RID: 11244
	public bool hasModifier;

	// Token: 0x04002BED RID: 11245
	public int modifierRarity;

	// Token: 0x04002BEE RID: 11246
	public ItemModifier modifier;

	// Token: 0x04002BEF RID: 11247
	private bool isPulsing;
}
