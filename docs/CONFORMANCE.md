# Writing a conformance runner

Every language SDK in this repository proves it obeys [API_CONTRACT.md](API_CONTRACT.md) by
executing the shared fixtures in [`../conformance/`](../conformance/). This document is what you
follow when adding a ninth language, or when a fixture change breaks your suite.

## Why fixtures rather than "write good tests in each language"

Eight independent implementations of the same wire protocol drift. They drift silently, because
each language's tests are written by whoever wrote that language's client, and they encode that
person's reading of the API. The fixtures are a single reading, checked into one place, that every
suite is forced to agree with.

The mechanism that makes this real is [§4](#4-the-completeness-assertion). Without it, fixtures
become decorative: a suite that quietly runs 30 of 80 cases looks exactly like a suite that passes.

## 1. Layout

```
conformance/
  spec.json              version, defaults, the authoritative case list
  cases/
    request/*.json       an SDK call -> the HTTP request it must produce
    response/*.json      a canned HTTP response -> the result or error it must produce
    retry/*.json         a scripted response sequence -> attempts and sleeps
    validation/*.json    a bad call -> a local validation error, with no HTTP request
    typecheck/*.json     a snippet that must NOT compile (statically typed languages)
    print/*.json         a print call -> its request, result, error, retries or validation
  skips/<lang>.json      declared skips, each requiring a reason
  lint.mjs               validates the fixtures themselves
```

## 2. Case anatomy

Every case is `{ id, note, given, expect }`. The `note` states which contract rule the case pins
and why it exists; `lint.mjs` rejects a case without one.

### `request` — assert on the outgoing request

```json
{
  "id": "request/param-label-size",
  "note": "C4: label.width and label.height are INCHES, not dots.",
  "given": {
    "client": { "apiKey": null },
    "source": "zpl", "target": "png", "bodyText": "^XA...^XZ",
    "options": { "label": { "width": 4.0, "height": 6.0 } }
  },
  "expect": {
    "method": "POST",
    "path": "/api/v2/convert/zpl/to/png",
    "headers": { "content-type": "text/plain", "accept": "*/*" },
    "headersAbsent": ["authorization"],
    "headersMatch": { "user-agent": "^labelzoom-[a-z0-9]+-sdk/" },
    "queryJson": { "params": { "label": { "width": 4.0, "height": 6.0 } } },
    "bodyText": "^XA...^XZ"
  }
}
```

`given.options` is expressed in the **wire** shape (nested, camelCase), not in any one language's
ergonomics. Your runner translates it into your SDK's surface — chained `withLabelSize(4, 6)` in
C#, `label_width=4.0, label_height=6.0` in Python, an `Options` struct literal in Go. That
translation layer is the only per-language code in a runner, and writing it is what proves the
divergences in [API_CONTRACT.md §9](API_CONTRACT.md#9-divergences) are only skin deep.

### `response`, `retry`, `validation`, `typecheck`

- **`response`** supplies `given.{status, headers, bodyText|bodyBase64}` and expects either
  `expect.result` or `expect.error`.
- **`retry`** supplies `given.{maxRetries, responses[]}` and expects `attempts`,
  `sleepsSeconds[]`, and a terminal result or error. An entry may be
  `{"transportError": "connect"}` instead of a response.
- **`validation`** expects `expect.validationError.parameter` and asserts
  `expect.requestsSent === 0`.
- **`typecheck`** supplies a `given.snippet` that must fail to compile. Dynamically typed
  languages declare these in `skips/`.

### `print` — the print surface (contract rule P)

One kind covers every print call, because each one mixes what the other kinds test separately.
`given.operation` picks the call:

| `operation` | Call | Extra `given` fields |
|---|---|---|
| `print` | print a document | `printerId`, `source`, `bodyText`, `sourceEncoding`, `options`, `copies`, `idempotencyKey` |
| `printTemplate` | print a template | `printerId`, `templateId`, `data`, `validate`, `copies`, `idempotencyKey` |
| `getJob` | get a job | `jobId` |
| `getQuota` | read the print quota | — |

`given.responses[]` is the scripted response sequence, as in `retry` cases, and is empty for a
validation case. `given.maxRetries` defaults to 0. `options` holds source options, plus
`rotation`, the one target option the printer target stage takes, in the wire shape, applied the
way a `request` case applies them. `sourceEncoding: "base64text"` means the document is given as
base64 text, as in a `request` case.

`expect` may hold:

- `request`: assertions on the **first** request, in the `request` vocabulary, plus two more:
  `query`, a map of plain query parameters to exact values (parameters it doesn't list aren't
  checked; `queryAbsent` covers absence), and `bodyJson`, compared structurally like `queryJson`.
  Keep `{}` and `[]` apart when comparing `bodyJson`: a decoder that reads both as an empty array
  or map would let `print/template-no-data` pass while the SDK sends `[]`.
- `result`: exactly one of `printJob`, `printBatch`, `job` or `quota`, matching the operation.
  Compare only the members given. Timestamps compare as instants, so `2026-10-11T15:00:00.000Z`
  matches `2026-10-11T15:00:00Z`. `null` means the SDK reports no value.
- `error`, with the `response` semantics, plus `code` when given (`null` means none).
- `attempts` and `sleepsSeconds`, with the `retry` semantics.
- `sameHeaderAcrossAttempts`: header names whose value must be identical on every attempt. This
  is how **P4** (one Idempotency-Key per call, reused on retry) is pinned.
- `validationError` and `requestsSent`, with the `validation` semantics.

## 3. Assertion semantics — the parts that bite

These are not stylistic. Getting them wrong produces a suite that is green in seven languages
and flaky in the eighth.

**Compare `queryJson` structurally, never as a string.** URL-decode the `params` value, parse it as
JSON, and deep-compare. JSON object key order differs per language — Go randomizes map iteration
outright — and percent-encoding differs per standard library (`%2F` vs `/`, `+` vs `%20`). String
comparison here is flake by construction.

**Headers are a case-insensitive map.** Lowercase both sides before comparing. `lint.mjs` enforces
lowercase keys in the fixtures so the intent is unambiguous. Note `expect.headers` is a *subset*
assertion — extra headers your HTTP stack adds are fine — while `headersAbsent` is exact.

**`expect.url` vs `expect.path`.** A case gives one or the other. `path` ignores the host; `url`
asserts the fully resolved URL and is used for the base-URL cases.

**Numbers.** `4.0` must serialize as a JSON number, not `"4.0"`. Compare numerically so `4` and
`4.0` match — languages disagree about trailing zeros.

**`expect.queryJsonAbsentKeys`** asserts that the named keys are *not* present, which is how rule
C1 (no client-side defaults leaking into the request) is tested.

**Sleeps are recorded, not slept.** Inject a fake sleeper (contract rule F4) that appends to a list
and returns immediately, and disable jitter in the test seam. A runner that actually sleeps turns
the retry cases into 10 seconds of CI time per language.

## 4. The completeness assertion

**Every runner must end with:**

```
assert executed_case_ids == spec.cases - declared_skips(lang)
```

An unknown case id in `skips/<lang>.json` is a hard failure, not a warning. So is a case that
exists in `spec.json` but was never executed.

This is the entire anti-drift mechanism. A suite that silently skips what it fails is worse than no
suite, because it reports success.

Skips live in `conformance/skips/<lang>.json` and **require a non-empty `reason`**, enforced by
`lint.mjs`:

```json
{
  "language": "python",
  "skips": [
    { "id": "typecheck/url-is-not-a-target",
      "reason": "Python has no compile step; SourceFormat/TargetFormat are Literal types checked by mypy in a separate lint job, not by the test suite." }
  ]
}
```

The legitimate skips today are of three kinds:

- **`print/validation-base64-text-not-printable` in Go, Python and Rust.** Their print call takes no
  base64-text input, so the call the case describes can't be written. Don't add a base64 input to
  print just to reject it. The languages whose print reaches a base64 builder or flag (C#, Java,
  TypeScript, PHP, Ruby) run the case.
- **`validation/data-element-not-an-object` in Java.** Its `withData` accepts only `Map<String, ?>`,
  so a non-object element can't be written, and the compiler enforces what the case checks at run
  time.
- **`typecheck/*` in Python and Ruby.**

**PHP does not skip
them**: it has no compile step either, but `SourceFormat` and `TargetFormat` are real enums, so
its runner shells out to PHPStan and asserts each snippet is rejected. A dynamically executed
language with a static analyzer in its dev dependencies should run these, not declare them away.

**Go and Rust run them by actually compiling.** Each writes the snippet into a throwaway
module with a path dependency on the local SDK, builds it offline, and asserts the compiler
rejects it — Go on the offending identifier, Rust on the error code (`E0599`, `E0308`), which
is stable across releases in a way diagnostic prose is not. Both also carry a **positive
control**: a snippet of the same shape that must *succeed*. Without it, a harness bug that
reports "did not compile" unconditionally makes every typecheck case green forever, which is a
false pass in the direction that matters.

This is stronger than reflecting over the enum the way the Java and .NET runners do. Asserting
"`TargetFormat` has no `URL` member" still passes if someone widens the target parameter to a
plain string — which is exactly the regression these fixtures exist to catch.

## 5. Error kinds

`expect.error.kind` is a symbolic name from `spec.json`'s `errorKinds`. Each runner keeps a small
map from that name to its own type:

One row per language, because a column per language stopped fitting at eight:

| Language | `BadRequest` maps to | …and the rest follow |
|---|---|---|
| C# | `BadRequestException` | `<Kind>Exception` |
| TypeScript | `BadRequestError` | `<Kind>Error` |
| Java | `LabelZoomBadRequestException` | `LabelZoom<Kind>Exception` |
| Python | `BadRequestError` | `<Kind>Error` |
| PHP | `BadRequestException` | `<Kind>Exception` |
| Go | `*BadRequestError` | `*<Kind>Error`, all unwrapping to `*APIError` |
| Ruby | `LabelZoom::BadRequestError` | `LabelZoom::<Kind>Error`, all under `LabelZoom::APIError` |
| Rust | `ApiErrorKind::BadRequest` | a variant of `ApiErrorKind`, inside `Error::Api(ApiError)` |

Rust is the one that is not a type per kind: it has no inheritance, so the "single base
type" of **E4** is the `Error::Api` variant and the kind is data on it. See
[API_CONTRACT.md §9](API_CONTRACT.md#9-divergences).

## 6. HTTP stub per language

Never open a socket in the conformance suite.

| Language | Stub |
|---|---|
| C# | `StubHttpMessageHandler : HttpMessageHandler` via the `LabelZoomClient(HttpClient)` ctor |
| TypeScript | `undici` `MockAgent` |
| Java | the internal `HttpTransport` SPI, with a `RecordingTransport` |
| Python | `httpx.MockTransport` |
| PHP | an in-repo `MockHttpClient implements Psr\Http\Client\ClientInterface` |
| Go | `http.Client{Transport: roundTripperFunc(...)}` |
| Ruby | `webmock` |
| Rust | the internal `Transport` trait, with a `RecordingTransport` |

Six of the eight need a transport seam in the SDK's own design. Add it in the design, not as a
test-only afterthought — rule F4 requires the same thing for the sleeper.

## 7. Adding or changing a case

1. Add `conformance/cases/<kind>/<name>.json` with a `note` citing the rule.
2. Add the id to `spec.json`'s `cases` and bump `caseCount`.
3. Run `node conformance/lint.mjs`.
4. Run **every** language suite. Every workflow includes `conformance/**` in its path filter
   specifically so a fixture change cannot land green against one language.
5. If the change alters a rule rather than adding coverage, update
   [API_CONTRACT.md](API_CONTRACT.md) in the same commit and bump `spec.version`.

Changing a fixture to make a failing SDK pass is backwards. Either the SDK is wrong, or the
contract is — decide which, in the PR description.
