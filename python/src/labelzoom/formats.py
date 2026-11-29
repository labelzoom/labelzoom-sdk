"""Source and target formats, and the one table that maps them to media types."""

from __future__ import annotations

from typing import Literal, get_args

from .errors import LabelZoomValidationError

#: Formats the LabelZoom API can convert *from*.
#:
#: A different type from :data:`TargetFormat` on purpose. That is what makes ``jpg`` and
#: ``url`` un-selectable as conversion targets: ``jpg`` is an input spelling of ``jpeg``,
#: ``url`` is a fetch instruction rather than a format, and neither is a member of
#: ``TargetFormat``. ``mypy`` rejects the call; there is no round trip to find out.
SourceFormat = Literal[
    "zpl",
    "epl",
    "ipl",
    "tspl",
    "dpl",
    "sbpl",
    # Epson ColorWorks ESC/Label, a dialect of ZPL.
    "esclabel",
    # Honeywell/Intermec Fingerprint and Direct Protocol.
    "fingerprint",
    # GoDEX EZPL. Not an EPL dialect.
    "ezpl",
    # Zebra CPCL, for Zebra's mobile printers.
    "cpcl",
    # Toshiba TEC TPCL.
    "tpcl",
    # NiceLabel (``.nlbl``, ``.lbl``) and BarTender (``.btw``) design files. Send the bytes.
    "nlbl",
    "lbl",
    "btw",
    # A DYMO Label ``.label`` or ``.dymo`` design file (XML).
    "dymo",
    "xml",
    "json",
    "pdf",
    "png",
    "bmp",
    "gif",
    "jpeg",
    "jpg",
    # A URL, sent as the request body. The *server* then fetches it and converts what it
    # finds -- a server-side fetch of a URL you supply, so validate it first if it came from
    # untrusted input.
    "url",
]

#: Formats the LabelZoom API can convert *to*.
#:
#: ``jpg`` and ``url`` are intentionally absent: ``jpg`` is an input spelling that normalizes to
#: ``jpeg``, and ``url`` is a fetch instruction rather than a format, so ``target="url"`` is a
#: type error rather than a runtime 404.
#:
#: Printer-language output can carry raw binary -- EPL ``GW``, TSPL ``BITMAP``, IPL's
#: ``STX``/``ETX`` framing and packed bitmap columns, SBPL's inline graphics between ``ESC``
#: commands, EZPL's ``Q`` graphics; read ``result.content`` rather than ``result.text`` for
#: those targets. CPCL and TPCL write graphics as hex, so their output is text.
TargetFormat = Literal[
    "zpl",
    "epl",
    "ipl",
    "tspl",
    "dpl",
    "sbpl",
    "cpcl",
    "ezpl",
    "tpcl",
    "xml",
    "json",
    "pdf",
    "png",
    "bmp",
    "gif",
    "jpeg",
]

#: The formats print accepts: every :data:`SourceFormat` except ``url``.
#:
#: The printer's configuration picks the output language, and LabelZoom converts the document
#: to it, so a PDF or a BarTender file prints on a ZPL printer. ``url`` is absent because print
#: doesn't fetch, and ``mypy`` rejects it. Fetch the document and print its bytes instead.
PrintSource = Literal[
    "zpl",
    "epl",
    "ipl",
    "tspl",
    "dpl",
    "sbpl",
    "esclabel",
    "fingerprint",
    "ezpl",
    "cpcl",
    "tpcl",
    "nlbl",
    "lbl",
    "btw",
    "dymo",
    "xml",
    "json",
    "pdf",
    "png",
    "bmp",
    "gif",
    "jpeg",
    "jpg",
]

SOURCE_FORMATS: tuple[SourceFormat, ...] = get_args(SourceFormat)
TARGET_FORMATS: tuple[TargetFormat, ...] = get_args(TargetFormat)
PRINT_SOURCES: tuple[PrintSource, ...] = get_args(PrintSource)

#: Color handling when rasterizing or tracing images.
ColorMode = Literal["BW", "GRAYSCALE", "COLOR"]

#: How a source PDF is interpreted.
PdfConversionMode = Literal["IMAGE", "NATIVE"]

#: Image compression used when writing ZPL.
ZplImageCompression = Literal["Z64", "COMPRESSED_HEX"]

#: How pages fill the columns of a multi-column row (``layout_across`` > 1). ``SEQUENTIAL``
#: puts each page in the next column; ``REPEAT`` prints each page across the whole row.
LayoutFill = Literal["SEQUENTIAL", "REPEAT"]

# The one place in the SDK that knows the format matrix.
#
# The superseded .NET builder hierarchy spread this across seven classes and they drifted:
# one handled 2 of the 15 sources there were then, another returned the source content type as
# the target format. Keep it here.
_SOURCE_MEDIA_TYPES: dict[str, str] = {
    "zpl": "text/plain",
    "epl": "text/plain",
    "ipl": "text/plain",
    "tspl": "text/plain",
    "dpl": "text/plain",
    "sbpl": "text/plain",
    "esclabel": "text/plain",
    "fingerprint": "text/plain",
    "ezpl": "text/plain",
    "cpcl": "text/plain",
    "tpcl": "text/plain",
    "nlbl": "application/octet-stream",
    "lbl": "application/octet-stream",
    "btw": "application/octet-stream",
    "dymo": "application/xml",
    "xml": "application/xml",
    "json": "application/json",
    "pdf": "application/pdf",
    "png": "image/png",
    "bmp": "image/bmp",
    "gif": "image/gif",
    "jpeg": "image/jpeg",
    "jpg": "image/jpeg",
    "url": "text/plain",
}


def source_wire_token(source: SourceFormat) -> str:
    """``jpg`` is an alias callers use for files they already have.

    The wire spelling is ``jpeg``.
    """
    return "jpeg" if source == "jpg" else source


def target_wire_token(target: TargetFormat) -> str:
    return target


def source_media_type(source: SourceFormat) -> str:
    return _SOURCE_MEDIA_TYPES[source]


def validate_formats(source: str, target: str) -> None:
    """Reject unknown formats locally.

    ``mypy`` already rejects them, but the SDK cannot assume the caller runs it. Failing here
    turns a 404 round trip into an immediate error that names the valid values -- the runtime
    stand-in for the compile-time guarantee the statically typed SDKs get for free.
    """
    if source not in _SOURCE_MEDIA_TYPES:
        raise LabelZoomValidationError(
            "source",
            f"{source!r} is not a source format. Valid values: "
            + ", ".join(repr(f) for f in SOURCE_FORMATS)
            + ".",
        )
    if target not in TARGET_FORMATS:
        extra = (
            " Note that 'jpg' and 'url' are source-only: pass 'jpeg' as the target, and 'url'"
            " only as a source."
            if target in {"jpg", "url"}
            else ""
        )
        raise LabelZoomValidationError(
            "target",
            f"{target!r} is not a target format. Valid values: "
            + ", ".join(repr(f) for f in TARGET_FORMATS)
            + f".{extra}",
        )


def validate_print_source(source: str) -> None:
    """Reject a source print can't send, locally (contract rule P2).

    Every source format prints except ``url``, because print doesn't fetch. The check runs when
    the call does, so it also catches a ``url`` that reached the call without a type check.
    """
    if source == "url":
        raise LabelZoomValidationError(
            "source",
            "A URL can't be printed: print doesn't fetch. Fetch the document and print its "
            "bytes.",
        )
    if source not in PRINT_SOURCES:
        raise LabelZoomValidationError(
            "source",
            f"{source!r} is not a source format print takes. Valid values: "
            + ", ".join(repr(f) for f in PRINT_SOURCES)
            + ".",
        )
