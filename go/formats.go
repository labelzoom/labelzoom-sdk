package labelzoom

import "fmt"

// SourceFormat is the format of the document being converted.
//
// It is a distinct type from [TargetFormat], and the two sets are not the same: JPG and URL
// are source-only. JPG is an input spelling that normalizes to JPEG on the wire, and URL is
// an instruction to the server to go fetch a document rather than a format at all. Passing a
// SourceFormat where a TargetFormat is wanted does not compile.
type SourceFormat string

// TargetFormat is the format to convert into.
//
// There is no TargetURL: URL is a fetch instruction, not an output format. Most printer
// languages round-trip -- EPL, IPL, TSPL, DPL, SBPL and CPCL are targets as well as sources.
type TargetFormat string

// The twenty-three document formats, plus URL.
const (
	SourceZPL  SourceFormat = "zpl"
	SourceEPL  SourceFormat = "epl"
	SourceIPL  SourceFormat = "ipl"
	SourceTSPL SourceFormat = "tspl"
	SourceDPL  SourceFormat = "dpl"
	SourceSBPL SourceFormat = "sbpl"
	// SourceESCLabel is Epson ColorWorks ESC/Label, a dialect of ZPL.
	SourceESCLabel SourceFormat = "esclabel"
	// SourceFingerprint is Honeywell/Intermec Fingerprint and Direct Protocol.
	SourceFingerprint SourceFormat = "fingerprint"
	// SourceEZPL is GoDEX EZPL. It is not an EPL dialect.
	SourceEZPL SourceFormat = "ezpl"
	// SourceCPCL is Zebra CPCL, for Zebra's mobile printers.
	SourceCPCL SourceFormat = "cpcl"
	// SourceTPCL is Toshiba TEC TPCL.
	SourceTPCL SourceFormat = "tpcl"
	// SourceNLBL is a NiceLabel or ZebraDesigner 3 .nlbl design file. Send its bytes.
	SourceNLBL SourceFormat = "nlbl"
	// SourceLBL is a NiceLabel .lbl design file. Send its bytes.
	SourceLBL SourceFormat = "lbl"
	// SourceBTW is a BarTender .btw design file. Send its bytes.
	SourceBTW SourceFormat = "btw"
	// SourceDYMO is a DYMO Label .label or .dymo design file (XML).
	SourceDYMO SourceFormat = "dymo"
	SourceXML  SourceFormat = "xml"
	SourceJSON SourceFormat = "json"
	SourcePDF  SourceFormat = "pdf"
	SourcePNG  SourceFormat = "png"
	SourceBMP  SourceFormat = "bmp"
	SourceGIF  SourceFormat = "gif"
	SourceJPEG SourceFormat = "jpeg"
	// SourceJPG is an alias for SourceJPEG and is sent as "jpeg".
	SourceJPG SourceFormat = "jpg"
	// SourceURL has the server fetch a document and convert what it finds. The request body
	// is the URL. Validate it first if it came from untrusted input: the fetch happens
	// server-side, from LabelZoom's network.
	SourceURL SourceFormat = "url"
)

// The sixteen output formats.
const (
	TargetZPL TargetFormat = "zpl"
	// TargetEPL output can inline raw binary (the GW command); read Result.Bytes rather
	// than Result.Text when a label might carry graphics.
	TargetEPL TargetFormat = "epl"
	// TargetIPL frames commands in STX/ETX and carries graphics as packed bitmap columns;
	// read Result.Bytes rather than Result.Text when a label might carry graphics.
	TargetIPL TargetFormat = "ipl"
	// TargetTSPL output can inline raw binary (the BITMAP command); read Result.Bytes
	// rather than Result.Text when a label might carry graphics.
	TargetTSPL TargetFormat = "tspl"
	TargetDPL  TargetFormat = "dpl"
	// TargetSBPL frames every command with ESC and embeds graphics inline; read
	// Result.Bytes rather than Result.Text when a label might carry graphics.
	TargetSBPL TargetFormat = "sbpl"
	// TargetCPCL is Zebra CPCL. Graphics are written as hex, so the output is plain text.
	TargetCPCL TargetFormat = "cpcl"
	// TargetEZPL is GoDEX EZPL. Its Q graphics are raw binary; read Result.Bytes rather than
	// Result.Text when a label might carry graphics.
	TargetEZPL TargetFormat = "ezpl"
	// TargetTPCL is Toshiba TEC TPCL. Graphics are written as hex, so the output is plain text.
	TargetTPCL TargetFormat = "tpcl"
	TargetXML  TargetFormat = "xml"
	TargetJSON TargetFormat = "json"
	TargetPDF  TargetFormat = "pdf"
	TargetPNG  TargetFormat = "png"
	TargetBMP  TargetFormat = "bmp"
	TargetGIF  TargetFormat = "gif"
	TargetJPEG TargetFormat = "jpeg"
)

// SourceFormats lists every accepted source, in the contract's order.
func SourceFormats() []SourceFormat {
	return []SourceFormat{
		SourceZPL, SourceEPL, SourceIPL, SourceTSPL, SourceDPL, SourceSBPL,
		SourceESCLabel, SourceFingerprint, SourceEZPL, SourceCPCL, SourceTPCL,
		SourceNLBL, SourceLBL, SourceBTW, SourceDYMO,
		SourceXML, SourceJSON, SourcePDF, SourcePNG, SourceBMP, SourceGIF,
		SourceJPEG, SourceJPG, SourceURL,
	}
}

// TargetFormats lists every accepted target, in the contract's order.
func TargetFormats() []TargetFormat {
	return []TargetFormat{
		TargetZPL, TargetEPL, TargetIPL, TargetTSPL, TargetDPL, TargetSBPL, TargetCPCL,
		TargetEZPL, TargetTPCL, TargetXML, TargetJSON, TargetPDF, TargetPNG, TargetBMP, TargetGIF,
		TargetJPEG,
	}
}

// sourceMediaTypes is the format metadata table, defined once.
//
// It is deliberately the only place a format's media type appears. The superseded .NET
// design had a builder class per format, each independently knowing this mapping, and they
// drifted -- one of them emitted the source type as the target.
var sourceMediaTypes = map[SourceFormat]string{
	SourceZPL:         "text/plain",
	SourceEPL:         "text/plain",
	SourceIPL:         "text/plain",
	SourceTSPL:        "text/plain",
	SourceDPL:         "text/plain",
	SourceSBPL:        "text/plain",
	SourceESCLabel:    "text/plain",
	SourceFingerprint: "text/plain",
	SourceEZPL:        "text/plain",
	SourceCPCL:        "text/plain",
	SourceTPCL:        "text/plain",
	SourceNLBL:        "application/octet-stream",
	SourceLBL:         "application/octet-stream",
	SourceBTW:         "application/octet-stream",
	SourceDYMO:        "application/xml",
	SourceXML:         "application/xml",
	SourceJSON:        "application/json",
	SourcePDF:         "application/pdf",
	SourcePNG:         "image/png",
	SourceBMP:         "image/bmp",
	SourceGIF:         "image/gif",
	SourceJPEG:        "image/jpeg",
	SourceJPG:         "image/jpeg",
	// The body is the URL itself.
	SourceURL: "text/plain",
}

// wireToken is the path segment for this source. JPG normalizes to "jpeg".
func (f SourceFormat) wireToken() string {
	if f == SourceJPG {
		return string(SourceJPEG)
	}
	return string(f)
}

// mediaType is the request Content-Type for this source.
func (f SourceFormat) mediaType() (string, error) {
	mediaType, ok := sourceMediaTypes[f]
	if !ok {
		return "", &ValidationError{
			Parameter: "from",
			Message:   fmt.Sprintf("%q is not a source format the LabelZoom API accepts.", string(f)),
		}
	}
	return mediaType, nil
}

// wireToken is the path segment for this target. Targets need no normalization.
func (f TargetFormat) wireToken() string { return string(f) }

func (f TargetFormat) validate() error {
	for _, known := range TargetFormats() {
		if f == known {
			return nil
		}
	}
	return &ValidationError{
		Parameter: "to",
		Message:   fmt.Sprintf("%q is not a target format the LabelZoom API produces.", string(f)),
	}
}

// ColorMode selects how color is reduced when rasterizing. Server default GRAYSCALE.
type ColorMode string

// The color modes the API accepts.
const (
	ColorModeBW        ColorMode = "BW"
	ColorModeGrayscale ColorMode = "GRAYSCALE"
	ColorModeColor     ColorMode = "COLOR"
)

// PDFConversionMode selects how a PDF source is interpreted. Server default IMAGE.
type PDFConversionMode string

// The PDF conversion modes the API accepts.
const (
	// PDFConversionModeImage rasterizes the page.
	PDFConversionModeImage PDFConversionMode = "IMAGE"
	// PDFConversionModeNative extracts the page's text and vectors.
	PDFConversionModeNative PDFConversionMode = "NATIVE"
)

// ZPLImageCompression selects the encoding of images embedded in ZPL output.
// Server default Z64.
type ZPLImageCompression string

// The ZPL image compressions the API accepts.
const (
	ZPLImageCompressionZ64           ZPLImageCompression = "Z64"
	ZPLImageCompressionCompressedHex ZPLImageCompression = "COMPRESSED_HEX"
)

// LayoutFill selects how pages fill the columns of a multi-column row ([LayoutOptions].Across
// above 1). Server default SEQUENTIAL.
type LayoutFill string

// The layout fills the API accepts.
const (
	// LayoutFillSequential puts each page in the next column.
	LayoutFillSequential LayoutFill = "SEQUENTIAL"
	// LayoutFillRepeat prints each page across the whole row.
	LayoutFillRepeat LayoutFill = "REPEAT"
)
