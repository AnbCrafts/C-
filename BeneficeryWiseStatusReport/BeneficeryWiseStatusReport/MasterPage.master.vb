Imports BD_PROLEAD.Web
Imports System.Data
Imports System.Data.SqlTypes


Partial Class MasterPage
    Inherits System.Web.UI.MasterPage

    'Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
    '    Dim userInfo As BD_PROLEADUserEntity = New BD_PROLEADUserEntity()

    '    If (Not (Session(Constant.SessionKeys.UserInfo) Is Nothing)) Then
    '        userInfo = CType(Session(Constant.SessionKeys.UserInfo), BD_PROLEADUserEntity)
    '        If userInfo.OtpValidateYnEntity.ToUpper.Equals("Y") Then
    '            'lblCompany.Text = Constant.Common.Company
    '            hyperUserId.Text = "Hi, " + userInfo.userIDEntity
    '            lblPullOutUserId.Text = userInfo.userIDEntity
    '            'lblPullOutUserEmpId.Text = IIf(userInfo.userEmpIdEntity.Equals(String.Empty), "NA", userInfo.userEmpIdEntity)
    '            lblPullOutUserName.Text = userInfo.userFirstNameEntity & " " & userInfo.userLastNameEntity
    '            'lblPullOutUserGroupCode.Text = userInfo.userGroupCodeEntity
    '            'lblPullOutUserRegion.Text = userInfo.userRegionEntity
    '            'lblPullOutUserBranch.Text = userInfo.userBranchEntity
    '            lblPullOutUserDepartment.Text = IIf(userInfo.userRealDepartmentEntity.Equals(String.Empty), "NA", userInfo.userRealDepartmentEntity)
    '        Else
    '            Response.Redirect("~/Login.aspx", True)
    '        End If
    '    Else
    '        Response.Redirect("~/Login.aspx", True)
    '    End If

    'End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim userInfo As BD_PROLEADUserEntity = New BD_PROLEADUserEntity()

        If (Not (Session(Constant.SessionKeys.UserInfo) Is Nothing)) Then
            userInfo = CType(Session(Constant.SessionKeys.UserInfo), BD_PROLEADUserEntity)
            Dim fileName As String = System.IO.Path.GetFileName(Page.AppRelativeVirtualPath)
            Dim isPasswordExpired As Boolean = String.Equals(userInfo.userPasswordExpYNEntity, "Y", StringComparison.OrdinalIgnoreCase)

            ' Force change-password only when password is expired. Skip for the change-password page itself and for murthy.
            If isPasswordExpired AndAlso Not fileName.ToUpper.Equals("CHANGEPASSWORD.ASPX") AndAlso Not userInfo.userIDEntity.ToLower.Equals("murthy") Then
                Response.Redirect("ChangePassword.aspx", True)
                Return
            End If

            hyperUserId.Text = "Hi, " + userInfo.userIDEntity
            lblPullOutUserId.Text = userInfo.userIDEntity
            lblPullOutUserName.Text = userInfo.userFirstNameEntity & " " & userInfo.userLastNameEntity
            lblPullOutUserDepartment.Text = IIf(userInfo.userRealDepartmentEntity.Equals(String.Empty), "NA", userInfo.userRealDepartmentEntity)
        Else
            Response.Redirect("~/Login.aspx", True)
        End If

    End Sub
End Class

