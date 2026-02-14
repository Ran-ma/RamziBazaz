namespace RamziBazaz.Core.DTOs;

public class ContentPageWithBlocksDto : ContentPageDto
{
    public List<ContentBlockDto> Blocks { get; set; } = [];
}
