namespace RamziBazaz.Core.DTOs;

public class TradeCategoryDto
{
    public Guid Id { get; set; }
    public string NameEn { get; set; } = "";
    public string NameAr { get; set; } = "";
    public string NameZh { get; set; } = "";
    public string? NameKu { get; set; }
    public int SortOrder { get; set; }
}

public class TradeTermDto
{
    public Guid Id { get; set; }
    public Guid CategoryId { get; set; }
    public string CategoryNameEn { get; set; } = "";
    public string CategoryNameAr { get; set; } = "";
    public string CategoryNameZh { get; set; } = "";
    public string? CategoryNameKu { get; set; }

    public string TermEn { get; set; } = "";
    public string TermAr { get; set; } = "";
    public string TermZh { get; set; } = "";
    public string? TermKu { get; set; }

    public string DefinitionEn { get; set; } = "";
    public string DefinitionAr { get; set; } = "";
    public string DefinitionZh { get; set; } = "";
    public string? DefinitionKu { get; set; }

    public string? AudioEnUrl { get; set; }
    public string? AudioArUrl { get; set; }
    public string? AudioZhUrl { get; set; }
    public string? AudioKuUrl { get; set; }
}

public class TradeTermSearchDto
{
    public Guid? CategoryId { get; set; }
    public string? Q { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public class PagedResultDto<T>
{
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int Total { get; set; }
    public List<T> Items { get; set; } = new();
}
