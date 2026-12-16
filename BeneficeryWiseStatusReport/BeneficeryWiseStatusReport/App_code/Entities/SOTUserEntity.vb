'**************************************************
'Copyright	    : BD_PROLEAD, MCC, KOLKATA
'Source	        : App_Code/Entities/BD_PROLEADUserEntity.vb
'Created Date	: 06-December-2007
'Created By	    : Saravanan
'Version	    : R01.00.00
'Description	: Code behind file for Red User Class

'Modified By       Modified On       Version         Reason

'*************************************************************

Imports Microsoft.VisualBasic
Namespace BD_PROLEAD.Web

    Public Class BD_PROLEADUserEntity

        Private userID As String
        Private userPWD As String
        Private userFirstName As String
        Private userLastName As String
        Private userGroupCode As String
        Private userEmail As String
        Private userDepartment As String
        Private userRealDepartment As String
        Private userStatus As String
        Private currentFinancialYear As String
        Private currentFinancialYearRange As String
        Private userDepotCode As String
        Private mobileNo As String
        Private passwordExpYn As String
        Private validateOtpYn As String
        Public Sub New()

            userID = String.Empty
            userPWD = String.Empty
            userFirstName = String.Empty
            userLastName = String.Empty
            userGroupCode = String.Empty
            userEmail = String.Empty
            userDepartment = String.Empty
            userRealDepartment = String.Empty
            userStatus = String.Empty
            currentFinancialYear = String.Empty
            currentFinancialYearRange = String.Empty
            userDepotCode = String.Empty
            mobileNo = String.Empty
            passwordExpYn = String.Empty
            validateOtpYn = String.Empty
        End Sub
        Public Property userDepotCodeEntity() As String
            Get
                Return userDepotCode
            End Get
            Set(ByVal value As String)
                userDepotCode = value
            End Set
        End Property
        'Login User ID
        Public Property userIDEntity() As String
            Get
                Return userID
            End Get
            Set(ByVal value As String)
                userID = value
            End Set
        End Property

        'Login User Password
        Public Property userPWDEntity() As String
            Get
                Return userPWD
            End Get
            Set(ByVal value As String)
                userPWD = value
            End Set
        End Property

        'Login User FirstName
        Public Property userFirstNameEntity() As String
            Get
                Return userFirstName
            End Get
            Set(ByVal value As String)
                userFirstName = value
            End Set
        End Property

        'Login User LastName
        Public Property userLastNameEntity() As String
            Get
                Return userLastName
            End Get
            Set(ByVal value As String)
                userLastName = value
            End Set
        End Property

        'Login User GroupCode
        Public Property userGroupCodeEntity() As String
            Get
                Return userGroupCode
            End Get
            Set(ByVal value As String)
                userGroupCode = value
            End Set
        End Property

        'Login User Email
        Public Property userEmailEntity() As String
            Get
                Return userEmail
            End Get
            Set(ByVal value As String)
                userEmail = value
            End Set
        End Property

        'Login User Department
        Public Property userDepartmentEntity() As String
            Get
                Return userDepartment
            End Get
            Set(ByVal value As String)
                userDepartment = value
            End Set
        End Property

        'Login User Real Department
        Public Property userRealDepartmentEntity() As String
            Get
                Return userRealDepartment
            End Get
            Set(ByVal value As String)
                userRealDepartment = value
            End Set
        End Property

        Public Property userStatusEntity() As String
            Get
                Return userStatus
            End Get
            Set(ByVal value As String)
                userStatus = value
            End Set
        End Property

        'Current Financial Year
        Public Property currentFinancialYearEntity() As String
            Get
                Return currentFinancialYear
            End Get
            Set(ByVal value As String)
                currentFinancialYear = value
            End Set
        End Property

        'Current Financial Year Range
        Public Property currentFinancialYearRangeEntity() As String
            Get
                Return currentFinancialYearRange
            End Get
            Set(ByVal value As String)
                currentFinancialYearRange = value
            End Set
        End Property

        Public Property userMobileEntity() As String
            Get
                Return mobileNo
            End Get
            Set(ByVal value As String)
                mobileNo = value
            End Set
        End Property
        Public Property userPasswordExpYNEntity() As String
            Get
                Return passwordExpYn
            End Get
            Set(ByVal value As String)
                passwordExpYn = value
            End Set
        End Property
        Public Property OtpValidateYnEntity() As String
            Get
                Return validateOtpYn
            End Get
            Set(ByVal value As String)
                validateOtpYn = value
            End Set
        End Property

    End Class

End Namespace
