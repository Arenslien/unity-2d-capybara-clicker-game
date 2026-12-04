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

    private PurchaseUpgradeUseCase _purchaseUpgradeUseCase;

    private void Start()
    {
        _purchaseUpgradeUseCase = new PurchaseUpgradeUseCase();

        CurrencyManager.Instance.OnCurrencyChanged += () => Refresh(UpgradeManager.Instance.Get(_upgradeType));
        UpgradeManager.Instance.OnUpgradeChanged += Refresh;

        _buyButton.onClick.AddListener(OnBuyButtonClicked);

        Refresh(UpgradeManager.Instance.Get(_upgradeType));
    }

    private void Refresh(IReadOnlyUpgrade upgrade)
    {
        if (upgrade.Type != _upgradeType) return;

        _levelText.text = $"Lv.{upgrade.Level}";

        _nameText.text = upgrade.Spec.Name;

        _descriptionText.text = string.Format(upgrade.Spec.DescriptionFormat, upgrade.Effect.ToFormattedString());

        _costText.text = upgrade.IsMaxLevel ? MaxCostText : upgrade.Cost.ToFormattedString();

        _buyButton.interactable = _purchaseUpgradeUseCase.CanExecute(_upgradeType);
    }

    private void OnBuyButtonClicked()
    {
        _purchaseUpgradeUseCase.Execute(_upgradeType);
    }
}