// The XML that travels inside the PDF, built with System.Xml.Linq.
//
// This is a PARTIAL rendering of the Thai e-Tax invoice XML (the cross-industry
// invoice structure the Revenue Department accepts): the document, the two parties,
// the totals and the lines. A real system has more to fill in - delivery, payment
// terms, address codes, allowances - and must validate the result against the
// official schema before it is sent. BluePrint does not read or check this XML:
// to the PDF it is a file to attach, like any other.

using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;

static class InvoiceXml
{
    const string Base = "urn:etda:uncefact:data:standard:";

    public static byte[] Build(Invoice doc)
    {
        // The root element and both namespaces depend on the kind of document.
        string kind = doc.TypeCode switch
        {
            "388" => "TaxInvoice",
            "380" => "Invoice",
            "80" or "81" => "DebitCreditNote",
            _ => throw new InvalidDataException($"Unknown document type code '{doc.TypeCode}'."),
        };
        XNamespace rsm = $"{Base}{kind}_CrossIndustryInvoice:2";
        XNamespace ram = $"{Base}{kind}_ReusableAggregateBusinessInformationEntity:2";

        string Money(decimal v) => v.ToString("0.00", CultureInfo.InvariantCulture);
        string Date(DateTime d) => d.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);

        XElement Party(string element, Party p) => new(ram + element,
            new XElement(ram + "Name", p.Name),
            new XElement(ram + "SpecifiedTaxRegistration",
                new XElement(ram + "ID", new XAttribute("schemeID", "TXID"), p.TaxId + p.Branch)),
            new XElement(ram + "PostalTradeAddress",
                new XElement(ram + "PostcodeCode", p.Postcode),
                new XElement(ram + "LineOne", p.LineOne),
                p.LineTwo is null ? null : new XElement(ram + "LineTwo", p.LineTwo),
                new XElement(ram + "CountryID", new XAttribute("schemeID", "3166-1 alpha-2"), "TH")));

        var exchanged = new XElement(rsm + "ExchangedDocument",
            new XElement(ram + "ID", doc.Id),
            new XElement(ram + "Name", doc.Name),
            new XElement(ram + "TypeCode", doc.TypeCode),
            new XElement(ram + "IssueDateTime", Date(doc.IssueDateTime)),
            doc.Purpose is null ? null : new XElement(ram + "Purpose", doc.Purpose),
            doc.PurposeCode is null ? null : new XElement(ram + "PurposeCode", doc.PurposeCode),
            new XElement(ram + "CreationDateTime", Date(doc.IssueDateTime)));

        var agreement = new XElement(ram + "ApplicableHeaderTradeAgreement",
            Party("SellerTradeParty", doc.Seller),
            Party("BuyerTradeParty", doc.Buyer),
            doc.Reference is not { } r ? null : new XElement(ram + "AdditionalReferencedDocument",
                new XElement(ram + "IssuerAssignedID", r.Id),
                new XElement(ram + "IssueDateTime", Date(r.IssueDateTime)),
                new XElement(ram + "ReferenceTypeCode", r.TypeCode)));

        // On a note the lines carry the difference: LineTotalAmount is the corrected value
        // and DifferenceInformationAmount the change, the tax being charged on the change.
        var summation = new XElement(ram + "SpecifiedTradeSettlementHeaderMonetarySummation",
            doc.IsNote ? new XElement(ram + "OriginalInformationAmount", Money(doc.OriginalAmount ?? 0)) : null,
            new XElement(ram + "LineTotalAmount", Money(doc.IsNote ? doc.CorrectAmount : doc.LineTotal)),
            doc.IsNote ? new XElement(ram + "DifferenceInformationAmount", Money(doc.LineTotal)) : null,
            new XElement(ram + "TaxBasisTotalAmount", Money(doc.TaxBasis)),
            new XElement(ram + "TaxTotalAmount", Money(doc.VatAmount)),
            new XElement(ram + "GrandTotalAmount", Money(doc.GrandTotal)));

        var settlement = new XElement(ram + "ApplicableHeaderTradeSettlement",
            new XElement(ram + "InvoiceCurrencyCode", new XAttribute("listID", "ISO 4217 3A"), doc.Currency),
            new XElement(ram + "ApplicableTradeTax",
                new XElement(ram + "TypeCode", "VAT"),
                new XElement(ram + "CalculatedRate", Money(doc.VatRate)),
                new XElement(ram + "BasisAmount", Money(doc.TaxBasis)),
                new XElement(ram + "CalculatedAmount", Money(doc.VatAmount))),
            summation);

        var lines = doc.Lines.Select((l, i) => new XElement(ram + "IncludedSupplyChainTradeLineItem",
            new XElement(ram + "AssociatedDocumentLineDocument", new XElement(ram + "LineID", i + 1)),
            new XElement(ram + "SpecifiedTradeProduct",
                new XElement(ram + "ID", l.Id),
                new XElement(ram + "Name", l.Name)),
            new XElement(ram + "SpecifiedLineTradeAgreement",
                new XElement(ram + "GrossPriceProductTradePrice", new XElement(ram + "ChargeAmount", Money(l.UnitPrice)))),
            new XElement(ram + "SpecifiedLineTradeDelivery",
                new XElement(ram + "BilledQuantity", new XAttribute("unitCode", l.Unit),
                             l.Quantity.ToString(CultureInfo.InvariantCulture))),
            new XElement(ram + "SpecifiedLineTradeSettlement",
                new XElement(ram + "SpecifiedTradeSettlementLineMonetarySummation",
                    new XElement(ram + "NetLineTotalAmount", Money(l.Amount)),
                    new XElement(ram + "NetIncludingTaxesLineTotalAmount",
                        Money(l.Amount + Math.Round(l.Amount * doc.VatRate / 100m, 2, MidpointRounding.AwayFromZero)))))));

        var root = new XElement(rsm + $"{kind}_CrossIndustryInvoice",
            new XAttribute(XNamespace.Xmlns + "ram", ram),
            new XAttribute(XNamespace.Xmlns + "rsm", rsm),
            new XElement(rsm + "ExchangedDocumentContext",
                new XElement(ram + "GuidelineSpecifiedDocumentContextParameter",
                    new XElement(ram + "ID", new XAttribute("schemeAgencyID", "ETDA"),
                                 new XAttribute("schemeVersionID", "v2.0"), "ER3-2560"))),
            exchanged,
            new XElement(rsm + "SupplyChainTradeTransaction", agreement, settlement, lines));

        // UTF-8 without a byte order mark, indented: the bytes attached are the bytes a
        // reader gets back from the PDF, so they should be plain to read. Line ends are
        // always LF, so a Linux server attaches the same bytes as a Windows desk
        // (the default follows the machine: CRLF on Windows, LF on Linux).
        var settings = new XmlWriterSettings { Encoding = new UTF8Encoding(false), Indent = true, NewLineChars = "\n" };
        using var ms = new MemoryStream();
        using (var w = XmlWriter.Create(ms, settings))
            new XDocument(new XDeclaration("1.0", "utf-8", null), root).Save(w);
        return ms.ToArray();
    }
}
