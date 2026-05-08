Imports System.Data
Imports Oracle.ManagedDataAccess.Client
Imports System.Linq
Imports MueblesOnline.Infrastructure.Oracle

Namespace Services
    Public Class ClientService
        Private ReadOnly _executor As OracleProcedureExecutor

        Public Sub New(connectionString As String)
            _executor = New OracleProcedureExecutor(connectionString)
        End Sub

        Public Function ListClients(documentText As String, nameFilter As String, emailFilter As String, ByRef code As Integer, ByRef message As String) As List(Of ClientViewModel)
            Dim dt = _executor.ExecuteReader(
                "PKG_MUE_USUARIO.PR_USUARIO_LISTAR",
                Sub(cmd)
                    cmd.Parameters.Add("P_DOCUMENTO_TEXTO", OracleDbType.Varchar2, ToDbValue(NullIfWhiteSpace(documentText)), ParameterDirection.Input)
                    cmd.Parameters.Add("P_NOMBRE", OracleDbType.Varchar2, NullIfWhiteSpace(nameFilter), ParameterDirection.Input)
                    cmd.Parameters.Add("P_EMAIL", OracleDbType.Varchar2, NullIfWhiteSpace(emailFilter), ParameterDirection.Input)
                    cmd.Parameters.Add("O_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output
                End Sub,
                "O_CURSOR",
                code,
                message
            )

            Dim clients = dt.AsEnumerable().Select(Function(r) New ClientViewModel With {
                .UserId = SafeInt(r, "USU_USUARIO"),
                .RoleId = SafeInt(r, "ROL_ROL"),
                .Login = SafeString(r, "USU_LOGIN"),
                .DocumentNumber = SafeLong(r, "USU_NUMERO_DOCUMENTO"),
                .FirstName = SafeString(r, "USU_PRIMER_NOMBRE"),
                .LastName = SafeString(r, "USU_PRIMER_APELLIDO"),
                .Country = SafeString(r, "USU_PAIS"),
                .Email = SafeString(r, "USU_CORREO"),
                .UserType = SafeString(r, "USU_TIPO_USUARIO"),
                .IsActive = SafeInt(r, "USU_ACTIVO")
            }).ToList()

            ' Compatibilidad: en BD antiguas PR_USUARIO_LISTAR no devuelve USU_ACTIVO.
            If Not dt.Columns.Contains("USU_ACTIVO") Then
                For Each c In clients
                    c.IsActive = ResolveUserActive(c.UserId, fallback:=c.IsActive)
                Next
            End If

            Return clients
        End Function

        Public Function ListUsers(documentText As String, nameFilter As String, emailFilter As String, roleId As Integer?, ByRef code As Integer, ByRef message As String) As List(Of ClientViewModel)
            Dim dt As DataTable = Nothing
            Dim usedFallback As Boolean = False

            Try
                dt = _executor.ExecuteReader(
                    "PKG_MUE_USUARIO.PR_USUARIO_LISTAR_GESTION",
                    Sub(cmd)
                        cmd.Parameters.Add("P_DOCUMENTO_TEXTO", OracleDbType.Varchar2, ToDbValue(NullIfWhiteSpace(documentText)), ParameterDirection.Input)
                        cmd.Parameters.Add("P_NOMBRE", OracleDbType.Varchar2, NullIfWhiteSpace(nameFilter), ParameterDirection.Input)
                        cmd.Parameters.Add("P_EMAIL", OracleDbType.Varchar2, NullIfWhiteSpace(emailFilter), ParameterDirection.Input)
                        cmd.Parameters.Add("P_ROL_ROL", OracleDbType.Int32, If(roleId.HasValue, CType(roleId.Value, Object), DBNull.Value), ParameterDirection.Input)
                        cmd.Parameters.Add("O_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output
                    End Sub,
                    "O_CURSOR",
                    code,
                    message
                )
            Catch ex As OracleException
                Dim normalized = ex.Message.ToLowerInvariant()
                Dim missingGestionProc = normalized.Contains("pr_usuario_listar_gestion") AndAlso
                    (normalized.Contains("se debe declarar") OrElse normalized.Contains("must be declared"))

                If Not missingGestionProc Then
                    Throw
                End If

                usedFallback = True
                dt = _executor.ExecuteReader(
                    "PKG_MUE_USUARIO.PR_USUARIO_LISTAR",
                    Sub(cmd)
                        cmd.Parameters.Add("P_DOCUMENTO_TEXTO", OracleDbType.Varchar2, ToDbValue(NullIfWhiteSpace(documentText)), ParameterDirection.Input)
                        cmd.Parameters.Add("P_NOMBRE", OracleDbType.Varchar2, NullIfWhiteSpace(nameFilter), ParameterDirection.Input)
                        cmd.Parameters.Add("P_EMAIL", OracleDbType.Varchar2, NullIfWhiteSpace(emailFilter), ParameterDirection.Input)
                        cmd.Parameters.Add("O_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output
                    End Sub,
                    "O_CURSOR",
                    code,
                    message
                )
            End Try

            Dim users = dt.AsEnumerable().Select(Function(r) New ClientViewModel With {
                .UserId = SafeInt(r, "USU_USUARIO"),
                .RoleId = SafeInt(r, "ROL_ROL"),
                .Login = SafeString(r, "USU_LOGIN"),
                .DocumentNumber = SafeLong(r, "USU_NUMERO_DOCUMENTO"),
                .FirstName = SafeString(r, "USU_PRIMER_NOMBRE"),
                .LastName = SafeString(r, "USU_PRIMER_APELLIDO"),
                .Email = SafeString(r, "USU_CORREO"),
                .UserType = SafeString(r, "USU_TIPO_USUARIO"),
                .IsActive = SafeInt(r, "USU_ACTIVO")
            }).ToList()

            If usedFallback AndAlso roleId.HasValue Then
                users = users.Where(Function(u) u.RoleId = roleId.Value).ToList()
            End If

            ' Compatibilidad: en fallback, PR_USUARIO_LISTAR no trae USU_ACTIVO.
            If usedFallback Then
                For Each u In users
                    u.IsActive = ResolveUserActive(u.UserId, fallback:=u.IsActive)
                Next
            End If

            Return users
        End Function

        Public Sub ChangeUserStatus(userId As Integer, isActive As Integer, ByRef code As Integer, ByRef message As String)
            _executor.ExecuteNonQuery(
                "PKG_MUE_USUARIO.PR_USUARIO_CAMBIAR_ESTADO",
                Sub(cmd)
                    cmd.Parameters.Add("P_USU_USUARIO", OracleDbType.Int32, userId, ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_ACTIVO", OracleDbType.Int32, isActive, ParameterDirection.Input)
                End Sub,
                code,
                message
            )
        End Sub

        Public Sub SyncUserTypeByRole(userId As Integer, roleId As Integer, ByRef code As Integer, ByRef message As String)
            Dim targetType = If(roleId = AppCatalogSettings.AdminRoleId, AppCatalogSettings.UserTypeAdminChar, AppCatalogSettings.UserTypeClientChar)
            Try
                _executor.ExecuteNonQuery(
                    "PKG_MUE_USUARIO.PR_USUARIO_ACTUALIZAR_TIPO",
                    Sub(cmd)
                        cmd.Parameters.Add("P_USU_USUARIO", OracleDbType.Int32, userId, ParameterDirection.Input)
                        cmd.Parameters.Add("P_USU_TIPO_USUARIO", OracleDbType.Varchar2, targetType, ParameterDirection.Input)
                    End Sub,
                    code,
                    message
                )
            Catch ex As OracleException
                Dim normalized = ex.Message.ToLowerInvariant()
                Dim missingProc = normalized.Contains("pr_usuario_actualizar_tipo") AndAlso
                    (normalized.Contains("se debe declarar") OrElse normalized.Contains("must be declared"))

                If Not missingProc Then
                    Throw
                End If

                ' Compatibilidad con BD donde aún no existe el procedimiento.
                code = 0
                message = "Compatibilidad: PR_USUARIO_ACTUALIZAR_TIPO no existe en esta BD, se omite sincronización de tipo."
            End Try
        End Sub

        Public Function GetClient(userId As Integer, ByRef code As Integer, ByRef message As String) As ClientViewModel
            Dim dt = _executor.ExecuteReader(
                "PKG_MUE_USUARIO.PR_USUARIO_OBTENER",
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

            Dim r = dt.Rows(0)
            Dim tdcTipo = SafeInt(r, "TDC_TIPO_DOCUMENTO")
            If tdcTipo < 1 Then
                tdcTipo = AppCatalogSettings.DocumentTypeDpiId
            End If
            Return New ClientViewModel With {
                .UserId = SafeInt(r, "USU_USUARIO"),
                .RoleId = SafeInt(r, "ROL_ROL"),
                .DocumentTypeId = tdcTipo,
                .ProfessionId = SafeNullableInt(r, "PRF_PROFESION"),
                .Login = SafeString(r, "USU_LOGIN"),
                .IsActive = SafeInt(r, "USU_ACTIVO"),
                .DocumentNumber = SafeLong(r, "USU_NUMERO_DOCUMENTO"),
                .NIT = FormatNitForForm(SafeNullableLong(r, "USU_NIT")),
                .FirstName = SafeString(r, "USU_PRIMER_NOMBRE"),
                .MiddleName = SafeString(r, "USU_SEGUNDO_NOMBRE"),
                .LastName = SafeString(r, "USU_PRIMER_APELLIDO"),
                .SecondLastName = SafeString(r, "USU_SEGUNDO_APELLIDO"),
                .BirthDate = SafeNullableDate(r, "USU_FECHA_DE_NACIMIENTO"),
                .HomePhone = SafeNullableLong(r, "USU_TELEFONO_RESIDENCIA"),
                .MobilePhone = SafeNullableLong(r, "USU_TELEFONO_CELULAR"),
                .Zone = SafeNullableInt(r, "USU_ZONA"),
                .Municipality = SafeString(r, "USU_MUNICIPIO"),
                .Department = SafeString(r, "USU_DEPARTAMENTO"),
                .City = SafeString(r, "USU_CIUDAD"),
                .Country = SafeString(r, "USU_PAIS"),
                .Email = SafeString(r, "USU_CORREO"),
                .UserType = SafeString(r, "USU_TIPO_USUARIO")
            }
        End Function

        Public Function GetUserById(userId As Integer, ByRef code As Integer, ByRef message As String) As ClientViewModel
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

            Dim r = dt.Rows(0)
            Dim tdcTipo = SafeInt(r, "TDC_TIPO_DOCUMENTO")
            If tdcTipo < 1 Then
                tdcTipo = AppCatalogSettings.DocumentTypeDpiId
            End If
            Return New ClientViewModel With {
                .UserId = SafeInt(r, "USU_USUARIO"),
                .RoleId = SafeInt(r, "ROL_ROL"),
                .DocumentTypeId = tdcTipo,
                .ProfessionId = SafeNullableInt(r, "PRF_PROFESION"),
                .Login = SafeString(r, "USU_LOGIN"),
                .IsActive = SafeInt(r, "USU_ACTIVO"),
                .DocumentNumber = SafeLong(r, "USU_NUMERO_DOCUMENTO"),
                .NIT = FormatNitForForm(SafeNullableLong(r, "USU_NIT")),
                .FirstName = SafeString(r, "USU_PRIMER_NOMBRE"),
                .MiddleName = SafeString(r, "USU_SEGUNDO_NOMBRE"),
                .LastName = SafeString(r, "USU_PRIMER_APELLIDO"),
                .SecondLastName = SafeString(r, "USU_SEGUNDO_APELLIDO"),
                .BirthDate = SafeNullableDate(r, "USU_FECHA_DE_NACIMIENTO"),
                .HomePhone = SafeNullableLong(r, "USU_TELEFONO_RESIDENCIA"),
                .MobilePhone = SafeNullableLong(r, "USU_TELEFONO_CELULAR"),
                .Zone = SafeNullableInt(r, "USU_ZONA"),
                .Municipality = SafeString(r, "USU_MUNICIPIO"),
                .Department = SafeString(r, "USU_DEPARTAMENTO"),
                .City = SafeString(r, "USU_CIUDAD"),
                .Country = SafeString(r, "USU_PAIS"),
                .Email = SafeString(r, "USU_CORREO"),
                .UserType = SafeString(r, "USU_TIPO_USUARIO")
            }
        End Function

        Public Sub CreateClient(model As ClientViewModel, ByRef code As Integer, ByRef message As String)
            _executor.ExecuteNonQuery(
                "PKG_MUE_USUARIO.PR_USUARIO_INSERTAR",
                Sub(cmd)
                    cmd.Parameters.Add("P_ROL_ROL", OracleDbType.Int32, model.RoleId, ParameterDirection.Input)
                    cmd.Parameters.Add("P_TDC_TIPO_DOCUMENTO", OracleDbType.Int32, model.DocumentTypeId, ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRF_PROFESION", OracleDbType.Int32, ToDbValue(model.ProfessionId), ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_LOGIN", OracleDbType.Varchar2, model.Login, ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_PASSWORD_HASH", OracleDbType.Varchar2, model.Password, ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_ACTIVO", OracleDbType.Int32, model.IsActive, ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_NUMERO_DOCUMENTO", OracleDbType.Int64, model.DocumentNumber.Value, ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_PRIMER_NOMBRE", OracleDbType.Varchar2, model.FirstName, ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_SEGUNDO_NOMBRE", OracleDbType.Varchar2, model.MiddleName, ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_PRIMER_APELLIDO", OracleDbType.Varchar2, model.LastName, ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_SEGUNDO_APELLIDO", OracleDbType.Varchar2, model.SecondLastName, ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_FECHA_DE_NACIMIENTO", OracleDbType.Date, ToDbValue(model.BirthDate), ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_TELEFONO_RESIDENCIA", OracleDbType.Int64, ToDbValue(model.HomePhone), ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_TELEFONO_CELULAR", OracleDbType.Int64, ToDbValue(model.MobilePhone), ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_ZONA", OracleDbType.Int32, ToDbValue(model.Zone), ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_MUNICIPIO", OracleDbType.Varchar2, model.Municipality, ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_DEPARTAMENTO", OracleDbType.Varchar2, model.Department, ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_CIUDAD", OracleDbType.Varchar2, model.City, ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_PAIS", OracleDbType.Varchar2, model.Country, ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_CORREO", OracleDbType.Varchar2, model.Email, ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_NIT", OracleDbType.Int64, ToDbValue(ParseNit(model.NIT)), ParameterDirection.Input)
                    cmd.Parameters.Add("O_USU_USUARIO", OracleDbType.Int32).Direction = ParameterDirection.Output
                End Sub,
                code,
                message
            )
        End Sub

        Public Sub UpdateClient(model As ClientViewModel, ByRef code As Integer, ByRef message As String)
            _executor.ExecuteNonQuery(
                "PKG_MUE_USUARIO.PR_USUARIO_ACTUALIZAR",
                Sub(cmd)
                    cmd.Parameters.Add("P_USU_USUARIO", OracleDbType.Int32, model.UserId, ParameterDirection.Input)
                    cmd.Parameters.Add("P_ROL_ROL", OracleDbType.Int32, model.RoleId, ParameterDirection.Input)
                    cmd.Parameters.Add("P_TDC_TIPO_DOCUMENTO", OracleDbType.Int32, model.DocumentTypeId, ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRF_PROFESION", OracleDbType.Int32, ToDbValue(model.ProfessionId), ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_LOGIN", OracleDbType.Varchar2, model.Login, ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_NUMERO_DOCUMENTO", OracleDbType.Int64, model.DocumentNumber.Value, ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_PRIMER_NOMBRE", OracleDbType.Varchar2, model.FirstName, ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_SEGUNDO_NOMBRE", OracleDbType.Varchar2, model.MiddleName, ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_PRIMER_APELLIDO", OracleDbType.Varchar2, model.LastName, ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_SEGUNDO_APELLIDO", OracleDbType.Varchar2, model.SecondLastName, ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_FECHA_DE_NACIMIENTO", OracleDbType.Date, ToDbValue(model.BirthDate), ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_TELEFONO_RESIDENCIA", OracleDbType.Int64, ToDbValue(model.HomePhone), ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_TELEFONO_CELULAR", OracleDbType.Int64, ToDbValue(model.MobilePhone), ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_ZONA", OracleDbType.Int32, ToDbValue(model.Zone), ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_MUNICIPIO", OracleDbType.Varchar2, model.Municipality, ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_DEPARTAMENTO", OracleDbType.Varchar2, model.Department, ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_CIUDAD", OracleDbType.Varchar2, model.City, ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_PAIS", OracleDbType.Varchar2, model.Country, ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_CORREO", OracleDbType.Varchar2, model.Email, ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_NIT", OracleDbType.Int64, ToDbValue(ParseNit(model.NIT)), ParameterDirection.Input)
                End Sub,
                code,
                message
            )
        End Sub

        Public Sub DeleteClient(userId As Integer, ByRef code As Integer, ByRef message As String)
            _executor.ExecuteNonQuery(
                "PKG_MUE_USUARIO.PR_USUARIO_ELIMINAR",
                Sub(cmd)
                    cmd.Parameters.Add("P_USU_USUARIO", OracleDbType.Int32, userId, ParameterDirection.Input)
                End Sub,
                code,
                message
            )
        End Sub

        Public Function FindUserIdByLogin(login As String) As Integer?
            If String.IsNullOrWhiteSpace(login) Then
                Return Nothing
            End If

            Dim code As Integer
            Dim message As String = ""
            Try
                Dim dt = _executor.ExecuteReader(
                    "PKG_MUE_USUARIO.PR_USUARIO_BUSCAR_ID_POR_LOGIN",
                    Sub(cmd)
                        cmd.Parameters.Add("P_USU_LOGIN", OracleDbType.Varchar2, login.Trim(), ParameterDirection.Input)
                        cmd.Parameters.Add("O_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output
                    End Sub,
                    "O_CURSOR",
                    code,
                    message
                )
                If code <> 0 OrElse dt.Rows.Count = 0 Then
                    Return Nothing
                End If
                Return SafeInt(dt.Rows(0), "USU_USUARIO")
            Catch
                Return Nothing
            End Try
        End Function

        Public Function FindDuplicateField(model As ClientViewModel, Optional excludeUserId As Integer? = Nothing) As String
            Dim code As Integer
            Dim message As String = ""
            Dim nitNumber = ParseNit(model.NIT)
            Dim dt = _executor.ExecuteReader(
                "PKG_MUE_USUARIO.PR_USUARIO_BUSCAR_CAMPO_DUPLICADO",
                Sub(cmd)
                    cmd.Parameters.Add("P_USU_LOGIN", OracleDbType.Varchar2, model.Login, ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_CORREO", OracleDbType.Varchar2, model.Email, ParameterDirection.Input)
                    cmd.Parameters.Add("P_TDC_TIPO_DOCUMENTO", OracleDbType.Int32, model.DocumentTypeId, ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_NUMERO_DOCUMENTO", OracleDbType.Int64, model.DocumentNumber.GetValueOrDefault(), ParameterDirection.Input)
                    cmd.Parameters.Add("P_USU_NIT", OracleDbType.Int64, If(nitNumber.HasValue, CType(nitNumber.Value, Object), DBNull.Value), ParameterDirection.Input)
                    cmd.Parameters.Add("P_EXCLUIR_USUARIO", OracleDbType.Int32, If(excludeUserId.HasValue, CType(excludeUserId.Value, Object), DBNull.Value), ParameterDirection.Input)
                    cmd.Parameters.Add("O_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output
                End Sub,
                "O_CURSOR",
                code,
                message
            )

            If code <> 0 OrElse dt.Rows.Count = 0 Then
                Return ""
            End If

            Return SafeString(dt.Rows(0), "DUP_FIELD")
        End Function

        Public Function ListProfessions(ByRef code As Integer, ByRef message As String) As List(Of KeyValuePair(Of Integer, String))
            Dim dt = _executor.ExecuteReader(
                "PKG_MUE_USUARIO.PR_PROFESION_LISTAR",
                Sub(cmd)
                    cmd.Parameters.Add("O_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output
                End Sub,
                "O_CURSOR",
                code,
                message
            )

            Return dt.AsEnumerable().Select(Function(r) New KeyValuePair(Of Integer, String)(
                SafeInt(r, "PRF_PROFESION"),
                SafeString(r, "PRF_NOMBRE")
            )).ToList()
        End Function

        Private Shared Function SafeString(row As DataRow, column As String) As String
            If Not row.Table.Columns.Contains(column) OrElse row.IsNull(column) Then Return ""
            Return Convert.ToString(row(column))
        End Function

        Private Shared Function SafeInt(row As DataRow, column As String) As Integer
            If Not row.Table.Columns.Contains(column) OrElse row.IsNull(column) Then Return 0
            Return Convert.ToInt32(row(column))
        End Function

        Private Shared Function SafeLong(row As DataRow, column As String) As Long
            If Not row.Table.Columns.Contains(column) OrElse row.IsNull(column) Then Return 0
            Return Convert.ToInt64(row(column))
        End Function

        Private Shared Function SafeNullableInt(row As DataRow, column As String) As Integer?
            If Not row.Table.Columns.Contains(column) OrElse row.IsNull(column) Then Return Nothing
            Return Convert.ToInt32(row(column))
        End Function

        Private Shared Function SafeNullableLong(row As DataRow, column As String) As Long?
            If Not row.Table.Columns.Contains(column) OrElse row.IsNull(column) Then Return Nothing
            Return Convert.ToInt64(row(column))
        End Function

        Private Shared Function SafeNullableDate(row As DataRow, column As String) As Date?
            If Not row.Table.Columns.Contains(column) OrElse row.IsNull(column) Then Return Nothing
            Return Convert.ToDateTime(row(column))
        End Function

        Private Shared Function FormatNitForForm(nit As Long?) As String
            If Not nit.HasValue Then Return String.Empty
            Return nit.Value.ToString()
        End Function

        Private Shared Function ToDbValue(value As Object) As Object
            If value Is Nothing Then Return DBNull.Value
            Return value
        End Function

        Private Shared Function NullIfWhiteSpace(value As String) As String
            If String.IsNullOrWhiteSpace(value) Then
                Return Nothing
            End If
            Return value.Trim()
        End Function

        Private Shared Function ParseNit(nit As String) As Long?
            If String.IsNullOrWhiteSpace(nit) Then Return Nothing
            nit = New String(nit.Where(Function(ch) Char.IsDigit(ch)).ToArray())
            If String.IsNullOrWhiteSpace(nit) Then Return Nothing
            Dim parsed As Long
            If Long.TryParse(nit, parsed) Then Return parsed
            Return Nothing
        End Function

        Private Function ResolveUserActive(userId As Integer, fallback As Integer) As Integer
            If userId <= 0 Then Return fallback
            Try
                Dim code As Integer
                Dim message As String = ""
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
                If code = 0 AndAlso dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    Return SafeInt(dt.Rows(0), "USU_ACTIVO")
                End If
            Catch
            End Try
            Return fallback
        End Function
    End Class
End Namespace
