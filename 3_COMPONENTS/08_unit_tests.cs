// ======================================================================
// 08 UNIT TESTS - MSTest (25.06: "testy jednostkowe funkcji z aplikacji konsolowej").
// Visual Studio: Solution -> Add -> New Project -> "MSTest Test Project" (C#)
//   -> test project: Add -> Project Reference -> your console project
//   -> make the tested method "public static" in "public class Program" -> write the tests -> Test -> Run All Tests
// The tests call Program.Szyfruj exactly like in the 25.06 solution.
// Compiled + run by ../BlocksTests (dotnet test; there "Program" = the methods of 04_strings_random.cs).
// ======================================================================
namespace BlocksTests;

//@ TEST-01 | MSTest class: one [TestMethod] per case, descriptive names (the 5 cases of 25.06) | MSTest project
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

//@ TEST-02 | other asserts: IsTrue / IsFalse / AreNotEqual | MSTest project
[TestClass]
public class InneAsercjeTests
{
    [TestMethod]
    public void CzyPalindrom_Kajak_ZwracaPrawde()
    {
        Assert.IsTrue(Program.CzyPalindrom("Kajak"));
    }

    [TestMethod]
    public void CzyPalindrom_React_ZwracaFalsz()
    {
        Assert.IsFalse(Program.CzyPalindrom("React"));
    }

    [TestMethod]
    public void WielkaPierwsza_ala_ZmieniaTekst()
    {
        Assert.AreNotEqual("ala", Program.WielkaPierwsza("ala"));
    }
}

//@ TEST-04 | test project file that restores OFFLINE (versions shipped with Visual Studio 2022) | -
// <Project Sdk="Microsoft.NET.Sdk">
//   <PropertyGroup>
//     <TargetFramework>net9.0</TargetFramework>   <!-- the same as the tested project (net8.0 on an older PC) -->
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
