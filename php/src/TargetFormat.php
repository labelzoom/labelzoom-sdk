<?php

declare(strict_types=1);

namespace LabelZoom\Sdk;

/**
 * A format the LabelZoom API can convert *to*.
 *
 * `Jpg` and `Url` are intentionally absent: `jpg` is an input spelling that normalizes to
 * {@see self::Jpeg}, and `url` is a fetch instruction rather than a format, so asking for one
 * fails statically rather than as a runtime 404. There is no `TargetFormat::Url` to write.
 */
enum TargetFormat: string
{
    /** Zebra Programming Language. All labels are concatenated. */
    case Zpl = 'zpl';

    /**
     * Eltron Programming Language. All labels are concatenated.
     *
     * Read `getBytes()` rather than `getText()`: EPL's `GW` graphics command inlines raw binary
     * that a charset decode can corrupt.
     */
    case Epl = 'epl';

    /**
     * Intermec Printer Language. All labels are concatenated. Commands are framed in `STX`/`ETX`
     * and graphics travel as packed bitmap columns, so prefer `getBytes()`.
     */
    case Ipl = 'ipl';

    /**
     * TSC printer language. All labels are concatenated. As with {@see self::Epl}, the `BITMAP`
     * command inlines raw binary, so prefer `getBytes()`.
     */
    case Tspl = 'tspl';

    /** Datamax Printer Language. All labels are concatenated. */
    case Dpl = 'dpl';

    /**
     * SATO Barcode Printer Language. All labels are concatenated. Every command is framed with
     * `ESC` and graphics are embedded inline, so prefer `getBytes()`.
     */
    case Sbpl = 'sbpl';

    /**
     * Zebra CPCL, for Zebra's mobile printers. All labels are concatenated. Graphics are written as
     * hex, so the output is plain text.
     */
    case Cpcl = 'cpcl';

    /**
     * GoDEX EZPL. All labels are concatenated. `Q` graphics are raw binary, so prefer `getBytes()`.
     */
    case Ezpl = 'ezpl';

    /**
     * Toshiba TEC TPCL. All labels are concatenated. Graphics are written as hex, so the output is
     * plain text.
     */
    case Tpcl = 'tpcl';

    /** LabelZoom XML. First label only. */
    case Xml = 'xml';

    /** LabelZoom JSON. First label only. Requires a paid license. */
    case Json = 'json';

    /** PDF document, one page per label. */
    case Pdf = 'pdf';

    /** PNG image. First label only. */
    case Png = 'png';

    /** BMP image. First label only. */
    case Bmp = 'bmp';

    /** GIF image. First label only. */
    case Gif = 'gif';

    /** JPEG image. First label only. */
    case Jpeg = 'jpeg';

    /** The token used in the request path. */
    public function wireToken(): string
    {
        return $this->value;
    }
}
