using NUnit.Framework;

namespace NUnit5NestedHelperRepro;

#if !IMPLICIT_FIXTURE
[TestFixture]
#endif
public sealed class ContainerTests
{
    [Test]
    public void UsesGenericHelper() => Assert.That(new Helper<int>(42).Value, Is.EqualTo(42));

    private sealed class Helper<T>(T value)
    {
        public T Value { get; } = value;
    }
}

[TestFixture]
public sealed class UnrelatedTests
{
    [Test]
    public void CanRunIndividually() => Assert.That(string.Empty.Length, Is.Zero);
}
