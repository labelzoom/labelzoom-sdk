using System;
using System.Collections.Generic;

namespace LabelZoom.Sdk
{
    /// <summary>
    /// A format the LabelZoom API can convert <em>from</em>.
    /// </summary>
    /// <remarks>
    /// Deliberately a different type from <see cref="TargetFormat"/>. The sets are not identical:
    /// <see cref="Jpg"/> and <see cref="Url"/> are source-only, so there is no
    /// <c>TargetFormat.Url</c> to name.
    /// <para>
    /// Every member carries an explicit value, and those values are part of the public API. C#
    /// compiles an enum member into the <em>calling</em> assembly as its number, so renumbering an
    /// existing member silently changes what already-built code asks for. New members take the
    /// next unused number, wherever they are declared.
    /// </para>
    /// </remarks>
    public enum SourceFormat
    {
        /// <summary>Zebra Programming Language. Sent as <c>text/plain</c>.</summary>
        Zpl = 0,

        /// <summary>Eltron Programming Language. Sent as <c>text/plain</c>.</summary>
        Epl = 1,

        /// <summary>Intermec Printer Language. Sent as <c>text/plain</c>.</summary>
        Ipl = 13,

        /// <summary>TSC Printer Language. Sent as <c>text/plain</c>.</summary>
        Tspl = 2,

        /// <summary>Datamax Printer Language. Sent as <c>text/plain</c>.</summary>
        Dpl = 3,

        /// <summary>SATO Barcode Printer Language. Sent as <c>text/plain</c>.</summary>
        Sbpl = 14,

        /// <summary>
        /// Epson ColorWorks ESC/Label, a dialect of ZPL with color. Sent as <c>text/plain</c>.
        /// </summary>
        EscLabel = 15,

        /// <summary>
        /// Honeywell and Intermec Fingerprint and Direct Protocol. Sent as <c>text/plain</c>.
        /// </summary>
        Fingerprint = 16,

        /// <summary>GoDEX EZPL. Sent as <c>text/plain</c>.</summary>
        Ezpl = 17,

        /// <summary>Zebra CPCL, for Zebra's mobile printers. Sent as <c>text/plain</c>.</summary>
        Cpcl = 18,

        /// <summary>Toshiba TEC TPCL. Sent as <c>text/plain</c>.</summary>
        Tpcl = 19,

        /// <summary>
        /// A NiceLabel or ZebraDesigner 3 <c>.nlbl</c> file. Sent as
        /// <c>application/octet-stream</c>.
        /// </summary>
        Nlbl = 20,

        /// <summary>A NiceLabel Pro 4 or 5 <c>.lbl</c> file. Sent as <c>application/octet-stream</c>.</summary>
        Lbl = 21,

        /// <summary>A BarTender <c>.btw</c> or <c>.btc</c> file. Sent as <c>application/octet-stream</c>.</summary>
        Btw = 22,

        /// <summary>
        /// A DYMO Connect <c>.dymo</c> or DYMO Label <c>.label</c> file. Sent as
        /// <c>application/xml</c>.
        /// </summary>
        Dymo = 23,

        /// <summary>LabelZoom XML. Sent as <c>application/xml</c>.</summary>
        Xml = 4,

        /// <summary>LabelZoom JSON. Sent as <c>application/json</c>.</summary>
        Json = 5,

        /// <summary>PDF document. Sent as <c>application/pdf</c>.</summary>
        Pdf = 6,

        /// <summary>PNG image. Sent as <c>image/png</c>.</summary>
        Png = 7,

        /// <summary>BMP image. Sent as <c>image/bmp</c>.</summary>
        Bmp = 8,

        /// <summary>GIF image. Sent as <c>image/gif</c>.</summary>
        Gif = 9,

        /// <summary>JPEG image. Sent as <c>image/jpeg</c>.</summary>
        Jpeg = 10,

        /// <summary>Alias for <see cref="Jpeg"/>; normalized to <c>jpeg</c> on the wire.</summary>
        Jpg = 11,

        /// <summary>
        /// A URL, sent as the request body with <c>text/plain</c>. The <em>server</em> then fetches
        /// that URL and converts whatever it finds.
        /// </summary>
        /// <remarks>
        /// This hands a caller-supplied URL to a server-side fetch. Do not pass a URL derived from
        /// untrusted input without validating it first.
        /// </remarks>
        Url = 12,
    }

    /// <summary>
    /// A format the LabelZoom API can convert <em>to</em>.
    /// </summary>
    /// <remarks>
    /// Deliberately a different type from <see cref="SourceFormat"/>. <c>JPG</c> and <c>URL</c> are
    /// intentionally absent: <c>JPG</c> is an input spelling that normalizes to <see cref="Jpeg"/>,
    /// and <c>URL</c> is a fetch instruction rather than a format.
    /// <para>
    /// Every member carries an explicit value, and those values are part of the public API. C#
    /// compiles an enum member into the <em>calling</em> assembly as its number, so renumbering an
    /// existing member silently changes what already-built code asks for. New members take the
    /// next unused number, wherever they are declared.
    /// </para>
    /// </remarks>
    public enum TargetFormat
    {
        /// <summary>Zebra Programming Language. All labels are concatenated.</summary>
        Zpl = 0,

        /// <summary>
        /// Eltron Programming Language. All labels are concatenated.
        /// Read <see cref="ConversionResult.Bytes"/>, not
        /// <see cref="ConversionResult.Text"/> — the <c>GW</c> graphics command inlines
        /// raw binary that a charset decode can corrupt.
        /// </summary>
        Epl = 1,

        /// <summary>
        /// Intermec Printer Language. All labels are concatenated. Commands are framed in
        /// <c>STX</c>/<c>ETX</c> and graphics travel as packed bitmap columns, so prefer
        /// <see cref="ConversionResult.Bytes"/>.
        /// </summary>
        Ipl = 11,

        /// <summary>
        /// TSC printer language. All labels are concatenated. As with <see cref="Epl"/>, the
        /// <c>BITMAP</c> command inlines raw binary, so prefer
        /// <see cref="ConversionResult.Bytes"/>.
        /// </summary>
        Tspl = 2,

        /// <summary>Datamax Printer Language. All labels are concatenated.</summary>
        Dpl = 3,

        /// <summary>
        /// SATO Barcode Printer Language. All labels are concatenated. Every command is framed
        /// with <c>ESC</c> and graphics are embedded inline, so prefer
        /// <see cref="ConversionResult.Bytes"/>.
        /// </summary>
        Sbpl = 12,

        /// <summary>
        /// Zebra CPCL, for Zebra's mobile printers. All labels are concatenated. Graphics are
        /// written as hex, so the output is plain text.
        /// </summary>
        Cpcl = 13,

        /// <summary>
        /// GoDEX EZPL. All labels are concatenated. <c>Q</c> graphics are raw binary, so prefer
        /// <see cref="ConversionResult.Bytes"/>.
        /// </summary>
        Ezpl = 14,

        /// <summary>
        /// Toshiba TEC TPCL. All labels are concatenated. Graphics are written as hex, so the
        /// output is plain text.
        /// </summary>
        Tpcl = 15,

        /// <summary>LabelZoom XML. First label only.</summary>
        Xml = 4,

        /// <summary>LabelZoom JSON. First label only. Requires a paid license.</summary>
        Json = 5,

        /// <summary>PDF document, one page per label.</summary>
        Pdf = 6,

        /// <summary>PNG image. First label only.</summary>
        Png = 7,

        /// <summary>BMP image. First label only.</summary>
        Bmp = 8,

        /// <summary>GIF image. First label only.</summary>
        Gif = 9,

        /// <summary>JPEG image. First label only.</summary>
        Jpeg = 10,
    }

    /// <summary>Color handling when rasterizing or tracing images.</summary>
    public enum ColorMode
    {
        /// <summary>Two-color black and white.</summary>
        Bw,

        /// <summary>Grayscale. The server default.</summary>
        Grayscale,

        /// <summary>Full color.</summary>
        Color,
    }

    /// <summary>How a source PDF is interpreted.</summary>
    public enum PdfConversionMode
    {
        /// <summary>Rasterize the page and trace it. The server default.</summary>
        Image,

        /// <summary>Read the PDF's native drawing operations.</summary>
        Native,
    }

    /// <summary>Image compression used when writing ZPL.</summary>
    public enum ZplImageCompression
    {
        /// <summary>Base-64 encoded, DEFLATE compressed. The server default.</summary>
        Z64,

        /// <summary>Run-length encoded hexadecimal.</summary>
        CompressedHex,
    }

    /// <summary>
    /// How pages fill the columns of a multi-column row, when
    /// <see cref="Conversion.ZplTargetBuilder.WithLayout"/> puts more than one label across.
    /// </summary>
    /// <remarks>
    /// The values are explicit because C# compiles enum members into callers as numbers: a new
    /// member takes the next unused value, and an existing one never changes.
    /// </remarks>
    public enum LayoutFill
    {
        /// <summary>Each page goes in the next column. The server default.</summary>
        Sequential = 0,

        /// <summary>Each page fills the whole row.</summary>
        Repeat = 1,
    }

    /// <summary>
    /// Wire tokens and media types for <see cref="SourceFormat"/> and <see cref="TargetFormat"/>.
    /// </summary>
    /// <remarks>
    /// This is the single place in the SDK that knows the format matrix. The superseded builder
    /// hierarchy spread the same knowledge across seven classes, and they drifted — one of them
    /// handled 2 of 15 sources, another returned the source content type as the target format.
    /// Keep it here.
    /// </remarks>
    internal static class Formats
    {
        private static readonly Dictionary<SourceFormat, string> SourceTokens =
            new Dictionary<SourceFormat, string>
            {
                [SourceFormat.Zpl] = "zpl",
                [SourceFormat.Epl] = "epl",
                [SourceFormat.Ipl] = "ipl",
                [SourceFormat.Tspl] = "tspl",
                [SourceFormat.Dpl] = "dpl",
                [SourceFormat.Sbpl] = "sbpl",
                [SourceFormat.EscLabel] = "esclabel",
                [SourceFormat.Fingerprint] = "fingerprint",
                [SourceFormat.Ezpl] = "ezpl",
                [SourceFormat.Cpcl] = "cpcl",
                [SourceFormat.Tpcl] = "tpcl",
                [SourceFormat.Nlbl] = "nlbl",
                [SourceFormat.Lbl] = "lbl",
                [SourceFormat.Btw] = "btw",
                [SourceFormat.Dymo] = "dymo",
                [SourceFormat.Xml] = "xml",
                [SourceFormat.Json] = "json",
                [SourceFormat.Pdf] = "pdf",
                [SourceFormat.Png] = "png",
                [SourceFormat.Bmp] = "bmp",
                [SourceFormat.Gif] = "gif",
                // Rule A2: jpg normalizes to jpeg. One canonical wire spelling.
                [SourceFormat.Jpeg] = "jpeg",
                [SourceFormat.Jpg] = "jpeg",
                [SourceFormat.Url] = "url",
            };

        private static readonly Dictionary<SourceFormat, string> SourceMediaTypes =
            new Dictionary<SourceFormat, string>
            {
                [SourceFormat.Zpl] = "text/plain",
                [SourceFormat.Epl] = "text/plain",
                [SourceFormat.Ipl] = "text/plain",
                [SourceFormat.Tspl] = "text/plain",
                [SourceFormat.Dpl] = "text/plain",
                [SourceFormat.Sbpl] = "text/plain",
                [SourceFormat.EscLabel] = "text/plain",
                [SourceFormat.Fingerprint] = "text/plain",
                [SourceFormat.Ezpl] = "text/plain",
                [SourceFormat.Cpcl] = "text/plain",
                [SourceFormat.Tpcl] = "text/plain",
                [SourceFormat.Nlbl] = "application/octet-stream",
                [SourceFormat.Lbl] = "application/octet-stream",
                [SourceFormat.Btw] = "application/octet-stream",
                [SourceFormat.Dymo] = "application/xml",
                [SourceFormat.Xml] = "application/xml",
                [SourceFormat.Json] = "application/json",
                [SourceFormat.Pdf] = "application/pdf",
                [SourceFormat.Png] = "image/png",
                [SourceFormat.Bmp] = "image/bmp",
                [SourceFormat.Gif] = "image/gif",
                [SourceFormat.Jpeg] = "image/jpeg",
                [SourceFormat.Jpg] = "image/jpeg",
                [SourceFormat.Url] = "text/plain",
            };

        private static readonly Dictionary<TargetFormat, string> TargetTokens =
            new Dictionary<TargetFormat, string>
            {
                [TargetFormat.Zpl] = "zpl",
                [TargetFormat.Epl] = "epl",
                [TargetFormat.Ipl] = "ipl",
                [TargetFormat.Tspl] = "tspl",
                [TargetFormat.Dpl] = "dpl",
                [TargetFormat.Sbpl] = "sbpl",
                [TargetFormat.Cpcl] = "cpcl",
                [TargetFormat.Ezpl] = "ezpl",
                [TargetFormat.Tpcl] = "tpcl",
                [TargetFormat.Xml] = "xml",
                [TargetFormat.Json] = "json",
                [TargetFormat.Pdf] = "pdf",
                [TargetFormat.Png] = "png",
                [TargetFormat.Bmp] = "bmp",
                [TargetFormat.Gif] = "gif",
                [TargetFormat.Jpeg] = "jpeg",
            };

        internal static string ToWireToken(this SourceFormat format) =>
            SourceTokens.TryGetValue(format, out var token)
                ? token
                : throw new ArgumentOutOfRangeException(nameof(format), format, "Unknown source format.");

        internal static string ToMediaType(this SourceFormat format) =>
            SourceMediaTypes.TryGetValue(format, out var mediaType)
                ? mediaType
                : throw new ArgumentOutOfRangeException(nameof(format), format, "Unknown source format.");

        internal static string ToWireToken(this TargetFormat format) =>
            TargetTokens.TryGetValue(format, out var token)
                ? token
                : throw new ArgumentOutOfRangeException(nameof(format), format, "Unknown target format.");

        internal static string ToWireToken(this ColorMode mode) =>
            mode switch
            {
                ColorMode.Bw => "BW",
                ColorMode.Grayscale => "GRAYSCALE",
                ColorMode.Color => "COLOR",
                _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, null),
            };

        internal static string ToWireToken(this PdfConversionMode mode) =>
            mode switch
            {
                PdfConversionMode.Image => "IMAGE",
                PdfConversionMode.Native => "NATIVE",
                _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, null),
            };

        internal static string ToWireToken(this ZplImageCompression compression) =>
            compression switch
            {
                ZplImageCompression.Z64 => "Z64",
                ZplImageCompression.CompressedHex => "COMPRESSED_HEX",
                _ => throw new ArgumentOutOfRangeException(nameof(compression), compression, null),
            };

        internal static string ToWireToken(this LayoutFill fill) =>
            fill switch
            {
                LayoutFill.Sequential => "SEQUENTIAL",
                LayoutFill.Repeat => "REPEAT",
                _ => throw new ArgumentOutOfRangeException(nameof(fill), fill, null),
            };
    }
}
