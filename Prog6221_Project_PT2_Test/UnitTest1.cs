using RecipeCreatorApp.Model;
using RecipeCreatorApp.Util;

namespace Prog6221_Project_PT2_Test
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void TestCheckCalFalse()
        {
            Menu menu = new Menu();
            int test = 299;
            bool expected = false;
            bool result = menu.CheckTotalCal(test);
            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void TestCheckCalTrue()
        {
            Menu menu = new Menu();
            int test = 311;
            bool expected = true;
            bool result = menu.CheckTotalCal(test);
            Assert.AreEqual(expected, result);
        }
    }
}