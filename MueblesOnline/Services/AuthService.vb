Imports System.Data
Imports Oracle.ManagedDataAccess.Client
Imports MueblesOnline.Infrastructure.Oracle

Namespace Services
    Public Class AuthService
        Private ReadOnly _executor As OracleProcedureExecutor

        Public Sub New(connectionString As String)
            _executor = New OracleProcedureExecutor(connectionString)
        End Sub

        Public Function Login(userLogin As String, password As String, ByRef code As Integer, ByRef message As String) As AuthenticatedUserViewModel
            Dim dt = _executor.ExecuteReader(
                "PKG_MUE_USUARIO.PR_USUARIO_LOGIN",
                Sub(cmd)
                    cmd.Parameters.Add("P_USU_LOGIN", OracleDbType.Varchar2, userLogin, ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_PASSWORD_HASH", OracleDbType.Varchar2, password, ParameterDirection.Input)
                    cmd.Parameters.Add("O_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output
                End Sub,
                "O_CURSOR",
                code,
                message
            )

            If code <> 0 OrElse dt.Rows.Count = 0 Then
                If code = 0 Then
                    code = 1
                    message = "Credenciales inválidas."
                End If
                Return Nothing
            End If

            Dim row = dt.Rows(0)
            Return New AuthenticatedUserViewModel With {
                .UserId = Convert.ToInt32(row("USU_USUARIO")),
                .Login = Convert.ToString(row("USU_LOGIN")),
                .RoleId = Convert.ToInt32(row("ROL_ROL")),
                .UserType = SafeString(row, "USU_TIPO_USUARIO"),
                .Email = SafeString(row, "USU_CORREO"),
                .FullName = (Convert.ToString(row("USU_PRIMER_NOMBRE")) & " " & Convert.ToString(row("USU_PRIMER_APELLIDO"))).Trim()
            }
        End Function

        Public Function GetProfile(userId As Integer, ByRef code As Integer, ByRef message As String) As UserProfileViewModel
            Dim dt = _executor.ExecuteReader(
                "PKG_MUE_USUARIO.PR_USUARIO_MI_PERFIL_OBTENER",
                Sub(cmd)
                    cmd.Parameters.Add("P_USU_USUARIO", OracleDbType.Int32, userId, ParameterDirection.Input)
                    cmd.Parameters.Add("O_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output
                End Sub,
                "O_CURSOR",
                code,
                message
            )

            If code <> 0 OrElse dt.Rows.Count = 0 Then
                Return Nothing
            End If

            Dim row = dt.Rows(0)
            Return New UserProfileViewModel With {
                .UserId = SafeInt(row, "USU_USUARIO"),
                .RoleId = SafeInt(row, "ROL_ROL"),
                .Login = SafeString(row, "USU_LOGIN"),
                .FirstName = SafeString(row, "USU_PRIMER_NOMBRE"),
                .MiddleName = SafeString(row, "USU_SEGUNDO_NOMBRE"),
                .LastName = SafeString(row, "USU_PRIMER_APELLIDO"),
                .SecondLastName = SafeString(row, "USU_SEGUNDO_APELLIDO"),
                .HomePhone = SafeNullableInt(row, "USU_TELEFONO_RESIDENCIA"),
                .MobilePhone = SafeNullableInt(row, "USU_TELEFONO_CELULAR"),
                .Zone = SafeNullableInt(row, "USU_ZONA"),
                .Municipality = SafeString(row, "USU_MUNICIPIO"),
                .Department = SafeString(row, "USU_DEPARTAMENTO"),
                .City = SafeString(row, "USU_CIUDAD"),
                .Country = SafeString(row, "USU_PAIS"),
                .Email = SafeString(row, "USU_CORREO"),
                .UserType = SafeString(row, "USU_TIPO_USUARIO")
            }
        End Function

        Public Sub UpdateProfile(model As UserProfileViewModel, ByRef code As Integer, ByRef message As String)
            _executor.ExecuteNonQuery(
                "PKG_MUE_USUARIO.PR_USUARIO_PERFIL_ACTUALIZAR",
                Sub(cmd)
                    cmd.Parameters.Add("P_USU_USUARIO", OracleDbType.Int32, model.UserId, ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_PRIMER_NOMBRE", OracleDbType.Varchar2, model.FirstName, ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_SEGUNDO_NOMBRE", OracleDbType.Varchar2, model.MiddleName, ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_PRIMER_APELLIDO", OracleDbType.Varchar2, model.LastName, ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_SEGUNDO_APELLIDO", OracleDbType.Varchar2, model.SecondLastName, ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_CORREO", OracleDbType.Varchar2, model.Email, ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_TELEFONO_RESIDENCIA", OracleDbType.Int32, ToDbValue(model.HomePhone), ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_TELEFONO_CELULAR", OracleDbType.Int32, ToDbValue(model.MobilePhone), ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_ZONA", OracleDbType.Int32, ToDbValue(model.Zone), ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_MUNICIPIO", OracleDbType.Varchar2, model.Municipality, ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_DEPARTAMENTO", OracleDbType.Varchar2, model.Department, ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_CIUDAD", OracleDbType.Varchar2, model.City, ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_PAIS", OracleDbType.Varchar2, model.Country, ParameterDirection.Input)
                End Sub,
                code,
                message
            )
        End Sub

        Public Sub ChangePassword(userId As Integer, currentPassword As String, newPassword As String, ByRef code As Integer, ByRef message As String)
            _executor.ExecuteNonQuery(
                "PKG_MUE_USUARIO.PR_USUARIO_CAMBIAR_PASSWORD",
                Sub(cmd)
                    cmd.Parameters.Add("P_USU_USUARIO", OracleDbType.Int32, userId, ParameterDirection.Input)
                    cmd.Parameters.Add("P_PASSWORD_ACTUAL", OracleDbType.Varchar2, currentPassword, ParameterDirection.Input)
                    cmd.Parameters.Add("P_PASSWORD_NUEVO", OracleDbType.Varchar2, newPassword, ParameterDirection.Input)
                End Sub,
                code,
                message
            )
        End Sub

        Private Shared Function SafeString(row As DataRow, column As String) As String
            If Not row.Table.Columns.Contains(column) OrElse row.IsNull(column) Then
                Return String.Empty
            End If
            Return Convert.ToString(row(column))
        End Function

        Private Shared Function SafeInt(row As DataRow, column As String) As Integer
            If Not row.Table.Columns.Contains(column) OrElse row.IsNull(column) Then
                Return 0
            End If
            Return Convert.ToInt32(row(column))
        End Function

        Private Shared Function SafeNullableInt(row As DataRow, column As String) As Integer?
            If Not row.Table.Columns.Contains(column) OrElse row.IsNull(column) Then
                Return Nothing
            End If
            Return Convert.ToInt32(row(column))
        End Function

        Private Shared Function ToDbValue(value As Integer?) As Object
            If value.HasValue Then
                Return value.Value
            End If
            Return DBNull.Value
        End Function
    End Class
End Namespace
