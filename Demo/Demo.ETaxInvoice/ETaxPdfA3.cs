// The PDF/A-3 settings of a Thai e-Tax document, in one place.
//
// BluePrint knows nothing about e-Tax, or about any country's rules. It writes a
// PDF/A-3 file with the attachments and XMP properties it is given, and checks
// only what PDF/A-3 itself requires. Everything below - the file name, the
// namespace, the prefix, the property names - comes from the e-Tax guideline and
// is the application's to get right. If the guideline changes, this file changes;
// BluePrint does not.

using BluePrint.Render.Export.Pdf;

static class ETaxPdfA3
{
    /// <summary>The name the XML must have inside the PDF.</summary>
    public const string XmlFileName = "ETDA-invoice.xml";

    public const string SchemaName = "Electronic Tax Invoice PDFA Extension Schema";
    public const string SchemaNamespace = "urn:etda:uncefact:data:standard:Invoice_CrossIndustryInvoice:2#";
    public const string SchemaPrefix = "rsm";
    public const string SchemaVersion = "2.0";

    /// <summary>
    /// PDF export options for one document: PDF/A-3U, the XML attached as the
    /// machine-readable alternative of the page, and the e-Tax XMP properties.
    /// </summary>
    public static PdfExportOptions Options(Invoice doc, byte[] xml)
    {
        var pdfA3 = new PdfA3ExportOptions
        {
            // U: every text in the file maps to Unicode, so the Thai text can be
            // searched and copied, not only seen.
            Conformance = PdfAConformance.U,

            // The PDF carries the XML and nothing else. Left unset, BluePrint attaches
            // the report definition whenever nothing else is attached; false says
            // plainly that it never belongs in an e-Tax file.
            EmbedSourceDefinition = false,

            Title = $"{doc.NameEn} {doc.Id}",
        };

        pdfA3.Attachments.Add(new PdfAttachment
        {
            Name = XmlFileName,
            Data = xml,
            MimeType = "text/xml",
            // Alternative: the XML says the same thing as the page, for a machine.
            Relationship = PdfAttachmentRelationship.Alternative,
            Description = "Tax Invoice XML Data",
            // When the data was last changed: the time the document was issued, not
            // the time this program ran.
            ModDate = new DateTimeOffset(doc.IssueDateTime, TimeSpan.FromHours(7)),
        });

        var schema = new XmpSchema { Name = SchemaName, NamespaceUri = SchemaNamespace, Prefix = SchemaPrefix };
        schema.Properties.Add(new XmpProperty
        {
            Name = "DocumentFileName", Value = XmlFileName,
            Description = "Name of the embedded XML file",
        });
        schema.Properties.Add(new XmpProperty
        {
            Name = "DocumentType", Value = doc.DocumentType,
            Description = "Type of the document: Tax Invoice, Invoice, Debit Note or Credit Note",
        });
        schema.Properties.Add(new XmpProperty
        {
            Name = "Version", Value = SchemaVersion,
            Description = "Version of the XML schema",
        });
        pdfA3.XmpSchemas.Add(schema);

        return new PdfExportOptions { EnablePdfA3 = true, PdfA3 = pdfA3 };
    }
}
