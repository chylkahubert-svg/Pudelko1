
using PudelkoLibrary;

namespace PudelkoTest
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void Objetosc_Poprawna()
        {
            var p = new Pudelko(2, 3, 4, UnitOfMeasure.meter);
            Assert.AreEqual(24.000000000, p.Objetosc);
        }

        [TestMethod]
        public void Pole_Poprawne()
        {
            var p = new Pudelko(2, 3, 4, UnitOfMeasure.meter);
            Assert.AreEqual(52.000000, p.Pole);
        }

        [TestMethod]
        public void OperatorPlus_Dziala()
        {
            var p1 = new Pudelko(1, 2, 3, UnitOfMeasure.meter);
            var p2 = new Pudelko(0.5, 0.5, 4, UnitOfMeasure.meter);

            var wynik = p1 + p2;

            Assert.IsTrue(wynik.Objetosc <= 1 * 2 * 3 + 0.5 * 0.5 * 4 + 0.000000001);
        }

        [TestMethod]
        public void OperatorRownosci_Dziala()
        {
            var p1 = new Pudelko(1, 2.1, 3.05, UnitOfMeasure.meter);
            var p2 = new Pudelko(2100, 1000, 3050, UnitOfMeasure.milimeter);

            Assert.IsTrue(p1 == p2);
        }

        [TestMethod]
        public void Parse_Dziala()
        {
            var p = Pudelko.Parse("2.500 m × 9.321 m × 0.100 m");

            Assert.AreEqual(2.5, p.A);
            Assert.AreEqual(9.321, p.B);
            Assert.AreEqual(0.1, p.C);
        }

        [TestMethod]
        public void Kompresuj_Daje_Szescian()
        {
            var p = new Pudelko(2, 3, 4, UnitOfMeasure.meter);
            var cube = p.Kompresuj();

            Assert.AreEqual(cube.A, cube.B);
            Assert.AreEqual(cube.B, cube.C);
        }
    }
}
