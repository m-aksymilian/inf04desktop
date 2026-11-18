// ======================================================================
// 08 UNIT TESTS - MSTest (25.06: "testy jednostkowe funkcji z aplikacji konsolowej").
// Visual Studio: Solution -> Add -> New Project -> "MSTest Test Project" (C#)
//   -> test project: Add -> Project Reference -> your console project
//   -> make the tested class + method public -> write the tests -> Test -> Run All Tests
// Compiled + run by ../BlocksTests (dotnet test). The tested methods come from 04_strings_random.cs.
// ======================================================================
using BlocksDemo;

namespace BlocksTests;

//@ TEST-01 | MSTest class: one [TestMethod] per case, Arrange-Act-Assert, descriptive names | MSTest project
[TestClass]
public class SzyfrTests
{
    [TestMethod]
    public void Szyfruj_KluczDodatni_PrzesuwaLitery()
    {
        // Arrange
        string tekst = "abc";
        int klucz = 3;

        // Act
        string wynik = Demo04Strings.Szyfruj(tekst, klucz);

        // Assert
        Assert.AreEqual("def", wynik);
    }

    [TestMethod]
    public void Szyfruj_LiteryNaKoncuAlfabetu_ZawijaNaPoczatek()
    {
        Assert.AreEqual("abc", Demo04Strings.Szyfruj("xyz", 3));
    }

    [TestMethod]
    public void Szyfruj_KluczUjemny_Odszyfrowuje()
    {
        Assert.AreEqual("abc", Demo04Strings.Szyfruj("def", -3));
    }

    [TestMethod]
    public void Szyfruj_KluczWiekszyNiz26_DzialaJakModulo()
    {
        Assert.AreEqual("def", Demo04Strings.Szyfruj("abc", 29));
    }

    [TestMethod]
    public void Szyfruj_SpacjaWTekscie_ZostajeBezZmian()
    {
        Assert.AreEqual("cd ef", Demo04Strings.Szyfruj("ab cd", 2));
    }
}

//@ TEST-02 | other asserts: IsTrue / IsFalse / IsNull / AreNotEqual / ThrowsException | MSTest project
[TestClass]
public class InneAsercjeTests
{
    [TestMethod]
    public void CzyPalindrom_Kajak_ZwracaPrawde()
    {
        Assert.IsTrue(Demo04Strings.CzyPalindrom("Kajak"));
        Assert.IsFalse(Demo04Strings.CzyPalindrom("React"));
    }

    [TestMethod]
    public void Lotto_SzescLiczb_BezPowtorzen()
    {
        List<int> liczby = Demo04Strings.Lotto(6, 49);
        Assert.AreEqual(6, liczby.Distinct().Count());
        Assert.IsTrue(liczby.All(l => l >= 1 && l <= 49));
    }

    [TestMethod]
    public void WielkaPierwsza_PustyTekst_ZwracaPusty()
    {
        Assert.AreEqual("", Demo04Strings.WielkaPierwsza("   "));
        Assert.AreNotEqual("ala", Demo04Strings.WielkaPierwsza("ala"));
    }

    [TestMethod]
    public void Podziel_Null_RzucaWyjatek()
    {
        Assert.ThrowsException<NullReferenceException>(() => Demo04Strings.Podziel(null));
    }
}

//@ TEST-03 | many cases in ONE method with [DataRow] (if the sheet allows; 25.06 wants separate methods) | MSTest project
[TestClass]
public class SzyfrDataRowTests
{
    [TestMethod]
    [DataRow("abc", 3, "def")]
    [DataRow("xyz", 3, "abc")]
    [DataRow("def", -3, "abc")]
    [DataRow("abc", 29, "def")]
    [DataRow("ab cd", 2, "cd ef")]
    [DataRow("abc", 0, "abc")]
    public void Szyfruj_PrzypadkiZTabeli(string tekst, int klucz, string oczekiwany)
    {
        Assert.AreEqual(oczekiwany, Demo04Strings.Szyfruj(tekst, klucz));
    }
}

//@ TEST-04 | test project file that restores OFFLINE (versions shipped with Visual Studio 2022) | -
// <Project Sdk="Microsoft.NET.Sdk">
//   <PropertyGroup>
//     <TargetFramework>net8.0</TargetFramework>   <!-- same as the tested project; -windows for WinForms -->
//     <IsTestProject>true</IsTestProject>
//   </PropertyGroup>
//   <ItemGroup>
//     <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.10.0-preview-24080-01" />
//     <PackageReference Include="MSTest.TestAdapter" Version="3.1.1" />
//     <PackageReference Include="MSTest.TestFramework" Version="3.1.1" />
//   </ItemGroup>
//   <ItemGroup>
//     <ProjectReference Include="..\Konsola\Konsola.csproj" />
//   </ItemGroup>
//   <ItemGroup>
//     <Using Include="Microsoft.VisualStudio.TestTools.UnitTesting" />
//   </ItemGroup>
// </Project>
// Check what YOUR exam PC has: C:\Program Files (x86)\Microsoft SDKs\NuGetPackages\<package>\<version>
