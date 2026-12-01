namespace InvoiceManagement.Application.Commands
{
    public record CreateInvoiceLineCommand
    (
        string Description,
        int Quantity,
        decimal UnitPrice,
        decimal TaxRate
    );
}
