Imports System.Data
Imports Oracle.ManagedDataAccess.Client
Imports System.Linq
Imports System.Text
Imports MueblesOnline.Infrastructure.Oracle

Namespace Services
    Public Class ClientService
        Private ReadOnly _executor As OracleProcedureExecutor
        Private ReadOnly _connectionString As String

        Public Sub New(connectionString As String)
            _connectionString = connectionString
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

            Return dt.AsEnumerable().Select(Function(r) New ClientViewModel With {
                .UserId = SafeInt(r, "USU_USUARIO"),
                .RoleId = SafeInt(r, "ROL_ROL"),
                .Login = SafeString(r, "USU_LOGIN"),
                .DocumentNumber = SafeLong(r, "USU_NUMERO_DOCUMENTO"),
                .FirstName = SafeString(r, "USU_PRIMER_NOMBRE"),
                .LastName = SafeString(r, "USU_PRIMER_APELLIDO"),
                .Country = SafeString(r, "USU_PAIS"),
                .Email = SafeString(r, "USU_CORREO"),
                .UserType = SafeString(r, "USU_TIPO_USUARIO")
            }).ToList()
        End Function

        Public Function ListUsers(documentText As String, nameFilter As String, emailFilter As String, roleId As Integer?, ByRef code As Integer, ByRef message As String) As List(Of ClientViewModel)
            code = 0
            message = "OK"
            Dim result As New List(Of ClientViewModel)()

            Try
                Using conn As New OracleConnection(_connectionString)
                    conn.Open()
                    Using cmd As New OracleCommand("", conn)
                        cmd.BindByName = True
                        cmd.CommandType = CommandType.Text
                        cmd.CommandText =
                            "SELECT U.USU_Usuario, U.ROL_Rol, U.USU_Login, U.USU_Numero_Documento, U.USU_Primer_Nombre, U.USU_Primer_Apellido, U.USU_Correo, U.USU_TIPO_USUARIO, U.USU_Activo " &
                            "FROM MUE_USUARIO U " &
                            "WHERE (:P_DOC IS NULL OR TO_CHAR(U.USU_Numero_Documento) LIKE '%' || :P_DOC || '%') " &
                            "AND (:P_NAME IS NULL OR UPPER(U.USU_Primer_Nombre || ' ' || U.USU_Primer_Apellido) LIKE '%' || UPPER(:P_NAME) || '%') " &
                            "AND (:P_EMAIL IS NULL OR UPPER(U.USU_Correo) LIKE '%' || UPPER(:P_EMAIL) || '%') " &
                            "AND (:P_ROLE IS NULL OR U.ROL_Rol = :P_ROLE) " &
                            "ORDER BY U.USU_Primer_Nombre, U.USU_Primer_Apellido"

                        Dim doc = NullIfWhiteSpace(documentText)
                        Dim name = NullIfWhiteSpace(nameFilter)
                        Dim email = NullIfWhiteSpace(emailFilter)

                        cmd.Parameters.Add("P_DOC", OracleDbType.Varchar2, If(doc Is Nothing, CType(DBNull.Value, Object), doc), ParameterDirection.Input)
                        cmd.Parameters.Add("P_NAME", OracleDbType.Varchar2, If(name Is Nothing, CType(DBNull.Value, Object), name), ParameterDirection.Input)
                        cmd.Parameters.Add("P_EMAIL", OracleDbType.Varchar2, If(email Is Nothing, CType(DBNull.Value, Object), email), ParameterDirection.Input)
                        cmd.Parameters.Add("P_ROLE", OracleDbType.Int32, If(roleId.HasValue, CType(roleId.Value, Object), DBNull.Value), ParameterDirection.Input)

                        Using reader = cmd.ExecuteReader()
                            While reader.Read()
                                result.Add(New ClientViewModel With {
                                    .UserId = Convert.ToInt32(reader("USU_Usuario")),
                                    .RoleId = Convert.ToInt32(reader("ROL_Rol")),
                                    .Login = Convert.ToString(reader("USU_Login")),
                                    .DocumentNumber = Convert.ToInt64(reader("USU_Numero_Documento")),
                                    .FirstName = Convert.ToString(reader("USU_Primer_Nombre")),
                                    .LastName = Convert.ToString(reader("USU_Primer_Apellido")),
                                    .Email = Convert.ToString(reader("USU_Correo")),
                                    .UserType = Convert.ToString(reader("USU_TIPO_USUARIO")),
                                    .IsActive = Convert.ToInt32(reader("USU_Activo"))
                                })
                            End While
                        End Using
                    End Using
                End Using
            Catch ex As Exception
                code = 1
                message = "No fue posible listar usuarios: " & ex.Message
            End Try

            Return result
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
            code = 0
            message = "OK"
            Try
                Dim targetType = If(roleId = AppCatalogSettings.AdminRoleId, AppCatalogSettings.UserTypeAdminChar, AppCatalogSettings.UserTypeClientChar)
                Using conn As New OracleConnection(_connectionString)
                    conn.Open()
                    Using cmd As New OracleCommand("UPDATE MUE_USUARIO SET USU_TIPO_USUARIO = :P_TIPO WHERE USU_USUARIO = :P_USER", conn)
                        cmd.BindByName = True
                        cmd.Parameters.Add("P_TIPO", OracleDbType.Varchar2, targetType, ParameterDirection.Input)
                        cmd.Parameters.Add("P_USER", OracleDbType.Int32, userId, ParameterDirection.Input)
                        Dim rows = cmd.ExecuteNonQuery()
                        If rows = 0 Then
                            code = 1
                            message = "No se pudo sincronizar tipo de usuario."
                        End If
                    End Using
                End Using
            Catch ex As Exception
                code = 1
                message = "No se pudo sincronizar tipo de usuario: " & ex.Message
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

            Try
                Using conn As New OracleConnection(_connectionString)
                    conn.Open()
                    Using cmd As New OracleCommand("SELECT USU_Usuario FROM MUE_USUARIO WHERE UPPER(TRIM(USU_Login)) = UPPER(TRIM(:P_LOGIN)) FETCH FIRST 1 ROWS ONLY", conn)
                        cmd.BindByName = True
                        cmd.CommandType = CommandType.Text
                        cmd.Parameters.Add("P_LOGIN", OracleDbType.Varchar2, login.Trim(), ParameterDirection.Input)
                        Dim raw = cmd.ExecuteScalar()
                        If raw Is Nothing OrElse raw Is DBNull.Value Then
                            Return Nothing
                        End If
                        Return Convert.ToInt32(raw)
                    End Using
                End Using
            Catch
                Return Nothing
            End Try
        End Function

        Public Function FindDuplicateField(model As ClientViewModel, Optional excludeUserId As Integer? = Nothing) As String
            Using conn As New OracleConnection(_connectionString)
                conn.Open()
                Using cmd As New OracleCommand("", conn)
                    cmd.BindByName = True
                    cmd.CommandType = CommandType.Text
                    Dim sql As New StringBuilder()
                    Dim nitNumber = ParseNit(model.NIT)
                    sql.AppendLine("SELECT DUP_FIELD")
                    sql.AppendLine("  FROM (")
                    If nitNumber.HasValue Then
                        sql.AppendLine("SELECT 'NIT' AS DUP_FIELD FROM MUE_USUARIO")
                        sql.AppendLine(" WHERE USU_Nit = :P_NIT")
                        If excludeUserId.HasValue Then
                            sql.AppendLine("   AND USU_Usuario <> :P_EXCLUDE_USER")
                        End If
                        sql.AppendLine("   AND ROWNUM = 1")
                        sql.AppendLine("UNION ALL")
                    End If
                    sql.AppendLine("SELECT 'Email' AS DUP_FIELD FROM MUE_USUARIO")
                    sql.AppendLine(" WHERE UPPER(TRIM(USU_Correo)) = UPPER(TRIM(:P_EMAIL))")
                    If excludeUserId.HasValue Then
                        sql.AppendLine("   AND USU_Usuario <> :P_EXCLUDE_USER")
                    End If
                    sql.AppendLine("   AND ROWNUM = 1")
                    sql.AppendLine("UNION ALL")
                    sql.AppendLine("SELECT 'Login' AS DUP_FIELD FROM MUE_USUARIO")
                    sql.AppendLine(" WHERE UPPER(TRIM(USU_Login)) = UPPER(TRIM(:P_LOGIN))")
                    If excludeUserId.HasValue Then
                        sql.AppendLine("   AND USU_Usuario <> :P_EXCLUDE_USER")
                    End If
                    sql.AppendLine("   AND ROWNUM = 1")
                    sql.AppendLine("UNION ALL")
                    sql.AppendLine("SELECT 'DocumentNumber' AS DUP_FIELD FROM MUE_USUARIO")
                    sql.AppendLine(" WHERE TDC_Tipo_Documento = :P_DOC_TYPE")
                    sql.AppendLine("   AND USU_Numero_Documento = :P_DOC_NUMBER")
                    If excludeUserId.HasValue Then
                        sql.AppendLine("   AND USU_Usuario <> :P_EXCLUDE_USER")
                    End If
                    sql.AppendLine("   AND ROWNUM = 1")
                    sql.AppendLine(")")
                    sql.AppendLine(" ORDER BY CASE DUP_FIELD")
                    sql.AppendLine("            WHEN 'NIT' THEN 1")
                    sql.AppendLine("            WHEN 'Email' THEN 2")
                    sql.AppendLine("            WHEN 'Login' THEN 3")
                    sql.AppendLine("            WHEN 'DocumentNumber' THEN 4")
                    sql.AppendLine("            ELSE 99")
                    sql.AppendLine("          END")
                    sql.AppendLine(" FETCH FIRST 1 ROWS ONLY")

                    cmd.CommandText = sql.ToString()
                    cmd.Parameters.Add("P_LOGIN", OracleDbType.Varchar2, model.Login, ParameterDirection.Input)
                    cmd.Parameters.Add("P_DOC_TYPE", OracleDbType.Int32, model.DocumentTypeId, ParameterDirection.Input)
                    cmd.Parameters.Add("P_DOC_NUMBER", OracleDbType.Int64, model.DocumentNumber.GetValueOrDefault(), ParameterDirection.Input)
                    cmd.Parameters.Add("P_EMAIL", OracleDbType.Varchar2, model.Email, ParameterDirection.Input)
                    If nitNumber.HasValue Then
                        cmd.Parameters.Add("P_NIT", OracleDbType.Int64, nitNumber.Value, ParameterDirection.Input)
                    End If
                    If excludeUserId.HasValue Then
                        cmd.Parameters.Add("P_EXCLUDE_USER", OracleDbType.Int32, excludeUserId.Value, ParameterDirection.Input)
                    End If

                    Using reader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Return Convert.ToString(reader("DUP_FIELD"))
                        End If
                    End Using
                End Using
            End Using

            Return ""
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
    End Class
End Namespace
