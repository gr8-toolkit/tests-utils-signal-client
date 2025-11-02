using NUnit.Framework;
using Tests.SetUpFixtures;

namespace Tests;

[SetUpFixture]
public static class GlobalSetUp
{
    internal static TestServiceFactory TestServiceFactory { get; private set; }

    [OneTimeSetUp]
    public static async Task SetUp()
    {
        TestServiceFactory = new TestServiceFactory();
        TestServiceFactory.CreateClient();
    }

    [OneTimeTearDown]
    public static void TearDown()
    {
        TestServiceFactory.Dispose();
    }
}