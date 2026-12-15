using ProductCatalog.Domain;
using Xunit;
namespace ProductCatalog.Tests;
public class ProductTests
{
    [Fact] public void Product_valide() { var p = new Product("Clavier", 49.90m, 10); Assert.Equal(49.90m, p.Price); }
    [Theory] [InlineData(0)] [InlineData(-2)] public void Prix_invalide(decimal price) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new Product("Clavier", price, 10));
    [Fact] public void Stock_negatif_refuse() => Assert.Throws<ArgumentOutOfRangeException>(() => new Product("Clavier", 10, -1));
    [Fact] public void Nom_vide_refuse() => Assert.Throws<ArgumentException>(() => new Product(" ", 10, 1));
}
