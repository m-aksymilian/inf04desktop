namespace Testy;

// one [TestMethod] per case from the sheet's table; the name says what is tested
[TestClass]
public class KonsolaTests
{
    [TestMethod]
    public void Przetworz_DanePodstawowe_ZwracaOczekiwanyWynik()
    {
        Assert.AreEqual("abc", Konsola.Program.Przetworz("abc", 0));
    }
}
