using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BusinessLayer
{
   public class clsTestType
    {
        public int TestTypeID { get; set; }
        public string TestTypeTitle { get; set; }

        public string TestTypeDescription { get; set; }
        public decimal TestTypeFees { get; set; }
        public enum enTestType { VisionTest = 1, WrittenTheoryTest = 2, PracticalStreetTest = 3 ,AllTestPassed=4};
        private clsTestType(int testTypeID, string testTypeTitle, string testTypeDescription, decimal testTypeFees)
        {
            TestTypeID = testTypeID;
            TestTypeTitle = testTypeTitle;
            TestTypeDescription = testTypeDescription;
            TestTypeFees = testTypeFees;
        }
        public clsTestType()
        {
            TestTypeID = -1;
            TestTypeTitle = string.Empty;
            TestTypeDescription = string.Empty;
            TestTypeFees = 0.0m;


        }
        public static DataTable GetAllTestType()
        {
            return DVLD_DataAccessLayer.clsTestTypeDataAccess.GetAllTestType();

        }
        public static clsTestType Find(int testTypeID)
        {
            string testTypeTitle = string.Empty;
            string testTypeDescription = string.Empty;
            decimal testTypeFees = 0.0m;

            if (DVLD_DataAccessLayer.clsTestTypeDataAccess.Find(testTypeID, ref testTypeTitle, ref testTypeDescription, ref testTypeFees))
            {
                return new clsTestType(testTypeID, testTypeTitle, testTypeDescription, testTypeFees);
             
            }
            else
            {
                return null;
            }
        }
        public bool UpdateTestType()
        {
            return clsTestTypeDataAccess.UpdateTestType(this.TestTypeID, this.TestTypeTitle, this.TestTypeDescription, this.TestTypeFees);


        }
        public static enTestType GetTypeTest(byte TestPassed)
        {
            switch (TestPassed) {

                case 0:
                    return enTestType.VisionTest;//VisionTest
                case 1:
                    return enTestType.WrittenTheoryTest;//WrittenTheoryTest
                case 2:
                    return enTestType.PracticalStreetTest;//PracticalStreetTest
                default:
                    return enTestType.AllTestPassed;





            }
        }
        public bool Save()
        {
            return UpdateTestType();
        }
    }
}
