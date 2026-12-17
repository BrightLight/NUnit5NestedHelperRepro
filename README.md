# NUnit 5 nested generic helper reproduction

NUnit 5.0.0 discovers the private `Helper<T>` class nested in `ContainerTests` as a fixture. The helper has no NUnit attributes or test methods. The project targets .NET 10 and uses NUnit3TestAdapter 6.4.0 with VSTest.

## Reproduce from the command line

With the .NET 10 SDK or newer, run this from the repository root.

```sh
dotnet test --settings discovery.runsettings --list-tests
```

Open `bin/Debug/net10.0/Dump/D_NUnit5NestedHelperRepro.dll.dump` and search for `ContainerTests+Helper`. The dump contains a `GenericFixture` with a zero-test `TestFixture` child marked `NotRunnable`. The console lists only `UsesGenericHelper` and `CanRunIndividually`, and both pass with `dotnet test`.

Run the following separately to compare NUnit 4.6.1 and NUnit 5.0.0 with the enclosing fixture inferred from `[Test]`. Inspect the dump after each run because discovery overwrites it.

```sh
dotnet test -p:NUnitVersion=4.6.1 --settings discovery.runsettings --list-tests
dotnet test -p:ImplicitFixture=true --settings discovery.runsettings --list-tests
```

Both comparisons discover the two real tests and omit the helper from the discovery tree.

## Reproduce in Rider

Open `NUnit5NestedHelperRepro.csproj` in Rider and build with the default settings. In `Tests.cs`, click the method gutter icon beside `UnrelatedTests.CanRunIndividually`. On Rider 2026.3.1, the menu shows “Why can't I run tests?” and the discovery exception names `ContainerTests+Helper<T>`.
