using DVLD_DataAccessLayer;
namespace DVLD_BusinessLayer
{
    public class clsTest
    {
        public int TestID { get; set; }
        public int TestAppointmentID { get; set; }
        public byte TestResult { get; set; }
        public string Notes { get; set; }

        public int CreatedByUserID { get; set; }
        public clsTest()
        {
            TestID = 0;
            TestAppointmentID = 0;
            TestResult = 0;
            Notes = string.Empty;
           
            CreatedByUserID = 0;
        }
        private clsTest(int testID, int testAppointmentID, byte testResult, string notes, int createdByUserID)
        {
            TestID = testID;
            TestAppointmentID = testAppointmentID;
            TestResult = testResult;
            Notes = notes;
  
            CreatedByUserID = createdByUserID;
        }
        private bool _AddNewTest()
        {
            this.TestID = clsTestsDataAccess.AddNewTest(this.TestAppointmentID, this.TestResult, this.CreatedByUserID, this.Notes);
            return (this.TestID > 0);
        }
        public static bool TestsPassed(int LDLAID,ref byte TestPassed)
        {
            return clsTestsDataAccess.TestsPassed(LDLAID, ref TestPassed);


        }
        public static bool DeleteTestByLocalDrivingLicenseApplicationID(int LDLID)
        {
            return clsTestsDataAccess.DeleteTestsByLocalDrivingLicenseApplicationID(LDLID);
        }
        public static bool IsTestExistByLDLA(int LDLA)
        {
            return clsTestsDataAccess.IsTestExistByLDLA(LDLA);

        }
        public static bool IsPassed(int LDlaID, int TestTypeID)
        {
            return clsTestsDataAccess.IsTestPassed(LDlaID, TestTypeID);
        }
        public bool Save()
        {
            return _AddNewTest();
        }
  
        }
}
