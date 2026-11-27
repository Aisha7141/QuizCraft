namespace WebApp.ViewModels.Spill;

public class SortMatchGameViewModel
{
    public int Module { get; set; }
    public List<SortMatchGameItemViewModel> Pairs { get; set; } = [];
    public List<SortMatchGameItemViewModel> ShuffledPairs { get; set; } = [];
}

public class SortMatchGameItemViewModel
{
    public int Id { get; set; }
    public string Term { get; set; } = string.Empty;
    public string Definition { get; set; } = string.Empty;
}
