namespace vinyl_store.net.model;

/// <summary>
/// Готовый текстовый чек для скачивания.
/// </summary>
public class ReceiptFile
{
    public string FileName { get; set; } = "receipt.txt";
    public string ContentType { get; set; } = "text/plain; charset=utf-8";
    public byte[] Content { get; set; } = [];
}
