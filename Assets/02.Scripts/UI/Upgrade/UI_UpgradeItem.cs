using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_UpgradeItem : MonoBehaviour
{
    private const string MaxCostText = "MAX";

    [SerializeField] private UpgradeType _upgradeType;
    [SerializeField] private TextMeshProUGUI _levelText;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _descriptionText;
    [SerializeField] private TextMeshProUGUI _costText;
    [SerializeField] private Button _buyButton;

    private Upgrade _upgrade;

    private void Start()
    {
        UpgradeManager.Instance.OnUpgradeChanged += Refresh;

        _buyButton.onClick.AddListener(OnBuyButtonClicked);

        Refresh(UpgradeManager.Instance.Get(_upgradeType));
    }

    private void Refresh(Upgrade upgrade)
    {
        if (upgrade.Type != _upgradeType) return;

        _levelText.text = $"Lv.{_upgrade.Level}";

        _nameText.text = _upgrade.Spec.Name;

        _descriptionText.text = string.Format(upgrade.Spec.DescriptionFormat, upgrade.Effect.ToFormattedString());

        _costText.text = upgrade.IsMaxLevel ? MaxCostText : upgrade.Cost.ToFormattedString();
    }

    private void OnBuyButtonClicked()
    {
    }
}