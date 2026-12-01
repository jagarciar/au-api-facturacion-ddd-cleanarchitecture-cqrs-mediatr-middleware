namespace InvoiceManagement.Application.Commands
{
    public record UpdateInvoiceLineCommand
    (
        Guid Id,
        string Description,
        int Quantity,
        decimal UnitPrice,
        decimal TaxRate
    );
}
