# USER ACCEPTANCE TEST (UAT) SPECIFICATION
# Barangay Maly Information Management System
**Test Period:** September 16, 2026 – December 7, 2026  
**Prepared by:** QA / Testing Team  
**Document Status:** Final Consolidated (Deduplicated & Module-Grouped — 36 Test Cases)  

---

| TEST CASE ID | DATE | DESCRIPTION | FUNCTIONALITY |
|---|---|---|---|
| TC_01 | 9/28/2026 | User Login and Role-Based Access Routing | Authentication / Login Credential |

| S# | PRE REQUISITE | S# | TEST DATA |
|---|---|---|---|
| 1 | Open Barangay Maly Information Management System | 1 | Valid Super Admin: UnameTxtBox = "superadmin", PassTxtbox = "Admin@2026" |
| 2 | System displays the Login Form UI (LogInForm) | 2 | Valid Admin Role: UnameTxtBox = "admin01", PassTxtbox = "Admin@2026" |
| 3 | Ensure MySQL/XAMPP database service is running | 3 | Invalid UN: UnameTxtBox = "wronguser", PassTxtbox = "Admin@2026" |
|  |  | 4 | Invalid PW: UnameTxtBox = "superadmin", PassTxtbox = "wrongpass" |
|  |  | 5 | Inactive account: UnameTxtBox = "archiveduser", PassTxtbox = "Test@1234" |
|  |  | 6 | Blank fields: leave UnameTxtBox and PassTxtbox empty |
|  |  | 7 | Password visibility toggle: SeePassBtn clicked |
|  |  | 8 | Server Settings Shortcut: Ctrl+Shift+D on LogInForm -> ServerConfig_Form (Server IP/Host, Port, Database, MySQL User/Pass + Super Admin Verification) |

| TEST CASE SCENARIO: | TC_01_TCS_01 - Valid Username and Password (Super Admin) |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Type UnameTxtBox = "superadmin", PassTxtbox = "Admin@2026" | Fields accept the entered credentials; password displays masked asterisks | Fields accepted the entered credentials; password displayed masked asterisks | Passed |
| 2 | Click LogInBtn ("Login") button | Message dialog appears stating "Welcome, superadmin!" | Message dialog appeared stating "Welcome, superadmin!" | Passed |
| 3 | Click "OK" on dialog | System redirects to Dashboard Layout with full Super Admin navigation menu (Dashboard, Residents, Households, Ayuda, Officials, Accounts, Reports, Audit, Database) | System redirected to Dashboard Layout with full Super Admin navigation menu visible | Passed |
| 4 | Verify audit trail entry | An entry in audittrail table is created with Action = "LOGIN SUCCESS" and Username = "superadmin" | An entry in audittrail table was created with Action = "LOGIN SUCCESS" and Username = "superadmin" | Passed |

| TEST CASE SCENARIO: | TC_01_TCS_02 - Valid Username and Password (Admin Role) |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Type UnameTxtBox = "admin01", PassTxtbox = "Admin@2026" | Fields accept entered credentials; password text is masked | Fields accepted entered credentials; password text was masked | Passed |
| 2 | Click LogInBtn ("Login") button | Welcome dialog appears stating "Welcome, admin01!" | Welcome dialog appeared stating "Welcome, admin01!" | Passed |
| 3 | Click "OK" | System redirects to Dashboard Layout; navigation menu shows only forms granted to Admin permissions; Ayuda Add button is hidden/restricted | System redirected to Dashboard Layout; navigation menu showed only forms granted to Admin permissions | Passed |
| 4 | Verify audit trail | Audit entry created with Action = "LOGIN SUCCESS" and Username = "admin01" | Audit entry created with Action = "LOGIN SUCCESS" and Username = "admin01" | Passed |

| TEST CASE SCENARIO: | TC_01_TCS_03 - Invalid Username (Account Does Not Exist) |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Type UnameTxtBox = "wronguser", PassTxtbox = "Admin@2026" | Fields accept the entered text | Fields accepted the entered text | Passed |
| 2 | Click LogInBtn ("Login") button | Error dialog appears stating "Invalid username or password." | Error dialog appeared stating "Invalid username or password." | Passed |
| 3 | Click "OK" | System remains on Login Form with fields cleared and reset | System remained on Login Form with fields cleared and reset | Passed |
| 4 | Verify audit trail | Audit entry created with Action = "LOGIN FAILED" and reason "Invalid credentials" | Audit entry created with Action = "LOGIN FAILED" and reason "Invalid credentials" | Passed |

| TEST CASE SCENARIO: | TC_01_TCS_04 - Correct Username but Wrong Password |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Type UnameTxtBox = "superadmin", PassTxtbox = "wrongpass" | Fields accept the entered text | Fields accepted the entered text | Passed |
| 2 | Click LogInBtn ("Login") button | Error dialog appears stating "Invalid username or password." | Error dialog appeared stating "Invalid username or password." | Passed |
| 3 | Click "OK" | System remains on Login Form; password field is cleared and receives focus | System remained on Login Form; password field was cleared and received focus | Passed |
| 4 | Verify audit trail | Audit entry created with Action = "LOGIN FAILED" and reason "Invalid password" | Audit entry created with Action = "LOGIN FAILED" and reason "Invalid password" | Passed |

| TEST CASE SCENARIO: | TC_01_TCS_05 - Blank Username and Password Validation |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Leave both UnameTxtBox and PassTxtbox empty | Fields remain completely empty | Fields remained completely empty | Passed |
| 2 | Click LogInBtn ("Login") button | Error dialog appears stating "Please enter your username." | Error dialog appeared stating "Please enter your username." | Passed |
| 3 | Click "OK" | System remains on Login Form; UnameTxtBox receives input focus | System remained on Login Form; UnameTxtBox received input focus | Passed |
| 4 | Type UnameTxtBox = "superadmin" but leave PassTxtbox empty; click LogInBtn | Error dialog appears stating "Please enter your password." | Error dialog appeared stating "Please enter your password." | Passed |

| TEST CASE SCENARIO: | TC_01_TCS_06 - Inactive / Archived Account Login Attempt |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Type UnameTxtBox = "archiveduser" (IsActive = 0), PassTxtbox = "Test@1234" | Fields accept entered credentials | Fields accepted entered credentials | Passed |
| 2 | Click LogInBtn ("Login") button | Error dialog appears stating "Your account is inactive. Please contact the administrator." | Error dialog appeared stating "Your account is inactive. Please contact the administrator." | Passed |
| 3 | Click "OK" | System remains on Login Form; login attempt is rejected | System remained on Login Form; login attempt was rejected | Passed |
| 4 | Verify audit trail | Audit entry created with Action = "LOGIN FAILED" and reason "Account inactive" | Audit entry created with Action = "LOGIN FAILED" and reason "Account inactive" | Passed |

| TEST CASE SCENARIO: | TC_01_TCS_07 - Password Visibility Toggle and Navigation to ForgetPass |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Type PassTxtbox = "Admin@2026" | Password characters are masked with bullet/asterisk characters | Password characters were masked with bullet/asterisk characters | Passed |
| 2 | Click SeePassBtn (Eye icon) | Password text unmasks and displays in plain readable text | Password text unmasked and displayed in plain readable text | Passed |
| 3 | Click SeePassBtn again | Password text re-masks into asterisks | Password text re-masked into asterisks | Passed |
| 4 | Click ForgetBtn ("Forgot Password?") | System opens the ForgetPass form modal and hides or minimizes LogInForm | System opened the ForgetPass form modal and hid LogInForm | Passed |

| TEST CASE SCENARIO: | TC_01_TCS_08 - Super Admin-Protected Database Server Configuration (Ctrl+Shift+D and Encrypted dbconfig.dat) |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Press Ctrl+Shift+D while on LogInForm | ServerConfig_Form modal opens displaying current connection fields (defaulting to localhost:3306 / barangay_maly when dbconfig.dat is absent) and Super Admin Authorization fields | ServerConfig_Form opened cleanly with current settings and Super Admin Authorization section | Passed |
| 2 | Enter Server LAN IP (e.g. 192.168.1.100), Port = 3306, Database = "barangay_maly", MySQL User/Pass, then click "Test Connection" | DbConfigManager.TestConnection connects to target MySQL server offline over LAN, verifies UserAccounts table, and shows 'Connection to ... succeeded!' | Test Connection succeeded against target server and verified UserAccounts schema | Passed |
| 3 | Enter a standard Admin username/password in Super Admin Authorization and click 'Verify & Save' | DbConfigManager.VerifySuperAdminOnTarget rejects non-Super Admin with "Access Denied: Only an active Super Admin account can save server settings."; existing dbconfig.dat remains untouched | Regular Admin account was blocked from saving server settings; existing configuration stayed intact | Passed |
| 4 | Enter an active Super Admin username/password and click 'Verify & Save' | Credentials verify against target server; DbConfigManager.SaveConfig writes AES-256-CBC encrypted dbconfig.dat (no plain-text password) and logs 'UPDATE SERVER CONFIG' in audittrail | Encrypted dbconfig.dat saved and audit trail recorded UPDATE SERVER CONFIG | Passed |

---

| TEST CASE ID | DATE | DESCRIPTION | FUNCTIONALITY |
|---|---|---|---|
| TC_02 | 9/28/2026 | Password Reset via Security Key Verification | Password Recovery / Account Security |

| S# | PRE REQUISITE | S# | TEST DATA |
|---|---|---|---|
| 1 | User is on the ForgetPass form (accessed via Forgot Password? on LogInForm) | 1 | Search User: txtUsername = "admin01" |
| 2 | Target user account exists in the database with assigned Security Key | 2 | Non-existent User: txtUsername = "unknown_user_999" |
| 3 | Super Admin Master Key is known for master override testing | 3 | Valid Account Security Key: txtSecurityKey = "SEC-ADMIN01-9876" |
|  |  | 4 | Super Admin Master Key: txtSecurityKey = "MASTER_SEC_KEY_2026" |
|  |  | 5 | Invalid Security Key: txtSecurityKey = "WRONG_KEY_0000" |
|  |  | 6 | Valid New Password: txtNewPass = "NewSecure#2026", txtConfirmPass = "NewSecure#2026" |
|  |  | 7 | Short Password: txtNewPass = "abc", txtConfirmPass = "abc" |
|  |  | 8 | Mismatched Password: txtNewPass = "NewSecure#2026", txtConfirmPass = "Mismatch#9999" |

| TEST CASE SCENARIO: | TC_02_TCS_01 - Blank or Non-Existent Username Search |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Leave txtUsername blank and click btnSearch | Error dialog appears stating "Please enter a username to search." | Error dialog appeared stating "Please enter a username to search." | Passed |
| 2 | Enter txtUsername = "unknown_user_999" and click btnSearch | Error dialog appears stating "Username not found." | Error dialog appeared stating "Username not found." | Passed |
| 3 | Observe control states | Security key input (txtSecurityKey) and password fields remain disabled/locked | Security key input and password fields remained disabled/locked | Passed |

| TEST CASE SCENARIO: | TC_02_TCS_02 - Valid Username Search and Account Key Verification |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtUsername = "admin01" and click btnSearch | System locates account; prompt appears: 'Please enter your Account Unique Security Key (or Super Admin Master Key):' | System located account; prompt appeared requesting Account Unique Security Key | Passed |
| 2 | txtSecurityKey field is enabled | Field is unlocked and ready for key input | Field was unlocked and ready for key input | Passed |
| 3 | Enter invalid key txtSecurityKey = "WRONG_KEY_0000" and click btnVerifyKey | Error dialog appears stating "Invalid Security Key for this account. Access denied." | Error dialog appeared stating "Invalid Security Key for this account. Access denied." | Passed |
| 4 | Enter valid key txtSecurityKey = "SEC-ADMIN01-9876" and click btnVerifyKey | Dialog appears stating "User identity verified successfully. You may now reset your password." | Dialog appeared stating "User identity verified successfully. You may now reset your password." | Passed |
| 5 | Observe password reset fields | txtNewPass and txtConfirmPass become enabled; focus shifts to txtNewPass | txtNewPass and txtConfirmPass became enabled; focus shifted to txtNewPass | Passed |

| TEST CASE SCENARIO: | TC_02_TCS_03 - Super Admin Master Key Override Verification |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtUsername = "admin01" and click btnSearch | Account is located and security key input is enabled | Account was located and security key input was enabled | Passed |
| 2 | Enter master key txtSecurityKey = "MASTER_SEC_KEY_2026" and click btnVerifyKey | Dialog appears stating "User identity verified successfully. You may now reset your password." | Dialog appeared stating "User identity verified successfully. You may now reset your password." | Passed |
| 3 | Verify reset fields unlock | System unlocks password reset panel allowing master key password override | System unlocked password reset panel allowing master key password override | Passed |

| TEST CASE SCENARIO: | TC_02_TCS_04 - Password Validation Constraints (Length and Mismatch) |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtNewPass = "abc", txtConfirmPass = "abc" and click btnResetPass | Error dialog appears stating "Password must be at least 8 characters long." | Error dialog appeared stating "Password must be at least 8 characters long." | Passed |
| 2 | Enter txtNewPass = "NewSecure#2026", txtConfirmPass = "Mismatch#9999" and click btnResetPass | Error dialog appears stating "Passwords do not match." | Error dialog appeared stating "Passwords do not match." | Passed |
| 3 | Click SeePassBtn and SeePassBtn2 | Both password boxes toggle between masked asterisks and readable plain text | Both password boxes toggled between masked asterisks and readable plain text | Passed |

| TEST CASE SCENARIO: | TC_02_TCS_05 - Successful Password Reset and Redirection |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtNewPass = "NewSecure#2026", txtConfirmPass = "NewSecure#2026" | Fields accept matching valid new passwords | Fields accepted matching valid new passwords | Passed |
| 2 | Click btnResetPass button | Success dialog appears stating "Password updated successfully." | Success dialog appeared stating "Password updated successfully." | Passed |
| 3 | Click "OK" | ForgetPass closes; system redirects back to LogInForm; user can now login with new password | ForgetPass closed; system redirected back to LogInForm; verified new password | Passed |
| 4 | Verify audit trail | Audit entry created with Action = "PASSWORD RESET" and Username = "admin01" | Audit entry created with Action = "PASSWORD RESET" and Username = "admin01" | Passed |

---

| TEST CASE ID | DATE | DESCRIPTION | FUNCTIONALITY |
|---|---|---|---|
| TC_03 | 9/28/2026 | Dashboard Statistics, Carousel Navigation, and Sidebar Form Routing | Dashboard Analytics & Navigation Control |

| S# | PRE REQUISITE | S# | TEST DATA |
|---|---|---|---|
| 1 | User is logged into the application (Super Admin and Admin accounts) | 1 | Current User Session: Super Admin (superadmin) / Admin (admin01) |
| 2 | System database contains active residents, households, and registered officials | 2 | Sidebar Navigation Buttons: btnDashboard, btnResidents, btnHouseholds, btnAyuda, btnBarangayInfo, btnAccounts, btnReports, btnAudit, btnDatabase, btnLogout |
|  |  | 3 | Carousel Navigation Buttons: NextBtn, LeftButtonPB |
|  |  | 4 | Official PictureBoxes: ChairmanPic, BrgyKagawad1Pic - 11Pic, SkChairmanPic, SkKagawad1Pic - 8Pic |
|  |  | 5 | User Settings Button: btnUserSettings |
|  |  | 6 | Rapid Sidebar Click Stress Test: Rapid consecutive clicks across DashboardBtn, ResidentBtn, BtnHousehold, BtnAyudaProgram, BtnAudit |

| TEST CASE SCENARIO: | TC_03_TCS_01 - Live Statistics Cards Loading on Initial Launch |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Log in as Super Admin and view Dashboard_Layout (Dashboard1_Form) | Dashboard loads with real-time statistics cards: Total Residents, Total Households, Total Males, Total Females, Senior Citizens | Dashboard loaded with real-time statistics cards matching actual database record counts | Passed |
| 2 | Verify database count synchronization | Card numbers match SELECT COUNT(*) from residents and household tables exactly | Card numbers matched SELECT COUNT(*) from residents and household tables exactly | Passed |
| 3 | Observe Barangay Captain portrait in ChairmanPic | ChairmanPic loads official photo from barangayofficials database or default placeholder | ChairmanPic loaded official photo from barangayofficials database | Passed |

| TEST CASE SCENARIO: | TC_03_TCS_02 - Officials Carousel Navigation (Barangay Officials to SK Officials) |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Click NextBtn on Dashboard1_Form carousel | Screen transitions to Dashboard2_Form displaying Sangguniang Kabataan (SK) Officials directory | Screen transitioned to Dashboard2_Form displaying SK Officials directory | Passed |
| 2 | Observe SK Chairman and Kagawad PictureBoxes | SkChairmanPic and SkKagawad1Pic through SkKagawad8Pic display respective youth officials' photos and names | SkChairmanPic and SkKagawad1Pic through SkKagawad8Pic displayed respective youth officials' photos and names | Passed |
| 3 | Click LeftButtonPB on Dashboard2_Form | Carousel transitions backward to Dashboard1_Form displaying Barangay Officials | Carousel transitioned backward to Dashboard1_Form displaying Barangay Officials | Passed |

| TEST CASE SCENARIO: | TC_03_TCS_03 - Demographics Charts Tab Navigation (Dashboard3_Form) |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Click NextBtn from Dashboard2_Form to navigate to Dashboard3_Form | Dashboard3_Form loads showing population demographic visual charts (Age brackets, Gender ratio, Purok distribution) | Dashboard3_Form loaded showing population demographic visual charts | Passed |
| 2 | Hover over chart segments | Data tooltips display exact resident count values per demographic segment | Data tooltips displayed exact resident count values per demographic segment | Passed |

| TEST CASE SCENARIO: | TC_03_TCS_04 - Sidebar Menu Routing to Main System Modules |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Click btnResidents on sidebar | ResidentMain_Form is loaded into MainContentPanel; header title updates to 'Resident Management' | ResidentMain_Form was loaded into MainContentPanel; header title updated | Passed |
| 2 | Click btnHouseholds on sidebar | HouseholdMain_Form is loaded into MainContentPanel; header updates to 'Household Management' | HouseholdMain_Form was loaded into MainContentPanel; header updates to 'Household Management' | Passed |
| 3 | Click btnAyuda on sidebar | AyudaMain_Form is loaded into MainContentPanel; header updates to 'Ayuda Management' | AyudaMain_Form was loaded into MainContentPanel; header updates to 'Ayuda Management' | Passed |
| 4 | Click btnBarangayInfo on sidebar | BrgyInfoAdding_Form / Officials hub is loaded into MainContentPanel | BrgyInfoAdding_Form was loaded into MainContentPanel | Passed |
| 5 | Click btnReports, btnAudit, btnDatabase sequentially | ReportsMain_Form, Audit_Form, and DatabaseBackupMain_Form load without errors | ReportsMain_Form, Audit_Form, and DatabaseBackupMain_Form loaded without errors | Passed |

| TEST CASE SCENARIO: | TC_03_TCS_05 - Role-Based Access Enforcement on Sidebar for Regular Admin |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Log in as admin01 (Regular Admin role) | Dashboard loads with admin permissions; sensitive controls are evaluated | Dashboard loaded with admin permissions; sensitive controls were evaluated | Passed |
| 2 | Attempt to access Ayuda Add form or restricted accounts module | System restricts access or displays: 'Access Denied: Admin accounts do not have access to Ayuda Add Form.' | System restricted access and displayed access restriction notification | Passed |
| 3 | Click btnUserSettings in top header | ManageUserAccount_Form modal opens pre-populated with admin01's account details | ManageUserAccount_Form modal opened pre-populated with admin01's account details | Passed |

| TEST CASE SCENARIO: | TC_03_TCS_06 - Sidebar Logout Confirmation Dialog |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Click btnLogout button on sidebar | Confirmation message dialog appears: 'Are you sure you want to logout?' with Yes/No buttons | Confirmation message dialog appeared: 'Are you sure you want to logout?' | Passed |
| 2 | Click 'No' | Logout is cancelled; user remains on current Dashboard screen | Logout was cancelled; user remained on current Dashboard screen | Passed |
| 3 | Click btnLogout button again and click 'Yes' | User session is cleared, audit trail logs Action = 'LOGOUT SUCCESS', and system redirects to LogInForm | User session was cleared, audit log created, redirected to LogInForm | Passed |

| TEST CASE SCENARIO: | TC_03_TCS_07 - Rapid Sidebar Navigation Click Protection and DataGridView Disposal Safety |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Rapidly click multiple sidebar buttons (ResidentBtn, BtnHousehold, BtnAyudaProgram, BtnAudit) in quick succession before each form finishes loading | Dashboard_Layout.LoadContentPanel enforces the isFormLoading re-entrancy lock so overlapping rapid clicks are safely ignored and disposed without tearing down an actively loading form | Dashboard_Layout.LoadContentPanel enforced isFormLoading and safely ignored overlapping rapid clicks without crashing | Passed |
| 2 | Observe form rendering and DataGridView styling (DataGridViewHelper.ApplyStandardStyling, AddTextColumn, AddButtonColumn) | Null and disposal guards (dgv Is Nothing OrElse dgv.IsDisposed OrElse dgv.Disposing) prevent System.NullReferenceException ("Error loading form: Object reference not set to an instance of an object."); the active form loads cleanly | Null and disposal guards prevented NullReferenceException; the active form and DataGridView loaded cleanly | Passed |
| 3 | Click normally between ResidentBtn and BtnHousehold after rapid clicking | Navigation continues smoothly with full grid styling and responsive layouts intact | Navigation continued smoothly with full grid styling and responsive layouts intact | Passed |

---

| TEST CASE ID | DATE | DESCRIPTION | FUNCTIONALITY |
|---|---|---|---|
| TC_04 | 9/28/2026 | Add and Edit Resident Records with Demographics and Categories | Resident Registration & Profile Management |

| S# | PRE REQUISITE | S# | TEST DATA |
|---|---|---|---|
| 1 | Log in as Super Admin or authorized staff | 1 | Valid Full Resident Profile: txtFname = "Juan", txtMname = "Santos", txtLname = "Dela Cruz", txtSuffix = "Jr.", DTPDateofBirth = "01/15/1990", txtPlaceofBirth = "Caloocan City", cbSex = "Male", cbCivilStatus = "Single", txtReligion = "Roman Catholic", txtCitezenship = "Filipino", txtOccupation = "Electrician", txtContactNum = "09171234567", txtEmailAddress = "juan.delacruz@email.com", cbHouseholdNum = "HH-001", CbEducationLevel = "College", CbEducationalStatus = "Graduate", CbYes = Checked (Voter = Yes), CategoriesCLB = ["Voter"], txtAdditionalInfo = "Head of family, registered resident" |
| 2 | Navigate to Resident Management -> Add Resident (ResidentAdding_Form) | 2 | Senior Citizen Profile: DTPDateofBirth = "01/15/1960" (Age >= 60) |
| 3 | At least one Household exists in the database (e.g. HH-001) | 3 | Missing First Name: txtFname = "" (leave blank) |
| 4 | Note: ResidentAdding_Form does NOT contain a photo upload PictureBox | 4 | Missing Last Name: txtLname = "" (leave blank) |
|  |  | 5 | Missing Sex: cbSex unselected (SelectedIndex = -1) |
|  |  | 6 | Missing Household: cbHouseholdNum unselected (SelectedIndex = -1) |
|  |  | 7 | Update Resident Profile: txtOccupation = "Master Electrician", txtContactNum = "09189998877" |

| TEST CASE SCENARIO: | TC_04_TCS_01 - Valid Full-Profile Resident Registration |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtFname = "Juan", txtMname = "Santos", txtLname = "Dela Cruz", txtSuffix = "Jr.", DTPDateofBirth = "01/15/1990", txtPlaceofBirth = "Caloocan City", cbSex = "Male", cbCivilStatus = "Single", txtReligion = "Roman Catholic", txtCitezenship = "Filipino", txtOccupation = "Electrician", txtContactNum = "09171234567", txtEmailAddress = "juan.delacruz@email.com", CbEducationLevel = "College", CbEducationalStatus = "Graduate", CbYes = Checked, txtAdditionalInfo = "Head of family, registered resident" | All form controls accept entered text and selections | All form controls accepted entered text and selections | Passed |
| 2 | Select cbHouseholdNum = "HH-001" | Household address auto-populates in txtAddressInfo as 'Blk 1 Lot 2 Maly Road, Barangay Maly' | Household address auto-populated in txtAddressInfo as 'Blk 1 Lot 2 Maly Road, Barangay Maly' | Passed |
| 3 | Check "Voter" in CategoriesCLB checklist | CategoriesCLB reflects checked state for Voter | CategoriesCLB reflected checked state for Voter | Passed |
| 4 | Click BtnAddResident ("Add Resident") button | Message dialog appears stating "Resident added successfully." | Message dialog appeared stating "Resident added successfully." | Passed |
| 5 | Click "OK" | Form resets and clears all input controls; new resident appears at top of dgvResidents in LIFO order | Form reset and cleared all input controls; resident appeared at top of dgvResidents in LIFO order | Passed |
| 6 | Verify audit trail | Entry in audittrail created with Action = "ADD RESIDENT" and Name = "Juan Dela Cruz" | Entry in audittrail created with Action = "ADD RESIDENT" and Name = "Juan Dela Cruz" | Passed |

| TEST CASE SCENARIO: | TC_04_TCS_02 - Automatic Senior Citizen Category Assignment (Age >= 60) |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Set DTPDateofBirth = "01/15/1960" (Age = 66 as of current year) with valid profile data | System date picker calculates age >= 60 | System date picker calculated age >= 60 | Passed |
| 2 | Click BtnAddResident button | Resident is saved; system automatically links Senior Citizen category in residentcategory table; dialog states "Resident added successfully." | Resident was saved with Senior Citizen category linked automatically; dialog appeared stating "Resident added successfully." | Passed |
| 3 | Verify resident in ResidentMain_Form category filter | Selecting "Senior Citizen" filter displays the newly added resident | Selecting "Senior Citizen" filter displayed the newly added resident | Passed |

| TEST CASE SCENARIO: | TC_04_TCS_03 - Missing First Name Validation |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Leave txtFname empty; fill txtLname = "Dela Cruz", cbSex = "Male", cbHouseholdNum = "HH-001" | Form accepts partial data; txtFname remains blank | Form accepts partial data; txtFname remained blank | Passed |
| 2 | Click BtnAddResident button | Error dialog appears stating "First name is required." | Error dialog appeared stating "First name is required." | Passed |
| 3 | Click "OK" | System remains on ResidentAdding_Form with entered data preserved; form does not clear | System remained on ResidentAdding_Form with entered data preserved | Passed |

| TEST CASE SCENARIO: | TC_04_TCS_04 - Missing Last Name Validation |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtFname = "Juan", leave txtLname empty; fill cbSex = "Male", cbHouseholdNum = "HH-001" | Form accepts partial data; txtLname remains blank | Form accepts partial data; txtLname remained blank | Passed |
| 2 | Click BtnAddResident button | Error dialog appears stating "Last name is required." | Error dialog appeared stating "Last name is required." | Passed |
| 3 | Click "OK" | System remains on form with inputs preserved | System remained on form with inputs preserved | Passed |

| TEST CASE SCENARIO: | TC_04_TCS_05 - Missing Sex Field Validation |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtFname = "Juan", txtLname = "Dela Cruz", leave cbSex unselected (SelectedIndex = -1) | Form accepts text inputs; cbSex is unselected | Form accepts text inputs; cbSex was unselected | Passed |
| 2 | Click BtnAddResident button | Error dialog appears stating "Sex is required." | Error dialog appeared stating "Sex is required." | Passed |
| 3 | Click "OK" | Form focus shifts to cbSex without data loss | Form focus shifted to cbSex without data loss | Passed |

| TEST CASE SCENARIO: | TC_04_TCS_06 - Missing Household Selection Validation |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter valid resident details but leave cbHouseholdNum unselected (SelectedIndex = -1) | cbHouseholdNum has no selection; txtAddressInfo is empty | cbHouseholdNum had no selection; txtAddressInfo was empty | Passed |
| 2 | Click BtnAddResident button | Error dialog appears stating "Please select a valid household." | Error dialog appeared stating "Please select a valid household." | Passed |
| 3 | Click "OK" | System prompts user to select an existing household before proceeding | System prompted user to select an existing household before proceeding | Passed |

| TEST CASE SCENARIO: | TC_04_TCS_07 - Edit Existing Resident Profile Data |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Open ResidentAdding_Form in Edit Mode for resident Juan Dela Cruz | Form loads all resident profile fields; button displays 'Update Resident' | Form loaded all resident profile fields; button displayed 'Update Resident' | Passed |
| 2 | Modify txtOccupation = "Master Electrician" and txtContactNum = "09189998877" | Fields accept modified values | Fields accepted modified values | Passed |
| 3 | Click BtnAddResident ('Update Resident') button | Success dialog appears stating "Resident updated successfully." | Success dialog appeared stating "Resident updated successfully." | Passed |
| 4 | Click "OK" | ResidentMain_Form grid refreshes displaying updated occupation and contact number; audit trail records 'UPDATE RESIDENT' | Grid refreshed displaying updated occupation and contact number; audit trail recorded 'UPDATE RESIDENT' | Passed |

| TEST CASE SCENARIO: | TC_04_TCS_08 - Cancel Resident Entry via BtnCancel |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter partial text in fields and click BtnCancel | Form prompts confirmation or closes modal without saving dirty data to database | Form closed modal without saving dirty data to database | Passed |
| 2 | Verify database state | No new record is inserted into residents table | No new record was inserted into residents table | Passed |

---

| TEST CASE ID | DATE | DESCRIPTION | FUNCTIONALITY |
|---|---|---|---|
| TC_05 | 9/28/2026 | View, Search, Filter, and Archive Resident Records | Resident List Management |

| S# | PRE REQUISITE | S# | TEST DATA |
|---|---|---|---|
| 1 | User is logged into the system | 1 | Search Query: txtSearch = "Juan" |
| 2 | Navigate to ResidentMain_Form from sidebar | 2 | Search Query (Zero Results): txtSearch = "XYZNOTEXIST999" |
| 3 | Resident records exist in the database (including active residents and multiple categories) | 3 | Category Filter: cbFilterCategory = "Senior Citizen" |
|  |  | 4 | Category Filter (All): cbFilterCategory = "All" |
|  |  | 5 | Archive Target: select resident "Juan Dela Cruz" |
|  |  | 6 | Import Button: BtnImportResidents ("Import Residents") |

| TEST CASE SCENARIO: | TC_05_TCS_01 - Resident Grid Loads in LIFO Order |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Open ResidentMain_Form | dgvResidents loads all active residents | dgvResidents loaded all active residents | Passed |
| 2 | Verify display ordering | The most recently registered resident appears at the top (Row 1) in LIFO order | The most recently registered resident appeared at the top in LIFO order | Passed |

| TEST CASE SCENARIO: | TC_05_TCS_02 - Search Resident by First or Last Name |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Type "Juan" into txtSearch box and click btnSearch | Search input accepts keyword | Search input accepted keyword | Passed |
| 2 | Observe dgvResidents rows | Grid filters to show only residents whose first, middle, or last name contains 'Juan' | Grid filtered to show only residents matching keyword | Passed |
| 3 | Clear txtSearch and click btnSearch | Grid reloads complete list of active residents | Grid reloaded complete list of active residents | Passed |

| TEST CASE SCENARIO: | TC_05_TCS_03 - Search with Non-Existent Resident Name |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Type "XYZNOTEXIST999" into txtSearch and click btnSearch | Grid displays zero rows; no exception or crash occurs | Grid displayed zero rows without exception | Passed |

| TEST CASE SCENARIO: | TC_05_TCS_04 - Filter Resident List by Category Dropdown |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Select cbFilterCategory = "Senior Citizen" | Grid refreshes to show only residents tagged with Senior Citizen category | Grid refreshed to show only Senior Citizen residents | Passed |
| 2 | Select cbFilterCategory = "All" | Grid resets to display all active residents regardless of category | Grid reset to display all active residents | Passed |

| TEST CASE SCENARIO: | TC_05_TCS_05 - Action Column 'Edit' Navigation |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Click the 'Edit' button in the Action column for a resident row | ResidentAdding_Form opens in Edit Mode populated with selected resident's details | ResidentAdding_Form opened in Edit Mode populated with selected resident's details | Passed |

| TEST CASE SCENARIO: | TC_05_TCS_06 - Archive Resident Record with Confirmation |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Click 'Archive' button in Action column for resident 'Juan Dela Cruz' | Confirmation dialog appears: 'Archive Juan Dela Cruz? This action cannot be undone.' with Yes/No buttons | Confirmation dialog appeared: 'Archive Juan Dela Cruz? This action cannot be undone.' | Passed |
| 2 | Click 'No' | Archiving is aborted; resident remains active in dgvResidents | Archiving was aborted; resident remained active in dgvResidents | Passed |
| 3 | Click 'Archive' again and click 'Yes' | Dialog appears stating "Resident archived successfully."; resident is removed from active dgvResidents; audit trail logs Action = "ARCHIVE RESIDENT" | Dialog appeared stating "Resident archived successfully."; resident was removed from active grid; audit trail logged | Passed |

| TEST CASE SCENARIO: | TC_05_TCS_07 - Navigate to Bulk Resident Import via BtnImportResidents and RBAC Check |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Log in as Super Admin or Admin with CanAdd("ResidentMain_Form") = True and open ResidentMain_Form | BtnImportResidents is visible next to btnAddNewResident and properly positioned by ResidentMainResponsiveManager.PositionImportResidentsButton | BtnImportResidents displayed next to btnAddNewResident with proper responsive positioning | Passed |
| 2 | Click BtnImportResidents button | ResidentImport_Form loads inside Dashboard_Layout content panel | ResidentImport_Form loaded cleanly inside Dashboard_Layout content panel | Passed |
| 3 | Log in as Admin with CanAdd("ResidentMain_Form") = False and open ResidentMain_Form | BtnImportResidents is hidden (or blocks access with "You do not have permission to import residents.") | BtnImportResidents remained hidden for unauthorized Admin account | Passed |

---

| TEST CASE ID | DATE | DESCRIPTION | FUNCTIONALITY |
|---|---|---|---|
| TC_06 | 9/28/2026 | Add and Manage Resident Classification Categories | Reference Data Management |

| S# | PRE REQUISITE | S# | TEST DATA |
|---|---|---|---|
| 1 | Open ResidentAdding_Form | 1 | Blank Category: txtCategoryName = "" |
| 2 | Click BtnAddNewCategory button to open AddNewCategory_Form modal dialog | 2 | Existing Category: txtCategoryName = "Senior Citizen" |
|  |  | 3 | Valid New Category: txtCategoryName = "Solo Parent" |
|  |  | 4 | Exit Action: ExitBtn clicked |

| TEST CASE SCENARIO: | TC_06_TCS_01 - Blank Category Name Submission |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Leave txtCategoryName empty and click btnAddCategory | ToolTip / Validation balloon appears stating "Please type a category name." | ToolTip appeared stating "Please type a category name." | Passed |
| 2 | Observe form state | Category is not saved; focus remains on txtCategoryName | Category was not saved; focus remained on txtCategoryName | Passed |

| TEST CASE SCENARIO: | TC_06_TCS_02 - Duplicate Category Name Validation |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtCategoryName = "Senior Citizen" and click btnAddCategory | ToolTip / dialog appears stating '"Senior Citizen" already exists.' | ToolTip appeared stating '"Senior Citizen" already exists.' | Passed |
| 2 | Observe database state | Duplicate entry is prevented in residentcategoryref table | Duplicate entry was prevented in residentcategoryref table | Passed |

| TEST CASE SCENARIO: | TC_06_TCS_03 - Valid New Category Registration |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtCategoryName = "Solo Parent" and click btnAddCategory | ToolTip / dialog appears stating 'Category "Solo Parent" added successfully.' | ToolTip appeared stating 'Category "Solo Parent" added successfully.' | Passed |
| 2 | Verify ResidentAdding_Form update | AddNewCategory_Form closes; CategoriesCLB on ResidentAdding_Form refreshes and contains 'Solo Parent' ready for selection | Form closed; CategoriesCLB refreshed containing 'Solo Parent' | Passed |
| 3 | Verify audit trail | Entry in audittrail created with Action = "ADD RESIDENT CATEGORY" and Name = "Solo Parent" | Entry in audittrail created with Action = "ADD RESIDENT CATEGORY" | Passed |

| TEST CASE SCENARIO: | TC_06_TCS_04 - Exit Modal via ExitBtn Icon |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Click ExitBtn icon on AddNewCategory_Form top bar | AddNewCategory_Form modal closes immediately without adding any category | AddNewCategory_Form modal closed immediately without adding any category | Passed |

---

| TEST CASE ID | DATE | DESCRIPTION | FUNCTIONALITY |
|---|---|---|---|
| TC_07 | 11/29/2026 | Bulk Import Resident Records from Excel (.xlsx) and CSV (.csv) with Two-Pass Family Linking | Bulk Resident Import & Relational Data Mapping |

| S# | PRE REQUISITE | S# | TEST DATA |
|---|---|---|---|
| 1 | User is logged in with CanAdd("ResidentMain_Form") permission | 1 | Template download: btnDownloadTemplate -> saves ResidentImportTemplate.xlsx (34 columns + sample Head and Member rows) |
| 2 | Navigate to ResidentMain_Form and click BtnImportResidents to open ResidentImport_Form | 2 | Valid Excel batch (Test_Residents_Import.xlsx, 7 rows): Pass 1 Heads (Roberto Mendoza in HH-2026-1001, Carlo Bautista Jr. in HH-2026-1002, Ana Reyes in auto-created HH-2026-1005) + Pass 2 Members (Elena Mendoza as Wife, Miguel Mendoza as Son, Lourdes Bautista as Mother listed before Head with Categories = "Senior Citizen, PWD", CategoryAdditionalInfo = "Uses cane") |
| 3 | MySQL/XAMPP barangay_maly database is running with categories and relationship reference tables populated | 3 | Valid CSV file: ResidentImportTemplate.csv |
| 4 | Test files prepared using the 34-column template (Test_Residents_Import.xlsx and ResidentImportTemplate.csv) | 4 | Duplicate resident row: re-importing an existing resident with identical FirstName, LastName, DateOfBirth, and HouseholdId |
|  |  | 5 | Invalid row (Row 8): LastName = "TestFail", FirstName = "NoBirthdate", blank DateOfBirth = "" |
|  |  | 6 | Invalid Sex value (Sex = "Unknown") and Empty Excel/CSV file (0 data rows) |

| TEST CASE SCENARIO: | TC_07_TCS_01 - Download Official 34-Column Resident Excel Template |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Click btnDownloadTemplate ("Download Template (.xlsx)") button | SaveFileDialog opens defaulting to "ResidentImportTemplate.xlsx" with Excel Workbook (*.xlsx) filter | SaveFileDialog opened defaulting to "ResidentImportTemplate.xlsx" | Passed |
| 2 | Choose destination folder and click Save | ResidentImportLogic.GenerateTemplate writes the 34-column template with sample Head & Member rows; dialog displays "Template downloaded successfully!" | Generated 34-column Excel template and displayed "Template downloaded successfully!" | Passed |

| TEST CASE SCENARIO: | TC_07_TCS_02 - Browse and Validate Empty or Unsupported File |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Click btnBrowse ("Browse File...") and select an empty .xlsx file (0 data rows) | Warning dialog displays "The selected file does not contain any data rows."; lblProgress shows "Status: Selected file contains no data rows." and btnImport stays disabled | Warning dialog appeared and btnImport remained disabled | Passed |
| 2 | Verify txtFilePath and control states | Selected path appears in read-only txtFilePath; unsupported file types throw a handled File Read Error dialog without crashing | txtFilePath updated and invalid files were handled cleanly without crashing | Passed |

| TEST CASE SCENARIO: | TC_07_TCS_03 - Bulk Import Valid Residents (.xlsx) with Two-Pass Family Linking, Categories, Education, and Auto-Household Creation |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Select Test_Residents_Import.xlsx via btnBrowse and click btnImport ('Start Import'), then confirm Yes | btnImport runs ImportResidents asynchronously while prgImport and lblProgress update row-by-row | Import executed asynchronously with live progress bar and status updates | Passed |
| 2 | Verify Pass 1 Family Heads and Pass 2 Family Members ordering in dgvResults | Rows 2, 6, 7 (Roberto Mendoza, Carlo Bautista, Ana Reyes) process in Pass 1 and create familyhead rows; Rows 3, 4, 5 (Elena, Miguel, and out-of-order Lourdes Bautista) link accurately in Pass 2 into familymembers | Pass 1 Heads and Pass 2 Members processed in sequence; Lourdes Bautista linked to Carlo Bautista accurately | Passed |
| 3 | Verify relational database inserts (household, address, residents, education, residentcategory, audittrail) | HH-2026-1005 auto-creates address + household; education levels/statuses and multi-categories ("Senior Citizen, PWD" with "Uses cane") persist; audittrail records Action = "IMPORT RESIDENT" | All relational records and audit trail entries verified in barangay_maly database | Passed |

| TEST CASE SCENARIO: | TC_07_TCS_04 - Per-Row Transaction Partial Import, Validation Failure Reporting, and Export Failed Rows |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Inspect Row 8 (NoBirthdate TestFail with blank DateOfBirth) and summary labels after import finishes | Row 8 fails with Status = "Failed" and reason "Invalid or blank DateOfBirth..."; 6 valid rows still commit; lblSummary displays "Total: 7  \|  Succeeded: 6  \|  Skipped: 0  \|  Failed: 1" | Row 8 rolled back with clear reason while 6 valid rows committed; lblSummary matched 7 / 6 / 0 / 1 | Passed |
| 2 | Acknowledge "Import Completed With Issues" dialog and inspect btnExportFailed | dgvResults color-codes Status cells (Green Success / Red Failed) and btnExportFailed ("Export Failed Rows (.xlsx)") becomes enabled | dgvResults color-coded rows and enabled btnExportFailed | Passed |
| 3 | Click btnExportFailed and save Failed_Residents_*.xlsx | ExportFailedRows creates an Excel workbook containing only Row 8 plus an ErrorReason column; dialog displays "Failed rows exported successfully!" | Exported Failed_Residents Excel file with ErrorReason column and showed confirmation dialog | Passed |

| TEST CASE SCENARIO: | TC_07_TCS_05 - Duplicate Resident Skip Detection and CSV File Import Support |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Re-import a file containing an already-registered resident with identical FirstName, LastName, DateOfBirth, and HouseholdId | Row rolls back cleanly with Status = "Skipped" (amber) and reason "Resident already exists in this household with identical name and birthdate." | Duplicate resident was skipped cleanly without creating duplicate DB rows | Passed |
| 2 | Select ResidentImportTemplate.csv via btnBrowse and click btnImport | ReadCsvToDataTable parses quoted and comma-separated fields accurately and imports valid CSV records identically to Excel | CSV file parsed and imported accurately | Passed |

| TEST CASE SCENARIO: | TC_07_TCS_06 - Return to Resident Directory via Back Button |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Click btnBack ("< Back") on ResidentImport_Form | Dashboard_Layout reloads ResidentMain_Form showing newly imported residents in the directory grid | Dashboard_Layout reloaded ResidentMain_Form with newly imported residents visible | Passed |

---

| TEST CASE ID | DATE | DESCRIPTION | FUNCTIONALITY |
|---|---|---|---|
| TC_08 | 9/28/2026 | View, Search, and Navigate Household Records Directory | Household Directory Master Grid |

| S# | PRE REQUISITE | S# | TEST DATA |
|---|---|---|---|
| 1 | Log in as authorized user | 1 | Search Query: txtSearch = "HH-001" |
| 2 | Navigate to HouseholdMain_Form from sidebar menu | 2 | Search Query (Street): txtSearch = "Maly Road" |
| 3 | Household records exist in the database (including active households and family units) | 3 | Search Query (Zero Results): txtSearch = "NONEXISTENT_HH_999" |
|  |  | 4 | Action targets: Existing household row HH-001 |
|  |  | 5 | Import Button: BtnImportHousehold ("Import Household") |

| TEST CASE SCENARIO: | TC_08_TCS_01 - Household Directory Grid Initial Load in LIFO Order |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Open HouseholdMain_Form | dgvHouseholds displays all active household records | dgvHouseholds displayed all active household records | Passed |
| 2 | Verify sort order | The most recently registered household appears in the first row (LIFO order) | The most recently registered household appeared in the first row in LIFO order | Passed |

| TEST CASE SCENARIO: | TC_08_TCS_02 - Search Household by Number or Street Name |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtSearch = "HH-001" and click btnSearch | Search query filters the grid immediately | Search query filtered the grid immediately | Passed |
| 2 | Observe dgvHouseholds results | Grid displays only record with Household Number 'HH-001' | Grid displayed only record matching 'HH-001' | Passed |
| 3 | Clear txtSearch, enter "Maly Road", and click btnSearch | Grid displays all households located on 'Maly Road' | Grid displayed all households located on 'Maly Road' | Passed |
| 4 | Clear txtSearch and click btnSearch | Grid reloads full household directory | Grid reloaded full household directory | Passed |

| TEST CASE SCENARIO: | TC_08_TCS_03 - Search with Non-Existent Query |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtSearch = "NONEXISTENT_HH_999" and click btnSearch | Grid displays zero rows; system remains stable without error | Grid displayed zero rows without error | Passed |

| TEST CASE SCENARIO: | TC_08_TCS_04 - Navigate to HouseholdViewFamily_Form via Action Column |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Click 'View Families' button in Action column of row HH-001 | HouseholdViewFamily_Form opens showing family units and member rosters for household HH-001 | HouseholdViewFamily_Form opened showing family units and member rosters | Passed |

| TEST CASE SCENARIO: | TC_08_TCS_05 - Navigate to HouseholdEdit_Form via Action Column |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Click 'Edit' button in Action column of row HH-001 | HouseholdEdit_Form opens populated with current address and ownership data of HH-001 | HouseholdEdit_Form opened populated with address and ownership data | Passed |

| TEST CASE SCENARIO: | TC_08_TCS_06 - Archive Household Record with Confirmation |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Click 'Archive' button in Action column for household HH-001 | Confirmation dialog appears: 'Archive household HH-001? All associated records will be deactivated.' | Confirmation dialog appeared: 'Archive household HH-001?' | Passed |
| 2 | Click 'No' | Archiving is aborted; household remains active in grid | Archiving was aborted; household remained active | Passed |
| 3 | Click 'Archive' and click 'Yes' | Dialog appears stating "Household archived successfully."; household is removed from active dgvHouseholds grid; audit trail logs Action = "ARCHIVE HOUSEHOLD" | Dialog appeared stating "Household archived successfully."; audit trail logged | Passed |

| TEST CASE SCENARIO: | TC_08_TCS_07 - Navigate to Bulk Household Import via BtnImportHousehold and Responsive Layout Verification |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Log in as Super Admin or Admin with CanAdd("HouseholdMain_Form") = True and open HouseholdMain_Form | BtnImportHousehold displays cleanly above dgvHouseholdInfo without overlap (HouseholdMainResponsiveManager positions button at 0.1125 height and shifts dgvTop to 0.17) | BtnImportHousehold displayed cleanly above dgvHouseholdInfo with zero overlap | Passed |
| 2 | Click BtnImportHousehold button | HouseholdImport_Form loads inside Dashboard_Layout content panel | HouseholdImport_Form loaded cleanly inside Dashboard_Layout content panel | Passed |
| 3 | Log in as Admin with CanAdd("HouseholdMain_Form") = False and open HouseholdMain_Form | BtnImportHousehold is hidden for accounts without add permission | BtnImportHousehold remained hidden for unauthorized Admin account | Passed |

---

| TEST CASE ID | DATE | DESCRIPTION | FUNCTIONALITY |
|---|---|---|---|
| TC_09 | 9/28/2026 | Register a New Household Record with Complete Address Hierarchy | New Household Registration |

| S# | PRE REQUISITE | S# | TEST DATA |
|---|---|---|---|
| 1 | Log in as authorized user | 1 | Valid Household Data: txtHouseholdNum = "HH-2026-0099", txtBlockNum = "Blk 12", txtLotNum = "Lot 4", txtStreetName = "Sampaguita St", txtSubdivision = "Villa Maly", txtBarangay = "Maly", txtCity = "San Mateo", txtProvince = "Rizal", txtOwnershipStatus = "Owned" |
| 2 | Click btnAddHousehold on HouseholdMain_Form to launch HouseholdAdding_Form | 2 | Missing Household Number: txtHouseholdNum = "" (blank) |
|  |  | 3 | Missing Block Number: txtBlockNum = "" (blank) |
|  |  | 4 | Missing Lot Number: txtLotNum = "" (blank) |
|  |  | 5 | Missing Street Name: txtStreetName = "" (blank) |
|  |  | 6 | Duplicate Household Number: txtHouseholdNum = "HH-001" (already registered in database) |

| TEST CASE SCENARIO: | TC_09_TCS_01 - Valid Household Registration with Complete Address Hierarchy |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtHouseholdNum = "HH-2026-0099", txtBlockNum = "Blk 12", txtLotNum = "Lot 4", txtStreetName = "Sampaguita St", txtSubdivision = "Villa Maly", txtBarangay = "Maly", txtCity = "San Mateo", txtProvince = "Rizal", txtOwnershipStatus = "Owned" | All form textboxes accept inputs | All form textboxes accepted inputs | Passed |
| 2 | Click BtnSaveHousehold button | Success dialog appears stating "Household added successfully." | Success dialog appeared stating "Household added successfully." | Passed |
| 3 | Click "OK" | HouseholdAdding_Form closes; HouseholdMain_Form refreshes and displays 'HH-2026-0099' in first row | Form closed; HouseholdMain_Form refreshed displaying 'HH-2026-0099' | Passed |
| 4 | Verify audit trail | Entry in audittrail created with Action = "ADD HOUSEHOLD" and ID = "HH-2026-0099" | Entry in audittrail created with Action = "ADD HOUSEHOLD" | Passed |

| TEST CASE SCENARIO: | TC_09_TCS_02 - Missing Household Number Validation |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Leave txtHouseholdNum blank; fill all address fields and click BtnSaveHousehold | Error dialog appears stating "Household Number is required." | Error dialog appeared stating "Household Number is required." | Passed |
| 2 | Observe form state | System remains on HouseholdAdding_Form; entered address fields remain intact | System remained on HouseholdAdding_Form with fields intact | Passed |

| TEST CASE SCENARIO: | TC_09_TCS_03 - Missing Block Number Validation |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtHouseholdNum = "HH-2026-0100", leave txtBlockNum blank, fill Lot, Street, Barangay | Form accepts partial data | Form accepted partial data | Passed |
| 2 | Click BtnSaveHousehold button | Error dialog appears stating "Block Number is required." | Error dialog appeared stating "Block Number is required." | Passed |
| 3 | Click "OK" | Focus moves to txtBlockNum | Focus moved to txtBlockNum | Passed |

| TEST CASE SCENARIO: | TC_09_TCS_04 - Missing Lot Number or Street Name Validation |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Fill Block but leave txtLotNum blank; click BtnSaveHousehold | Error dialog appears stating "Lot Number is required." | Error dialog appeared stating "Lot Number is required." | Passed |
| 2 | Fill Lot but leave txtStreetName blank; click BtnSaveHousehold | Error dialog appears stating "Street Name is required." | Error dialog appeared stating "Street Name is required." | Passed |

| TEST CASE SCENARIO: | TC_09_TCS_05 - Duplicate Household Number Validation |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtHouseholdNum = "HH-001" (existing) and fill all valid address fields | Fields accept entered text | Fields accepted entered text | Passed |
| 2 | Click BtnSaveHousehold button | Error dialog appears stating "Household Number already exists. Please use a different number." | Error dialog appeared stating "Household Number already exists. Please use a different number." | Passed |
| 3 | Observe database state | Duplicate entry is prevented in household table | Duplicate entry was prevented in household table | Passed |

| TEST CASE SCENARIO: | TC_09_TCS_06 - Cancel Registration via BtnCancel |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter partial text in fields and click BtnCancel | HouseholdAdding_Form closes without saving record | HouseholdAdding_Form closed without saving record | Passed |

---

| TEST CASE ID | DATE | DESCRIPTION | FUNCTIONALITY |
|---|---|---|---|
| TC_10 | 9/28/2026 | Enroll a New Family and Assign Family Head to Household | Family Composition Enrollment & Head Assignment |

| S# | PRE REQUISITE | S# | TEST DATA |
|---|---|---|---|
| 1 | Open HouseholdViewFamily_Form for household HH-001 | 1 | Valid Family: txtFamilyName = "Dela Cruz Family", cbFamilyHead = "Juan Dela Cruz" |
| 2 | Click btnAddFamily to launch HouseholdAddNewFamily_Form | 2 | Blank Family Name: txtFamilyName = "" |
| 3 | Eligible registered residents assigned to HH-001 exist in database | 3 | Unselected Family Head: cbFamilyHead unselected (SelectedIndex = -1) |

| TEST CASE SCENARIO: | TC_10_TCS_01 - Valid Family Enrollment and Family Head Assignment |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtFamilyName = "Dela Cruz Family" | Textbox accepts family name | Textbox accepted family name | Passed |
| 2 | Select cbFamilyHead = "Juan Dela Cruz" from dropdown | Dropdown displays eligible residents assigned to this household address | Dropdown displayed eligible residents assigned to this household address | Passed |
| 3 | Click btnAddFamily button | Success dialog appears stating "Family saved successfully." | Success dialog appeared stating "Family saved successfully." | Passed |
| 4 | Click "OK" | HouseholdAddNewFamily_Form closes; HouseholdViewFamily_Form refreshes and displays 'Dela Cruz Family' with Head 'Juan Dela Cruz' | Form closed; HouseholdViewFamily_Form refreshed displaying new family | Passed |
| 5 | Verify audit trail | Entry in audittrail created with Action = "ADD FAMILY" and Family = "Dela Cruz Family" | Entry in audittrail created with Action = "ADD FAMILY" | Passed |

| TEST CASE SCENARIO: | TC_10_TCS_02 - Blank Family Name Validation |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Leave txtFamilyName blank; select cbFamilyHead = "Juan Dela Cruz" and click btnAddFamily | Error dialog appears stating "Please enter a Family Name." | Error dialog appeared stating "Please enter a Family Name." | Passed |
| 2 | Observe form state | Family is not saved; focus remains on txtFamilyName | Family was not saved; focus remained on txtFamilyName | Passed |

| TEST CASE SCENARIO: | TC_10_TCS_03 - Unselected Family Head Validation |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtFamilyName = "Santos Family", leave cbFamilyHead unselected and click btnAddFamily | Error dialog appears stating "Please select a Family Head." | Error dialog appeared stating "Please select a Family Head." | Passed |
| 2 | Observe form state | Submission is blocked until a head is chosen | Submission was blocked until a head was chosen | Passed |

| TEST CASE SCENARIO: | TC_10_TCS_04 - Cancel Family Enrollment |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Click btnCancel button | HouseholdAddNewFamily_Form closes without saving new family unit | HouseholdAddNewFamily_Form closed without saving new family unit | Passed |

---

| TEST CASE ID | DATE | DESCRIPTION | FUNCTIONALITY |
|---|---|---|---|
| TC_11 | 9/28/2026 | Modify the Address Details of an Existing Household Record | Household Address Modification |

| S# | PRE REQUISITE | S# | TEST DATA |
|---|---|---|---|
| 1 | Navigate to HouseholdMain_Form | 1 | Initial Record: Household HH-001, Blk 1, Lot 2, Maly Road, Owned |
| 2 | Click Edit action on household HH-001 to open HouseholdEdit_Form | 2 | Updated Fields: txtBlockNum = "Blk 3", txtLotNum = "Lot 5", txtOwnershipStatus = "Rented" |
|  |  | 3 | Invalid Blank Field: txtStreetName = "" |

| TEST CASE SCENARIO: | TC_11_TCS_01 - Household Number Field is Read-Only |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Observe txtHouseholdNum textbox | Textbox contains 'HH-001' and is locked / read-only; user cannot modify the household primary identifier | Textbox contained 'HH-001' and was locked / read-only | Passed |

| TEST CASE SCENARIO: | TC_11_TCS_02 - Modify Household Address Hierarchy and Ownership |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Change txtBlockNum = "Blk 3", txtLotNum = "Lot 5", txtOwnershipStatus = "Rented" | Textboxes accept modifications | Textboxes accepted modifications | Passed |
| 2 | Click BtnUpdateHousehold button | Success dialog appears stating "Household updated successfully." | Success dialog appeared stating "Household updated successfully." | Passed |
| 3 | Click "OK" | HouseholdEdit_Form closes; HouseholdMain_Form refreshes displaying updated block, lot, and ownership status | Form closed; HouseholdMain_Form refreshed displaying updated details | Passed |
| 4 | Verify audit trail | Entry in audittrail created with Action = "UPDATE HOUSEHOLD" and ID = "HH-001" | Entry in audittrail created with Action = "UPDATE HOUSEHOLD" | Passed |

| TEST CASE SCENARIO: | TC_11_TCS_03 - Clearing Required Street Name Rejects Update |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Clear txtStreetName (set to blank) and click BtnUpdateHousehold | Error dialog appears stating "Street Name is required." | Error dialog appeared stating "Street Name is required." | Passed |
| 2 | Observe database state | Database records remain unmodified; form preserves user input | Database records remained unmodified | Passed |

| TEST CASE SCENARIO: | TC_11_TCS_04 - Cancel Household Edit |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Click BtnCancel button | HouseholdEdit_Form closes and discards uncommitted changes | HouseholdEdit_Form closed and discarded uncommitted changes | Passed |

---

| TEST CASE ID | DATE | DESCRIPTION | FUNCTIONALITY |
|---|---|---|---|
| TC_12 | 9/28/2026 | Edit Family Head and Member Relationship Types in Household | Family Composition Modification |

| S# | PRE REQUISITE | S# | TEST DATA |
|---|---|---|---|
| 1 | Open HouseholdViewFamily_Form for household HH-001 | 1 | Family: Dela Cruz Family |
| 2 | Click btnEditFamily to open HouseholdEditFamily_Form for Dela Cruz Family | 2 | Family Head: Juan Dela Cruz |
|  |  | 3 | Family Members: Maria Dela Cruz, Pedro Dela Cruz |
|  |  | 4 | Updated Relationship: cbRelationshipType = "Spouse" for Maria Dela Cruz |
|  |  | 5 | Invalid Action: Attempting to change relationship for Juan Dela Cruz (Head) |

| TEST CASE SCENARIO: | TC_12_TCS_01 - Update Family Member Relationship Type |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Select row for member 'Maria Dela Cruz' in dgvFamilyMembers grid | Row is selected; cbRelationshipType dropdown enables | Row was selected; cbRelationshipType dropdown enabled | Passed |
| 2 | Select cbRelationshipType = "Spouse" and click btnUpdateRelationship | Success dialog appears stating "Relationship updated successfully." | Success dialog appeared stating "Relationship updated successfully." | Passed |
| 3 | Observe dgvFamilyMembers | Grid reflects 'Spouse' in Relationship column for Maria Dela Cruz | Grid reflected 'Spouse' in Relationship column | Passed |

| TEST CASE SCENARIO: | TC_12_TCS_02 - Constraint: Family Head Relationship Cannot Be Modified Here |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Select row for Family Head 'Juan Dela Cruz' in dgvFamilyMembers grid | Row is selected; system detects resident is designated Head | Row was selected; system detected resident is designated Head | Passed |
| 2 | Select cbRelationshipType = "Sibling" and click btnUpdateRelationship | Warning dialog appears stating "The Family Head's relationship cannot be changed here." | Warning dialog appeared stating "The Family Head's relationship cannot be changed here." | Passed |
| 3 | Observe grid state | Relationship for Juan Dela Cruz remains 'Head' without change | Relationship remained 'Head' without change | Passed |

| TEST CASE SCENARIO: | TC_12_TCS_03 - Save Family Composition Changes |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Click btnSaveFamily button | Success dialog appears stating "Family updated successfully." | Success dialog appeared stating "Family updated successfully." | Passed |
| 2 | Verify audit trail | Entry in audittrail created with Action = "UPDATE FAMILY COMPOSITION" | Entry in audittrail created with Action = "UPDATE FAMILY COMPOSITION" | Passed |

---

| TEST CASE ID | DATE | DESCRIPTION | FUNCTIONALITY |
|---|---|---|---|
| TC_13 | 9/28/2026 | View Household Family Units and Member Rosters | Household Family Composition Viewer |

| S# | PRE REQUISITE | S# | TEST DATA |
|---|---|---|---|
| 1 | Navigate to HouseholdMain_Form | 1 | Target Household: HH-001 (Blk 1 Lot 2 Maly Road) |
| 2 | Click View Families on household HH-001 to open HouseholdViewFamily_Form | 2 | Families in Household: Dela Cruz Family |
|  |  | 3 | Members in Family: Juan Dela Cruz (Head), Maria Dela Cruz (Spouse), Pedro Dela Cruz (Child) |

| TEST CASE SCENARIO: | TC_13_TCS_01 - Household Header Info and Families Grid Loading |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Open HouseholdViewFamily_Form for HH-001 | Header label lblHouseholdInfo displays 'Household: HH-001 - Blk 1 Lot 2 Maly Road' | Header label displayed household number and complete address | Passed |
| 2 | Observe dgvFamilies grid | Grid lists all family units belonging to this household ('Dela Cruz Family') | Grid listed family units belonging to this household | Passed |

| TEST CASE SCENARIO: | TC_13_TCS_02 - Select Family to View Member Roster |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Click on row 'Dela Cruz Family' in dgvFamilies | dgvMembers grid immediately populates with members of Dela Cruz Family | dgvMembers grid immediately populated with family members | Passed |
| 2 | Verify member details | Columns display Full Name, Age, Sex, Civil Status, and Relationship to Head (Juan: Head, Maria: Spouse, Pedro: Child) | Columns displayed accurate member details and relationships | Passed |

| TEST CASE SCENARIO: | TC_13_TCS_03 - Navigation to Add New Family and Edit Family Modals |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Click btnAddFamily button | HouseholdAddNewFamily_Form opens with current household pre-selected | HouseholdAddNewFamily_Form opened with household pre-selected | Passed |
| 2 | Close modal and click btnEditFamily button | HouseholdEditFamily_Form opens for selected family unit | HouseholdEditFamily_Form opened for selected family unit | Passed |
| 3 | Click btnClose button | HouseholdViewFamily_Form closes and returns to HouseholdMain_Form | HouseholdViewFamily_Form closed and returned to HouseholdMain_Form | Passed |

---

| TEST CASE ID | DATE | DESCRIPTION | FUNCTIONALITY |
|---|---|---|---|
| TC_14 | 9/28/2026 | Add and Manage Family Member Relationship Types | Relationship Type Reference Data Management |

| S# | PRE REQUISITE | S# | TEST DATA |
|---|---|---|---|
| 1 | Open HouseholdEditFamily_Form | 1 | Blank Name: txtRelationshipName = "" |
| 2 | Click BtnAddNewRelationship button to open AddNewRelationshipType_Form modal | 2 | Exceeding Limit (>50 chars): txtRelationshipName = "A" * 55 |
|  |  | 3 | Valid Relationship: txtRelationshipName = "Grandchild" |
|  |  | 4 | Exit Action: ExitBtn clicked |

| TEST CASE SCENARIO: | TC_14_TCS_01 - Blank Relationship Type Submission |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Leave txtRelationshipName empty and click btnSave | ToolTip / Validation balloon appears stating "Please type a relationship type name." | ToolTip appeared stating "Please type a relationship type name." | Passed |
| 2 | Observe form state | Relationship is not saved; focus remains on txtRelationshipName | Relationship was not saved; focus remained on txtRelationshipName | Passed |

| TEST CASE SCENARIO: | TC_14_TCS_02 - Name Length Exceeding 50 Characters |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter a string of 55 characters into txtRelationshipName and click btnSave | ToolTip / dialog appears stating "Name must be 50 characters or fewer." | ToolTip appeared stating "Name must be 50 characters or fewer." | Passed |
| 2 | Observe database state | Validation prevents saving over-length string | Validation prevented saving over-length string | Passed |

| TEST CASE SCENARIO: | TC_14_TCS_03 - Valid New Relationship Type Entry |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtRelationshipName = "Grandchild" and click btnSave | ToolTip / dialog appears stating '"Grandchild" saved successfully.' | ToolTip appeared stating '"Grandchild" saved successfully.' | Passed |
| 2 | Verify dropdown update on parent form | AddNewRelationshipType_Form closes; cbRelationshipType dropdown on HouseholdEditFamily_Form refreshes and contains 'Grandchild' | Form closed; dropdown refreshed and contained 'Grandchild' | Passed |
| 3 | Verify audit trail | Entry in audittrail created with Action = "ADD RELATIONSHIP TYPE" and Name = "Grandchild" | Entry in audittrail created with Action = "ADD RELATIONSHIP TYPE" | Passed |

| TEST CASE SCENARIO: | TC_14_TCS_04 - Exit Modal via ExitBtn Icon |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Click ExitBtn icon on AddNewRelationshipType_Form top bar | Modal closes immediately without saving any data | Modal closed immediately without saving any data | Passed |

---

| TEST CASE ID | DATE | DESCRIPTION | FUNCTIONALITY |
|---|---|---|---|
| TC_15 | 11/29/2026 | Bulk Import Household and Address Records from Excel (.xlsx) and CSV (.csv) | Bulk Household & Address Import |

| S# | PRE REQUISITE | S# | TEST DATA |
|---|---|---|---|
| 1 | User is logged in with CanAdd("HouseholdMain_Form") permission | 1 | Template download: btnDownloadTemplate -> saves HouseholdImportTemplate.xlsx (12 columns + sample row HH-2026-0001) |
| 2 | Navigate to HouseholdMain_Form and click BtnImportHousehold to open HouseholdImport_Form | 2 | Valid Excel batch (Test_Households_Import.xlsx, 5 rows): Rows 2-3 valid complete addresses (HH-2026-1001, HH-2026-1002), Row 4 (HH-2026-1003) with blank Barangay (defaults to "Maly"), Row 5 duplicate HH-2026-1001 in batch, Row 6 (HH-2026-1004) missing StreetName |
| 3 | MySQL/XAMPP barangay_maly database is running | 3 | Valid CSV file: HouseholdImportTemplate.csv |
| 4 | Test files prepared using the 12-column template (Test_Households_Import.xlsx and HouseholdImportTemplate.csv) | 4 | Existing DB household number: re-importing HH-2026-1001 already saved in household table |
|  |  | 5 | Empty Excel/CSV file (0 data rows) |

| TEST CASE SCENARIO: | TC_15_TCS_01 - Download Official 12-Column Household Excel Template |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Click btnDownloadTemplate ("Download Template (.xlsx)") button | SaveFileDialog opens defaulting to "HouseholdImportTemplate.xlsx" with Excel Workbook (*.xlsx) filter | SaveFileDialog opened defaulting to "HouseholdImportTemplate.xlsx" | Passed |
| 2 | Select save path and click Save | HouseholdImportLogic.GenerateTemplate generates the 12-column template with sample row HH-2026-0001; dialog displays "Template downloaded successfully!" | Generated 12-column Excel template and displayed "Template downloaded successfully!" | Passed |

| TEST CASE SCENARIO: | TC_15_TCS_02 - Browse and Validate Empty File |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Click btnBrowse ("Browse File...") and choose an empty Excel/CSV file (0 data rows) | Warning dialog displays "The selected file does not contain any data rows." and btnImport remains disabled | Warning dialog appeared and btnImport remained disabled | Passed |

| TEST CASE SCENARIO: | TC_15_TCS_03 - Bulk Import Valid Households (.xlsx) Including Default Barangay Assignment |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Browse Test_Households_Import.xlsx, click btnImport ('Start Import'), and confirm Yes | Rows 2, 3, and 4 (HH-2026-1001, HH-2026-1002, HH-2026-1003) execute inside per-row transactions and commit | Rows 2, 3, and 4 committed cleanly with live progress bar updates | Passed |
| 2 | Verify address, household, default Barangay, and audit trail in MySQL | address and household tables link via AddressID; Row 4 blank Barangay defaults to "Maly"; audittrail records Action = "IMPORT HOUSEHOLD" | All 3 households, addresses (including default Barangay = "Maly"), and audit trail entries verified in DB | Passed |

| TEST CASE SCENARIO: | TC_15_TCS_04 - Duplicate Household Skip (Within File Batch and Against Existing Database) |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Observe Row 5 (duplicate HH-2026-1001 in same Excel file) in dgvResults | Row 5 is skipped without error with Status = "Skipped" (amber) and message "Duplicate in import file. Already created in this batch..." | Row 5 was skipped cleanly with batch-duplicate message | Passed |
| 2 | Re-import an Excel/CSV row whose HouseholdNumber already exists in the household table | Database check skips insertion cleanly with message "Household already exists in database..." | Existing DB household was skipped cleanly without duplicating address or household rows | Passed |

| TEST CASE SCENARIO: | TC_15_TCS_05 - Incomplete Address Validation Failure and Export Failed Rows |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Observe Row 6 (HH-2026-1004 with blank StreetName) and summary counts | Row 6 fails with Status = "Failed" (red) and reason "Address details incomplete: BlockNumber, LotNumber, and StreetName are required."; lblSummary shows "Total: 5  \|  Succeeded: 3  \|  Skipped: 1  \|  Failed: 1" | Row 6 failed with validation message and lblSummary displayed 5 / 3 / 1 / 1 | Passed |
| 2 | Click OK on "Import Completed With Issues" dialog, then click btnExportFailed | Failed_Households_*.xlsx exports Row 6 with an ErrorReason column; dialog displays "Failed rows exported successfully!" | Exported Failed_Households Excel file with ErrorReason column and displayed confirmation | Passed |

| TEST CASE SCENARIO: | TC_15_TCS_06 - CSV Import Support and Return Navigation |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Select HouseholdImportTemplate.csv via btnBrowse and click btnImport | ReadCsvToDataTable parses CSV columns and processes records identically to Excel | CSV file parsed and processed cleanly | Passed |
| 2 | Click btnBack ("< Back") on HouseholdImport_Form | Dashboard_Layout reloads HouseholdMain_Form showing newly imported households in dgvHouseholdInfo | Dashboard_Layout reloaded HouseholdMain_Form with imported households visible | Passed |

---

| TEST CASE ID | DATE | DESCRIPTION | FUNCTIONALITY |
|---|---|---|---|
| TC_16 | 9/28/2026 | Ayuda Programs Registry Directory and Navigation Hub | Ayuda Program Directory & Navigation Hub |

| S# | PRE REQUISITE | S# | TEST DATA |
|---|---|---|---|
| 1 | Log in as Super Admin or authorized staff | 1 | Search Query: txtSearch = "Financial" |
| 2 | Navigate to AyudaMain_Form from sidebar menu | 2 | Status Filter: cbFilterStatus = "Ongoing" |
| 3 | Existing ayuda programs (Upcoming, Ongoing, Completed) exist in database | 3 | Status Filter (All): cbFilterStatus = "All" |
| 4 | Permissions evaluated via 9-row canonical matrix (AyudaMain_Form CanView/CanAdd/CanDelete; AyudaAudit_Form CanView) | 4 | Target Program Row: "Financial Assistance 2026" |

| TEST CASE SCENARIO: | TC_16_TCS_01 - Ayuda Registry Grid Loads in LIFO Order with Status Badges |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Open AyudaMain_Form | dgvAyudaPrograms loads all active and historical ayuda programs | dgvAyudaPrograms loaded all ayuda programs | Passed |
| 2 | Verify ordering and status column | The most recently created program appears on row 1; status badges display accurately (Upcoming, Ongoing, Completed, Closed) based on current date vs term dates | Most recent program appeared on row 1; status badges displayed accurately | Passed |

| TEST CASE SCENARIO: | TC_16_TCS_02 - Search Program by Name or Giver |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtSearch = "Financial" and click btnSearch | Grid filters dynamically to programs matching 'Financial' | Grid filtered dynamically to matching programs | Passed |
| 2 | Clear search box and click btnSearch | Grid reloads full registry list | Grid reloaded full registry list | Passed |

| TEST CASE SCENARIO: | TC_16_TCS_03 - Filter Programs by Status Dropdown |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Select cbFilterStatus = "Ongoing" | Grid shows only programs where current date is between Term Start and Term End and slots remain | Grid showed only active ongoing programs | Passed |
| 2 | Select cbFilterStatus = "All" | Grid resets to display all programs | Grid reset to display all programs | Passed |

| TEST CASE SCENARIO: | TC_16_TCS_04 - Action Column Routing to AyudaRecording_Form |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Click 'Record Claim' button in Action column of an Ongoing program | AyudaRecording_Form opens pre-selected with the chosen ayuda program | AyudaRecording_Form opened pre-selected with chosen program | Passed |

| TEST CASE SCENARIO: | TC_16_TCS_05 - Action Column Routing to AyudaAudit_Form with CanView("AyudaAudit_Form") RBAC Check |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Log in as Super Admin or Admin with CanView("AyudaAudit_Form") = True and click "Audit" button on a program row | AyudaAudit_Form opens filtered directly to claims for that specific program | AyudaAudit_Form opened filtered to claims for specific program | Passed |
| 2 | Log in as Admin with CanView("AyudaAudit_Form") = False and open AyudaMain_Form | Audit column/button is hidden or blocked so unauthorized Admins cannot access audit logs | Audit access remained hidden/blocked when CanView("AyudaAudit_Form") was False | Passed |

| TEST CASE SCENARIO: | TC_16_TCS_06 - Action Column Routing to Edit Mode (AyudaAdd_Form) |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Click 'Edit' button in Action column of program | AyudaAdd_Form opens in Edit Mode with program fields populated | AyudaAdd_Form opened in Edit Mode with program fields populated | Passed |

---

| TEST CASE ID | DATE | DESCRIPTION | FUNCTIONALITY |
|---|---|---|---|
| TC_17 | 9/28/2026 | Create New Ayuda Program with Beneficiary Demographics, Dates, and Fairness Checks | Ayuda Program Creation & Eligibility Configuration |

| S# | PRE REQUISITE | S# | TEST DATA |
|---|---|---|---|
| 1 | Log in as Super Admin or authorized officer | 1 | Valid Full Program: txtGiver = "DSWD Central", txtProgramName = "Emergency Cash Aid 2026", cbAyudaType = "Cash Assistance", dtpTermStart = "10/01/2026", dtpTermEnd = "10/15/2026", txtSlots = "250", txtQuantityPerBeneficiary = "3000", clbTargetCategories = ["Senior Citizen", "Solo Parent"], clbTargetEducation = ["All"], clbCivilStatus = ["All"], txtDescription = "Emergency subsidy for vulnerable households" |
| 2 | Open AyudaAdd_Form from AyudaMain_Form (btnAddNewAyuda) | 2 | Missing Giver: txtGiver = "" |
|  |  | 3 | Missing Program Name: txtProgramName = "" |
|  |  | 4 | Same-Day Program (Invalid): dtpTermStart = "10/01/2026", dtpTermEnd = "10/01/2026" |
|  |  | 5 | End Date Before Start (Invalid): dtpTermStart = "10/15/2026", dtpTermEnd = "10/01/2026" |
|  |  | 6 | Duplicate Name: txtProgramName = "Emergency Cash Aid 2026" |
|  |  | 7 | Zero Slots / Negative Quantity: txtSlots = "0", txtQuantityPerBeneficiary = "-500" |

| TEST CASE SCENARIO: | TC_17_TCS_01 - Create Valid Ayuda Program with Demographic Targeting |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtGiver = "DSWD Central", txtProgramName = "Emergency Cash Aid 2026", cbAyudaType = "Cash Assistance", dtpTermStart = "10/01/2026", dtpTermEnd = "10/15/2026", txtSlots = "250", txtQuantityPerBeneficiary = "3000", txtDescription = "Emergency subsidy" | All form inputs accept entered values | All form inputs accepted entered values | Passed |
| 2 | Check "Senior Citizen" and "Solo Parent" in clbTargetCategories checklist | Checklist updates selected categories | Checklist updated selected categories | Passed |
| 3 | Click btnSave button | Success dialog appears stating "Ayuda program added successfully." | Success dialog appeared stating "Ayuda program added successfully." | Passed |
| 4 | Click "OK" | AyudaAdd_Form closes; AyudaMain_Form refreshes and displays 'Emergency Cash Aid 2026' with 250 Total Slots and 250 Remaining Slots | Form closed; AyudaMain_Form refreshed displaying new program with 250 remaining slots | Passed |
| 5 | Verify audit trail | Entry in audittrail created with Action = "CREATE AYUDA PROGRAM" and Program = "Emergency Cash Aid 2026" | Entry in audittrail created with Action = "CREATE AYUDA PROGRAM" | Passed |

| TEST CASE SCENARIO: | TC_17_TCS_02 - Missing Source Agency / Giver Validation |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Leave txtGiver blank; fill txtProgramName and valid dates, then click btnSave | Error dialog appears stating "Source Agency / Giver is required." | Error dialog appeared stating "Source Agency / Giver is required." | Passed |
| 2 | Observe form state | Program is not saved; focus remains on txtGiver | Program was not saved; focus remained on txtGiver | Passed |

| TEST CASE SCENARIO: | TC_17_TCS_03 - Missing Program Name Validation |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtGiver = "DSWD", leave txtProgramName blank and click btnSave | Error dialog appears stating "Program Name is required." | Error dialog appeared stating "Program Name is required." | Passed |
| 2 | Observe form state | Focus shifts to txtProgramName without losing other form data | Focus shifted to txtProgramName without losing other data | Passed |

| TEST CASE SCENARIO: | TC_17_TCS_04 - Invalid Date Range Constraints (Same-Day or Reversed Dates) |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Set dtpTermStart = "10/01/2026" and dtpTermEnd = "10/01/2026" (same date) and click btnSave | Error dialog appears stating "Term End must be at least one day after Term Start. Same-day programs are not allowed." | Error dialog appeared stating "Term End must be at least one day after Term Start. Same-day programs are not allowed." | Passed |
| 2 | Set dtpTermStart = "10/15/2026" and dtpTermEnd = "10/01/2026" (end date before start date) | Error dialog appears stating "Term End must be at least one day after Term Start. Same-day programs are not allowed." | Error dialog appeared stating "Term End must be at least one day after Term Start. Same-day programs are not allowed." | Passed |

| TEST CASE SCENARIO: | TC_17_TCS_05 - Duplicate Program Name Validation |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtProgramName = "Emergency Cash Aid 2026" (existing program) and click btnSave | Error dialog appears stating "Program Name already exists. Please use a different name." | Error dialog appeared stating "Program Name already exists. Please use a different name." | Passed |
| 2 | Observe database state | Duplicate program entry is prevented in ayudaprogram table | Duplicate program entry was prevented in ayudaprogram table | Passed |

| TEST CASE SCENARIO: | TC_17_TCS_06 - Fairness Check: Zero Slots or Negative Quantity |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtSlots = "0" or negative quantity txtQuantityPerBeneficiary = "-500" and click btnSave | Validation error dialog appears preventing zero slots or negative distribution quantities | Validation error dialog appeared preventing zero slots or negative amounts | Passed |

---

| TEST CASE ID | DATE | DESCRIPTION | FUNCTIONALITY |
|---|---|---|---|
| TC_18 | 9/28/2026 | Edit Existing Ayuda Program, Lock Rules, and Archive Validation | Ayuda Program Maintenance & RBAC Rules |

| S# | PRE REQUISITE | S# | TEST DATA |
|---|---|---|---|
| 1 | Log in under Super Admin role and Admin role to test permission boundary | 1 | Program to Edit: Emergency Cash Aid 2026 (Ongoing) |
| 2 | Open AyudaAdd_Form in Edit Mode for existing program | 2 | Completed Program to Edit: Relief Goods 2025 (Term End in past) |
|  |  | 3 | Modified Slots: txtSlots = "300" |
|  |  | 4 | Archive Action: btnArchiveProgram clicked |

| TEST CASE SCENARIO: | TC_18_TCS_01 - Authorized Edit of Ongoing Program Details |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Log in as Super Admin (Barangay Captain) and open AyudaAdd_Form in Edit Mode for ongoing program | Form loads existing program data; controls unlock for editing | Form loaded program data; controls unlocked for editing | Passed |
| 2 | Modify txtSlots = "300" and extend dtpTermEnd to "10/20/2026" | Inputs accept updated values | Inputs accepted updated values | Passed |
| 3 | Click btnSave button | Success dialog appears stating "Ayuda program updated successfully." | Success dialog appeared stating "Ayuda program updated successfully." | Passed |
| 4 | Verify audit trail | Entry in audittrail created with Action = "UPDATE AYUDA PROGRAM" | Entry in audittrail created with Action = "UPDATE AYUDA PROGRAM" | Passed |

| TEST CASE SCENARIO: | TC_18_TCS_02 - Role Boundary: Non-Captain / Unauthorized Staff Attempting Edit |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Log in as staff / non-captain user and attempt to edit ongoing program | System displays restriction dialog: "Only the Barangay Captain can edit an ongoing program." | System displayed restriction dialog: "Only the Barangay Captain can edit an ongoing program." | Passed |
| 2 | Observe form state | Form remains in read-only viewing mode | Form remained in read-only viewing mode | Passed |

| TEST CASE SCENARIO: | TC_18_TCS_03 - Locked Status: Attempting to Edit Completed / Expired Program |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Attempt to open or save edits on a program whose Term End date has passed | Error dialog appears stating "Completed programs cannot be edited." | Error dialog appeared stating "Completed programs cannot be edited." | Passed |
| 2 | Observe controls | Save button is disabled / locked to prevent altering historic distribution rules | Save button was disabled / locked | Passed |

| TEST CASE SCENARIO: | TC_18_TCS_04 - Archive Ayuda Program with Confirmation |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Click btnArchiveProgram button | Confirmation dialog appears: 'Archive this ayuda program? Active claims will be locked.' | Confirmation dialog appeared: 'Archive this ayuda program?' | Passed |
| 2 | Click 'Yes' | Success dialog appears stating "Ayuda program archived successfully."; program is removed from active registry | Success dialog appeared stating "Ayuda program archived successfully." | Passed |

---

| TEST CASE ID | DATE | DESCRIPTION | FUNCTIONALITY |
|---|---|---|---|
| TC_19 | 9/28/2026 | Security PIN Authorization for Sensitive Ayuda Override Operations | PIN-Based Security Authentication Modal |

| S# | PRE REQUISITE | S# | TEST DATA |
|---|---|---|---|
| 1 | Trigger a sensitive ayuda action (e.g. claim deletion or slot override) | 1 | Blank PIN: txtPin = "" |
| 2 | System prompts AyudaAuthPin_Form modal dialog | 2 | Invalid PIN: txtPin = "0000" |
|  |  | 3 | Valid Authorized Security PIN: txtPin = "8821" |
|  |  | 4 | Toggle button: SeePinBtn clicked |

| TEST CASE SCENARIO: | TC_19_TCS_01 - PIN Masking and Visibility Toggle |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Type txtPin = "8821" | Input digits are masked as password bullets / asterisks | Input digits were masked as password bullets | Passed |
| 2 | Click SeePinBtn (Eye icon) | Digits unmask and display in clear plain text | Digits unmasked and displayed in clear plain text | Passed |
| 3 | Click SeePinBtn again | Digits return to masked state | Digits returned to masked state | Passed |

| TEST CASE SCENARIO: | TC_19_TCS_02 - Blank PIN Submission Validation |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Leave txtPin blank and click btnSubmitPin | Error dialog appears stating "Please enter your Security PIN." | Error dialog appeared stating "Please enter your Security PIN." | Passed |
| 2 | Observe modal state | Modal remains open; action is not authorized | Modal remained open; action was not authorized | Passed |

| TEST CASE SCENARIO: | TC_19_TCS_03 - Invalid Security PIN Rejection |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtPin = "0000" and click btnSubmitPin | Error dialog appears stating "Invalid Security PIN. Authorization denied." | Error dialog appeared stating "Invalid Security PIN. Authorization denied." | Passed |
| 2 | Verify audit trail | Entry in audittrail created with Action = "SECURITY PIN FAILED" | Entry in audittrail created with Action = "SECURITY PIN FAILED" | Passed |

| TEST CASE SCENARIO: | TC_19_TCS_04 - Valid Security PIN Grants Authorization |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtPin = "8821" and click btnSubmitPin | Dialog appears stating "Authorization successful." | Dialog appeared stating "Authorization successful." | Passed |
| 2 | Observe workflow | AyudaAuthPin_Form closes and returns DialogResult.OK; caller function proceeds with protected action | Modal closed returning OK; caller proceeded with action | Passed |

| TEST CASE SCENARIO: | TC_19_TCS_05 - Cancel PIN Authorization |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Click btnCancel button | Modal closes immediately; caller operation is safely aborted | Modal closed immediately; operation was safely aborted | Passed |

---

| TEST CASE ID | DATE | DESCRIPTION | FUNCTIONALITY |
|---|---|---|---|
| TC_20 | 9/28/2026 | Record Resident Ayuda Claim with Eligibility, Date Lock, and Slot Decrement | Ayuda Claim Recording & Slot Decrement |

| S# | PRE REQUISITE | S# | TEST DATA |
|---|---|---|---|
| 1 | Ongoing ayuda program exists with remaining slots > 0 | 1 | Program: Emergency Cash Aid 2026 (Remaining Slots: 250) |
| 2 | Resident 'Juan Dela Cruz' matches targeting criteria and has not claimed yet | 2 | Eligible Resident: Juan Dela Cruz (Senior Citizen, Voter) |
| 3 | Open AyudaRecording_Form for the target program | 3 | Claim Date: dtpClaimDate = Today (Current System Date) |
| 4 | Recording permissions enforced via CanAdd("AyudaMain_Form") in consolidated RBAC matrix | 4 | Future/Past Claim Date: dtpClaimDate = "10/01/2025" (Mismatch with Today) |
|  |  | 5 | Ineligible Resident: Resident without matching category |
|  |  | 6 | Duplicate Resident: Juan Dela Cruz (submitting a second claim) |

| TEST CASE SCENARIO: | TC_20_TCS_01 - Valid Ayuda Claim Recording and Real-Time Slot Decrement |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Select 'Emergency Cash Aid 2026' from cbAyudaProgram; search and select resident 'Juan Dela Cruz' | Eligible resident info populates into beneficiary panel; claim date defaults to today | Beneficiary info populated; claim date defaulted to today | Passed |
| 2 | Click btnClaim button | Success dialog appears stating "Ayuda claimed successfully. Remaining slots have been updated." | Success dialog appeared stating "Ayuda claimed successfully. Remaining slots have been updated." | Passed |
| 3 | Click "OK" | System writes claim to ayudabeneficiaries table; Remaining Slots on program decrements from 250 to 249 in real time | Claim recorded in database; remaining slots decremented to 249 | Passed |
| 4 | Verify audit trail | Entry in audittrail created with Action = "CLAIM AYUDA" and Resident = "Juan Dela Cruz" | Entry in audittrail created with Action = "CLAIM AYUDA" | Passed |

| TEST CASE SCENARIO: | TC_20_TCS_02 - Duplicate Claim Enforcement (Same Resident Attempting Second Claim) |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Select 'Emergency Cash Aid 2026' and select 'Juan Dela Cruz' again; click btnClaim | Error dialog appears stating "This resident has already claimed this ayuda." | Error dialog appeared stating "This resident has already claimed this ayuda." | Passed |
| 2 | Observe database state | Duplicate claim is blocked; remaining slot count stays at 249 | Duplicate claim was blocked; slots remained unchanged | Passed |

| TEST CASE SCENARIO: | TC_20_TCS_03 - Claim Date Mismatch Validation |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Change dtpClaimDate to a date that does not match today and click btnClaim | Error dialog appears stating "The claim date must match today's date." | Error dialog appeared stating "The claim date must match today's date." | Passed |
| 2 | Observe form state | Claim is rejected until date is aligned with current distribution date | Claim was rejected until date was aligned | Passed |

| TEST CASE SCENARIO: | TC_20_TCS_04 - Ineligible Resident Selection Rejection |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Select a resident whose profile does not meet program category requirements | Error dialog appears stating "This resident is not eligible/enlisted for the selected ayuda." | Error dialog appeared stating "This resident is not eligible/enlisted for the selected ayuda." | Passed |
| 2 | Observe form state | Claim submission button is disabled or claim is rejected | Claim submission was blocked | Passed |

| TEST CASE SCENARIO: | TC_20_TCS_05 - Exhausted / Full Program Claim Attempt |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Select a program with Remaining Slots = 0 and attempt claim | Error dialog appears stating "This ayuda is no longer available. It may be full, expired, or inactive." | Error dialog appeared stating "This ayuda is no longer available. It may be full, expired, or inactive." | Passed |

---

| TEST CASE ID | DATE | DESCRIPTION | FUNCTIONALITY |
|---|---|---|---|
| TC_21 | 9/28/2026 | View, Filter, and Export Historical Ayuda Distribution Records | Ayuda Distribution Audit / History Monitoring |

| S# | PRE REQUISITE | S# | TEST DATA |
|---|---|---|---|
| 1 | Log in as authorized user | 1 | Search Query: txtSearch = "Juan Dela Cruz" |
| 2 | Navigate to AyudaAudit_Form from AyudaMain_Form or sidebar | 2 | Date Filter: dtpFrom = "10/01/2026", dtpTo = "10/31/2026" |
| 3 | Claim records exist in the ayudabeneficiaries database | 3 | Program Filter: cbProgramFilter = "Emergency Cash Aid 2026" |
|  |  | 4 | Export Target: btnExportCSV, btnExportExcel |

| TEST CASE SCENARIO: | TC_21_TCS_01 - Ayuda Distribution Log Grid Initial Load in LIFO Order |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Open AyudaAudit_Form | dgvAyudaLogs loads all claim records from database | dgvAyudaLogs loaded all claim records | Passed |
| 2 | Verify grid display columns and order | Columns show Claim ID, Program Name, Resident Name, Date Claimed, Quantity/Amount Received, Released By, Remarks; newest claim appears on top | Columns displayed complete claim details with newest claim on top | Passed |

| TEST CASE SCENARIO: | TC_21_TCS_02 - Filter Claims by Program and Date Range |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Select cbProgramFilter = "Emergency Cash Aid 2026" | Grid filters to show claims under this program only | Grid filtered to show claims under this program only | Passed |
| 2 | Set dtpFrom = "10/01/2026" and dtpTo = "10/31/2026" | Grid updates to show only claims recorded within October 2026 | Grid updated to show only claims within selected dates | Passed |

| TEST CASE SCENARIO: | TC_21_TCS_03 - Search Claims by Resident Name or Claim ID |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtSearch = "Juan Dela Cruz" and press Enter | Grid filters to display claims recorded for Juan Dela Cruz | Grid filtered to display claims for Juan Dela Cruz | Passed |
| 2 | Clear search box | Grid reloads filtered list | Grid reloaded filtered list | Passed |

| TEST CASE SCENARIO: | TC_21_TCS_04 - Export Distribution Audit Logs to CSV / Excel |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Click btnExportCSV button and choose destination path | File Save dialog opens; system saves CSV file; success dialog states "Ayuda distribution log exported to CSV successfully." | File Save dialog opened; system saved CSV; success dialog appeared | Passed |
| 2 | Click btnExportExcel button | System generates and saves XLSX report file; success message appears stating "Export completed successfully." | System generated XLSX report file; success message appeared | Passed |

---

| TEST CASE ID | DATE | DESCRIPTION | FUNCTIONALITY |
|---|---|---|---|
| TC_22 | 9/28/2026 | Edit Historical Ayuda Claim Record and Recalculate Distribution Slots | Ayuda Claim Correction & Audit Update |

| S# | PRE REQUISITE | S# | TEST DATA |
|---|---|---|---|
| 1 | Log in as Super Admin | 1 | Target Claim: Juan Dela Cruz - Emergency Cash Aid 2026 |
| 2 | Open AyudaAudit_Form and select an existing claim row | 2 | Modified Remarks: txtRemarks = "Adjusted claim amount based on verification" |
| 3 | Click Edit button to launch AyudaEditRecording_Form | 3 | Delete Claim Action: btnDeleteClaim clicked with Security PIN authorization |

| TEST CASE SCENARIO: | TC_22_TCS_01 - Update Claim Remarks and Amount Received |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Open AyudaEditRecording_Form for target claim | Form populates with resident name, program name, and existing claim values | Form populated with resident name, program name, and existing claim values | Passed |
| 2 | Modify txtRemarks = "Adjusted claim amount based on verification" and click btnUpdateClaim | Success dialog appears stating "Claim record updated successfully." | Success dialog appeared stating "Claim record updated successfully." | Passed |
| 3 | Click "OK" | AyudaAudit_Form refreshes showing updated remarks; audit trail logs Action = 'UPDATE AYUDA CLAIM' | Grid refreshed showing updated remarks; audit trail logged | Passed |

| TEST CASE SCENARIO: | TC_22_TCS_02 - Delete Claim Record with Security PIN Verification and Slot Restoration |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Click btnDeleteClaim button | Confirmation dialog appears: 'Delete this claim record? This will restore 1 slot back to the program.' | Confirmation dialog appeared: 'Delete this claim record?' | Passed |
| 2 | Click 'Yes' | System prompts AyudaAuthPin_Form modal dialog for PIN authorization | System prompted AyudaAuthPin_Form modal | Passed |
| 3 | Enter valid Security PIN and click Submit | Dialog appears stating "Claim record deleted successfully."; claim is removed from database; remaining slots on Emergency Cash Aid 2026 increments from 249 back to 250 in real time | Dialog appeared stating "Claim record deleted successfully."; slots incremented back to 250 | Passed |
| 4 | Verify audit trail | Entry in audittrail created with Action = "DELETE AYUDA CLAIM" and Resident = "Juan Dela Cruz" | Entry in audittrail created with Action = "DELETE AYUDA CLAIM" | Passed |

| TEST CASE SCENARIO: | TC_22_TCS_03 - Cancel Edit Claim Modal |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Click btnCancel button | AyudaEditRecording_Form closes without saving changes | AyudaEditRecording_Form closed without saving changes | Passed |

---

| TEST CASE ID | DATE | DESCRIPTION | FUNCTIONALITY |
|---|---|---|---|
| TC_23 | 9/28/2026 | Configure Barangay Header Identity, Mission, Vision, and Official Logo Upload | Barangay System Identity Configuration |

| S# | PRE REQUISITE | S# | TEST DATA |
|---|---|---|---|
| 1 | Log in as Super Admin | 1 | Valid Info: txtBrgyName = "Barangay Maly", txtMission = "To provide transparent and efficient public service to all constituents.", txtVision = "A progressive, peaceful, and self-sustaining community.", txtHistoricalBackground = "Established in the heart of San Mateo, Rizal..." |
| 2 | Navigate to Barangay Information module (BrgyInfoAdding_Form) | 2 | Official Logo: BrgyLogoPic uploaded with "maly_seal.png" |
| 3 | Ensure valid image files (.png, .jpg) are accessible on local drive | 3 | Missing Name: txtBrgyName = "" (blank) |
|  |  | 4 | Selected Actions: btnEditSelected, btnArchievedSelected clicked |

| TEST CASE SCENARIO: | TC_23_TCS_01 - Update Barangay Information and Upload Official Logo |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtBrgyName = "Barangay Maly", txtMission = "To provide transparent...", txtVision = "A progressive...", txtHistoricalBackground = "Established..." | Textboxes accept entered text | Textboxes accepted entered text | Passed |
| 2 | Click btnUploadLogo button and select 'maly_seal.png' | OpenFileDialog allows image selection; BrgyLogoPic displays preview of the official seal | OpenFileDialog allowed image selection; BrgyLogoPic displayed seal preview | Passed |
| 3 | Click btnSaveInfo button | Success dialog appears stating "Barangay information updated successfully." | Success dialog appeared stating "Barangay information updated successfully." | Passed |
| 4 | Click "OK" | System saves profile; dashboard header and report templates update with new name and logo | System saved profile; dashboard and report headers updated | Passed |
| 5 | Verify audit trail | Entry in audittrail created with Action = "UPDATE BARANGAY INFO" | Entry in audittrail created with Action = "UPDATE BARANGAY INFO" | Passed |

| TEST CASE SCENARIO: | TC_23_TCS_02 - Missing Barangay Name Validation |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Clear txtBrgyName (leave blank) and click btnSaveInfo | Error dialog appears stating "Barangay Name is required." | Error dialog appeared stating "Barangay Name is required." | Passed |
| 2 | Observe form state | Changes are not committed to database | Changes were not committed to database | Passed |

| TEST CASE SCENARIO: | TC_23_TCS_03 - Edit Selected Information Record via btnEditSelected |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Select historical info entry in grid and click btnEditSelected | Selected record values populate into editing textboxes and BrgyLogoPic | Selected record values populated into editing textboxes and BrgyLogoPic | Passed |
| 2 | Modify text and save | Dialog appears stating "Barangay information updated successfully." | Dialog appeared stating "Barangay information updated successfully." | Passed |

| TEST CASE SCENARIO: | TC_23_TCS_04 - Archive Selected Information Record via btnArchievedSelected |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Select record row in grid and click btnArchievedSelected | Confirmation dialog appears: 'Archive selected barangay information record?' | Confirmation dialog appeared: 'Archive selected record?' | Passed |
| 2 | Click 'Yes' | Success dialog appears stating "Information record archived successfully."; record status updates to inactive | Success dialog appeared stating "Information record archived successfully." | Passed |
| 3 | Verify audit trail | Entry in audittrail created with Action = "ARCHIVE BARANGAY INFO" | Entry in audittrail created with Action = "ARCHIVE BARANGAY INFO" | Passed |

| TEST CASE SCENARIO: | TC_23_TCS_05 - Cancel Changes via btnCancel |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Make edits and click btnCancel | Form discards unsaved edits and reloads original database values | Form discarded unsaved edits and reloaded original values | Passed |

---

| TEST CASE ID | DATE | DESCRIPTION | FUNCTIONALITY |
|---|---|---|---|
| TC_24 | 9/28/2026 | Manage Barangay Officials Directory, Official Photo Upload, Term Dates, and Archiving | Officials Directory & Barangay Identity Management |

| S# | PRE REQUISITE | S# | TEST DATA |
|---|---|---|---|
| 1 | Log in as Super Admin | 1 | Valid Official Data: txtOfficialName = "Hon. Roberto Gomez", cbPosition = "Barangay Kagawad", cbCommittee = "Peace and Order", dtpTermStart = "11/01/2023", dtpTermEnd = "11/01/2026" |
| 2 | Navigate to Officials Directory module (BrgyOfficials_Form) | 2 | Official Photo: BrgyLogoPic uploaded with "kagawad_gomez.jpg" |
| 3 | Official portrait images (.jpg/.png) available on local system | 3 | Missing Name: txtOfficialName = "" |
|  |  | 4 | Unselected Position: cbPosition unselected (SelectedIndex = -1) |
|  |  | 5 | Invalid Dates: dtpTermStart = "11/01/2026", dtpTermEnd = "11/01/2023" |

| TEST CASE SCENARIO: | TC_24_TCS_01 - Register New Official with Portrait Photo Upload in BrgyLogoPic |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtOfficialName = "Hon. Roberto Gomez", cbPosition = "Barangay Kagawad", cbCommittee = "Peace and Order", dtpTermStart = "11/01/2023", dtpTermEnd = "11/01/2026" | Controls accept official demographic details | Controls accepted official demographic details | Passed |
| 2 | Click btnUploadPhoto and select portrait image 'kagawad_gomez.jpg' | BrgyLogoPic displays the preview of the official's portrait photo | BrgyLogoPic displayed preview of the official's portrait photo | Passed |
| 3 | Click btnAddOfficial button | Success dialog appears stating "Official added successfully." | Success dialog appeared stating "Official added successfully." | Passed |
| 4 | Click "OK" | dgvOfficials refreshes showing Hon. Roberto Gomez; Dashboard carousel displays photo in Kagawad PictureBox | Grid refreshed showing new official; Dashboard carousel updated | Passed |
| 5 | Verify audit trail | Entry in audittrail created with Action = "ADD OFFICIAL" and Name = "Hon. Roberto Gomez" | Entry in audittrail created with Action = "ADD OFFICIAL" | Passed |

| TEST CASE SCENARIO: | TC_24_TCS_02 - Missing Official Name or Position Validation |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Leave txtOfficialName blank and click btnAddOfficial | Error dialog appears stating "Official name is required." | Error dialog appeared stating "Official name is required." | Passed |
| 2 | Fill name but leave cbPosition unselected; click btnAddOfficial | Error dialog appears stating "Please select an official position." | Error dialog appeared stating "Please select an official position." | Passed |

| TEST CASE SCENARIO: | TC_24_TCS_03 - Invalid Term Dates Validation (Term End Before Term Start) |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Set dtpTermStart = "11/01/2026" and dtpTermEnd = "11/01/2023" and click btnAddOfficial | Error dialog appears stating "Term End date must be later than Term Start date." | Error dialog appeared stating "Term End date must be later than Term Start date." | Passed |
| 2 | Observe form state | Submission is blocked until dates are corrected | Submission was blocked until dates were corrected | Passed |

| TEST CASE SCENARIO: | TC_24_TCS_04 - Update Existing Official Profile and Photo |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Select 'Hon. Roberto Gomez' from dgvOfficials grid | Fields populate with official's details and BrgyLogoPic loads existing photo | Fields populated and BrgyLogoPic loaded photo | Passed |
| 2 | Modify cbCommittee = "Infrastructure & Public Works" and click btnUpdateOfficial | Success dialog appears stating "Official updated successfully." | Success dialog appeared stating "Official updated successfully." | Passed |
| 3 | Verify audit trail | Entry in audittrail created with Action = "UPDATE OFFICIAL" | Entry in audittrail created with Action = "UPDATE OFFICIAL" | Passed |

| TEST CASE SCENARIO: | TC_24_TCS_05 - Archive Official Record with Confirmation |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Select official row and click btnArchiveOfficial | Confirmation dialog appears: 'Archive official Hon. Roberto Gomez?' | Confirmation dialog appeared: 'Archive official Hon. Roberto Gomez?' | Passed |
| 2 | Click 'Yes' | Success dialog appears stating "Official archived successfully."; official is removed from active dgvOfficials grid | Success dialog appeared stating "Official archived successfully." | Passed |
| 3 | Verify audit trail | Entry in audittrail created with Action = "ARCHIVE OFFICIAL" | Entry in audittrail created with Action = "ARCHIVE OFFICIAL" | Passed |

---

| TEST CASE ID | DATE | DESCRIPTION | FUNCTIONALITY |
|---|---|---|---|
| TC_25 | 11/29/2026 | Manage User Accounts with 3-Tier Captain/Super Admin Protection and 9-Module Permission Matrix | User Account Lifecycle, Hierarchy Protection & Canonical RBAC Matrix |

| S# | PRE REQUISITE | S# | TEST DATA |
|---|---|---|---|
| 1 | Log in as Barangay Captain (IsBarangayCaptain = 1) and as non-Captain Super Admin (IsBarangayCaptain = 0) across tests | 1 | Own Account Exclusion: logged-in Super Admin account excluded by UserId <> @CurrentUserId |
| 2 | Navigate to Accounts Management (ManageAllAccounts_Form) | 2 | Valid New Admin: txtFname = "Maria", txtLname = "Santos", txtUname = "encoder_staff", txtPass = "Password#2026", cbRole = "Admin", txtSecCode = generated SEC-XXXX-XXXX |
| 3 | UserAccounts contains Captain, another Super Admin, RecoveryAdmin, and Admin accounts; Forms table contains 9 canonical modules | 3 | 9 Canonical Modules in dgvFormsToAccess: Resident Management (View/Add/Edit/Delete), Resident Import (View/Add), Household Management (View/Add/Edit/Delete), Household Import (View/Add), Household Families (View/Add/Edit), Ayuda Distribution (View/Add/Delete), Ayuda Audit (View/Delete), Reports Generation (View/Add/Edit), View Generated Reports (View) |
|  |  | 4 | Protected Accounts: Captain account, peer Super Admin account, and Master RecoveryAdmin account |
|  |  | 5 | Invalid Passwords: txtPass = "123" (< 8 chars), txtPass = txtUname, duplicate txtUname = "superadmin123" |

| TEST CASE SCENARIO: | TC_25_TCS_01 - Own Account Hidden & Non-Captain Super Admin Role/Captain Controls Locked |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Log in as non-Captain Super Admin and open ManageAllAccounts_Form | Current logged-in user's own account is completely hidden from dgvAccounts (WHERE UserId <> @CurrentUserId) | Logged-in Super Admin's own account was hidden from dgvAccounts | Passed |
| 2 | Inspect cbRole and Captain (cbYes / cbNo) controls while in Add Mode | cbRole defaults and locks to "Admin" (non-Captain Super Admins cannot select "Super Admin"); lblCaptain, cbYes, and cbNo remain hidden | cbRole locked to "Admin" and Captain Yes/No checkboxes remained hidden | Passed |
| 3 | Search own username via txtSearch + BtnSearch | Search query also filters out UserId <> @CurrentUserId so own account never appears | Search results excluded current user's own account | Passed |

| TEST CASE SCENARIO: | TC_25_TCS_02 - Read-Only Protection for Peer Super Admins, Barangay Captain, and RecoveryAdmin |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | As non-Captain Super Admin, double-click a peer Super Admin, Barangay Captain, or RecoveryAdmin row in dgvAccounts | Details load for viewing only; txtFname, txtLname, txtUname, txtPass, txtSecCode are ReadOnly; Generate, cbRole, btnEdit, and btnArchieve are disabled; permissions grid is read-only | Protected account loaded in strict read-only mode with edit/archive controls disabled | Passed |
| 2 | Click the Active (IsActive) checkbox cell on a peer Super Admin / Captain / RecoveryAdmin row in dgvAccounts | dgvAccounts_CellBeginEdit cancels edit (e.Cancel = True) so the checkbox cannot be toggled | Active checkbox remained locked and could not be toggled for protected accounts | Passed |
| 3 | Verify backend guard (UpdateAdminAccount / ArchiveAccount) | ManageAllAccountsLogic.CanCurrentUserModifyTarget returns False for non-Captain Super Admins targeting Super Admin/Captain/RecoveryAdmin | Backend modification and archive guards blocked unauthorized changes | Passed |

| TEST CASE SCENARIO: | TC_25_TCS_03 - Barangay Captain Full Management Authority & RecoveryAdmin Archive Protection |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Log in as Barangay Captain (IsBarangayCaptain = 1) and open ManageAllAccounts_Form | Own Captain account is hidden, but peer Super Admin accounts are editable; selecting cbRole = "Super Admin" shows Captain Yes/No (cbYes/cbNo) checkboxes | Captain account had full edit/archive control over peer Super Admins and Admin accounts | Passed |
| 2 | Select RecoveryAdmin row and click btnArchieve | System blocks archiving RecoveryAdmin even for Barangay Captain with "You do not have permission to archive this account." | RecoveryAdmin remained protected from archiving across all user tiers | Passed |

| TEST CASE SCENARIO: | TC_25_TCS_04 - Create Valid Admin Account Using Consolidated 9-Row Option A Permission Matrix |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtFname = "Maria", txtLname = "Santos", txtUname = "encoder_staff", txtPass = "Password#2026", cbRole = "Admin", and click Generate PictureBox | Generate_Click populates txtSecCode with a fresh "SEC-XXXX-XXXX" code | Fields accepted inputs and Generate produced a valid SEC-XXXX-XXXX key | Passed |
| 2 | Inspect dgvFormsToAccess 9 canonical rows and unavailable action checkboxes | Non-applicable cells (e.g., Edit/Delete on Resident Import & Household Import; View-only on View Generated Reports; Add/Edit on Ayuda Audit) are grayed out, unchecked, and ReadOnly | All 9 canonical modules loaded with unsupported action cells grayed out and locked | Passed |
| 3 | Check View/Add/Edit on Resident Management, Resident Import (View/Add), Household Management (View/Add), and Reports Generation (View), then click btnAdd | Account created with encrypted SecurityKey and UserPermissions saved; dialog shows "Account created successfully!" and generated Security Key; dgvAccounts refreshes | Account created with exact permissions and appeared in dgvAccounts | Passed |

| TEST CASE SCENARIO: | TC_25_TCS_05 - Password Strength & Duplicate Username Validation |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtPass = "123" (< 8 chars) and click btnAdd | Validation dialog displays "Password must be at least 8 characters long." | Validation dialog displayed "Password must be at least 8 characters long." | Passed |
| 2 | Enter txtUname = "testuser" and txtPass = "testuser", then click btnAdd | Validation dialog displays "Password cannot be the same as the username." | Validation dialog displayed "Password cannot be the same as the username." | Passed |
| 3 | Enter existing username in txtUname with valid password and click btnAdd | Dialog displays "Failed to create account. Username may already exist." | Dialog displayed "Failed to create account. Username may already exist." | Passed |

| TEST CASE SCENARIO: | TC_25_TCS_06 - Runtime RBAC Enforcement of Consolidated Permissions on Admin Login |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Edit "encoder_staff" via btnEdit to uncheck CanAdd on Resident Import, Household Management, and Ayuda Audit CanView, then save | Success dialog displays "Account updated successfully!"; UserPermissions table updates cleanly | Updated permissions saved cleanly for "encoder_staff" | Passed |
| 2 | Log in as "encoder_staff" and inspect Dashboard sidebar, ResidentMain_Form, HouseholdMain_Form, and AyudaMain_Form | Dashboard btnHouseholdAdding obeys CanAdd("HouseholdMain_Form"); ResidentMain_Form.BtnImportResidents hides when ResidentImport_Form CanAdd = False; AyudaMain_Form Audit button hides when AyudaAudit_Form CanView = False; ungranted forms deny click/direct open | All 9 canonical permissions strictly enforced button visibility and click guards | Passed |

| TEST CASE SCENARIO: | TC_25_TCS_07 - Search, Archive, and Unarchive Admin Account |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtSearch = "encoder_staff" and click BtnSearch | dgvAccounts filters to show "encoder_staff" with decrypted SecurityKey | dgvAccounts filtered cleanly showing "encoder_staff" | Passed |
| 2 | Select "encoder_staff", click btnArchieve, confirm Yes, then uncheck/recheck Active and click Unarchive | Archive sets IsActive = 0 ("Account archived successfully!"); Unarchive sets IsActive = 1 ("Account unarchived and activated successfully!") | Archive and Unarchive toggled IsActive cleanly with confirmation dialogs | Passed |

---

| TEST CASE ID | DATE | DESCRIPTION | FUNCTIONALITY |
|---|---|---|---|
| TC_26 | 9/28/2026 | Self-Service User Profile and Password Update | Self-Service Account Settings |

| S# | PRE REQUISITE | S# | TEST DATA |
|---|---|---|---|
| 1 | Log in under any valid active account (e.g. admin01) | 1 | Current User: txtCurrentUsername = "admin01" (read-only) |
| 2 | Click btnUserSettings icon on top header to open ManageUserAccount_Form | 2 | Correct Old Password: txtOldPassword = "Admin@2026" |
|  |  | 3 | Incorrect Old Password: txtOldPassword = "WrongPassword#999" |
|  |  | 4 | Valid New Password: txtNewPassword = "NewPass#2026", txtConfirmPassword = "NewPass#2026" |
|  |  | 5 | Short New Password: txtNewPassword = "abc", txtConfirmPassword = "abc" |
|  |  | 6 | Mismatched New Password: txtNewPassword = "NewPass#2026", txtConfirmPassword = "Different#123" |
|  |  | 7 | Password Toggles: SeePassBtn, SeePassBtn2 |

| TEST CASE SCENARIO: | TC_26_TCS_01 - Initial Form Load Pre-Populates Current Username |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Open ManageUserAccount_Form | txtCurrentUsername displays 'admin01' and is locked / read-only; old and new password fields are empty | txtCurrentUsername displayed 'admin01' and was read-only | Passed |

| TEST CASE SCENARIO: | TC_26_TCS_02 - Incorrect Current Password Validation |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtOldPassword = "WrongPassword#999", txtNewPassword = "NewPass#2026", txtConfirmPassword = "NewPass#2026" | Fields accept input | Fields accepted input | Passed |
| 2 | Click btnUpdateProfile button | Error dialog appears stating "Current password is incorrect." | Error dialog appeared stating "Current password is incorrect." | Passed |
| 3 | Observe form state | Password is not changed; txtOldPassword field is cleared and receives focus | Password was not changed; field cleared | Passed |

| TEST CASE SCENARIO: | TC_26_TCS_03 - Short Password Validation (< 6 or 8 Characters) |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtOldPassword = "Admin@2026", txtNewPassword = "abc", txtConfirmPassword = "abc" and click btnUpdateProfile | Error dialog appears stating "Password must be at least 6 characters long." | Error dialog appeared stating "Password must be at least 6 characters long." | Passed |

| TEST CASE SCENARIO: | TC_26_TCS_04 - Password Confirmation Mismatch Validation |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtOldPassword = "Admin@2026", txtNewPassword = "NewPass#2026", txtConfirmPassword = "Different#123" and click btnUpdateProfile | Error dialog appears stating "Passwords do not match. Please try again." | Error dialog appeared stating "Passwords do not match. Please try again." | Passed |

| TEST CASE SCENARIO: | TC_26_TCS_05 - Valid Password Update and Password Visibility Toggle |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtOldPassword = "Admin@2026", txtNewPassword = "NewPass#2026", txtConfirmPassword = "NewPass#2026" | Inputs accept matching valid credentials | Inputs accepted matching valid credentials | Passed |
| 2 | Click SeePassBtn and SeePassBtn2 | New password and confirmation text toggle between masked and plain text | Both boxes toggled between masked and plain text | Passed |
| 3 | Click btnUpdateProfile button | Success dialog appears stating "User account updated successfully." | Success dialog appeared stating "User account updated successfully." | Passed |
| 4 | Click "OK" | ManageUserAccount_Form closes; audit trail records Action = 'UPDATE USER PASSWORD' | Modal closed; audit trail recorded Action = 'UPDATE USER PASSWORD' | Passed |

---

| TEST CASE ID | DATE | DESCRIPTION | FUNCTIONALITY |
|---|---|---|---|
| TC_27 | 9/28/2026 | Generate, Filter, Export, and Print Barangay Official Reports | Report Generation Engine |

| S# | PRE REQUISITE | S# | TEST DATA |
|---|---|---|---|
| 1 | Log in as authorized user | 1 | Demographic Report: cbReportType = "Demographics", cbReportSubType = "Population Summary" |
| 2 | Navigate to Reports module (ReportsMain_Form) | 2 | Ayuda Report: cbReportType = "Ayuda Distribution", cbReportSubType = "Beneficiary Roster" |
| 3 | System database contains active residents, households, and ayuda claim data | 3 | Date Range: dtpStartDate = "10/01/2026", dtpEndDate = "10/31/2026" |
|  |  | 4 | Invalid Date Range: dtpStartDate = "10/31/2026", dtpEndDate = "10/01/2026" |
|  |  | 5 | Actions: btnGenerateReport, btnPrintReport, btnExportPDF, btnExportExcel |

| TEST CASE SCENARIO: | TC_27_TCS_01 - Generate Demographic Summary Report |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Select cbReportType = "Demographics", cbReportSubType = "Population Summary", dtpStartDate = "10/01/2026", dtpEndDate = "10/31/2026" | Dropdowns and date pickers accept filter inputs | Dropdowns and date pickers accepted filter inputs | Passed |
| 2 | Click btnGenerateReport button | reportViewerPanel displays formatted demographic report preview complete with Barangay Maly header, official seal, totals, and signatures | reportViewerPanel displayed formatted report preview with official seal and totals | Passed |
| 3 | Verify audit trail | Entry in audittrail created with Action = "GENERATE REPORT" and Type = "Demographics" | Entry in audittrail created with Action = "GENERATE REPORT" | Passed |

| TEST CASE SCENARIO: | TC_27_TCS_02 - Generate Ayuda Beneficiary Distribution Report |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Select cbReportType = "Ayuda Distribution", cbReportSubType = "Beneficiary Roster" and click btnGenerateReport | reportViewerPanel populates with beneficiary list, distribution dates, quantities received, and releasing staff | reportViewerPanel populated with beneficiary distribution data | Passed |

| TEST CASE SCENARIO: | TC_27_TCS_03 - Export Generated Report to PDF Document |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Click btnExportPDF button and specify destination file path | SaveFileDialog prompts path; system renders and exports PDF file; success dialog states "Report exported to PDF successfully." | SaveFileDialog prompted path; system exported PDF; success dialog appeared | Passed |
| 2 | Open exported PDF in Adobe / Edge viewer | PDF renders all text, table borders, and barangay seal with exact layout fidelity | PDF rendered all text, tables, and seal accurately | Passed |

| TEST CASE SCENARIO: | TC_27_TCS_04 - Export Generated Report to Excel Spreadsheet |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Click btnExportExcel button | SaveFileDialog prompts path; system exports XLSX spreadsheet; success dialog states "Report exported to Excel successfully." | SaveFileDialog prompted path; system exported XLSX; success dialog appeared | Passed |

| TEST CASE SCENARIO: | TC_27_TCS_05 - Print Report Launch |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Click btnPrintReport button | System launches standard Windows Print Preview / Printer Selection dialog | System launched Windows Print Preview dialog | Passed |

| TEST CASE SCENARIO: | TC_27_TCS_06 - Date Range Validation (Start Date After End Date) |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Set dtpStartDate = "10/31/2026" and dtpEndDate = "10/01/2026" and click btnGenerateReport | Error dialog appears stating "Start Date cannot be after End Date." | Error dialog appeared stating "Start Date cannot be after End Date." | Passed |

---

| TEST CASE ID | DATE | DESCRIPTION | FUNCTIONALITY |
|---|---|---|---|
| TC_28 | 9/28/2026 | Add and Edit Custom Report Types and Sub-Types | Report Classification Configuration |

| S# | PRE REQUISITE | S# | TEST DATA |
|---|---|---|---|
| 1 | Open ReportsMain_Form | 1 | Valid New Type: txtTypeName = "Disaster Relief", txtSubTypeName = "Damage Assessment", txtDescription = "Assessment of calamity damages" |
| 2 | Click btnManageReportTypes button to open NewReportType_Form modal | 2 | Blank Name: txtTypeName = "" |
|  |  | 3 | Duplicate Type: txtTypeName = "Demographics" |
|  |  | 4 | Edit Type: modify txtSubTypeName to "Annual Population Audit" |

| TEST CASE SCENARIO: | TC_28_TCS_01 - Create Valid Custom Report Type and Sub-Type |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtTypeName = "Disaster Relief", txtSubTypeName = "Damage Assessment", txtDescription = "Assessment of calamity damages" | Textboxes accept classification inputs | Textboxes accepted classification inputs | Passed |
| 2 | Click btnAddType button | Success dialog appears stating "Report type added successfully." | Success dialog appeared stating "Report type added successfully." | Passed |
| 3 | Click "OK" | dgvReportTypes refreshes showing new classification; ReportsMain_Form dropdowns update | dgvReportTypes refreshed showing new classification | Passed |
| 4 | Verify audit trail | Entry in audittrail created with Action = "ADD REPORT TYPE" | Entry in audittrail created with Action = "ADD REPORT TYPE" | Passed |

| TEST CASE SCENARIO: | TC_28_TCS_02 - Blank Report Type Name Validation |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Leave txtTypeName blank and click btnAddType | Error dialog appears stating "Report type name is required." | Error dialog appeared stating "Report type name is required." | Passed |

| TEST CASE SCENARIO: | TC_28_TCS_03 - Duplicate Report Type Validation |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtTypeName = "Demographics" (existing type) and click btnAddType | Error dialog appears stating "Report type already exists." | Error dialog appeared stating "Report type already exists." | Passed |

| TEST CASE SCENARIO: | TC_28_TCS_04 - Edit Existing Report Type |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Select record in dgvReportTypes and modify txtSubTypeName to 'Annual Population Audit' | Field accepts modification | Field accepted modification | Passed |
| 2 | Click btnUpdateType button | Success dialog appears stating "Report type updated successfully." | Success dialog appeared stating "Report type updated successfully." | Passed |

---

| TEST CASE ID | DATE | DESCRIPTION | FUNCTIONALITY |
|---|---|---|---|
| TC_29 | 9/28/2026 | Browse, Filter, and Re-Open Previously Generated and Saved Report Files | Historical Reports Document Archive |

| S# | PRE REQUISITE | S# | TEST DATA |
|---|---|---|---|
| 1 | Log in as authorized user | 1 | Search Query: txtSearch = "Demographics" |
| 2 | Click btnViewSavedReports on ReportsMain_Form to open ViewGeneratedReports_Form | 2 | Search Query (Zero Results): txtSearch = "NONEXISTENT_REPORT_999" |
| 3 | At least one report file has been generated and saved to the reports directory | 3 | Type Filter: cbFilterType = "Demographics" |
|  |  | 4 | Action Targets: btnOpenReport, btnDeleteReport |

| TEST CASE SCENARIO: | TC_29_TCS_01 - Saved Reports Archive Grid Loads in LIFO Order |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Open ViewGeneratedReports_Form | dgvSavedReports displays all saved report archive entries | dgvSavedReports displayed all saved report archive entries | Passed |
| 2 | Verify columns and order | Columns show Report ID, File Name, Report Type, Generation Date, Generated By, File Path; most recently created file appears in row 1 | Columns displayed complete report details with newest file in row 1 | Passed |

| TEST CASE SCENARIO: | TC_29_TCS_02 - Search and Filter Saved Reports |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtSearch = "Demographics" and click btnSearch | Grid filters to show reports matching 'Demographics' | Grid filtered to show reports matching 'Demographics' | Passed |
| 2 | Select cbFilterType = "Demographics" | Grid displays only Demographic reports | Grid displayed only Demographic reports | Passed |

| TEST CASE SCENARIO: | TC_29_TCS_03 - Open Selected Report with Default System Viewer |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Select a saved PDF report row and click btnOpenReport | System launches default OS application (Adobe Acrobat / Edge) and displays the selected report file | System launched default application displaying the selected report file | Passed |

| TEST CASE SCENARIO: | TC_29_TCS_04 - Delete Saved Report Archive Record with Confirmation |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Select a report row and click btnDeleteReport | Confirmation dialog appears: 'Delete this saved report record?' | Confirmation dialog appeared: 'Delete this saved report record?' | Passed |
| 2 | Click 'Yes' | Success dialog appears stating "Report record deleted successfully."; entry is removed from archive grid; audit trail logs Action = "DELETE GENERATED REPORT" | Success dialog appeared stating "Report record deleted successfully."; audit trail logged | Passed |

---

| TEST CASE ID | DATE | DESCRIPTION | FUNCTIONALITY |
|---|---|---|---|
| TC_30 | 9/28/2026 | Real-Time Audit Trail Logging, Multi-Field Search, Date Filtering, and File Export | Audit Trail / System Security Monitoring |

| S# | PRE REQUISITE | S# | TEST DATA |
|---|---|---|---|
| 1 | Log in as Super Admin | 1 | Search Query: txtSearch = "superadmin" |
| 2 | Navigate to Audit Trail module (Audit_Form) from sidebar | 2 | Search Query (Action): txtSearch = "LOGIN SUCCESS" |
| 3 | System activities have occurred generating entries in audittrail database table | 3 | Action Filter: cbActionFilter = "ADD RESIDENT" |
|  |  | 4 | Date Filter: dtpStartDate = "10/01/2026", dtpEndDate = "10/31/2026" |
|  |  | 5 | Export Targets: btnExportCSV, btnExportExcel |

| TEST CASE SCENARIO: | TC_30_TCS_01 - Audit Trail Grid Loads in LIFO Order with Complete Details |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Open Audit_Form | dgvAuditTrail loads all logged system activities | dgvAuditTrail loaded all system activities | Passed |
| 2 | Verify columns and ordering | Columns show Log ID, Timestamp, Username, Action, Module / Form, Target ID / Details, IP Address; the most recent action appears on top in row 1 | Columns displayed complete audit metadata in LIFO order | Passed |

| TEST CASE SCENARIO: | TC_30_TCS_02 - Search Audit Logs by Username or Keyword |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtSearch = "superadmin" and click btnFilter | Grid filters to show only actions performed by user 'superadmin' | Grid filtered to show actions performed by 'superadmin' | Passed |
| 2 | Enter txtSearch = "LOGIN SUCCESS" and click btnFilter | Grid filters to show all successful login events | Grid filtered to show all successful login events | Passed |
| 3 | Clear txtSearch and click btnFilter | Grid reloads all records | Grid reloaded all records | Passed |

| TEST CASE SCENARIO: | TC_30_TCS_03 - Filter Audit Logs by Action Type and Date Range |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Select cbActionFilter = "ADD RESIDENT" | Grid shows only resident creation log entries | Grid showed only resident creation log entries | Passed |
| 2 | Set dtpStartDate = "10/01/2026" and dtpEndDate = "10/31/2026" and click btnFilter | Grid displays only audit records logged between October 1 and October 31, 2026 | Grid displayed only records within the selected date range | Passed |

| TEST CASE SCENARIO: | TC_30_TCS_04 - Export Audit Trail Logs to CSV / Excel Spreadsheet |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Click btnExportCSV button and choose file path | SaveFileDialog prompts path; system writes CSV file; success dialog states "Audit trail exported successfully." | SaveFileDialog prompted path; system exported CSV file; success dialog appeared | Passed |
| 2 | Click btnExportExcel button | SaveFileDialog prompts path; system writes XLSX file; success dialog appears stating "Audit trail exported to Excel successfully." | SaveFileDialog prompted path; system exported XLSX file; success dialog appeared | Passed |

---

| TEST CASE ID | DATE | DESCRIPTION | FUNCTIONALITY |
|---|---|---|---|
| TC_31 | 9/28/2026 | Create AES-256 Encrypted Database Backup (.brgy) with Custom Notes and Directory Selection | Database Backup & Encrypted File Export |

| S# | PRE REQUISITE | S# | TEST DATA |
|---|---|---|---|
| 1 | Log in as Super Admin | 1 | Valid Backup: txtBackupName = "BrgyMaly_Full_20261013", txtNotes = "Scheduled weekly full database backup", Destination = "C:\Backups" |
| 2 | Navigate to Database module (DatabaseBackupMain_Form / DatabaseBackup_Form) | 2 | Missing File Name: txtBackupName = "" |
| 3 | Target destination folder exists on local storage (e.g. C:\Backups) | 3 | Invalid Folder: txtDestinationFolder = "Z:\NonExistentPath" |
|  |  | 4 | Invalid File Name Characters: txtBackupName = "Backup*2026?/test" |
|  |  | 5 | Confirmation Prompt: Yes / No |

| TEST CASE SCENARIO: | TC_31_TCS_01 - Create Valid AES-256 Encrypted Backup (.brgy File) |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtBackupName = "BrgyMaly_Full_20261013", txtNotes = "Scheduled weekly backup" | Textboxes accept entered text | Textboxes accepted entered text | Passed |
| 2 | Click btnBrowseFolder and select 'C:\Backups' | FolderBrowserDialog sets destination folder path | FolderBrowserDialog set destination folder path | Passed |
| 3 | Click btnStartBackup button | Confirmation dialog appears: 'Start database backup now?' | Confirmation dialog appeared: 'Start database backup now?' | Passed |
| 4 | Click 'Yes' | Progress bar advances during mysqldump and AES-256 encryption; success dialog states "Database backup completed successfully." | Progress bar advanced; encrypted .brgy backup generated; success dialog appeared | Passed |
| 5 | Verify generated file on disk | File 'BrgyMaly_Full_20261013.brgy' exists at C:\Backups; file contains magic header identifier | File 'BrgyMaly_Full_20261013.brgy' verified on disk with valid magic header | Passed |
| 6 | Verify audit trail and backup log | Entry created in backuplogs table and audittrail with Action = "DATABASE BACKUP" | Entry created in backuplogs and audittrail | Passed |

| TEST CASE SCENARIO: | TC_31_TCS_02 - Missing File Name Validation |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Leave txtBackupName blank and click btnStartBackup | Error dialog appears stating "Please enter a file name." | Error dialog appeared stating "Please enter a file name." | Passed |
| 2 | Observe form state | Backup process is not initiated | Backup process was not initiated | Passed |

| TEST CASE SCENARIO: | TC_31_TCS_03 - Non-Existent Destination Folder Validation |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Set txtDestinationFolder = "Z:\NonExistentPath" and click btnStartBackup | Error dialog appears stating "Selected backup folder does not exist." | Error dialog appeared stating "Selected backup folder does not exist." | Passed |

| TEST CASE SCENARIO: | TC_31_TCS_04 - Invalid File Name Characters Validation |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtBackupName = "Backup*2026?/test" and click btnStartBackup | Error dialog appears stating "File name contains invalid characters." | Error dialog appeared stating "File name contains invalid characters." | Passed |

| TEST CASE SCENARIO: | TC_31_TCS_05 - Cancel Backup on Confirmation Dialog |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Fill valid backup inputs and click btnStartBackup | Confirmation dialog appears: 'Start database backup now?' | Confirmation dialog appeared: 'Start database backup now?' | Passed |
| 2 | Click 'No' | Backup process is safely aborted; no file is created | Backup was aborted; no file was created | Passed |

---

| TEST CASE ID | DATE | DESCRIPTION | FUNCTIONALITY |
|---|---|---|---|
| TC_32 | 9/28/2026 | View and Export Database Backup History and Download Audit Logs | Backup Log Management & Export |

| S# | PRE REQUISITE | S# | TEST DATA |
|---|---|---|---|
| 1 | Log in as Super Admin | 1 | Search Query: txtSearch = "BrgyMaly_Full" |
| 2 | Open DatabaseDownloadLogs_Form from Database module | 2 | Search Query (Zero Results): txtSearch = "UNKNOWN_BACKUP_999" |
| 3 | Historical backup records exist in backuplogs table | 3 | Action Targets: btnExportLogs, btnOpenBackupLocation |

| TEST CASE SCENARIO: | TC_32_TCS_01 - Backup Log Grid Loads in LIFO Order |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Open DatabaseDownloadLogs_Form | dgvBackupLogs displays all database backup event records | dgvBackupLogs displayed all backup records | Passed |
| 2 | Verify columns and order | Columns show Log ID, File Name, File Size, Backup Date & Time, Created By, Notes, Status; newest backup appears at top in row 1 | Columns displayed complete backup metadata in LIFO order | Passed |

| TEST CASE SCENARIO: | TC_32_TCS_02 - Search Backup Logs by File Name or User |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtSearch = "BrgyMaly_Full" and click btnSearch | Grid filters to show backups matching 'BrgyMaly_Full' | Grid filtered to show matching backups | Passed |
| 2 | Clear txtSearch and click btnSearch | Grid reloads full backup history | Grid reloaded full backup history | Passed |

| TEST CASE SCENARIO: | TC_32_TCS_03 - Open Backup File Storage Location in Windows Explorer |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Select a backup log row and click btnOpenBackupLocation | System opens Windows Explorer highlighting the directory where the selected .brgy file is saved | Windows Explorer opened to the target backup folder | Passed |

| TEST CASE SCENARIO: | TC_32_TCS_04 - Export Backup Logs to CSV File |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Click btnExportLogs button and specify destination path | SaveFileDialog prompts path; system writes CSV file; success dialog states "Backup logs exported successfully." | SaveFileDialog prompted path; system wrote CSV; success dialog appeared | Passed |

---

| TEST CASE ID | DATE | DESCRIPTION | FUNCTIONALITY |
|---|---|---|---|
| TC_33 | 9/28/2026 | Restore Database from Valid Encrypted .brgy Backup File with Header Verification | Database Recovery & Restoration |

| S# | PRE REQUISITE | S# | TEST DATA |
|---|---|---|---|
| 1 | Log in as Super Admin | 1 | Valid Backup: txtBackupFilePath = "C:\Backups\BrgyMaly_Full_20261013.brgy" |
| 2 | Navigate to Database Restore module (DatabaseRestore_Form) | 2 | Invalid/Corrupted File: txtBackupFilePath = "C:\Backups\invalid_test.brgy" |
| 3 | A valid encrypted backup file 'BrgyMaly_Full_20261013.brgy' is available | 3 | Unselected File: txtBackupFilePath = "" (blank) |
| 4 | A corrupted / non-backup test file 'invalid_test.brgy' is prepared | 4 | Confirmation Prompt: Continue overwrite? Yes / No |

| TEST CASE SCENARIO: | TC_33_TCS_01 - Restore Database from Valid Encrypted .brgy Backup File |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Click btnBrowseBackupFile and select 'C:\Backups\BrgyMaly_Full_20261013.brgy' | txtBackupFilePath populates; system parses and displays backup metadata in lblBackupInfo (Creation Date, Source, Size) | txtBackupFilePath populated; metadata displayed in lblBackupInfo | Passed |
| 2 | Click btnVerifyHeader button | System confirms magic header matches authentic Barangay Maly backup signature | System confirmed authentic magic header signature | Passed |
| 3 | Click btnRestoreDatabase button | Critical warning dialog appears: 'Restoring will overwrite current database data. Continue?' with Yes/No buttons | Critical warning dialog appeared: 'Restoring will overwrite current database data. Continue?' | Passed |
| 4 | Click 'Yes' | Progress bar advances during decryption and MySQL schema/data import; success dialog appears stating "Database restored successfully." | Progress bar advanced during restore; success dialog appeared stating "Database restored successfully." | Passed |
| 5 | Verify system state | Database tables refresh with restored data; system logs audit trail Action = 'DATABASE RESTORE' | Database tables refreshed with restored data; audit trail logged | Passed |

| TEST CASE SCENARIO: | TC_33_TCS_02 - Restore Without Selecting Backup File Validation |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Leave txtBackupFilePath blank and click btnRestoreDatabase | Error dialog appears stating "Please select a backup file first." | Error dialog appeared stating "Please select a backup file first." | Passed |

| TEST CASE SCENARIO: | TC_33_TCS_03 - Corrupted or Invalid Magic Header Rejection |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Select 'invalid_test.brgy' (non-system file) and click btnRestoreDatabase | Error dialog appears stating "The selected file is not a valid Barangay Maly backup file (invalid magic header)." | Error dialog appeared stating "The selected file is not a valid Barangay Maly backup file (invalid magic header)." | Passed |
| 2 | Observe database state | Restore is aborted; current live database records remain untouched | Restore was aborted; database records remained untouched | Passed |

| TEST CASE SCENARIO: | TC_33_TCS_04 - Cancel Restore on Overwrite Confirmation Dialog |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Select valid .brgy backup and click btnRestoreDatabase | Warning dialog appears: 'Restoring will overwrite current database data. Continue?' | Warning dialog appeared: 'Restoring will overwrite current database data. Continue?' | Passed |
| 2 | Click 'No' | Restore operation is safely cancelled; no changes applied to database | Restore operation was cancelled; no changes applied | Passed |

---

| TEST CASE ID | DATE | DESCRIPTION | FUNCTIONALITY |
|---|---|---|---|
| TC_34 | 9/28/2026 | Direct Database Table Content Viewer for Data Auditing and Schema Inspection | Direct Database Table Viewer (Read-Only) |

| S# | PRE REQUISITE | S# | TEST DATA |
|---|---|---|---|
| 1 | Log in as Super Admin | 1 | Table Selection: cbTableList = "residents" |
| 2 | Open DatabaseView_Form from Database module | 2 | Table Selection (Household): cbTableList = "household" |
| 3 | Database contains standard tables (residents, household, ayudaprogram, etc.) | 3 | Table Search: txtSearchData = "Juan" |
|  |  | 4 | Export Target: btnExportTableData |

| TEST CASE SCENARIO: | TC_34_TCS_01 - Select Table from Dropdown and Load Raw Records |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Select cbTableList = "residents" | dgvTableData loads all raw records from residents table; lblRowCount displays 'Total Records: X' | dgvTableData loaded raw records from residents table; lblRowCount displayed record count | Passed |
| 2 | Inspect grid schema | All table columns are accurately displayed (residentid, firstname, lastname, sex, householdid, etc.) | All table columns were accurately displayed | Passed |

| TEST CASE SCENARIO: | TC_34_TCS_02 - Search Data Within Selected Table |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Enter txtSearchData = "Juan" and press Enter | dgvTableData filters rows containing 'Juan' in any column | dgvTableData filtered rows containing 'Juan' | Passed |
| 2 | Clear search box | dgvTableData reloads all rows for the selected table | dgvTableData reloaded all rows | Passed |

| TEST CASE SCENARIO: | TC_34_TCS_03 - Read-Only Constraint Enforcement (Direct Cell Edits Disabled) |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Double-click a cell in dgvTableData or press a key to edit cell text | Grid cell remains non-editable / locked; direct cell edits are completely disabled to preserve raw data integrity | Grid cells remained non-editable / locked preserving raw data integrity | Passed |

| TEST CASE SCENARIO: | TC_34_TCS_04 - Export Selected Table Records to CSV / Excel |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Click btnExportTableData button and choose destination path | SaveFileDialog prompts path; system writes CSV file of selected table; success dialog states "Table data exported successfully." | SaveFileDialog prompted path; system exported CSV file; success dialog appeared | Passed |

---

| TEST CASE ID | DATE | DESCRIPTION | FUNCTIONALITY |
|---|---|---|---|
| TC_35 | 12/7/2026 | Resident LN/FN/MN Ordering, 4-Tab Status Filters, Duplicate Guard, Household Transfer, Moved-Out Relatives Tracking, and Head Succession | Resident & Family Lifecycle Enhancements |

| S# | PRE REQUISITE | S# | TEST DATA |
|---|---|---|---|
| 1 | Migration script migration_2026_12_07.sql applied (ResidentStatus, OriginFamilyId, OriginRelationship, Husband relationship, updated accounts) | 1 | Accounts: captain, itadmin, kagawad1, kagawad2, RecoveryAdmin |
| 2 | User logged in with edit permissions for Residents and Households | 2 | New Resident with Blank Education: LastName = "ZetaTestLN", FirstName = "AlphaHead", DOB = 1985-05-10 |
|  |  | 3 | Quick New Household ("Others"): "Acacia St., House UAT-902" |

| TEST CASE SCENARIO: | TC_35_TCS_01 - Alphabetical LN, FN MN Ordering, 4 Status Pills, and Wide Address Column |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Open ResidentMain_Form at 1366x768 | Four tab pills (Active Residents, Inactive, Deceased, Archived) render cleanly above dgvResidents without overlapping the grid; Household Address column width is >= 350px | Tabs rendered at TabsBottom=155 above DGVTop=163 with zero overlap; HouseholdAddress width measured 420px | Passed |
| 2 | Inspect grid sorting and Dashboard active count parity | Residents are sorted alphabetically by Last Name, First Name, Middle Name; Dashboard total equals Active Residents tab count (Inactive and Deceased excluded) | Grid ordered cleanly LN, FN MN with Status column; Dashboard active count matched Active Residents count (20 = 20) | Passed |

| TEST CASE SCENARIO: | TC_35_TCS_02 - Optional Education Save, Duplicate Name+DOB Rejection, and Deceased Category Lock |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Add resident in ResidentAdding_Form leaving Education Level and Educational Status blank | Record saves cleanly without MySQL NOT NULL error | Resident saved cleanly with optional Education fields blank | Passed |
| 2 | Attempt to add another resident with the exact same Full Name and Date of Birth | System blocks duplicate insert and displays duplicate resident warning | Duplicate insert blocked (ErrorCode=2) with clear message | Passed |
| 3 | Select Status = "Deceased" in Add/Edit Resident form | All checked categories uncheck and Categories checklist disables so deceased residents cannot receive active aid categories | Categories unchecked and locked; deceased resident excluded from Dashboard and Ayuda eligibility | Passed |

| TEST CASE SCENARIO: | TC_35_TCS_03 - Household Transfer, Quick New Household ("Others"), Moved-Out Relatives Toggle, and Head Succession |
|---|---|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Open HouseholdEditFamily_Form for an active family | Family ID box is removed, button column reads "Edit Information", Status column is visible, and members sort Head -> Wife/Husband -> Son/Daughter | Verified no txtFamilyID control, header "Edit Information", ResidentStatus column present, and Head -> Wife -> Son order | Passed |
| 2 | Click "Edit Information" on spouse, choose "Others (Add New Household)" in Household ComboBox, enter "Acacia St., House UAT-902", and save | New household is created; spouse leaves old familymembers table cleanly; OriginFamilyId is recorded on spouse row | New household created and spouse transferred cleanly; old family count decreased to 2 and Show Moved-Out Relatives reported (1) | Passed |
| 3 | Mark Family Head Deceased and run Transfer Head succession to surviving Son | Deceased Head remains visible until succession; TransferFamilyHead promotes Son to Head and moves Former Head to familymembers as "Former Head (Deceased)" | Surviving Son promoted cleanly to Family Head while preserving family record integrity | Passed |

---

| TEST CASE ID | DATE | DESCRIPTION | FUNCTIONALITY |
|---|---|---|---|
| TC_36 | 12/7/2026 | Redesigned Ayuda Beneficiary Grid, Last 2 Ayudas History, No-Prior-First Sorting, Auth PIN Fix, and Print/Export Beneficiary List | Ayuda Beneficiary Selection & Print/Export |

| S# | PRE REQUISITE | S# | TEST DATA |
|---|---|---|---|
| 1 | User logged in as Barangay Captain or authorized Staff in AyudaAdd_Form | 1 | Category Dropdown: "All" (CategoryId = 0) |
| 2 | Active residents exist with and without past ayuda claim history | 2 | Ayuda Entry: Program with Target Category = "All", Selected Resident enrolled |
|  |  | 3 | Export Targets: .xlsx (EPPlus) and .doc (Word) |

| TEST CASE SCENARIO: | TC_36_TCS_01 - Immediate "All" Resident Load, 6-Column Grid, Last 2 Ayudas, and No-Prior-First Sorting |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Open AyudaAdd_Form without changing the category dropdown | Resident Category defaults to "All"; bottom full-width dgvBeneficiaries loads all active non-deceased residents with 11.5pt font and height > 220px | ComboBox defaulted to "All"; dgvBeneficiaries height=390px, font=11.5pt, loaded 22 active residents below action buttons | Passed |
| 2 | Inspect columns and row order in dgvBeneficiaries | Table displays Select checkbox, Full Name (LN, FN MN), Address, Contact #, Last Ayuda 1, and Last Ayuda 2; residents with No Prior Ayuda appear before residents with prior ayuda | All 6 columns verified; residents with zero prior claims sorted cleanly ahead of prior recipients | Passed |

| TEST CASE SCENARIO: | TC_36_TCS_02 - Save "All" Ayuda, Export Beneficiary List (.xlsx / .doc / Print), and Auth PIN Label Alignment |
|---|---|

| Scenario# | DETAILS | EXPECTED RESULT | ACTUAL RESULT | REMARKS |
|---|---|---|---|---|
| 1 | Save Ayuda program with Resident Category = "All" | Record saves cleanly in barangayaid (CategoryId stored as NULL without foreign key error) and prompts to Print/Export Beneficiary List | Saved cleanly to database and generated beneficiary list prompt | Passed |
| 2 | Export selected beneficiaries via AyudaBeneficiaryExportHelper to Excel (.xlsx) and Word (.doc) | Non-empty Excel and Word files are created containing No., Full Name, Address, Contact Number, and Signature columns | Verified valid .xlsx workbook and .doc document containing selected beneficiary details | Passed |
| 3 | Open AyudaAuthPin_Form modal dialog | Header label AuthPinLbl fits completely inside dialog bounds without clipping behind ExitBtn | Verified LblRight=455 < ExitLeft=464 with zero overlap | Passed |

---
