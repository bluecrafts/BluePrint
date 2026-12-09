// The document as the application holds it. In a real system this comes from
// the sales or accounting database; here it is read from Samples/documents/*.json.
//
// One object feeds both outputs, so the PDF a person reads and the XML a machine
// reads cannot disagree: Rows() flattens it into the rows the report prints, and
// InvoiceXml.Build() writes the same numbers as XML.

using System.Globalization;
using System.Text.Json;

sealed class Invoice
{
    /// <summary>Document type code: 388 tax invoice, 380 invoice, 80 debit note, 81 credit note.</summary>
    public required string TypeCode { get; init; }

    /// <summary>English name of the document type, written to the XMP metadata (DocumentType).</summary>
    public required string DocumentType { get; init; }

    /// <summary>Document name as printed and as written to the XML.</summary>
    public required string Name { get; init; }

    /// <summary>English name printed under the document name.</summary>
    public required string NameEn { get; init; }

    public required string Id { get; init; }
    public required DateTime IssueDateTime { get; init; }

    /// <summary>Why a debit or credit note was issued (code and text). Empty on an invoice.</summary>
    public string? PurposeCode { get; init; }
    public string? Purpose { get; init; }

    /// <summary>The document a debit or credit note corrects.</summary>
    public ReferencedDocument? Reference { get; init; }

    /// <summary>Value of the referenced document before the correction (notes only).</summary>
    public decimal? OriginalAmount { get; init; }

    public string Currency { get; init; } = "THB";
    public decimal VatRate { get; init; } = 7m;

    public required Party Seller { get; init; }
    public required Party Buyer { get; init; }
    public required List<InvoiceLine> Lines { get; init; }

    public bool IsNote => TypeCode is "80" or "81";

    // ---- amounts, computed once and used by both the PDF and the XML ----------------------------

    /// <summary>Sum of the lines. On a note the lines are the difference, not the new value.</summary>
    public decimal LineTotal => Lines.Sum(l => l.Amount);

    /// <summary>Value after the correction (notes only): original plus a debit, minus a credit.</summary>
    public decimal CorrectAmount => TypeCode == "81" ? (OriginalAmount ?? 0) - LineTotal : (OriginalAmount ?? 0) + LineTotal;

    public decimal TaxBasis => LineTotal;
    public decimal VatAmount => Math.Round(TaxBasis * VatRate / 100m, 2, MidpointRounding.AwayFromZero);
    public decimal GrandTotal => TaxBasis + VatAmount;

    public static Invoice Load(string path) =>
        JsonSerializer.Deserialize<Invoice>(File.ReadAllText(path), JsonSerializerOptions.Web)
        ?? throw new InvalidDataException($"No document in {path}");

    /// <summary>
    /// The rows the report prints: one per line, each carrying the document header too.
    /// Property names match the column names declared in etax-invoice.bpt.
    /// </summary>
    public IEnumerable<InvoiceRow> Rows()
    {
        var th = CultureInfo.GetCultureInfo("th-TH");   // Buddhist-era dates, as Thai documents print them
        string Date(DateTime d) => d.ToString("d MMMM yyyy", th);

        return Lines.Select((l, i) => new InvoiceRow
        {
            DocName = Name, DocNameEn = NameEn, DocNo = Id, IssueDateText = Date(IssueDateTime),
            IsNote = IsNote ? 1 : 0,
            RefDocName = Reference?.Name ?? "", RefDocNo = Reference?.Id ?? "",
            RefDocDateText = Reference is null ? "" : Date(Reference.IssueDateTime),
            Purpose = Purpose ?? "",
            SellerName = Seller.Name, SellerTaxId = Seller.TaxId, SellerBranch = Seller.BranchText,
            SellerAddress = Seller.Address, SellerPhone = Seller.Phone ?? "",
            BuyerName = Buyer.Name, BuyerTaxId = Buyer.TaxId, BuyerBranch = Buyer.BranchText, BuyerAddress = Buyer.Address,
            VatRate = VatRate, OriginalAmount = OriginalAmount ?? 0, CorrectAmount = CorrectAmount,
            SubTotal = LineTotal, VatAmount = VatAmount, GrandTotal = GrandTotal,
            LineNo = i + 1, ItemCode = l.Id, ItemName = l.Name, Quantity = l.Quantity, Unit = l.Unit,
            UnitPrice = l.UnitPrice, Amount = l.Amount,
        });
    }
}

sealed class ReferencedDocument
{
    public required string Id { get; init; }
    public required string TypeCode { get; init; }
    public required string Name { get; init; }
    public required DateTime IssueDateTime { get; init; }
}

sealed class Party
{
    public required string Name { get; init; }

    /// <summary>13-digit taxpayer number.</summary>
    public required string TaxId { get; init; }

    /// <summary>5-digit branch number; 00000 is the head office.</summary>
    public string Branch { get; init; } = "00000";

    /// <summary>Branch as printed on the form.</summary>
    public required string BranchText { get; init; }

    public required string LineOne { get; init; }
    public string? LineTwo { get; init; }
    public required string Postcode { get; init; }
    public string? Phone { get; init; }

    public string Address => string.Join(" ", new[] { LineOne, LineTwo, Postcode }.Where(s => !string.IsNullOrEmpty(s)));
}

sealed class InvoiceLine
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required decimal Quantity { get; init; }
    public required string Unit { get; init; }
    public required decimal UnitPrice { get; init; }

    public decimal Amount => Math.Round(Quantity * UnitPrice, 2, MidpointRounding.AwayFromZero);
}

/// <summary>One printed line. Names and types match the columns of etax-invoice.bpt.</summary>
sealed class InvoiceRow
{
    public string DocName { get; init; } = "";
    public string DocNameEn { get; init; } = "";
    public string DocNo { get; init; } = "";
    public string IssueDateText { get; init; } = "";
    public int IsNote { get; init; }
    public string RefDocName { get; init; } = "";
    public string RefDocNo { get; init; } = "";
    public string RefDocDateText { get; init; } = "";
    public string Purpose { get; init; } = "";
    public string SellerName { get; init; } = "";
    public string SellerTaxId { get; init; } = "";
    public string SellerBranch { get; init; } = "";
    public string SellerAddress { get; init; } = "";
    public string SellerPhone { get; init; } = "";
    public string BuyerName { get; init; } = "";
    public string BuyerTaxId { get; init; } = "";
    public string BuyerBranch { get; init; } = "";
    public string BuyerAddress { get; init; } = "";
    public decimal VatRate { get; init; }
    public decimal OriginalAmount { get; init; }
    public decimal CorrectAmount { get; init; }
    public decimal SubTotal { get; init; }
    public decimal VatAmount { get; init; }
    public decimal GrandTotal { get; init; }
    public int LineNo { get; init; }
    public string ItemCode { get; init; } = "";
    public string ItemName { get; init; } = "";
    public decimal Quantity { get; init; }
    public string Unit { get; init; } = "";
    public decimal UnitPrice { get; init; }
    public decimal Amount { get; init; }
}
