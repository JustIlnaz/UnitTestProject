using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using PracticalWork;

namespace PracticalWorkTests
{
    [TestClass]
    public class MathUtilsTests
    {
        [TestMethod]
        public void Gcd_48_18_Returns6()
        {
            Assert.AreEqual(6, Program.FindGcd(48, 18));
        }

        [TestMethod]
        public void Gcd_0_10_Returns10()
        {
            Assert.AreEqual(10, Program.FindGcd(0, 10));
        }

        [TestMethod]
        public void Gcd_NegativeNumbers_ReturnsPositive()
        {
            Assert.AreEqual(6, Program.FindGcd(-24, -18));
        }

        [TestMethod]
        public void Gcd_CoprimeNumbers_Returns1()
        {
            Assert.AreEqual(1, Program.FindGcd(17, 13));
        }

        [TestMethod]
        public void Gcd_SameNumbers_ReturnsSame()
        {
            Assert.AreEqual(5, Program.FindGcd(5, 5));
        }

        [TestMethod]
        public void Gcd_0_0_ThrowsException()
        {
            Assert.ThrowsException<ArgumentException>(() =>
                Program.FindGcd(0, 0));
        }
    }
}