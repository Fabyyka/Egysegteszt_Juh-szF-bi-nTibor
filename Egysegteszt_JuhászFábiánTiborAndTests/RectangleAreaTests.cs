using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Egysegteszt_JuhaszFabianTibor;

namespace Egysegteszt_JuhászFábiánTiborAndTests
{
    [TestClass]
    public class RectangleAreaTests
    {
        //1.
        [TestMethod]
        public void CalculateArea_PositiveNumbers_ReturnsCorrectArea()
        {
            double result = Rectangle.CalculateArea(5, 10);
            Assert.AreEqual(50, result);
        }

        //2.
        [TestMethod]
        public void CalculateArea_ZeroWidth_ReturnsZero()
        {
            double result = Rectangle.CalculateArea(0, 10);
            Assert.AreEqual(0, result);
        }

        //3.
        [TestMethod]
        public void CalculateArea_ZeroHeight_ReturnsZero()
        {
            double result = Rectangle.CalculateArea(10, 0);
            Assert.AreEqual(0, result);
        }

        //4.
        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void CalculateArea_NegativeWidth_ThrowsException()
        {
            Rectangle.CalculateArea(-5, 10);
        }

        //5.
        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void CalculateArea_NegativeHeight_ThrowsException()
        {
            Rectangle.CalculateArea(10, -5);
        }

        //6.
        [TestMethod]
        public void CalculateArea_LongerNumbers_ReturnsCorrectAreas()
        {
            double result = Rectangle.CalculateArea(1000000, 2000000);
            Assert.AreEqual(2000000000000, result);
        }

        //7.
        [TestMethod]
        public void CalculateArea_DecimalNumbers_ReturnsCorrectAreas()
        {
            double result = Rectangle.CalculateArea(4.5, 8.2);
            Assert.AreEqual(36.9, result);
        }

    }
}
