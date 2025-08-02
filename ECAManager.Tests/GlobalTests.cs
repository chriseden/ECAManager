using ECAManager.Global;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECAManager.Tests
{
    [TestClass]
    public sealed class GlobalTests
    {
        [TestMethod]
        public async Task DateTimeHelperTest()
        {
            var testdate = "22/04/2019 12:25";
            var helper = new DateTimeHelper();
            var result = helper.BuildDateTime(testdate);
            
            Assert.IsNotNull(result);
            Assert.AreEqual(new DateTime(2019, 4, 22, 12, 25, 0), result);

        }

        [TestMethod]
        public async Task ResultTest1()
        {
            var result = new Result<string>("Test");

            Assert.IsFalse(result.IsValid);
            Assert.IsNull( result.Value);            
            Assert.AreEqual("Test", result.Message);
            Assert.IsNull(result.Exception);
        }

        [TestMethod]
        public async Task ResultTest2()
        {
            var result = new Result<string>();

            Assert.IsFalse(result.IsValid);
            Assert.IsNull(result.Value);
            Assert.IsNull(result.Message);
            Assert.IsNull(result.Exception);
        }

        [TestMethod]
        public async Task ResultTest3()
        {
            var result = new Result<int>(45);

            Assert.IsTrue(result.IsValid);
            Assert.AreEqual(45, result.Value);
            Assert.IsNull( result.Message);
            Assert.IsNull(result.Exception);
        }

        [TestMethod]
        public async Task ResultTest4()
        {
            var result = new Result<int>(100, "Test");

            Assert.IsTrue(result.IsValid);
            Assert.AreEqual(100, result.Value);
            Assert.AreEqual("Test", result.Message);
            Assert.IsNull(result.Exception);
        }

        [TestMethod]
        public async Task ResultTest5()
        {
            var result = new Result<int>(100, "Test", false);

            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(100, result.Value);
            Assert.AreEqual("Test", result.Message);
            Assert.IsNull(result.Exception);
        }

        [TestMethod]
        public async Task ResultTest6()
        {
            var ex = new Exception("Test Exception");

            var result = new Result<string>(ex);

            Assert.IsFalse(result.IsValid);
            Assert.IsNull(result.Value);
            Assert.IsNull(result.Message);
            Assert.AreEqual(ex, result.Exception);
        }
    }
}
