namespace Finance.Domain.Assistant;

/// <summary>Category the person chose for a merchant, applied to that merchant's next transactions.</summary>
public sealed class MerchantCategoryRule
{
    public Guid Id { get; private set; }
    public Guid PersonId { get; private set; }
    public string MerchantKey { get; private set; } = "";
    public string Category { get; private set; } = "";

    private MerchantCategoryRule() { }

    public MerchantCategoryRule(Guid id, Guid personId, string merchantKey, string category)
    {
        Id = id;
        PersonId = personId;
        MerchantKey = merchantKey.Trim();
        Category = category.Trim();
    }

    public void ChangeCategory(string category) => Category = category.Trim();
}
