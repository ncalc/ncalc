# 7.7.0

## What's Changed
* Fix incosistent MathHelper behaviour with mixed floating-point and non-floating-point operations by @Bykiev in https://github.com/ncalc/ncalc/pull/668

# 7.6.0

## What's Changed
* Guard visitors against stack overflow on deeply nested expressions by @MilanJa in https://github.com/ncalc/ncalc/pull/657
* Create the context dictionaries on first use by @MilanJa in https://github.com/ncalc/ncalc/pull/658
* Share the default configuration and build option objects once by @MilanJa in https://github.com/ncalc/ncalc/pull/659
* Compare LIKE characters without allocating substrings by @MilanJa in https://github.com/ncalc/ncalc/pull/661
* Reuse cached boolean instances by @Bykiev in https://github.com/ncalc/ncalc/pull/663
* Collect parameter and function names in a single pass by @MilanJa in https://github.com/ncalc/ncalc/pull/660
* Stop accumulating parent handlers on nested expression parameters by @MilanJa in https://github.com/ncalc/ncalc/pull/662
* Skip the culture comparer when the LIKE or string comparison result is clear by @g4lb in https://github.com/ncalc/ncalc/pull/664
* Decode string escapes in a single pass so an escaped backslash before u stays literal by @vtxe02023274 in https://github.com/ncalc/ncalc/pull/656
* Reduce allocations during evaluation by @Bykiev in https://github.com/ncalc/ncalc/pull/655

## New Contributors
* @g4lb made their first contribution in https://github.com/ncalc/ncalc/pull/664

# 7.5.0
* Use ArgumentNullException.ThrowIfNull on modern frameworks by @Bykiev in https://github.com/ncalc/ncalc/pull/635
* Compute decimal Pow by squaring instead of the exact BigDecimal power by @MilanJa in https://github.com/ncalc/ncalc/pull/640
* Add .NET 11 targets by @Bykiev in https://github.com/ncalc/ncalc/pull/642
* Serialize Guid values in ToExpressionString by @vtxe02023274 in https://github.com/ncalc/ncalc/pull/645
* Escape quotes, backslashes and line breaks in serialized strings by @vtxe02023274 in https://github.com/ncalc/ncalc/pull/646
* Optimize Guid parsing by @Bykiev in https://github.com/ncalc/ncalc/pull/652
* Parlot v2.5.0 by @Bykiev in https://github.com/ncalc/ncalc/pull/647
* Optimize string parsing by @Bykiev in https://github.com/ncalc/ncalc/pull/653
* Improve DT parser performance by @Bykiev in https://github.com/ncalc/ncalc/pull/649
* Optimize not parser by @Bykiev in https://github.com/ncalc/ncalc/pull/650
* check InvalidOperatorSequence only at root expression by @Bykiev in https://github.com/ncalc/ncalc/pull/651
* Serialize DateTime values in a shape the date literal parser accepts by @vtxe02023274 in https://github.com/ncalc/ncalc/pull/648
* Throw on factorial overflow and keep decimals in lambda Round, Max and Min by @MilanJa in https://github.com/ncalc/ncalc/pull/641

## New Contributors
* @MilanJa made their first contribution in https://github.com/ncalc/ncalc/pull/640
* @vtxe02023274 made their first contribution in https://github.com/ncalc/ncalc/pull/645

# 7.4.0
* Use Parlot 2.2 and its operator tables and string pools by @sebastienros in https://github.com/ncalc/ncalc/pull/633

# 7.3.0
* Use Parlot source generator by @sebastienros in https://github.com/ncalc/ncalc/pull/533
* Parlot v2.1.0 by @Bykiev in https://github.com/ncalc/ncalc/pull/628
* Update FastExpressionCompiler for new frameworks by @Bykiev in https://github.com/ncalc/ncalc/pull/629

# 7.2.0
* Add `ConcurrentAsyncEvaluation` option by @gumbarros in https://github.com/ncalc/ncalc/pull/615
* Add `DisallowSingleEquals` option by @gumbarros in https://github.com/ncalc/ncalc/pull/619
* Pin package versions by @Bykiev in https://github.com/ncalc/ncalc/pull/622
* Fix skipped CI steps by @Bykiev in https://github.com/ncalc/ncalc/pull/623
* Fix issues by @Bykiev in https://github.com/ncalc/ncalc/pull/624
* Allow to run serialization tests in NativeAOT by @Bykiev in https://github.com/ncalc/ncalc/pull/625
* Fix exponentiation with lambdas by @Bykiev in https://github.com/ncalc/ncalc/pull/626

# 7.1.0
* Refactor: Unify built-in function registration and evaluation by @gumbarros in https://github.com/ncalc/ncalc/pull/610
* Add isNull and isNullOrEmpty built-in functions by @gumbarros in https://github.com/ncalc/ncalc/pull/612
* Added null coalescing operator by @gumbarros in https://github.com/ncalc/ncalc/pull/613
* Fix: Honor StringComparer at `in` comparisons when NoStringTypeCoercion is set by @cokert in https://github.com/ncalc/ncalc/pull/614

# 7.0.2
* Fix: Preserve dictionary comparers when copying `ExpressionContext` by @gumbarros in https://github.com/ncalc/ncalc/pull/608

# 7.0.1
* Add copy constructor to `ExpressionContext` by @gumbarros in https://github.com/ncalc/ncalc/pull/607

# 7.0.0
* Refactor expression configuration by separating immutable parsing/evaluation settings from runtime expression context by @gumbarros in https://github.com/ncalc/ncalc/pull/600
* Add `ExpressionConfiguration`, `ExpressionEvaluationOptions` for explicit configuration.
* Add `FloatingPointNumberType` and `IntegerNumberType` to configure parser number handling and string-to-number coercion in math helpers.
* Improve parser caching by including culture in the parser cache key.
* Refactor: Generate type-aware comparisons and optimize common numeric paths by @gumbarros in https://github.com/ncalc/ncalc/pull/601
* Fix serialization of floating-point numbers by @gumbarros in https://github.com/ncalc/ncalc/pull/605

## Breaking Changes
* `ExpressionContext` now represents only per-evaluation runtime state. `StaticParameters` was renamed to `Parameters`, and `Options`, `CultureInfo`, `MathHelperOptions`, `ComparisonOptions`, and the implicit conversions from `ExpressionOptions`/`CultureInfo` were removed. Configure parsing and evaluation with `ExpressionConfiguration` instead.
* `ExpressionContext` is no longer a `record` and all props are init only to incentive immutability.
* `Expression.Options` no longer exposes the getter. It is kept only as a setter that replaces `Expression.Configuration` using `ExpressionConfiguration.FromOptions(...)`. Use `Expression.Configuration`, `Expression.ParserOptions`, `Expression.EvaluationOptions`, `Expression.CultureInfo`, and `Expression.Configuration.CacheEnabled`.
* `Expression` constructors and `IExpressionFactory.Create` now accept `ExpressionConfiguration` and `CultureInfo`.
*  `Parameters`, `DynamicParameters`, `AsyncParameters`, `Functions`, and `AsyncFunctions` on `Expression` no longer have setters. Mutate the dictionaries on `Expression.Context` or replace them through a new `ExpressionContext`.
* `LogicalExpressionArgumentSeparator` was renamed to `ArgumentSeparator`.
* `LogicalExpressionParserOptions` no longer exposes `DecimalAsDefault` and `LongAsDefault`. Use `FloatingPointNumberType` and `IntegerNumberType`.
* `LogicalExpressionParser.GetOrCreateExpressionParser` now requires a `CultureInfo`, and `LogicalExpressionParser.Parse` accepts culture separately from parser options.
* `ILogicalExpressionFactory.Create` now accepts `LogicalExpressionParserOptions?` and `CultureInfo?` instead of `ExpressionOptions`.
* `IEvaluationVisitorFactory`, `EvaluationVisitor`, and `AsyncEvaluationVisitor` now require `ExpressionEvaluationOptions` and `CultureInfo`.
* `LogicalExpression` extension methods `Evaluate(...)` and `EvaluateAsync(...)` were removed. Evaluate through `Expression` or instantiate the appropriate evaluation visitor.
* `ComparisonOptions` was removed. Use `StringComparer` property.
* `MathHelperOptions` was renamed to `MathOptions`.
* `LogicalExpressionParserContext` was renamed to `LogicalExpressionParseContext` following Parlot convention
* The `NCalc.Antlr` package/plugin was removed. Use the default Parlot parser or provide a custom `ILogicalExpressionFactory`.

# 6.4.0
* fix: small fix for Ln support in NCalc.LambdaCompilation by @gogolevsergey in https://github.com/ncalc/ncalc/pull/590
* feat: Add LIKE escape support and EscapeLike helper by @gumbarros in https://github.com/ncalc/ncalc/pull/593
* feat: Add optional evaluation visitor factory to Expression by @george-domingos in https://github.com/ncalc/ncalc/pull/591
* feat: Add typed evaluation overloads by @gumbarros in https://github.com/ncalc/ncalc/pull/595
* feat: Add async parameter callback support by @gumbarros in https://github.com/ncalc/ncalc/pull/596

# 6.3.3
* Fix `in` operator behavior for different types by @gumbarros in https://github.com/ncalc/ncalc/pull/588
* Improve performance by caching expression helper options by @gumbarros in https://github.com/ncalc/ncalc/pull/589

# 6.3.2
* Fix numeric type coercion in `in` comparisons by @gumbarros in https://github.com/ncalc/ncalc/pull/587

# 6.3.1
* Changed `LogicalExpressionList` to implement `IReadOnlyList` instead of `IList` for improved performance by @george-domingos in https://github.com/ncalc/ncalc/pull/585

# 6.3.0
* Refactor: Restore dedicated sync evaluation path due reported performance regression by @gumbarros in https://github.com/ncalc/ncalc/pull/577
* Refactor cancellation token usage by @gumbarros in https://github.com/ncalc/ncalc/pull/579
* Add GetBuiltInFunctionNames method by @george-domingos in https://github.com/ncalc/ncalc/pull/581
* Move 'if', 'in' functions to the top of Evaluate and EvaluateAsync in BultiIn by @george-domingos in https://github.com/ncalc/ncalc/pull/582

# 6.2.0
* Feature/evaluate binary handler by @george-domingos in https://github.com/ncalc/ncalc/pull/576

# 6.1.1
* Fix factorial input bounds and overflow handling by @gumbarros and @pawlos in https://github.com/ncalc/ncalc/pull/575

# 6.1.0

* Refactor math numeric helpers into source generators by @gumbarros in https://github.com/ncalc/ncalc/pull/570
* Fix IEEE-754 NaN comparisons and unary negation semantics by @gumbarros in https://github.com/ncalc/ncalc/pull/571

# 6.0.0

* Unify sync and async paths into NCalc.Core by @gumbarros in https://github.com/ncalc/ncalc/pull/559
* Refactor: Split parser and domain into dedicated assemblies by @gumbarros in https://github.com/ncalc/ncalc/pull/560
* Refactor `EvaluationVisitor` removing `Lazy` to optimize binary expression handling. by @gumbarros in https://github.com/ncalc/ncalc/pull/561
* Refactor function and parameter events to not depend on `Expression` and better handle null parameter. by @gumbarros in https://github.com/ncalc/ncalc/pull/562
* Improve default expression cache by @gumbarros in https://github.com/ncalc/ncalc/pull/563
* Fix minor docs issue at operators.md. This closes #549 by @gumbarros in https://github.com/ncalc/ncalc/pull/564
* Wrap evaluation exceptions at `NCalcEvaluationException` by @gumbarros in https://github.com/ncalc/ncalc/pull/565
* Add new constructors overloads to `ExpressionContext.cs`.  by @gumbarros in https://github.com/ncalc/ncalc/pull/566
* Added `ToExpressionString` and `ParameterSubstitutionVisitor` by @gumbarros in https://github.com/ncalc/ncalc/pull/567
* Rename `CancellationToken` parameters from ct to cancellationToken to align with Microsoft naming conventions. by @gumbarros in https://github.com/ncalc/ncalc/pull/568

## Breaking Changes
* Public domain types moved out of the `NCalc.Domain` namespace and into `NCalc`. For example, use `NCalc.LogicalExpression`, `NCalc.BinaryExpression`, `NCalc.Function`, and `NCalc.ValueExpression` instead of `NCalc.Domain.*`.
* Parser types now live in the new `NCalc.Parser` assembly. Projects that use parser APIs directly must reference `NCalc.Parser` and `NCalc.Domain` in addition to `NCalc.Core` when those assemblies are not brought in transitively.
* `ArgumentSeparator` was renamed to `LogicalExpressionArgumentSeparator`. `LogicalExpressionParserOptions` no longer exposes `Default`, `WithCultureInfo`, `WithArgumentSeparator`, `Create`, or the implicit `CultureInfo` conversion; use object initialization or the new constructors instead.
* Sync and async evaluation were unified in `NCalc.Core`. `AsyncExpression`, `AsyncExpressionContext`, `IAsyncExpressionFactory`, `AsyncExpressionFactory`, `IAsyncEvaluationVisitorFactory`, `AsyncEvaluationVisitorFactory`, and `AsyncEvaluationVisitor` were removed; use `Expression`, `ExpressionContext`, `IExpressionFactory`, `IEvaluationVisitorFactory`, and `Expression.EvaluateAsync` instead.
* Async DI customization methods were removed from `NCalcServiceBuilder`: use `WithExpressionFactory` and `WithEvaluationVisitorFactory` instead of `WithAsyncExpressionFactory` and `WithAsyncEvaluationVisitorFactory`.
* Function and parameter callback delegates and argument types now use unified types in `NCalc.Handlers`. `FunctionArgs`, `ParameterArgs`, `ExpressionFunctionData`, `ExpressionParameterData`, `AsyncFunctionArgs`, `AsyncParameterArgs`, `AsyncExpressionFunctionData`, and `AsyncExpressionParameterData` were replaced by `FunctionEventArgs`, `ParameterEventArgs`, `FunctionData`, and `ParameterData`.
* Function callback arguments no longer expose arrays of nested `Expression` or `AsyncExpression` instances. `FunctionData` exposes `LogicalExpression` arguments and provides `Evaluate(index)` / `EvaluateAsync(index)` helpers for evaluating them with the current `ExpressionContext`.
* `AsyncExpressionFunction` now returns `Task<object?>` and receives `FunctionData`. `AsyncExpressionParameter` was removed; dynamic parameters now use `ExpressionParameter`.
* `ExpressionBase<TExpressionContext>` and `ExpressionContextBase` were removed. Custom expression types should derive from or compose `Expression` and use `ExpressionContext`.
* `LogicalExpression.ToString()` no longer serializes the expression tree. Use `ToExpressionString()` from `NCalc.Extensions` when an expression string representation is required.
* Public `CancellationToken` parameter names were renamed from `ct` to `cancellationToken`. Calls that use named arguments must be updated.
* Evaluation failures may now be wrapped in `NCalcEvaluationException`; inspect `InnerException` for the original exception.

# 5.13.0
* Arithmetic null or empty string as zero by @gumbarros in https://github.com/ncalc/ncalc/pull/546
* Support for multiple argument separators in expression by @Bykiev in https://github.com/ncalc/ncalc/pull/541
* Migrate unit tests to TUnit by @gumbarros in https://github.com/ncalc/ncalc/pull/553
* Breaking change: Switch to `NullLoggerFactory` as default logger by @gumbarros in https://github.com/ncalc/ncalc/pull/554
* Update packages by @Bykiev in https://github.com/ncalc/ncalc/pull/556
* New docs layout by @gumbarros in https://github.com/ncalc/ncalc/pull/555
* Added basic AOT functionality by @vpenades in https://github.com/ncalc/ncalc/pull/523

# 5.12.0
* Update Parlot parser (v1.5.7) by @Bykiev in https://github.com/ncalc/ncalc/pull/534
* Fix DateTime tests by @Bykiev in https://github.com/ncalc/ncalc/pull/535
* Fix reusing expression with different options by @Bykiev in https://github.com/ncalc/ncalc/pull/537
* Update .net packages by @Bykiev in https://github.com/ncalc/ncalc/pull/543
* Fix incorrect bitwise operator precedence by @Bykiev in https://github.com/ncalc/ncalc/pull/542
* Lambdas - allow to override if, in functions. Support for `ExpressionOptions.IgnoreCaseAtBuiltInFunctions` by @Bykiev in https://github.com/ncalc/ncalc/pull/536
* Added `Assert.Expression` extension to unit tests by @gumbarros in https://github.com/ncalc/ncalc/pull/544
* Fix json serialisation example by @joriszwart in https://github.com/ncalc/ncalc/pull/545
* Arithmetic null or empty string as zero by @gumbarros in https://github.com/ncalc/ncalc/pull/546

## New Contributors
* @joriszwart made their first contribution in #545

# 5.11.0
* Update packages by @Bykiev in https://github.com/ncalc/ncalc/pull/525
* Disable parser loop detection by @Bykiev in https://github.com/ncalc/ncalc/pull/527
* Replace hex and octal digits with Character by @Bykiev in https://github.com/ncalc/ncalc/pull/528

# 5.10.0
* Update packages by @Bykiev in https://github.com/ncalc/ncalc/pull/525
* Disable parser loop detection by @Bykiev in https://github.com/ncalc/ncalc/pull/527
* Replace hex and octal digits with Character by @Bykiev in https://github.com/ncalc/ncalc/pull/528

# 5.9.0
* Throw InvalidOperationException instead of RuntimeBinderException by @Bykiev in https://github.com/ncalc/ncalc/pull/495
* Update to .net 10 by @Bykiev in https://github.com/ncalc/ncalc/pull/496
* Refactor null and type checks into `HasNullOrTypeConflict` by @gumbarros in https://github.com/ncalc/ncalc/pull/500
* Extract non-scientific parser by @Bykiev in https://github.com/ncalc/ncalc/pull/503
* Simplify things by @Bykiev in https://github.com/ncalc/ncalc/pull/504
* Remove OR parser in NOT parser by @Bykiev in https://github.com/ncalc/ncalc/pull/507
* Remove obsolete Like(string value, string pattern, ExpressionContextB… by @Bykiev in https://github.com/ncalc/ncalc/pull/509
* Optimize In.Contains method by @Bykiev in https://github.com/ncalc/ncalc/pull/510
* Refactor `EvaluationHelper` to support generic type context by @gumbarros in https://github.com/ncalc/ncalc/pull/512
* Update to C# 14. by @gumbarros in https://github.com/ncalc/ncalc/pull/513
* Add CancellationToken support by @Bykiev in https://github.com/ncalc/ncalc/pull/508
* Parlot v1.5.6 by @Bykiev in https://github.com/ncalc/ncalc/pull/517
* Add factorial unary expression support by @gumbarros in https://github.com/ncalc/ncalc/pull/519

# 5.8.0
* Mark functions in SerializationVistor as virtual by @randellhodges in https://github.com/ncalc/ncalc/pull/477
* Add support for parsing milliseconds in time part by @Bykiev in https://github.com/ncalc/ncalc/pull/475
* Update packages by @Bykiev in https://github.com/ncalc/ncalc/pull/476, https://github.com/ncalc/ncalc/pull/482, https://github.com/ncalc/ncalc/pull/492
* docs: Fix broken link in `architecture.md` by @axunonb in https://github.com/ncalc/ncalc/pull/485
* Fix function with parameters serialization by @Bykiev in https://github.com/ncalc/ncalc/pull/480
* Add `LongAsDefault` option by @Bykiev in https://github.com/ncalc/ncalc/pull/484
* Update benchmark results by @Bykiev in https://github.com/ncalc/ncalc/pull/488
* Improve double parser by @Bykiev in https://github.com/ncalc/ncalc/pull/486
* Add support for using IN operator with IEnumerable by @Bykiev in https://github.com/ncalc/ncalc/pull/491
* Fix inequality comparer with StrictTypeMatching by @Bykiev in https://github.com/ncalc/ncalc/pull/489

## Breaking Changes
* Allow math operations with ulong types by @Bykiev in https://github.com/ncalc/ncalc/pull/481

This change can cause upcasting types in some cases. Also after theese changes an operator overload can be used for any types. For example, subtracting 2 dates will return a `TimeSpan` value, in previous versions the `InvalidOperationException` was thrown.

# 5.7.0
* Improve MathHelper performance by @Bykiev in https://github.com/ncalc/ncalc/pull/457
* Use static lambdas in parser where possible by @Bykiev in https://github.com/ncalc/ncalc/pull/461
* Lambda compilation missing support for IN/NOT IN operators by @zkenda in https://github.com/ncalc/ncalc/pull/464
* Lambda compilation missing support for LIKE/NOT LIKE operators by @zkenda in https://github.com/ncalc/ncalc/pull/463
* Add dynamic argument separator support for function arguments by @attiqeurrehman in https://github.com/ncalc/ncalc/pull/467

# 5.6.0
* Improve SerializationVisitor perf by @Bykiev in https://github.com/ncalc/ncalc/pull/451
* Update packages by @Bykiev in https://github.com/ncalc/ncalc/pull/452
* Move IsReal check in MathHelper by @Bykiev in https://github.com/ncalc/ncalc/pull/453
* Refactor Like/NotLike functions by @Bykiev in https://github.com/ncalc/ncalc/pull/454

## Breaking Changes
* Move lambda compilation to `NCalc.LambdaCompilation` by @gumbarros in https://github.com/ncalc/ncalc/pull/456

# 5.5.0

* Change parser by @Bykiev in https://github.com/ncalc/ncalc/pull/416
* Fix handling culture separator for datetimes by @Bykiev in https://github.com/ncalc/ncalc/pull/424
* Improve lambda compilation performance by @Bykiev in https://github.com/ncalc/ncalc/pull/407
* Update BenchmarkDotNet by @Bykiev in https://github.com/ncalc/ncalc/pull/425
* Small code improvements by @Bykiev in https://github.com/ncalc/ncalc/pull/422
* Fix tests results output on CI by @Bykiev in https://github.com/ncalc/ncalc/pull/432
* Update Parlot by @Bykiev in https://github.com/ncalc/ncalc/pull/436
* Update packages by @Bykiev in https://github.com/ncalc/ncalc/pull/419

## Breaking Changes
* The number with fractional part with scientific notation without specifying fractional part is not valid anymore (123.E2 is not a valid expression anymore, should be 123.0E2)

# 5.4.1
* Update Parlot version by @gumbarros in https://github.com/ncalc/ncalc/pull/397`

# 5.4.0
* Update NCalc.Core.csproj by @sebastienros in https://github.com/ncalc/ncalc/pull/381
* Update GH actions to latest by @sebastienros in https://github.com/ncalc/ncalc/pull/382
* Add binary, octal and hexadecimal number support. by @slobber in https://github.com/ncalc/ncalc/pull/388
* Update parameters.md by @gmkado in https://github.com/ncalc/ncalc/pull/385
* Documentation - Broken Links & Formatting by @Jason-Barratt in https://github.com/ncalc/ncalc/pull/389
* Use CultureInfo in string concatenation by @ridago in https://github.com/ncalc/ncalc/pull/392
* Fix culture info test by @ridago in https://github.com/ncalc/ncalc/pull/393
* Added `IEvaluationVisitorFactory` for more granular control over evaluation. by @gumbarros in https://github.com/ncalc/ncalc/pull/395
* Update 3rd party dependencies by @gumbarros in https://github.com/ncalc/ncalc/pull/396

## Breaking Changes
* Removed `IEvaluationService`, please use `IEvaluationVisitorFactory`. Check [this article](https://ncalc.github.io/ncalc/articles/overriding_evaluation.html) for more info.

# 5.3.1
* Small code quality improvements by @gumbarros in https://github.com/ncalc/ncalc/pull/365
* Fix Directory.Build.props inheritance by @sebastienros in https://github.com/ncalc/ncalc/pull/373
* Update packages by @Bykiev in https://github.com/ncalc/ncalc/pull/366
* Small code quality improvements by @gumbarros in https://github.com/ncalc/ncalc/pull/376
* Added issue #372 unit test by @gumbarros in https://github.com/ncalc/ncalc/pull/377

# 5.3.0
* Improve SerializationVisitor performance by @Bykiev in https://github.com/ncalc/ncalc/pull/353
* Remove nullable disable by @Bykiev in https://github.com/ncalc/ncalc/pull/355
* Improve performance of math functions by @Bykiev in https://github.com/ncalc/ncalc/pull/356
* Lambdas - use BigDecimal in Pow function by @Bykiev in https://github.com/ncalc/ncalc/pull/357
* Round - use int32 as digits parameter type by @Bykiev in https://github.com/ncalc/ncalc/pull/359
* Lambdas - add support for DecimalAsDefault by @Bykiev in https://github.com/ncalc/ncalc/pull/358
* Update to .NET 9, C# 13 and update all external dependencies to latest version. by @gumbarros in https://github.com/ncalc/ncalc/pull/361
* Update NCalc logo by @gumbarros in https://github.com/ncalc/ncalc/pull/363
* Added JSON polymorphism support by @gumbarros in https://github.com/ncalc/ncalc/pull/364

## Breaking Changes
* Remove obsolete `Expressions` property from `Function` class by @gumbarros in https://github.com/ncalc/ncalc/pull/362

# 5.2.11
* Update packages by @Bykiev in https://github.com/ncalc/ncalc/pull/346
* Fix culture support with NoStringTypeCoercion by @Bykiev in https://github.com/ncalc/ncalc/pull/347
* Added `ExpressionOptions.StrictTypeMatching` by @gumbarros in https://github.com/ncalc/ncalc/pull/351

# 5.2.10
* Issue 335 parsing of large decimal literals by @kierantop in https://github.com/ncalc/ncalc/pull/340
* Improve number parser readability by @gumbarros in https://github.com/ncalc/ncalc/pull/341
* Fix exponentiation at NCalc.Async by @gumbarros in https://github.com/ncalc/ncalc/pull/343

# 5.2.9
* Fix nested functions at `FunctionExtractionVisitor` by @gumbarros in https://github.com/ncalc/ncalc/pull/336
* Fix logical operator priority by @gumbarros in https://github.com/ncalc/ncalc/pull/338

# 5.2.8
* Fix `in` operator when there is an empty string by @gumbarros in https://github.com/ncalc/ncalc/pull/330

# 5.2.7
* Use `Microsoft.Extensions.Logging` instead of hard-coded logging by @gumbarros in https://github.com/ncalc/ncalc/pull/328
* `ExpressionOptions.NoStringTypeCoercion` should respect `in` operator by @gumbarros in https://github.com/ncalc/ncalc/pull/329

# 5.2.6
* Allow objects to be used with the `in` operator by @gumbarros in https://github.com/ncalc/ncalc/pull/325
* Fix ternary operator at NCalcAsync by @gumbarros in https://github.com/ncalc/ncalc/pull/326
* Code Quality: Remove exponentiation duplicated logic by @gumbarros in https://github.com/ncalc/ncalc/pull/327

# 5.2.5
* Added `Like` operator by @gumbarros in https://github.com/ncalc/ncalc/pull/324

# 5.2.4
* Add `ExpressionOptions.NoStringTypeCoercion` by @alexwarren in https://github.com/ncalc/ncalc/pull/321
* Add `ExpressionOptions.AllowNullOrEmptyExpressions` by @gumbarros in https://github.com/ncalc/ncalc/pull/322

# 5.2.3
* Roslynator - PrivateAssets="all" by @Bykiev in https://github.com/ncalc/ncalc/pull/319
* Fix compiler warnings in NCalc.Tests by @axunonb in https://github.com/ncalc/ncalc/pull/318

# 5.2.2
* Fix number parsing by @Bykiev in https://github.com/ncalc/ncalc/pull/316

# 5.2.1
* Fix inner parameter and functions at extraction visitors by @gumbarros in https://github.com/ncalc/ncalc/pull/306
* Fix ExpressionOptions.IterateParameters by @Bykiev in https://github.com/ncalc/ncalc/pull/309

# 5.2.0
* Added `FunctionExtractionVisitor` by @gumbarros in https://github.com/ncalc/ncalc/pull/290
* Re-use `LogicalExpressionList` logic for `Function` parameters by @gumbarros in https://github.com/ncalc/ncalc/pull/291
* Added `EvaluationHelper` and `in` operator should respect string comparer by @gumbarros in https://github.com/ncalc/ncalc/pull/292
* Small refactoring of MathHelper.ConvertToHighestPrecision by @Bykiev in https://github.com/ncalc/ncalc/pull/293
* Code cleanup by @Bykiev in https://github.com/ncalc/ncalc/pull/294
* Added `ExpressionBase` by @gumbarros in https://github.com/ncalc/ncalc/pull/297
* ifs improvement by @Bykiev in https://github.com/ncalc/ncalc/pull/298
* Update Parlot package by @Bykiev in https://github.com/ncalc/ncalc/pull/299
* Update Parlot (1.0.2) by @Bykiev in https://github.com/ncalc/ncalc/pull/300
* Add `ValueType.Guid` by @gumbarros in https://github.com/ncalc/ncalc/pull/301
* Breaking Change: Use `ValueTask` instead of `Task` at `NCalc.Async` by @gumbarros in https://github.com/ncalc/ncalc/pull/302

# 5.1.0
* Fix typo in MathHelper by @Bykiev in https://github.com/ncalc/ncalc/pull/273
* Small refactoring of Expression.IterateParameters by @Bykiev in https://github.com/ncalc/ncalc/pull/274
* Added `ShouldHandleBinaryExpression` unit test by @gumbarros in https://github.com/ncalc/ncalc/pull/278
* Add new `ExpressionOptions.StringConcat` to concat values as string by @Bykiev in https://github.com/ncalc/ncalc/pull/276
* Added `ExpressionOptions.AllowCharValues` by @gumbarros in https://github.com/ncalc/ncalc/pull/279
* Remove appveyor and use GH Actions with Coverlet by @gumbarros in https://github.com/ncalc/ncalc/pull/284
* Small performance improvement for `BinaryExpression` by @gumbarros in https://github.com/ncalc/ncalc/pull/283
* Move benchmarks to a separate workflow by @gumbarros in https://github.com/ncalc/ncalc/pull/285
* Improve string_concatenation.md docs by @gumbarros in https://github.com/ncalc/ncalc/pull/281
* Move event handlers to `ExpressionContext` by @gumbarros in https://github.com/ncalc/ncalc/pull/286
* Add support for Parlot parser compilation via AppContext switch by @Bykiev in https://github.com/ncalc/ncalc/pull/288
* Update Parlot parser by @Bykiev in https://github.com/ncalc/ncalc/pull/289
* Added `LogicalExpressionList` and `in` operator by @gumbarros in https://github.com/ncalc/ncalc/pull/287

# 5.0.0
* Overflow protection by @Bykiev in https://github.com/ncalc/ncalc/pull/256
* Consolidate NETStandard.Library package version by @Bykiev in https://github.com/ncalc/ncalc/pull/257
* Add OverflowProtection to `LambdaExpressionVisitor` by @gumbarros in https://github.com/ncalc/ncalc/pull/259
* Improve CI with `DOTNET_NOLOGO` and `DOTNET_CLI_TELEMETRY_OPTOUT` by @gumbarros in https://github.com/ncalc/ncalc/pull/260
* Fix treating an expression with whitespace in fractional part as valid by @Bykiev in https://github.com/ncalc/ncalc/pull/262
* Added `IDictionary<string,ExpressionFunction>` and `IDictionary<string,ExpressionParameter>` support by @gumbarros in https://github.com/ncalc/ncalc/pull/254
* Use decimal with exponentiation when DecimalAsDefault is used by @Bykiev in https://github.com/ncalc/ncalc/pull/269
* Add NOTRACE for the entire solution at Release by @gumbarros in https://github.com/ncalc/ncalc/pull/268
* Fix `AsyncFunctionArgs` regression by @gumbarros in https://github.com/ncalc/ncalc/pull/271
* Added `Id` property to `Identifier` by @gumbarros in https://github.com/ncalc/ncalc/pull/266
* Visitor pattern is now stateless with generics by @gumbarros in https://github.com/ncalc/ncalc/pull/272

## Breaking Changes
- `NCalcAsync` now uses `AsyncExpressionContext`
- `ExpressionContext` is now a `record` instead of a `class`, allowing support for shallow cloning
- `IEvaluationVisitor` is removed, please use `IEvaluationService` for an easier to implement interface
- `ILogicalExpressionVisitor` is now `ILogicalExpressionVisitor<T>`, where `<T>` is the return of the visitor
- `IAsyncLogicalExpressionVisitor` is removed, please use `ILogicalExpressionVisitor<Task<object?>>`
- `AdvancedExpression` and `AsyncAdvancedExpression` are removed, please use the respective constructors at `Expression` and `AsyncExpression` to prevent unnecessary casting.

# 4.3.3
* Add `MemberNotNullWhen` attribute to `HasErrors` by @gmcchessney in https://github.com/ncalc/ncalc/pull/250
* Fix tests by @Bykiev in https://github.com/ncalc/ncalc/pull/251
* Fix parsing fractional zero by @Bykiev in https://github.com/ncalc/ncalc/pull/253
* Refactor MathHelper by @Bykiev in https://github.com/ncalc/ncalc/pull/255

# 4.3.2
* Fix handling new lines in expression by @Bykiev in https://github.com/ncalc/ncalc/pull/234
* Add support UInt64 for binary operators by @Bykiev in https://github.com/ncalc/ncalc/pull/237
* Fix parsing expression by @Bykiev in https://github.com/ncalc/ncalc/pull/241
* Re-added `HasErrors` method to `NCalc.Async` by @gumbarros in https://github.com/ncalc/ncalc/pull/245
* Require braces to be closed by a brace of the same type by @gumbarros in https://github.com/ncalc/ncalc/pull/246
* Make unclosed brace cause a parsing exception by @gmcchessney in https://github.com/ncalc/ncalc/pull/243

# 4.3.1
* Fix handling new lines in expression by @Bykiev in https://github.com/ncalc/ncalc/pull/234

# 4.3.0
* Added `async` support by @gumbarros in https://github.com/ncalc/ncalc/pull/207
* Remove unused Parlot rule by @Bykiev in https://github.com/ncalc/ncalc/pull/221
* Inline `TypeHelper.IsReal` by @gumbarros in https://github.com/ncalc/ncalc/pull/225
* Allow whitespace at end of expression by @gumbarros and @Bykiev in https://github.com/ncalc/ncalc/pull/224
* Re-added Benchmark project by @gumbarros in https://github.com/ncalc/ncalc/pull/220
* Run Benchmark at CI by @gumbarros in https://github.com/ncalc/ncalc/pull/228
* Fixed not operator behavior by @gumbarros and @Bykiev in https://github.com/ncalc/ncalc/pull/227

## Breaking Changes
* `Expression` is now `AsyncExpression` at `NCalcAsync`, related classes are also prefixed with Async to prevent naming collisions
* Removed obsolete `HasOption` extension method from `ExpressionOptions`, please use `HasFlag`
* Removed obsolete `CaseInsensitiveComparer` enum member, please use `CaseInsensitiveStringComparer`

# 4.2.1
* [Fix treating NOT as unary in function name](https://github.com/ncalc/ncalc/pull/211) by [Andrey Bykiev](https://github.com/Bykiev)
* [Fix GetParametersNames() method inifinte loop with unary operators](https://github.com/ncalc/ncalc/pull/212) by [Andrey Bykiev](https://github.com/Bykiev)
* [Fix parsing floating-point numbers](https://github.com/ncalc/ncalc/pull/215) by [Andrey Bykiev](https://github.com/Bykiev)
* [Fix handling invalid expression with comma](https://github.com/ncalc/ncalc/pull/217) by [Sébastien Ros](https://github.com/sebastienros), [Andrey Bykiev](https://github.com/Bykiev)

# 4.2
* [Improve Parlot error handling](https://github.com/ncalc/ncalc/pull/181) by [Andrey Bykiev](https://github.com/Bykiev)
* [Fix OverflowException with double values](https://github.com/ncalc/ncalc/pull/188) by [Andrey Bykiev](https://github.com/Bykiev), [Gustavo Mauricio de Barros](https://github.com/gumbarros)
* [Fix double value precision loss](https://github.com/ncalc/ncalc/pull/188) by [Andrey Bykiev](https://github.com/Bykiev), [Gustavo Mauricio de Barros](https://github.com/gumbarros)
* [Add new ExpressionOptions.AllowBooleanCalculation and ExpressionOptions.OrdinalStringComparer options. ExpressionOptions.CaseInsensitiveComparer is now obsolete, please use ExpressionOptions.CaseInsensitiveStringComparer instead](https://github.com/ncalc/ncalc/pull/188) by [Gustavo Mauricio de Barros](https://github.com/gumbarros)
* [Add support for compilation of expressions to CLR lambdas](https://github.com/ncalc/ncalc/pull/188) by [Gustavo Mauricio de Barros](https://github.com/gumbarros). Credits to [Sebastian Klose](https://github.com/sklose) and [NCalc2 project](https://github.com/sklose/NCalc2) contributors
* [HasOption method from ExpressionOptions is now obsolete, please use HasFlag](https://github.com/ncalc/ncalc/pull/196) by [Gustavo Barros](https://github.com/gumbarros)
* [AOT apps now work again with NCalc](https://github.com/ncalc/ncalc/pull/200) by [Gustavo Barros](https://github.com/gumbarros)

## Breaking Changes
* [Do not convert external function name to lower case when ExpressionOptions.IgnoreCase option is used](https://github.com/ncalc/ncalc/pull/179) by [Andrey Bykiev](https://github.com/Bykiev)
* [Add support for using null with operators](https://github.com/ncalc/ncalc/pull/184) by [Andrey Bykiev](https://github.com/Bykiev)
* [Exceptions need to be handled as NCalcEvaluationException instead of ArgumentException and added TypeHelper](https://github.com/ncalc/ncalc/pull/182) by [Gustavo Barros](https://github.com/gumbarros)
* [Use IOptions instead of IOptionsSnapshot at LogicalExpressionMemoryCache](https://github.com/ncalc/ncalc/pull/187) by [Gustavo Barros](https://github.com/gumbarros)
* [Changed the logic of ExpressionOptions.DecimalAsDefault. When this option is specified, all function parameters are expected to be decimal](https://github.com/ncalc/ncalc/pull/188) by [Gustavo Barros](https://github.com/gumbarros)
* [Fully removed LogicalExpressionVisitor, please use ILogicalExpressionVisitor](https://github.com/ncalc/ncalc/pull/188) by [Gustavo Barros](https://github.com/gumbarros)

# 4.1
* [Remove excessive check for casing](https://github.com/ncalc/ncalc/pull/149) by [Andrey Bykiev](https://github.com/Bykiev)
* [Add support for comparison with null parameters](https://github.com/ncalc/ncalc/pull/156) by [Andrey Bykiev](https://github.com/Bykiev)
* [Fix support for TimeSpan and DateTime with hours, minutes and seconds](https://github.com/ncalc/ncalc/issues/158) by [Gustavo Barros](https://github.com/gumbarros)
* [Add Dependency Injection support with IMemoryCache plugin](https://github.com/ncalc/ncalc/issues/154) by [Gustavo Barros](https://github.com/gumbarros)
* [Add support for using semicolon as argument separator](https://github.com/ncalc/ncalc/pull/162) by [Andrey Bykiev](https://github.com/Bykiev)
* [Fix invalid token handling](https://github.com/ncalc/ncalc/pull/166) by [Andrey Bykiev](https://github.com/Bykiev)
* [Add support fo curly braces as alternative to square brackets](https://github.com/ncalc/ncalc/pull/169) by [Andrey Bykiev](https://github.com/Bykiev)
* [Re-added ANTLR as a plugin](https://github.com/ncalc/ncalc/pull/176) by [Gustavo Barros](https://github.com/gumbarros)

# 4.0
* [Parlot is used instead of Antlr for parsing](https://github.com/ncalc/ncalc/issues/137) by [Andrey Bykiev](https://github.com/Bykiev), [Gustavo Mauricio de Barros](https://github.com/gumbarros) and [Sébastien Ros](https://github.com/sebastienros)
* [`GetParametersNames` no longer adds same parameter more than one time to the result](https://github.com/ncalc/ncalc/issues/141) by [Gustavo Mauricio de Barros](https://github.com/gumbarros)
* [xUnit is now used for unit tests](https://github.com/ncalc/ncalc/issues/138) by [Gustavo Mauricio de Barros](https://github.com/gumbarros)
* [New DocFX website with articles and public API](https://github.com/ncalc/ncalc/issues/143) by [Gustavo Mauricio de Barros](https://github.com/gumbarros)

## Breaking Changes
* .NET Framework 4.6.1 no longer supported, please update to .NET Framework 4.6.2 or higher
* Renamed `EvaluateOptions` enum to `ExpressionOptions`
* Renamed `EvaluateOptionsExtensions` class to `ExpressionOptionsExtensions`
* Renamed `Expression.OriginalExpression` property  to `Expression.ExpressionString`
* Renamed `Expression.ParsedExpression` property to `Expression.LogicalExpression`
* Renamed `Numbers` static class to `MathHelper`
* Removed `Expression.Compile` static method, please use `LogicalExpressionFactory.Create`
* Removed unused `BinaryExpressionType.Unknown` enum value
* `Expression.Error` property now stores an `Exception` object instead of a `string`
* `Expression.GetParametersNames` method now returns a `List<String>` instead of a `string[]`

# 3.13.1
* [CompareUsingMostPreciseType is now public again](https://github.com/ncalc/ncalc/commit/c3eb2778c7e83ef191b8f647cdd98f802f6af3bf) by [Gustavo Mauricio de Barros](https://github.com/gumbarros)
* [Fixed `BitwiseXOr` behavior](https://github.com/ncalc/ncalc/pull/134) by [Gustavo Mauricio de Barros](https://github.com/gumbarros)

# 3.13

* [Performance: Use pattern matching instead of TypeCode](https://github.com/ncalc/ncalc/pull/126) by [Gustavo Mauricio de Barros](https://github.com/gumbarros)
* [Fix boolean comparison](https://github.com/ncalc/ncalc/pull/123) by [Gustavo Mauricio de Barros](https://github.com/gumbarros)
* [Test for inner exception type instead of exception message](https://github.com/ncalc/ncalc/pull/127) by [axunonb](https://github.com/axunonb)
* [Update project to create unsigned and signed versions of NCalcSync](https://github.com/ncalc/ncalc/pull/129) by [axunonb](https://github.com/axunonb)

# 3.12

* [Allow using decimal as default floating point type](https://github.com/ncalc/ncalc/pull/118) by [Luca Schimweg](https://github.com/lucaschimweg)
* [Use correct CLR types at GetMostPreciseType](https://github.com/ncalc/ncalc/pull/116/) by [Gustavo Mauricio de Barros](https://github.com/gumbarros)
* [Performance improvements: Optimize built-in functions name checking and use ConcurrentDictionary<string, WeakReference<LogicalExpression>> at caching](https://github.com/ncalc/ncalc/pull/114) by [Gustavo Mauricio de Barros](https://github.com/gumbarros)
* [Options were not propagating to EvaluationVisitor](https://github.com/ncalc/ncalc/pull/111) by [Gustavo Mauricio de Barros](https://github.com/gumbarros)

# 3.11

* [Evaluate function and parameters only once](https://github.com/ncalc/ncalc/pull/108) by [Gustavo Mauricio de Barros](https://github.com/gumbarros)
* [Performance improvements: CA1860 and CA1834](https://github.com/ncalc/ncalc/pull/105) by [Gustavo Mauricio de Barros](https://github.com/gumbarros)
* [Add GetParametersNames method to Expression.cs](https://github.com/ncalc/ncalc/pull/104) by [Gustavo Mauricio de Barros](https://github.com/gumbarros),
  [Added Expression.GetParameters() method](https://github.com/ncalc/ncalc/pull/104) by [Rodion Mostovoi](https://github.com/rodion-m)

# 3.10

* [Make EvaluationVisitor sub-class friendly](https://github.com/ncalc/ncalc/pull/92) by [Nick](https://github.com/thetreatment)
* [Add support for ifs(cond, val, default)](https://github.com/ncalc/ncalc/pull/91) by [Justin Baugh](https://github.com/baughj)
* [Added EvaluationVisitor at ctor](https://github.com/ncalc/ncalc/pull/90) by [Gustavo Mauricio de Barros](https://github.com/gumbarros)
* [Updated ANTLR runtime to v4.13.1](https://github.com/ncalc/ncalc/issues/81)

# 3.9

* [.NET 8 + C#12 + ReSharper refactors](https://github.com/ncalc/ncalc/pull/88) by [Gustavo Mauricio de Barros](https://github.com/gumbarros)
* [Added EvaluateOptions.CaseInsensitiveComparer](https://github.com/ncalc/ncalc/pull/86) by [Gustavo Mauricio de Barros](https://github.com/gumbarros)

# 3.8

* [CompareUsingMostPreciseType chooses first option, not best](https://github.com/ncalc/ncalc/issues/76) by [@ThomasHambach](https://github.com/ThomasHambach)
* [EvaluationVisitor.Result should be protected, not private](https://github.com/ncalc/ncalc/issues/79) by [Oleksandr Kovaliv](https://github.com/Kizuto3)

# 3.7

* [Add parameterless constructor to ValueExpression](https://github.com/ncalc/ncalc/pull/61) by [@ThomasHambach](https://github.com/ThomasHambach)
* [Add Min and Max to unit tests](https://github.com/ncalc/ncalc/pull/63) by by [@ThomasHambach](https://github.com/ThomasHambach)
* [Update from Antlr3.Runtime to Antlr4.Runtime.Standard 4.12.0](https://github.com/ncalc/ncalc-async/pull/18) by [@markcanary](https://github.com/markcanary)

# 3.6

* [Add arithmetic support for multiple operators and types](https://github.com/ncalc/ncalc/pull/59) by [Justin Baugh](https://github.com/baughj)
* [Using OrdinalIgnoreCase instead of ToLower() checks](https://github.com/ncalc/ncalc/pull/55) by [Andrey Bykiev](https://github.com/Bykiev)

# 3.5

* [Added Atan2 built-in function](https://github.com/ncalc/ncalc/pull/53) by [YuJiaHao](https://github.com/YuJiaHao)

# 3.4

* [Improved custom CultureInfo support](https://github.com/ncalc/ncalc/pull/52) by [rholek](https://github.com/rholek)

# 3.2

* [Disable tracing for Release builds](https://github.com/ncalc/ncalc/issues/51) by [Shifty15](https://github.com/Shifty15)

# 3.1

* [CultureInfo support](https://github.com/ncalc/ncalc/pull/46) by [Shifty15](https://github.com/Shifty15)

# 3.0

Several syntax changes to the grammar:

* [Exponentiation operator `**`](https://github.com/ncalc/ncalc/issues/36)
* [Case insensitive operators and key words (e.g. `AND` or `True`)](https://github.com/ncalc/ncalc/issues/37)
* [Support numbers with trailing dot (e.g. `47.`)](https://github.com/ncalc/ncalc/issues/21)
* [Support for positive sign (e.g. `+5`)](https://github.com/ncalc/ncalc/issues/11)

While these changes in themselves wouldn't introduce compatibility issues with previously valid statements, code that relies on statements with these constructs being invalid would be affected. The grammar also had to be regenerated with a new version of ANTLR with some fixes to it since it was clear that the generated source code had been modified manually. Manual review indicates that the regenerated grammar is identical, but because of both these reasons this is released as a new major version.

* [Bugfix: invalid tokens were skipped silently without any errors](https://github.com/ncalc/ncalc/issues/22). Expressions like `"4711"` would ignore the `"` (since that is not the string character in the NCalc syntax) and parse it as the number `4711`, but now an `EvaluationException` is thrown as for other syntax issues. This may affect existing expressions, but since they were always incorrect and now give an exception rather than silently getting a new value it does not merit a new major release.
* [Major bugfix: long integers are now treated as integers](https://github.com/ncalc/ncalc/issues/18). Previous versions converted them to single-precision floats, which caused data loss on large numbers. Since this affects the results of existing expressions, it requires a new major release.
* [New builtin function `Ln()`](https://github.com/ncalc/ncalc/pull/14)

# 2.0

Initial public release of the .NET Core version.
