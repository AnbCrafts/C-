<%@ Application Language="VB" %>
<%@ Import Namespace="BD_PROLEAD.Web" %>

<script runat="server">

    Sub Application_Start(ByVal sender As Object, ByVal e As EventArgs)
        ' Code that runs on application startup
    End Sub
    
    Sub Application_End(ByVal sender As Object, ByVal e As EventArgs)
        ' Code that runs on application shutdown
    End Sub
        
    Sub Application_Error(ByVal sender As Object, ByVal e As EventArgs)
        ' Code that runs when an unhandled error occurs
    End Sub

    Sub Session_Start(ByVal sender As Object, ByVal e As EventArgs)
        If Session(Constant.SessionKeys.UserInfo) Is Nothing Then
            Dim userInfo As New BD_PROLEADUserEntity()
            userInfo.userIDEntity = "testuser"
            userInfo.userFirstNameEntity = "Test"
            userInfo.userLastNameEntity = "User"
            userInfo.userRealDepartmentEntity = "IT"
            userInfo.userPasswordExpYNEntity = "N"
            Session(Constant.SessionKeys.UserInfo) = userInfo
        End If
    End Sub

    Sub Session_End(ByVal sender As Object, ByVal e As EventArgs)
        ' Code that runs when a session ends.
    End Sub
       
</script>