using DemoTestSOF304;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject
{ 

    [TestFixture]
    internal class MathCalTests
    {
        private MathCal _m;

        [SetUp]
        public void Setup()
        {
            _m = new MathCal();
        }

        // Phan vung < 1, 1-5, > 5
        
        //Gia tri bien n=5
        [Test]
        public void N_5_Return_9() => Assert.AreEqual(9, _m.SumOddNumber(5));


        [Test]
        public void N_0_Return_0() //Gia tri bien n=0
        {

            Assert.AreEqual(0, _m.SumOddNumber(0));
        }

        [Test]
        public void N_3_Return_4() //Gia tri trong vung 1<n<5, n=3
        {

            Assert.AreEqual(4, _m.SumOddNumber(3));
        }

        [Test]
        public void N_Minus1_Return_0() //Gia tri trong vung n<1, n = -1
        {

            Assert.AreEqual(0, _m.SumOddNumber(-1));
        }

        [Test]
        public void N_7_Return_16() //Gia tri trong vung n>5
        {

            Assert.AreEqual(16, _m.SumOddNumber(7));
        }
    }
}
