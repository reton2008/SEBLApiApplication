using CommonLibrary.Constants;
using LogInManagement.Model;
using LogInManagement.Repository.IRepository;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;


namespace LogInManagement.Repository
{
    public class LdapAdServerRepository : ILdapAdServerRepository
    {
        EncryptionDecryption encryptDecrypt = new EncryptionDecryption();
        //******************************************************************************************
        ///     Controller File : AccountController
        ///		Author          : Atikur Rahaman
        ///		Purpose         : Used for Account Related Controlling
        ///		Creation        : 09/07/2023
        ///		====================================================================================
        ///		Modification History
        ///		Author	 Date        Description of change
        ///		
        //******************************************************************************************

        private const string DisplayNameAttribute    = "DisplayName";          // Display Name
        private const string SAMAccountNameAttribute = "SAMAccountName";       // AD user Name  firstname.lastname
        private const string Fullname = "name";                                // Full Name
        private const string Email    = "mail";                                // Email Address
        private const string FirstName= "givenname";                           // First Name
        private const string LastName = "sn";                                  // Last Name
        private const string LoginName= "userPrincipalName";                   // Lgoin Name
        private const string DistinguishedName = "distinguishedName";          // DistinguishedName
        private const string PhoneNumber = "telephoneNumber";                  // Phone Number
        private const string MemberOf    = "memberOf";                         // Group Name
        private const string Designation = "title";                            // Job Title 
        private const string Department  = "department";                       // Department

        //*******************************************************************************************

        private readonly LdapConfig config;

        public LdapAdServerRepository(IOptions<LdapConfig> config)
        {
            this.config = config.Value;
        }

        //*******************************************************************************************
        /// Method Name          : LogIn
        /// Author               : Atikur Rahaman 
        /// Creation Date        : 09/07/2023
        /// Purpose              : LogIn using Active Directory (AD) 
        /// Modified By          :
        /// Modification Date    :
        /// Purpose              : 
        //*******************************************************************************************


        /********************************************************************************************************************/
        public async Task<ADUsers?> Login(string userName, string password)
        {
            try
            {
                using (DirectoryEntry entry = new DirectoryEntry(encryptDecrypt.Decryption(config.Path), userName, password))
                {
                    using (DirectorySearcher searcher = new DirectorySearcher(entry))
                    {
                        searcher.Filter = String.Format("({0}={1})", SAMAccountNameAttribute, userName);
                        searcher.PropertiesToLoad.Add(DisplayNameAttribute);
                        searcher.PropertiesToLoad.Add(SAMAccountNameAttribute);
                        searcher.PropertiesToLoad.Add(Fullname);
                        searcher.PropertiesToLoad.Add(Email);
                        searcher.PropertiesToLoad.Add(FirstName);
                        searcher.PropertiesToLoad.Add(LastName);
                        searcher.PropertiesToLoad.Add(LoginName);
                        searcher.PropertiesToLoad.Add(DistinguishedName);
                        searcher.PropertiesToLoad.Add(PhoneNumber);
                        searcher.PropertiesToLoad.Add(MemberOf);
                        searcher.PropertiesToLoad.Add(Designation);
                        searcher.PropertiesToLoad.Add(Department);
                        var result = searcher.FindOne();
                        if (result != null)
                        {
                            var displayName = result.Properties[DisplayNameAttribute];
                            var samAccountName = result.Properties[SAMAccountNameAttribute];
                            var fullname = result.Properties[Fullname];
                            var email = result.Properties[Email];
                            var firstName = result.Properties[FirstName];
                            var lastName = result.Properties[LastName];
                            var loginName = result.Properties[LoginName];
                            var distinguishedName = result.Properties[DistinguishedName];
                            var phoneNumber = result.Properties[PhoneNumber];
                            var memberOf = result.Properties[MemberOf];
                            var designation = result.Properties[Designation];
                            var department = result.Properties[Department];

                            return new ADUsers
                            {
                                DisplayName = displayName == null || displayName.Count <= 0 ? null : displayName[0].ToString(),
                                UserName = samAccountName == null || samAccountName.Count <= 0 ? null : samAccountName[0].ToString(),
                                Email = email == null || email.Count <= 0 ? null : email[0].ToString(),
                                FirstName = firstName == null || firstName.Count <= 0 ? null : firstName[0].ToString(),
                                LastName = lastName == null || lastName.Count <= 0 ? null : lastName[0].ToString(),
                                LogInName = loginName == null || loginName.Count <= 0 ? null : loginName[0].ToString(),
                                DistinguishedName = distinguishedName == null || distinguishedName.Count <= 0 ? null : distinguishedName[0].ToString(),
                                PhoneNumber = phoneNumber == null || phoneNumber.Count <= 0 ? null : phoneNumber[0].ToString(),
                                Designation = designation == null || designation.Count <= 0 ? null : designation[0].ToString(),
                                Department = department == null || department.Count <= 0 ? null : department[0].ToString()
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // if we get an error, it means we have a login failure.  
                // Log specific exception  
            }
            return null;
        }
        /********************************************************************************************************************/



        //*******************************************************************************************
        /// Method Name          : searchUserFromAd
        /// Author               : Atikur Rahaman 
        /// Creation Date        : 09/07/2023
        /// Purpose              : Search User From Active Directory (AD) 
        /// Modified By          :
        /// Modification Date    :
        /// Purpose              : 
        //*******************************************************************************************
        /********************************************************************************************************************/
        public async Task<ADUsers?> searchUserFromAd(string userName)
        {
            try
            {

                using (DirectoryEntry entry = new DirectoryEntry(encryptDecrypt.Decryption(config.Path)))
                {
                    using (DirectorySearcher searcher = new DirectorySearcher(entry))
                    {
                        searcher.Filter = String.Format("({0}={1})", SAMAccountNameAttribute, userName);
                        searcher.PropertiesToLoad.Add(DisplayNameAttribute);
                        searcher.PropertiesToLoad.Add(SAMAccountNameAttribute);
                        searcher.PropertiesToLoad.Add(Fullname);
                        searcher.PropertiesToLoad.Add(Email);
                        searcher.PropertiesToLoad.Add(FirstName);
                        searcher.PropertiesToLoad.Add(LastName);
                        searcher.PropertiesToLoad.Add(LoginName);
                        searcher.PropertiesToLoad.Add(DistinguishedName);
                        searcher.PropertiesToLoad.Add(PhoneNumber);
                        searcher.PropertiesToLoad.Add(MemberOf);
                        searcher.PropertiesToLoad.Add(Designation);
                        searcher.PropertiesToLoad.Add(Department);
                        var result = searcher.FindOne();
                        if (result != null)
                        {
                            var displayName = result.Properties[DisplayNameAttribute];
                            var samAccountName = result.Properties[SAMAccountNameAttribute];
                            var fullname = result.Properties[Fullname];
                            var email = result.Properties[Email];
                            var firstName = result.Properties[FirstName];
                            var lastName = result.Properties[LastName];
                            var loginName = result.Properties[LoginName];
                            var distinguishedName = result.Properties[DistinguishedName];
                            var phoneNumber = result.Properties[PhoneNumber];
                            var memberOf = result.Properties[MemberOf];
                            var designation = result.Properties[Designation];
                            var department = result.Properties[Department];

                            return new ADUsers
                            {
                                DisplayName = displayName == null || displayName.Count <= 0 ? null : displayName[0].ToString(),
                                UserName = samAccountName == null || samAccountName.Count <= 0 ? null : samAccountName[0].ToString(),
                                Email = email == null || email.Count <= 0 ? null : email[0].ToString(),
                                FirstName = firstName == null || firstName.Count <= 0 ? null : firstName[0].ToString(),
                                LastName = lastName == null || lastName.Count <= 0 ? null : lastName[0].ToString(),
                                LogInName = loginName == null || loginName.Count <= 0 ? null : loginName[0].ToString(),
                                DistinguishedName = distinguishedName == null || distinguishedName.Count <= 0 ? null : distinguishedName[0].ToString(),
                                PhoneNumber = phoneNumber == null || phoneNumber.Count <= 0 ? null : phoneNumber[0].ToString(),
                                Designation = designation == null || designation.Count <= 0 ? null : designation[0].ToString(),
                                Department = department == null || department.Count <= 0 ? null : department[0].ToString()
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // if we get an error, it means we have a login failure.  
                // Log specific exception  
            }
            return null;
        }
        /********************************************************************************************************************/
    }
}
