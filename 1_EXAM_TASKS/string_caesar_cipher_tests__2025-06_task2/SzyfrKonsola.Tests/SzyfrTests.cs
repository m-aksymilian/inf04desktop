// INF.04-02-25.06-SG part III - unit tests (MSTest). One method per case from Tabela 4, each with an assert.
// Run: Visual Studio -> Test -> Run All Tests (Test Explorer = screenshot test1.png), or: dotnet test
using SzyfrKonsola;

namespace SzyfrKonsola.Tests;

[TestClass]
public class SzyfrTests
{
    [TestMethod]
    public void Szyfruj_KluczDodatniMniejszyOdAlfabetu_PrzesuwaLitery()
    {
        Assert.AreEqual("def", Program.Szyfruj("abc", 3));
    }

    [TestMethod]
    public void Szyfruj_LiteryPozaAlfabetem_ZawijaNaPoczatek()
    {
        Assert.AreEqual("abc", Program.Szyfruj("xyz", 3));
    }

    [TestMethod]
    public void Szyfruj_KluczUjemny_Odszyfrowuje()
    {
        Assert.AreEqual("abc", Program.Szyfruj("def", -3));
    }

    [TestMethod]
    public void Szyfruj_KluczWiekszyNizDlugoscAlfabetu_DzialaJakModulo26()
    {
        Assert.AreEqual("def", Program.Szyfruj("abc", 29));
    }

    [TestMethod]
    public void Szyfruj_SpacjaWTekscie_ZostajeBezZmian()
    {
        Assert.AreEqual("cd ef", Program.Szyfruj("ab cd", 2));
    }
}
