/**
 * Formats the LabelZoom API can convert *from*.
 *
 * A different type from {@link TargetFormat} on purpose. That is what makes `jpg` and `url`
 * un-selectable as conversion targets: `jpg` is an input spelling of `jpeg`, `url` is a fetch
 * instruction rather than a format, and there is no such member of `TargetFormat` to name.
 */
export type SourceFormat =
  | 'zpl'
  | 'epl'
  | 'ipl'
  | 'tspl'
  | 'dpl'
  | 'sbpl'
  /** Epson ColorWorks ESC/Label, a dialect of ZPL. */
  | 'esclabel'
  /** Honeywell/Intermec Fingerprint and Direct Protocol. */
  | 'fingerprint'
  /** GoDEX EZPL. Not an EPL dialect. */
  | 'ezpl'
  /** Zebra CPCL, for Zebra mobile printers. */
  | 'cpcl'
  /** Toshiba TEC TPCL. */
  | 'tpcl'
  /** A NiceLabel or ZebraDesigner 3 `.nlbl` design file. Binary. */
  | 'nlbl'
  /** A NiceLabel `.lbl` design file. Binary. */
  | 'lbl'
  /** A BarTender `.btw` design file. Binary. */
  | 'btw'
  /** A DYMO Label `.label` or `.dymo` design file (XML). */
  | 'dymo'
  | 'xml'
  | 'json'
  | 'pdf'
  | 'png'
  | 'bmp'
  | 'gif'
  | 'jpeg'
  | 'jpg'
  /**
   * A URL, sent as the request body. The *server* then fetches it and converts what it finds.
   * This performs a server-side fetch of a URL you supply — validate it first if it came from
   * untrusted input.
   */
  | 'url';

/**
 * Formats the LabelZoom API can convert *to*.
 *
 * `jpg` and `url` are intentionally absent — `jpg` is an input spelling that normalizes to
 * `jpeg`, and `url` is a fetch instruction rather than a format, so `.to('url')` is a compile
 * error rather than a runtime 404.
 *
 * Printer-language output can carry raw binary — EPL `GW`, TSPL `BITMAP`, IPL's `STX`/`ETX`
 * framing and packed bitmap columns, SBPL's inline graphics between `ESC` commands, EZPL's `Q`
 * graphics. Read `result.bytes` rather than `result.text` for those targets. CPCL and TPCL write
 * graphics as hex, so their output is text.
 */
export type TargetFormat =
  | 'zpl'
  | 'epl'
  | 'ipl'
  | 'tspl'
  | 'dpl'
  | 'sbpl'
  | 'cpcl'
  | 'ezpl'
  | 'tpcl'
  | 'xml'
  | 'json'
  | 'pdf'
  | 'png'
  | 'bmp'
  | 'gif'
  | 'jpeg';

export const SOURCE_FORMATS: readonly SourceFormat[] = [
  'zpl', 'epl', 'ipl', 'tspl', 'dpl', 'sbpl',
  'esclabel', 'fingerprint', 'ezpl', 'cpcl', 'tpcl', 'nlbl', 'lbl', 'btw', 'dymo',
  'xml', 'json', 'pdf', 'png', 'bmp', 'gif', 'jpeg', 'jpg', 'url',
];

export const TARGET_FORMATS: readonly TargetFormat[] = [
  'zpl', 'epl', 'ipl', 'tspl', 'dpl', 'sbpl', 'cpcl', 'ezpl', 'tpcl',
  'xml', 'json', 'pdf', 'png', 'bmp', 'gif', 'jpeg',
];

/**
 * The one place in the SDK that knows the format matrix.
 *
 * The superseded .NET builder hierarchy spread this across seven classes and they drifted — one
 * handled 2 of 12 sources, another returned the source content type as the target format. Keep
 * it here.
 */
const SOURCE_MEDIA_TYPES: Record<SourceFormat, string> = {
  zpl: 'text/plain',
  epl: 'text/plain',
  ipl: 'text/plain',
  tspl: 'text/plain',
  dpl: 'text/plain',
  sbpl: 'text/plain',
  esclabel: 'text/plain',
  fingerprint: 'text/plain',
  ezpl: 'text/plain',
  cpcl: 'text/plain',
  tpcl: 'text/plain',
  nlbl: 'application/octet-stream',
  lbl: 'application/octet-stream',
  btw: 'application/octet-stream',
  dymo: 'application/xml',
  xml: 'application/xml',
  json: 'application/json',
  pdf: 'application/pdf',
  png: 'image/png',
  bmp: 'image/bmp',
  gif: 'image/gif',
  jpeg: 'image/jpeg',
  jpg: 'image/jpeg',
  url: 'text/plain',
};

/** `jpg` is an alias callers use for files they already have; the wire spelling is `jpeg`. */
export function sourceWireToken(format: SourceFormat): string {
  return format === 'jpg' ? 'jpeg' : format;
}

export function targetWireToken(format: TargetFormat): string {
  return format;
}

export function sourceMediaType(format: SourceFormat): string {
  const mediaType = SOURCE_MEDIA_TYPES[format];
  if (mediaType === undefined) {
    throw new TypeError(`Unknown source format: ${String(format)}`);
  }
  return mediaType;
}

/** Color handling when rasterizing or tracing images. */
export type ColorMode = 'BW' | 'GRAYSCALE' | 'COLOR';

/** How a source PDF is interpreted. */
export type PdfConversionMode = 'IMAGE' | 'NATIVE';

/** Image compression used when writing ZPL. */
export type ZplImageCompression = 'Z64' | 'COMPRESSED_HEX';

/**
 * How pages fill the columns of a multi-column row (`layout.across` > 1). `SEQUENTIAL` puts each
 * page in the next column; `REPEAT` prints each page across the whole row.
 */
export type LayoutFill = 'SEQUENTIAL' | 'REPEAT';
