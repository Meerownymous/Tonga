[![EO principles respected here](http://www.elegantobjects.org/badge.svg)](http://www.elegantobjects.org)
[![NuGet](https://img.shields.io/nuget/v/Tonga.svg)](https://www.nuget.org/packages/Tonga)

# Tonga

Object-oriented primitives for .NET, following the rules of both [Elegant Objects](http://www.elegantobjects.org) volumes.

Tonga is a fork of [Yaapii.Atoms](https://github.com/icarus-consulting/Yaapii.Atoms), and both of them port [Cactoos](https://github.com/yegor256/cactoos) by Yegor Bugayenko from Java to .NET. Tonga carries that further. It builds on `System.Func`, extension methods, tuples and primary constructors, and it changes evaluation, checks and the call form. [Differences to Yaapii.Atoms](#differences-to-yaapiiatoms) lists what changed.

```
dotnet add package Tonga
```

You need `net10.0`.

## Why Tonga

```csharp
people
    .AsFiltered(p => p.Age >= 18)
    .AsMapped(p => p.Name)
    .AsSorted()
    .AsJoined(", ")
    .Str();
```

You read that like any other fluent chain in .NET. Underneath it there is no pipeline, no query engine and no builder. Every call is a constructor, and every step is an object you can name and hold on to:

```csharp
var adults = people.AsFiltered(p => p.Age >= 18);   // a Filtered<Person>
var names  = adults.AsMapped(p => p.Name);          // a Mapped<Person, string>
```

Here is what the chain gives you, and what a fluent API usually takes away:

- **Wrap any step.** You can put `AsSticky`, `RetryOnError`, `BackFalling` or `ExceptionSwap` around any link. The link stays as it is, and so does the rest of the chain.
- **Replace any step.** Each link sits behind an interface with one method. Your test double for an `IText` is a class that returns a string. No mocking framework, no setup.
- **Extend with your own types.** You can use your `MyConfig : MapEnvelope` wherever an `IMap` is expected, and combine it with everything here.
- **Nothing runs until you ask.** Building the chain allocates and computes nothing. The work starts at `Str()`.

### When it does not fit

As a utility library, LINQ and the BCL are better: in reach, tooling, framework coverage and runtime optimization. The operations in Tonga are ordinary. What you gain is a better shape of the code around them.

So ask yourself one question: should your domain consist of objects that you decorate, or of data that you pass through functions? If your answer is the second one, everything here will be in your way.

You should know three more things before you adopt it. It needs `net10.0`. It has no concurrency guards ([What is missing](#what-is-missing)). And it is a 0.x version, so names can still change between releases.

## Principle

An object is the result of a behaviour. `Upper` is uppercase text. `Filtered` is a filtered sequence. `Maximum` is the greatest item of a sequence. Each name tells you what the object is. You compose objects by decorating them, and the result appears when you ask for it.

```csharp
using Tonga.Enumerable;
using Tonga.Text;

("hello", "world", "damn")
    .AsEnumerable()
    .AsMapped(word => word.AsText().AsUpper())
    .ItemAt(0)
    .Value()
    .Str();                                     // "HELLO"
```

Every link of that chain is a class, and you can construct it yourself:

```csharp
new ItemAt<IText>(
    new Mapped<string, IText>(
        word => new Upper(new AsText(word)),
        new AsEnumerable<string>("hello", "world", "damn")
    ),
    0
).Value().Str();
```

Both forms create the same objects. We call the extensions `…Smarts` (`EnumerableSmarts`, `TextSmarts`, `IOSmarts`, …), and you get them with the `using` of their namespace.

## When code runs

**Building objects runs nothing. Code runs when you make a materializing call.** Every type has one, named after what it returns:

| Type | Materializes with |
|---|---|
| `IText` | `Str()` |
| `IScalar<T>` | `Value()` |
| `IBytes` | `Raw()` |
| `INumber` | `Int()`, `Long()`, `Double()`, `Float()` |
| `IFact` | `IsTrue()`, `IsFalse()` |
| `IConduit` | `Stream()` |
| `IOptional<T>` | `Value()` |
| `IPair<K,V>` | `Value()` |
| `IEnumerable<T>` | `foreach`, `GetEnumerator()` |

```csharp
var text =
    new Uri("https://example.org/data.txt")
        .AsConduit()
        .AsText();          // nothing requested, nothing read

var content = text.Str();   // the request happens here
```

Composition costs you almost nothing. Each step in a chain is one allocation that holds a reference to the step before it. If you build ten decorators and never materialize them, you only pay for ten allocations. The same goes for a chain in a branch that turns out to be unused.

**The `As` prefix marks composition.** A call named `As…` wraps the object and returns the wrapper. It computes nothing:

```csharp
text.AsUpper()              // an uppercase text — nothing uppercased yet
items.AsFiltered(…)         // a filtered sequence — nothing tested yet
items.AsSorted()            // a sorted sequence — nothing compared yet
conduit.AsText()            // a text over a stream — nothing read yet
items.AsSticky()            // a buffered sequence — the buffer is still empty
```

Calls without the prefix return a different abstraction, and they are just as lazy. `items.Length()` is an `IScalar<long>` that counts on `Value()`. `items.Contains(…)` is an `IFact` that searches on `IsTrue()`:

```csharp
var count = items.Length();   // nothing counted
count.Value();                // counted here
```

**Enumerables** work per item wherever the operation allows it. `AsMapped` maps the current item while `MoveNext` advances, and `AsFiltered` tests it there:

```csharp
var names =
    people
        .AsMapped(p => p.Name)          // p.Name not read yet
        .AsFiltered(n => n.Length > 3);

foreach (var name in names) { … }       // mapping and filtering run per item
```

So `AsHead(3)` reads three items, and `HasAtLeast(3)` stops after three.

A few operations need every item before they can return the first one. `AsSorted`, `AsSortedBy` and `AsReversed` copy the source into a list and sort or reverse it, and that work happens in the first step of the iteration:

```csharp
var sorted = items.AsSorted();   // nothing read, nothing compared

var e = sorted.GetEnumerator();
e.MoveNext();                    // the whole source is read and sorted here
```

They are still lazy where it matters for composition, because building the chain runs nothing. The first `MoveNext` is the expensive one, because it reads the whole sequence. `Maximum`, `Minimum`, `AsReduced` and `Length` are similar: they read the whole source when you call `Value()`.

**Maps are lazy.** Constructing one runs nothing. The first access builds the key index. If you set up a value with a lambda, it runs when somebody asks for that key. The lambdas of all other keys don't run:

```csharp
var config =
    new AsMap<string, string>(
        new AsPair<string, string>("host", () => "localhost"),
        new AsPair<string, string>("secret", () => ReadSecretFromVault())
    );

var host = config["host"];     // ReadSecretFromVault has not been called
```

`Keys()` builds the index but materializes no value. `Lazy(key)` returns a `Func<Value>`, and even the lookup waits until you call it.

**To keep a result, close the chain with `AsSticky`.** It buffers what it wraps, and later reads come from that buffer:

```csharp
var names =
    people
        .AsMapped(p => p.Name)
        .AsFiltered(n => n.Length > 3)
        .AsSticky();           // computed once, on first enumeration
```

There is an `AsSticky` for enumerables, lists, maps and scalars. If you put it at the end of a chain, the chain buffers once. If you leave it out, every pass computes everything again. [Evaluation without default caching](#evaluation-without-default-caching) explains why we leave that to you.

## Compared to LINQ

### Enumerable

| LINQ | Tonga | Note |
|---|---|---|
| `Select` | `AsMapped` | overload with index available |
| `Where` | `AsFiltered` | |
| `OrderBy` | `AsSortedBy` | `AsSorted` sorts without a key |
| `Take` | `AsHead` | |
| `Skip` | `AsSkipped` | |
| `Distinct` | `AsDistinct` | |
| `Concat` | `AsJoined` | joins any number of sources |
| `Reverse` | `AsReversed` | |
| `Aggregate` | `AsReduced` | |
| `Intersect` | `AsIntersection` | |
| `Union` | `AsUnion` | |
| `Chunk` | `AsPartitioned` | |
| `ElementAt` | `ItemAt` | overload with fallback |
| `First` | `FirstOne` | overload with fallback |
| `Last` | `LastOne` | |
| `Count()` | `Length` | |
| `Max()` | `Maximum` | |
| `Min()` | `Minimum` | |
| `Any(x => …)` | `Contains` | returns `IFact` |
| `!Any()` | `IsEmpty` | returns `IFact` |
| `Count() >= n` | `HasAtLeast` | stops as soon as the answer is known |
| `Count() > n` | `HasMoreThan` | stops as soon as the answer is known |
| `Count() < n` | `HasLessThan` | stops as soon as the answer is known |
| `DefaultIfEmpty` | `AsBackFalling` | the fallback is a source, in LINQ it is a value |
| `ToList` | `AsList` / `AsSticky` | |
| `ToDictionary` | `AsDictionary` | |
| — | `AsCycled`, `AsEndless`, `AsRepeated` | |
| — | `AsReplaced` | replaces items matching a condition |
| — | `new Divergency<T>(…)` | symmetric difference |
| — | `Sibling` | neighbour of an item |
| — | `OnEach` | lambda invoked while advancing |

Be careful with `AsSingle`. It constructs a one-item sequence and has nothing to do with LINQ's `Single()`.

### Text

LINQ has nothing like this for text, so the left column shows how you'd write it in plain .NET.

| .NET | Tonga |
|---|---|
| `s.ToUpper()` | `AsUpper` |
| `s.Trim()` | `AsTrimmed` |
| `s.Split(…)` | `AsSplit` |
| `string.Join(…)` | `AsJoined` |
| `string.Format(…)` | `AsFormatted` |
| `s.Contains(…)` | `AsContains` → `IFact` |
| `s.StartsWith(…)` | `AsStartsWith` → `IFact` |
| `string.IsNullOrWhiteSpace` | `new IsBlank(…)` → `IFact` |
| `Convert.ToBase64String` | `AsBase64Encoded` |
| `s.Substring(…)` | `AsSubText` |

### What LINQ does not have

| Abstraction | Role |
|---|---|
| `IFact` | a statement that is true or false — composable through `And`, `Or`, `Not` |
| `IPipe<In,Out>` | a transformation, including `Conditional` and `Mux` |
| `ITap` | a side effect |
| `IConduit` | a stream source, decorable through `TeeOnRead`, `GZipCompressing`, `LoggingOnReadConduit` |
| `IOptional` | a value that may be absent, without `null` |
| `IMap` | an immutable mapping with `With` and `Lazy` |
| `IScalar` | a value produced later — with `RetryOnError`, `BackFalling`, `ExceptionSwap` |

### Difference in return type

A LINQ method returns a value. A Tonga object returns an object that produces the value once you ask for it. `AsFiltered` returns a sequence that filters while you enumerate it. `Length` returns an `IScalar<long>`. Nothing in the chain is evaluated until you call `.Value()` or `.Str()`, and until then you can keep decorating it.

## Evaluation without default caching

If a library buffers by default, you pay for it with every decorator. Each envelope keeps its own `List<T>`, its own lock and its own end flag. So a chain of four allocates four complete copies of your data and four locks, although one buffer at the end would be enough. The cost grows linearly with the number of decorators. And if you only read the data once, each of those buffers is filled and never read again.

So Tonga evaluates lazily. `EnumerableEnvelope` just passes the items through and allocates nothing, and you add a buffer where you need one:

```csharp
var names =
    people
        .AsMapped(p => p.Name)
        .AsFiltered(n => n.Length > 3)
        .AsSticky();          // one buffer, where the data is read more than once
```

Only you know how the data is read. The library can't tell whether you read an intermediate result once or ten times, so we leave that decision to you.

## Fluent API and EO principles

It starts with a simple idea: an extension that wraps is a constructor call without `new`. At runtime it is one allocation and one call, exactly the same as in the nested form. It creates no extra object, no indirection and no copy.

```csharp
public static IEnumerable<Out> AsMapped<In, Out>(this IEnumerable<In> src, Func<In, Out> fnc) =>
    new Mapped<In, Out>(fnc, src);
```

So the rule EO puts on constructors applies to extensions as well: **wrapping only, no code execution.** The body is one `new` call and nothing else: no condition, no loop, no computation, no state.

That rule has four consequences:

- **No hidden behaviour.** Everything `AsMapped` does happens in `Mapped`. The extension adds nothing.
- **Nothing is done ahead of time.** The call allocates the object, and evaluation still waits until you ask for the value.
- **No coupling.** `new Mapped<…>(…)` stays equally available. The tests in this repository use both forms.
- **Nothing to override.** The extension decides nothing, so it has no behaviour that you'd want to change in a subclass.

EO forbids static methods because their behaviour belongs to no object. It is logic without state and without identity, and you can't replace it, decorate it or test it by substitution. An extension that follows the rule above has no behaviour at all. The behaviour lives in `Mapped<In, Out>`, a class you can decorate and replace.

The two forms differ in reading order and type inference. You read the nested form from the inside out, and the last step comes first. You also have to write out the type arguments there, because constructors don't infer them. The chained form follows execution order and infers the types for you.

### Rule for new smarts

Write the body as `new X(…)`. Everything else belongs in the class. You may call another wrapper as long as that one follows the rule too — that is how `AsScalars` is composed of `AsMapped` and `AsScalar`.

Watch out for a missing `new`, because the compiler doesn't warn you. `AsStream(this byte[] bytes) => AsStream(bytes)` called itself and ran into endless recursion.

## Checks are decorators

A check belongs to the value it checks, so we build it as a decorator around that value. It returns the value and stays part of the chain:

```csharp
public sealed class AssertNotEmpty<T>(IEnumerable<T> origin, Exception ex) : IEnumerable<T>
```

```csharp
items.AssertNotEmpty().AsMapped(…)                 // checks while enumerating
new NullRejecting<string>(value).Value()           // checks while evaluating
text.AsStrict("red", "green", "blue").Str()        // checks against allowed values
```

The check is part of the object, so you cannot use the object without it. If a condition doesn't belong to a value, use `IFact` with `Check`:

```csharp
new Check(
    (() => number > 0).AsFact(),
    (() => number < 100).AsFact()
).IsTrue();
```

We have no standalone check objects. Cactoos and its ports have them, with an interface like this:

```csharp
public interface IFail { void Go(); }
```

The implementations have names such as `FailNull`, `FailWhen` or `FailZero`. We rejected them for three reasons.

**They are procedures.** The only method returns `void`. If the only purpose of an object is a side effect, there is nothing you can ask it for. It is a procedure written as a class.

**They are named after activities.** `FailWhen` and `FailNull` are imperatives. EO names an object for what it is.

**They are separate from the value they check.** You construct such an object, you call `Go()`, and then you continue with the original value. The check is an extra step, and somebody will forget it.

## One stream interface

Cactoos has `Input` and `Output` because Java splits streams into two hierarchies, `InputStream` and `OutputStream`. So a Java type tells you its direction.

.NET does not split them. `System.IO.Stream` is one class for both directions, and you only find out at runtime what a stream allows: `CanRead`, `CanWrite`, `CanSeek`. Read-only streams exist — `File.OpenRead`, `new MemoryStream(buffer, writable: false)` — and they are the same type with `CanWrite` set to false.

If we port the two Java interfaces to .NET, we get the same declaration twice. The member and the return type are the same, only the name is different. Both give you a `Stream` that may read, write or both. So Tonga has one interface:

```csharp
public interface IConduit { Stream Stream(); }
```

The stream itself tells you its direction, as always in .NET.

## Core abstractions

| Interface | Method | Namespace with implementations |
|---|---|---|
| `IText` | `Str()` | `Tonga.Text` |
| `IScalar<T>` | `Value()` | `Tonga.Scalar` |
| `IBytes` | `Raw()` | `Tonga.Bytes` |
| `INumber` | `Int()`, `Long()`, `Double()`, `Float()` | `Tonga.Number` |
| `IConduit` | `Stream()` | `Tonga.IO` |
| `IFact` | `IsTrue()`, `IsFalse()` | `Tonga.Fact` |
| `IPipe<In,Out>` | `Yield(In)` | `Tonga.Pipe` |
| `ITap` | `Trigger()` | `Tonga.Tap` |
| `IPair<K,V>` | `Key()`, `Value()` | `Tonga.Map` |
| `IMap<K,V>` | `this[K]`, `Keys()`, `Pairs()`, `With()` | `Tonga.Map` |
| `IOptional<T>` | `Has()`, `Value()`, `IfHas()`, `IfNot()` | `Tonga.Optional` |

## Differences to Yaapii.Atoms

| | Yaapii.Atoms | Tonga |
|---|---|---|
| Caching | sticky by default, `Live` decorators | lazy by default, `AsSticky` where needed |
| Functions | `IFunc`, `IBiFunc`, `IAction` | `System.Func` directly |
| Streams | `IInput` and `IOutput`, both declaring `Stream Stream()` | one `IConduit` |
| Checks | `IFail` in the `Error` namespace | decorators on the checked value |
| Predicates | `IScalar<bool>` | `IFact` |
| Call form | nested constructors | constructors or a `…Smarts` chain |
| Target | `netstandard2.0`, `net461` | `net10.0` |

Atoms buffered these objects for you, but here they compute everything again on every pass. So add an `AsSticky` wherever you enumerate a sequence more than once.

There is no automatic way to migrate. Names have changed (`AsString` → `Str`, `ManyOf` → `AsEnumerable`, `TextOf` → `AsText`, `First` → `FirstOne`, `None` → `Empty`). Evaluation is the other way round: lazy by default, where Atoms is sticky.

## What is missing

We have no synchronizing decorators. Objects in Tonga are not guarded for concurrent access, and `Sticky` is the only class that holds a lock. If you share an object between threads, you have to synchronize the access yourself.

## License

MIT. See [LICENSE](LICENSE).
