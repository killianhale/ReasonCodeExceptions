# ReasonCodeExceptions — modernization handoff

**Purpose:** preserve the problem statement and current technical context for the modernization effort.
**Starting point:** `wip` at `a25bee65317ee9a589596986f2c3e16b3bf0e652` (pushed November 28, 2026 UTC).
**Working branch:** `modernize/reason-code-exceptions`.

This is a handoff from the December 2026 architecture conversation, not a claim that the WIP implementation is a settled design. Preserve the intent while evaluating its unfinished parts. Do not turn exploratory examples into universal rules or assume that the current implementation fully expresses the original goals.

## The actual problem

Problem Details (RFC 9457) gives HTTP failures a standard response *shape*. It does not make the values in that shape specific, meaningful, actionable, safe to expose, or discoverable. Exception types and messages also often lose important context when a failure crosses service boundaries. Raw exception serialization is not an acceptable public error contract.

The project explores how to communicate failures usefully across several audiences:

- **Backend code and diagnostics:** retain a useful failure type, original cause, and structured facts known at the point the failure occurred.
- **Frontend or other API consumers:** receive a stable, machine-readable identity plus *selected* contextual information, whether or not anything is shown to the end user.
- **End users and support:** sometimes receive a comprehensible summary or support/reference code; they should not need technical messages or stack traces to report a problem.
- **Integrating developers:** have documentation, analogous to a Swagger/OpenAPI companion, that explains what a reported problem means and what to do next.

Validation is a special case: its field-level details can often be displayed directly near controls. Other backend failures commonly should not be shown verbatim. Localization is a long-term design constraint, not a requirement to implement translation infrastructure in the first modernization pass. Machine-readable identifiers and parameterized context should allow a client to produce localized text later without parsing exception messages.

The proposal behind **reason codes** is that a concise, stable code, perhaps with meaningful category/origin prefixes, can convey more immediate information than a generic message or exception type, improve user-to-support handoffs, and support consistent lookup. **This is a hypothesis to validate, not a requirement to assign a code to every .NET exception.** Avoid opaque or overly broad codes that merely recreate “an error occurred.”

## Exception semantics are valuable independently of reason codes

Cavatina's [HWC → Backend → Errors](https://github.com/Cavatina-Solutions/docs-socius-artifacts/blob/main/docs/HOW-WE-CODE.md#errors) now defines the baseline:

- Prefer a fitting specialized exception when the failure deserves a distinct identity; do not distinguish unrelated failures solely by changing `new Exception(message)` text.
- Capture failure-specific facts as structured exception data. Constructors accept the relevant facts; strongly typed, read-only properties make them easy to access, and `Exception.Data` makes them available to generic diagnostics. The properties may be backed by `Data` rather than duplicating storage.
- When wrapping a framework or dependency exception to add application meaning, preserve the original in `InnerException`.
- Do not confuse an exception's internal representation with the fields appropriate to expose externally.

Examples of useful failure-specific context include the failed dependency's name, the attempted operation, a relevant record identifier, or a third-party reference ID. An external payment reference might also help a consuming developer; whether it crosses the HTTP boundary must be an explicit decision. These are examples, not mandatory fields.

This practice should stand even if the reason-code experiment changes direction.

## Relationship with Context Runner

**Context Runner and ReasonCodeExceptions are complementary, not replacements for each other.**

- **Context Runner:** captures operation-wide context and telemetry as work progresses, correlates/causally relates operations across services when supported, and can make accumulated facts available to SRE tooling. A request, background operation, or message handler may add facts throughout its lifetime. A full operation-context bag is *not* automatically passed to other services; correlation/trace identifiers are the usual cross-boundary link.
- **ReasonCodeExceptions:** enriches the *particular failure*. The exception can carry the immediate dependency/operation/external identifier and the underlying exception. It is useful to diagnostics even without an HTTP response or Context Runner.
- **Problem Details translation:** deliberately projects some of the failure's identity and safe contextual values across the API boundary. This is a different path for information to leave the service. It may be useful to frontend code, integrating developers, or troubleshooting tools even when the user sees only a generic message.
- Some facts may appropriately appear in both an exception and an operation's context, because they have different readers and lifetimes. Do not require either system to carry the other's whole payload or introduce a mandatory Context Runner dependency into the exception core.

The HWC already defines operation context and structured logging separately under “Logging and operability”; follow those rules rather than inventing a parallel logging framework here.

## What is in the WIP, and where it stops

The `wip` branch already contains:

- A `ReasonCodeException` base class with a `ReasonCode` property, plus category and narrower exceptions (data, service, environment, authentication, and others), including prefix composition.
- An HTTP project with `IProblemDetailsConverter`, an extensible exception-to-status mapping, and Problem Details construction through ASP.NET Core types.
- A preliminary “problems UI” with embedded assets, exception discovery, XML-documentation reference extraction, a sample web app, and links/anchors intended to resemble a navigable error catalog.

These are meaningful starting pieces, not a finished end-to-end contract. Specific implementation gaps observed at the WIP revision:

- `ProblemDetailsConverter` and its handlers do **not** include the reason code in Problem Details, and do not establish a reason-specific, resolvable `type` URI. They set the title from the CLR type and the detail from `Exception.Message`, including for unexpected failures; the latter must not be exposed blindly.
- Converter handler lookup checks an exact type and its immediate base only; deeper inheritance or intentional overriding needs consideration.
- Logging happens during conversion, with levels derived mechanically from HTTP status (5xx = Error; other errors = Warning). That is not the operational policy sought here; expected refusal and recovered failure should not become needless warning/error noise, and an exception should be logged once where handled.
- `AppProblemsService` scans loaded exception types, instantiates examples to generate entries, and assigns positional IDs such as `Err-0`. Constructor requirements can omit valid types; positions are not stable public identifiers. A CLR type is also not necessarily a complete list of runtime reason codes.
- The catalog UI has placeholder explanatory content rather than useful descriptions, remediation guidance, and stable links. The XML reference reader does not supply a complete public problem definition.
- The sample registers the converter and problems UI but does not demonstrate a complete request exception-handler-to-Problem-Details-to-documentation flow. Its Swagger title/description still refer to Context Runner.
- `global.json` pins a .NET 9 SDK; Cavatina's current .NET baseline in the Socius artifacts samples is .NET 10. No substantial test suite is present in this WIP.

These limitations are part of an unfinished prototype. Keep the converter and catalog work as candidates for modernization; do not discard them merely because ASP.NET Core now provides better plumbing.

## Modernization work to perform

### 1. Keep the useful core; align with current Cavatina .NET practice

Target the current .NET 10 baseline and Cavatina HWC conventions when bringing this project into the Cavatina standards/toolchain. Preserve the ability to use reason-code exceptions without ASP.NET Core. Evaluate existing exception types and prefix construction for meaning and consistency; do not rename the code taxonomy or force a descriptor-first architecture before evaluating actual consumers.

Make failure-specific values accessible through typed properties and `Exception.Data` where appropriate. Preserve `InnerException` when wrapping failures.

### 2. Replace custom exception-handling plumbing with supported ASP.NET Core integration

Use the framework's `IExceptionHandler` with `AddExceptionHandler<T>()`, `AddProblemDetails()`, and `UseExceptionHandler()` for centralized request handling. Use the native Problem Details response facilities instead of inventing another general-purpose exception middleware. The existing `IProblemDetailsConverter` may remain responsible for the *meaning* of the mapping: reason code, status, title, safe detail, and selected extensions.

Keep the documentation-serving UI separate from request exception-handling plumbing. In .NET 10, handled exceptions can suppress default framework diagnostics: deliberately choose where exceptions are logged and avoid either losing unexpected-failure evidence or logging it twice.

### 3. Make the Problem Details contract genuinely useful

For recognized failures, aim for:

- A stable machine-readable reason code (where one is defined), distinct from localized/prose messages.
- A `type` URI that identifies the problem and resolves to useful documentation; the library's catalog should honor this part of the standard.
- A suitable status/title/detail, with public wording that is intentionally different from technical exception messages when needed.
- Carefully selected, documented contextual extensions when a consumer can actually use them. Nothing about `Exception.Data` makes the whole dictionary safe or appropriate to serialize.
- Existing request trace/correlation identity where useful to support and diagnostic handoff, without minting a redundant tracing scheme.

Not every exception has or needs an explicit reason code; a safe generic response remains necessary for unexpected failures. Clients may handle a failure silently, show an appropriately localized message, or show a support reference.

### 4. Finish the catalog as a companion to OpenAPI

Create a browsable, deep-linkable catalog of the *supported/documented* problems and their meaning, conditions, remediation, and safe public fields, rather than a dump of every `Exception` subclass loaded into the CLR. Make links stable across builds and type-order changes. Associate documented problems with endpoints when practical, using modern OpenAPI metadata/integration rather than requiring every controller to document ubiquitous framework exceptions.

The mechanism for obtaining entries is **open**: reflection over selected types, metadata/attributes, explicit registration, or a combination may work. Reflection itself is not prohibited; requiring construction of arbitrary exception instances is the part that currently makes the catalog brittle. Do not assume that every reason code is statically fixed by exception type, since the base exception can receive a code at runtime.

The catalog is developer/support-facing by default; its links may still help end users where an application chooses to expose them.

### 5. Respect operational significance

Follow the HWC's `ILogger<T>`, single-handling-site, structured-fields, and exception-overload conventions. The failure identity is useful for diagnostics and alert grouping; severity must consider whether the failure was expected, recovered, or actually disrupted the operation. Do not let the HTTP status alone decide whether someone should be woken up at 3 a.m. This does not require building an SRE platform inside ReasonCodeExceptions.

### 6. Verify with a real end-to-end sample

Replace the stale sample text and demonstrate at least a recognized domain/data failure, a wrapped downstream failure, a validation-style response, and an unexpected failure. Test that:

- Reason code, safe contextual extensions, status and documentation URI agree across the response and catalog.
- A generated link resolves to the correct entry; identifiers do not change merely because additional types are loaded.
- Unexpected/internal messages and raw `Data` are not leaked.
- Important failure context survives wrapping, and the inner cause remains available to diagnostics.
- Expected conditions don't generate noisy error logs; unexpected failures are captured exactly once.
- The system still behaves sensibly when an underlying exception has no reason code.

Apply the current HWC's .NET unit/integration test and toolchain standards to the modernization work.

## Decisions deliberately left open

- Exact reason-code syntax, prefix vocabulary, and the granularity at which a code identifies one failure.
- How error definitions are declared/discovered and how far type scanning/metadata/XML documentation should contribute.
- The final names and package boundaries of the core, ASP.NET Core integration, and documentation experience.
- Exactly which contextual fields a particular public API may project into Problem Details and how future localization tokens/arguments should be represented.
- The division between default diagnostic severity and host-specific alert policies.

Do not silently turn an illustrative answer to these questions into a Cavatina-wide standard. The previous comparison of external libraries was performed before the complete problem statement was articulated; no replacement was selected. For this effort, proceed with modernization of this repository and use the built-in .NET facilities where they already solve the plumbing.

## What counts as finished

A consuming Cavatina API can throw or wrap a meaningful exception with structured failure context, preserve its cause, centrally translate it into safe and useful Problem Details, offer stable documentation for supported reason codes, and log the outcome with appropriate operational significance. The core can work without Context Runner; Context Runner can enrich the wider diagnostic story when present. This is the capability to prove before declaring ReasonCodeExceptions adopted in the HWC.
