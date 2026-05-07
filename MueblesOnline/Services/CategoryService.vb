Imports System.Data
Imports System.Globalization
Imports System.Web.Mvc
Imports Oracle.ManagedDataAccess.Client
Imports MueblesOnline.Infrastructure.Oracle

Namespace Services
    Public Class CategoryService
        Private ReadOnly _executor As OracleProcedureExecutor

        Public Sub New(connectionString As String)
            _executor = New OracleProcedureExecutor(connectionString)
        End Sub

        ''' <summary>
        ''' Lista categorías desde MUE_CATEGORÍA (PKG_MUE_CATEGORIA.PR_CATEGORIA_LISTAR).
        ''' Ante error de red/Oracle o paquete inexistente devuelve solo la opción vacía (la página no debe caerse).
        ''' </summary>
        Public Function ListForDropDown(Optional filterTipo As String = Nothing, Optional selectedId As Integer? = Nothing) As List(Of SelectListItem)
            Dim opts As New List(Of SelectListItem) From {
                New SelectListItem With {.Text = "Selecciona categoría", .Value = "", .Selected = Not selectedId.HasValue}
            }

            Dim dt As DataTable = Nothing
            Dim code As Integer
            Dim message As String = ""

            Try
                dt = _executor.ExecuteReader(
                    "PKG_MUE_CATEGORIA.PR_CATEGORIA_LISTAR",
                    Sub(cmd)
                        Dim f = NullIfWhiteSpace(filterTipo)
                        cmd.Parameters.Add("P_FILTRO_TIPO", OracleDbType.Varchar2, If(f Is Nothing, CObj(DBNull.Value), f), ParameterDirection.Input)
                        cmd.Parameters.Add("O_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output
                    End Sub,
                    "O_CURSOR",
                    code,
                    message
                )
            Catch
                Return opts
            End Try

            If dt Is Nothing OrElse code <> 0 Then
                Return opts
            End If

            Dim anySel = False
            Dim seenIds As New HashSet(Of Integer)()

            For Each r In dt.AsEnumerable()
                Dim id = GetInt(r, "CATEGORIA_ID", "Categoria_Id", "CAT_CATEGORIA")
                If id <= 0 OrElse seenIds.Contains(id) Then Continue For
                seenIds.Add(id)

                Dim tipo = GetString(r, "TIPO", "Tipo", "CAT_TIPO")
                Dim nombre = GetString(r, "NOMBRE", "Nombre", "CAT_NOMBRE")
                Dim label = tipo
                If Not String.IsNullOrWhiteSpace(nombre) Then
                    If String.IsNullOrWhiteSpace(tipo) Then
                        label = nombre
                    Else
                        label = tipo & " · " & nombre
                    End If
                End If
                If String.IsNullOrWhiteSpace(label) Then label = id.ToString(CultureInfo.InvariantCulture)

                Dim sel = selectedId.HasValue AndAlso selectedId.Value = id
                If sel Then anySel = True
                opts.Add(New SelectListItem With {.Text = label, .Value = id.ToString(CultureInfo.InvariantCulture), .Selected = sel})
            Next

            If anySel Then
                For Each o In opts
                    If o.Value = "" Then o.Selected = False
                Next
            End If

            Return opts
        End Function

        ''' <summary>Listado administrativo con código/mensaje Oracle (sin Try/Catch silencioso).</summary>
        Public Function ListForAdmin(ByRef code As Integer, ByRef message As String, Optional filterTipo As String = Nothing) As List(Of CategoryViewModel)
            Dim dt = _executor.ExecuteReader(
                "PKG_MUE_CATEGORIA.PR_CATEGORIA_LISTAR",
                Sub(cmd)
                    Dim f = NullIfWhiteSpace(filterTipo)
                    cmd.Parameters.Add("P_FILTRO_TIPO", OracleDbType.Varchar2, If(f Is Nothing, CObj(DBNull.Value), f), ParameterDirection.Input)
                    cmd.Parameters.Add("O_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output
                End Sub,
                "O_CURSOR",
                code,
                message
            )

            If code <> 0 Then Return New List(Of CategoryViewModel)()

            Return dt.AsEnumerable().
                Select(Function(r) New CategoryViewModel With {
                    .CategoryId = GetInt(r, "CATEGORIA_ID", "Categoria_Id", "CAT_CATEGORIA"),
                    .Tipo = GetString(r, "TIPO", "Tipo", "CAT_TIPO"),
                    .Nombre = GetString(r, "NOMBRE", "Nombre", "CAT_NOMBRE")
                }).Where(Function(c) c.CategoryId > 0).ToList()
        End Function

        Public Function GetCategory(categoryId As Integer, ByRef code As Integer, ByRef message As String) As CategoryViewModel
            Dim list = ListForAdmin(code, message, Nothing)
            If code <> 0 Then Return Nothing
            Return list.FirstOrDefault(Function(c) c.CategoryId = categoryId)
        End Function

        Public Sub CreateCategory(model As CategoryViewModel, ByRef code As Integer, ByRef message As String)
            _executor.ExecuteNonQuery(
                "PKG_MUE_CATEGORIA.PR_CATEGORIA_INSERTAR",
                Sub(cmd)
                    cmd.Parameters.Add("P_CAT_TIPO", OracleDbType.Varchar2, model.Tipo.Trim(), ParameterDirection.Input)
                    cmd.Parameters.Add("P_CAT_NOMBRE", OracleDbType.Varchar2, ToDbValue(model.Nombre), ParameterDirection.Input)
                    cmd.Parameters.Add("O_CAT_CATEGORIA", OracleDbType.Int32).Direction = ParameterDirection.Output
                End Sub,
                code,
                message
            )
        End Sub

        Public Sub UpdateCategory(model As CategoryViewModel, ByRef code As Integer, ByRef message As String)
            _executor.ExecuteNonQuery(
                "PKG_MUE_CATEGORIA.PR_CATEGORIA_ACTUALIZAR",
                Sub(cmd)
                    cmd.Parameters.Add("P_CAT_CATEGORIA", OracleDbType.Int32, model.CategoryId, ParameterDirection.Input)
                    cmd.Parameters.Add("P_CAT_TIPO", OracleDbType.Varchar2, model.Tipo.Trim(), ParameterDirection.Input)
                    cmd.Parameters.Add("P_CAT_NOMBRE", OracleDbType.Varchar2, ToDbValue(model.Nombre), ParameterDirection.Input)
                End Sub,
                code,
                message
            )
        End Sub

        Public Sub DeleteCategory(categoryId As Integer, ByRef code As Integer, ByRef message As String)
            _executor.ExecuteNonQuery(
                "PKG_MUE_CATEGORIA.PR_CATEGORIA_ELIMINAR",
                Sub(cmd)
                    cmd.Parameters.Add("P_CAT_CATEGORIA", OracleDbType.Int32, categoryId, ParameterDirection.Input)
                End Sub,
                code,
                message
            )
        End Sub

        Private Shared Function ToDbValue(value As String) As Object
            If String.IsNullOrWhiteSpace(value) Then Return DBNull.Value
            Return value.Trim()
        End Function

        Private Shared Function NullIfWhiteSpace(s As String) As String
            If String.IsNullOrWhiteSpace(s) Then Return Nothing
            Return s.Trim()
        End Function

        Private Shared Function FindColumn(row As DataRow, ParamArray candidates As String()) As DataColumn
            For Each name In candidates
                For Each col As DataColumn In row.Table.Columns
                    If String.Equals(col.ColumnName, name, StringComparison.OrdinalIgnoreCase) Then
                        Return col
                    End If
                Next
            Next
            Return Nothing
        End Function

        Private Shared Function GetString(row As DataRow, ParamArray candidates As String()) As String
            Dim col = FindColumn(row, candidates)
            If col Is Nothing OrElse row.IsNull(col) Then Return String.Empty
            Return Convert.ToString(row(col)).Trim()
        End Function

        Private Shared Function GetInt(row As DataRow, ParamArray candidates As String()) As Integer
            Dim col = FindColumn(row, candidates)
            If col Is Nothing OrElse row.IsNull(col) Then Return 0
            Return Convert.ToInt32(row(col), CultureInfo.InvariantCulture)
        End Function
    End Class
End Namespace
