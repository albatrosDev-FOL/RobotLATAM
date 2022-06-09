using AmadeusLATAM.MBO.AutomatedDocuments.Reader;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using AmadeusLATAM.MBO.AutomatedDocuments.Entities;
using System.Collections.Generic;

namespace TestProject
{
    
    
    /// <summary>
    ///This is a test class for ReaderTest and is intended
    ///to contain all ReaderTest Unit Tests
    ///</summary>
    [TestClass()]
    public class ReaderTest
    {


        private TestContext testContextInstance;

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
        public TestContext TestContext
        {
            get
            {
                return testContextInstance;
            }
            set
            {
                testContextInstance = value;
            }
        }

        #region Additional test attributes
        // 
        //You can use the following additional attributes as you write your tests:
        //
        //Use ClassInitialize to run code before running the first test in the class
        //[ClassInitialize()]
        //public static void MyClassInitialize(TestContext testContext)
        //{
        //}
        //
        //Use ClassCleanup to run code after all tests in a class have run
        //[ClassCleanup()]
        //public static void MyClassCleanup()
        //{
        //}
        //
        //Use TestInitialize to run code before running each test
        //[TestInitialize()]
        //public void MyTestInitialize()
        //{
        //}
        //
        //Use TestCleanup to run code after each test has run
        //[TestCleanup()]
        //public void MyTestCleanup()
        //{
        //}
        //
        #endregion


        /// <summary>
        ///A test for BeginReader
        ///</summary>
        [TestMethod()]
        public void BeginReaderTest()
        {
            Reader target = new Reader(); // TODO: Initialize to an appropriate value
            DirectoryInfo pDirectory = new DirectoryInfo(@"C:\Users\edgar.chavarro\Desktop\Files"); // TODO: Initialize to an appropriate value
            string pFileName = "@1100002.JUL";// string.Empty; // TODO: Initialize to an appropriate value
            //bool expected = false; // TODO: Initialize to an appropriate value
            string actual;
            actual = target.BeginReader(pDirectory, pFileName);
            //Assert.AreEqual(expected, actual);
            //Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for Reader Constructor
        ///</summary>
        [TestMethod()]
        public void ReaderConstructorTest()
        {
            Reader target = new Reader();
            Assert.Inconclusive("TODO: Implement code to verify target");
        }

        /// <summary>
        ///A test for GetAirline
        ///</summary>
        [TestMethod()]
        [DeploymentItem("AmadeusLATAM.CDS.TurismoMASO_Reader.dll")]
        public void GetAirlineTest()
        {
            Reader_Accessor target = new Reader_Accessor(); // TODO: Initialize to an appropriate value
            target.GetAirline("");
            Assert.Inconclusive("A method that does not return a value cannot be verified.");
        }

        /// <summary>
        ///A test for GetCalculationFare
        ///</summary>
        [TestMethod()]
        [DeploymentItem("AmadeusLATAM.CDS.TurismoMASO_Reader.dll")]
        public void GetCalculationFareTest()
        {
            Reader_Accessor target = new Reader_Accessor(); // TODO: Initialize to an appropriate value
            //target.GetCalculationFare);
            Assert.Inconclusive("A method that does not return a value cannot be verified.");
        }

        /// <summary>
        ///A test for GetCommision
        ///</summary>
        [TestMethod()]
        [DeploymentItem("AmadeusLATAM.CDS.TurismoMASO_Reader.dll")]
        public void GetCommisionTest()
        {
            Reader_Accessor target = new Reader_Accessor(); // TODO: Initialize to an appropriate value
            string expected = string.Empty; // TODO: Initialize to an appropriate value
            string actual;
            actual = target.GetCommision("");
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for GetDates
        ///</summary>
        [TestMethod()]
        [DeploymentItem("AmadeusLATAM.CDS.TurismoMASO_Reader.dll")]
        public void GetDatesTest()
        {
            Reader_Accessor target = new Reader_Accessor(); // TODO: Initialize to an appropriate value
            target.GetDates("");
            Assert.Inconclusive("A method that does not return a value cannot be verified.");
        }

        /// <summary>
        ///A test for GetExchange
        ///</summary>
        [TestMethod()]
        [DeploymentItem("AmadeusLATAM.CDS.TurismoMASO_Reader.dll")]
        public void GetExchangeTest()
        {
            Reader_Accessor target = new Reader_Accessor(); // TODO: Initialize to an appropriate value
            string expected = string.Empty; // TODO: Initialize to an appropriate value
            string actual;
            actual = target.GetExchange("");
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for GetFareBasis
        ///</summary>
        [TestMethod()]
        [DeploymentItem("AmadeusLATAM.CDS.TurismoMASO_Reader.dll")]
        public void GetFareBasisTest()
        {
            Reader_Accessor target = new Reader_Accessor(); // TODO: Initialize to an appropriate value
            string expected = string.Empty; // TODO: Initialize to an appropriate value
            string actual;
            actual = target.GetFareBasis("",0);
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for GetFaresAndTaxes
        ///</summary>
        [TestMethod()]
        [DeploymentItem("AmadeusLATAM.CDS.TurismoMASO_Reader.dll")]
        public void GetFaresAndTaxesTest()
        {
            Reader_Accessor target = new Reader_Accessor(); // TODO: Initialize to an appropriate value
            List<Fare> expected = null; // TODO: Initialize to an appropriate value
            List<Fare> actual;
            actual = target.GetFaresAndTaxes("");
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for GetFileHeader
        ///</summary>
        [TestMethod()]
        [DeploymentItem("AmadeusLATAM.CDS.TurismoMASO_Reader.dll")]
        public void GetFileHeaderTest()
        {
            Reader_Accessor target = new Reader_Accessor(); // TODO: Initialize to an appropriate value
            target.GetFileHeader("");
            Assert.Inconclusive("A method that does not return a value cannot be verified.");
        }

        /// <summary>
        ///A test for GetFrequentFlyer
        ///</summary>
        [TestMethod()]
        [DeploymentItem("AmadeusLATAM.CDS.TurismoMASO_Reader.dll")]
        public void GetFrequentFlyerTest()
        {
            Reader_Accessor target = new Reader_Accessor(); // TODO: Initialize to an appropriate value
            string input = string.Empty; // TODO: Initialize to an appropriate value
            string expected = string.Empty; // TODO: Initialize to an appropriate value
            string actual;
            actual = target.GetFrequentFlyer(input);
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for GetIdentificationNumber
        ///</summary>
        [TestMethod()]
        [DeploymentItem("AmadeusLATAM.CDS.TurismoMASO_Reader.dll")]
        public void GetIdentificationNumberTest()
        {
            Reader_Accessor target = new Reader_Accessor(); // TODO: Initialize to an appropriate value
            string expected = string.Empty; // TODO: Initialize to an appropriate value
            string actual;
            actual = target.GetIdentificationNumber("",0);
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for GetIssueCommand
        ///</summary>
        [TestMethod()]
        [DeploymentItem("AmadeusLATAM.CDS.TurismoMASO_Reader.dll")]
        public void GetIssueCommandTest()
        {
            Reader_Accessor target = new Reader_Accessor(); // TODO: Initialize to an appropriate value
            target.GetIssueCommand("");
            Assert.Inconclusive("A method that does not return a value cannot be verified.");
        }

        /// <summary>
        ///A test for GetMUC1ALine
        ///</summary>
        [TestMethod()]
        [DeploymentItem("AmadeusLATAM.CDS.TurismoMASO_Reader.dll")]
        public void GetMUC1ALineTest()
        {
            Reader_Accessor target = new Reader_Accessor(); // TODO: Initialize to an appropriate value
            target.GetMUC1ALine("");
            Assert.Inconclusive("A method that does not return a value cannot be verified.");
        }

        /// <summary>
        ///A test for GetPassagerInfo
        ///</summary>
        [TestMethod()]
        [DeploymentItem("AmadeusLATAM.CDS.TurismoMASO_Reader.dll")]
        public void GetPassagerInfoTest()
        {
            Reader_Accessor target = new Reader_Accessor(); // TODO: Initialize to an appropriate value
            target.GetPassagerInfo("");
            Assert.Inconclusive("A method that does not return a value cannot be verified.");
        }

        /// <summary>
        ///A test for GetPayments
        ///</summary>
        [TestMethod()]
        [DeploymentItem("AmadeusLATAM.CDS.TurismoMASO_Reader.dll")]
        public void GetPaymentsTest()
        {
            Reader_Accessor target = new Reader_Accessor(); // TODO: Initialize to an appropriate value
            List<Payment> expected = null; // TODO: Initialize to an appropriate value
            List<Payment> actual;
            actual = target.GetPayments("");
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for GetRemarks
        ///</summary>
        [TestMethod()]
        [DeploymentItem("AmadeusLATAM.CDS.TurismoMASO_Reader.dll")]
        public void GetRemarksTest()
        {
            Reader_Accessor target = new Reader_Accessor(); // TODO: Initialize to an appropriate value
            List<Remark> expected = null; // TODO: Initialize to an appropriate value
            List<Remark> actual;
            actual = target.GetRemarks("");
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for GetSeats
        ///</summary>
        [TestMethod()]
        [DeploymentItem("AmadeusLATAM.CDS.TurismoMASO_Reader.dll")]
        public void GetSeatsTest()
        {
            Reader_Accessor target = new Reader_Accessor(); // TODO: Initialize to an appropriate value
            //target.GetSeats("","");
            Assert.Inconclusive("A method that does not return a value cannot be verified.");
        }

        /// <summary>
        ///A test for GetSegments
        ///</summary>
        [TestMethod()]
        [DeploymentItem("AmadeusLATAM.CDS.TurismoMASO_Reader.dll")]
        public void GetSegmentsTest()
        {
            Reader_Accessor target = new Reader_Accessor(); // TODO: Initialize to an appropriate value
            target.GetSegments("");
            Assert.Inconclusive("A method that does not return a value cannot be verified.");
        }

        /// <summary>
        ///A test for GetSignIn
        ///</summary>
        [TestMethod()]
        [DeploymentItem("AmadeusLATAM.CDS.TurismoMASO_Reader.dll")]
        public void GetSignInTest()
        {
            Reader_Accessor target = new Reader_Accessor(); // TODO: Initialize to an appropriate value
            target.GetSignIn("");
            Assert.Inconclusive("A method that does not return a value cannot be verified.");
        }

        /// <summary>
        ///A test for GetTickets
        ///</summary>
        [TestMethod()]
        [DeploymentItem("AmadeusLATAM.CDS.TurismoMASO_Reader.dll")]
        public void GetTicketsTest()
        {
            Reader_Accessor target = new Reader_Accessor(); // TODO: Initialize to an appropriate value
            string input = string.Empty; // TODO: Initialize to an appropriate value
            List<Ticket> expected = null; // TODO: Initialize to an appropriate value
            List<Ticket> actual;
            actual = target.GetTickets(input);
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for GetTourCode
        ///</summary>
        [TestMethod()]
        [DeploymentItem("AmadeusLATAM.CDS.TurismoMASO_Reader.dll")]
        public void GetTourCodeTest()
        {
            Reader_Accessor target = new Reader_Accessor(); // TODO: Initialize to an appropriate value
            string input = string.Empty; // TODO: Initialize to an appropriate value
            string expected = string.Empty; // TODO: Initialize to an appropriate value
            string actual;
            actual = target.GetTourCode(input);
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }

        /// <summary>
        ///A test for LoadFile
        ///</summary>
        [TestMethod()]
        [DeploymentItem("AmadeusLATAM.CDS.TurismoMASO_Reader.dll")]
        public void LoadFileTest()
        {
            Reader_Accessor target = new Reader_Accessor(); // TODO: Initialize to an appropriate value
            DirectoryInfo pDirectory = null; // TODO: Initialize to an appropriate value
            string pFileName = string.Empty; // TODO: Initialize to an appropriate value
            target.LoadFile(pDirectory, pFileName);
            Assert.Inconclusive("A method that does not return a value cannot be verified.");
        }

        /// <summary>
        ///A test for LoadRecord
        ///</summary>
        [TestMethod()]
        [DeploymentItem("AmadeusLATAM.CDS.TurismoMASO_Reader.dll")]
        public void LoadRecordTest()
        {
            Reader_Accessor target = new Reader_Accessor(); // TODO: Initialize to an appropriate value
            target.LoadRecord();
            Assert.Inconclusive("A method that does not return a value cannot be verified.");
        }

        /// <summary>
        ///A test for ValidatePaxType
        ///</summary>
        [TestMethod()]
        [DeploymentItem("AmadeusLATAM.CDS.TurismoMASO_Reader.dll")]
        public void ValidatePaxTypeTest()
        {
            Reader_Accessor target = new Reader_Accessor(); // TODO: Initialize to an appropriate value
            string input = string.Empty; // TODO: Initialize to an appropriate value
            string expected = string.Empty; // TODO: Initialize to an appropriate value
            string actual;
            actual = target.ValidatePaxType(input);
            Assert.AreEqual(expected, actual);
            Assert.Inconclusive("Verify the correctness of this test method.");
        }
    }
}
