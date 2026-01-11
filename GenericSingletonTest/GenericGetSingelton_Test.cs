namespace GenericSingletonTest
{
    using System.Runtime.Versioning;

    using GenericSingleton;

    [TestClass]
    public sealed class GenericGetSingelton_Test
    {
        [SupportedOSPlatform("windows")]
        [TestMethod]
        public void GetSingeltonProperty()
        {
            DatabaseConnection.ResetForTests();

            DatabaseConnection.Configure("FakeConnection");

            var instance = DatabaseConnection.Instance;

            Assert.AreEqual("FakeConnection", instance.ConnectionString);
        }
    }
}
