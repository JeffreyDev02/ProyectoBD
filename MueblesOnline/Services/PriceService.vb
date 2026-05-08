Imports System.Data
Imports Oracle.ManagedDataAccess.Client
Imports MueblesOnline.Infrastructure.Oracle

Namespace Services
    Public Class PriceService
        Private ReadOnly _executor As OracleProcedureExecutor
        Private ReadOnly _productService As ProductService

        Public Sub New(connectionString As String)
            _executor = New OracleProcedureExecutor(connectionString)
            _productService = New ProductService(connectionString)
        End Sub

        Public Function ListPrices(productId As Integer?, ByRef code As Integer, ByRef message As String) As List(Of PriceRecordViewModel)
            Dim dt = _executor.ExecuteReader(
                "PKG_MUE_PRECIO.PR_PRECIO_LISTAR",
                Sub(cmd)
                    cmd.Parameters.Add("P_PRO_PRODUCTO", OracleDbType.Int32, If(productId.HasValue, CType(productId.Value, Object), DBNull.Value), ParameterDirection.Input)
                    cmd.Parameters.Add("O_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output
                End Sub,
                "O_CURSOR",
                code,
                message
            )

            Return dt.AsEnumerable().Select(Function(r) New PriceRecordViewModel With {
                .PriceId = SafeInt(r, "PRE_PRECIO"),
                .ProductId = SafeInt(r, "PRO_PRODUCTO"),
                .Value = SafeDecimal(r, "PRE_VALOR"),
                .StartDate = SafeDate(r, "PRE_FECHA_INI"),
                .EndDate = SafeNullableDate(r, "PRE_FECHA_FIN"),
                .Active = SafeInt(r, "PRE_ACTIVO")
            }).ToList()
        End Function

        Public Function GetPrice(priceId As Integer, ByRef code As Integer, ByRef message As String) As PriceRecordViewModel
            Dim dt = _executor.ExecuteReader(
                "PKG_MUE_PRECIO.PR_PRECIO_OBTENER",
                Sub(cmd)
                    cmd.Parameters.Add("P_PRE_PRECIO", OracleDbType.Int32, priceId, ParameterDirection.Input)
                    cmd.Parameters.Add("O_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output
                End Sub,
                "O_CURSOR",
                code,
                message
            )

            If code <> 0 OrElse dt Is Nothing OrElse dt.Rows.Count = 0 Then Return Nothing
            Dim r = dt.Rows(0)
            Return New PriceRecordViewModel With {
                .PriceId = SafeInt(r, "PRE_PRECIO"),
                .ProductId = SafeInt(r, "PRO_PRODUCTO"),
                .Value = SafeDecimal(r, "PRE_VALOR"),
                .StartDate = SafeDate(r, "PRE_FECHA_INI"),
                .EndDate = SafeNullableDate(r, "PRE_FECHA_FIN"),
                .Active = SafeInt(r, "PRE_ACTIVO")
            }
        End Function

        Public Function TryResolveCurrentPrice(productId As Integer, ByRef currentPrice As Decimal) As Boolean
            Dim code As Integer
            Dim message As String = ""
            Dim prices = ListPrices(productId, code, message)
            If code <> 0 OrElse prices Is Nothing OrElse prices.Count = 0 Then
                Return False
            End If

            Dim today = Date.Today
            For Each p In prices
                If p Is Nothing OrElse p.Active <> 1 OrElse Not p.Value.HasValue Then Continue For
                If p.StartDate <= today AndAlso (Not p.EndDate.HasValue OrElse p.EndDate.Value >= today) Then
                    currentPrice = p.Value.Value
                    Return True
                End If
            Next

            For Each p In prices
                If p IsNot Nothing AndAlso p.Active = 1 AndAlso p.Value.HasValue Then
                    currentPrice = p.Value.Value
                    Return True
                End If
            Next

            Return False
        End Function

        Public Sub CreatePrice(model As PriceRecordViewModel, ByRef code As Integer, ByRef message As String)
            _executor.ExecuteNonQuery(
                "PKG_MUE_PRECIO.PR_PRECIO_INSERTAR",
                Sub(cmd)
                    cmd.Parameters.Add("P_PRO_PRODUCTO", OracleDbType.Int32, model.ProductId, ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRE_VALOR", OracleDbType.Decimal, model.Value.Value, ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRE_FECHA_INI", OracleDbType.Date, model.StartDate, ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRE_FECHA_FIN", OracleDbType.Date, If(model.EndDate.HasValue, CType(model.EndDate.Value, Object), DBNull.Value), ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRE_ACTIVO", OracleDbType.Int32, model.Active, ParameterDirection.Input)
                    cmd.Parameters.Add("O_PRE_PRECIO", OracleDbType.Int32).Direction = ParameterDirection.Output
                End Sub,
                code,
                message
            )
        End Sub

        Public Sub UpdatePrice(model As PriceRecordViewModel, ByRef code As Integer, ByRef message As String)
            _executor.ExecuteNonQuery(
                "PKG_MUE_PRECIO.PR_PRECIO_ACTUALIZAR",
                Sub(cmd)
                    cmd.Parameters.Add("P_PRE_PRECIO", OracleDbType.Int32, model.PriceId, ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRE_VALOR", OracleDbType.Decimal, model.Value.Value, ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRE_FECHA_INI", OracleDbType.Date, model.StartDate, ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRE_FECHA_FIN", OracleDbType.Date, If(model.EndDate.HasValue, CType(model.EndDate.Value, Object), DBNull.Value), ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRE_ACTIVO", OracleDbType.Int32, model.Active, ParameterDirection.Input)
                End Sub,
                code,
                message
            )
        End Sub

        Public Sub DeletePrice(priceId As Integer, ByRef code As Integer, ByRef message As String)
            _executor.ExecuteNonQuery(
                "PKG_MUE_PRECIO.PR_PRECIO_ELIMINAR",
                Sub(cmd)
                    cmd.Parameters.Add("P_PRE_PRECIO", OracleDbType.Int32, priceId, ParameterDirection.Input)
                End Sub,
                code,
                message
            )
        End Sub

        ''' <summary>
        ''' Sincroniza snapshot del producto (precio/stock actual) con el registro de precio recién cargado.
        ''' </summary>
        Public Sub SyncProductFromPriceRecord(model As PriceRecordViewModel, ByRef code As Integer, ByRef message As String)
            If model Is Nothing OrElse model.ProductId <= 0 OrElse Not model.Value.HasValue OrElse Not model.Stock.HasValue Then
                code = 1
                message = "No fue posible sincronizar precio/stock del producto."
                Return
            End If

            Dim readCode As Integer
            Dim readMsg As String = ""
            Dim current = _productService.GetForEdit(model.ProductId, readCode, readMsg)
            If readCode <> 0 OrElse current Is Nothing Then
                code = If(readCode = 0, 1, readCode)
                message = If(String.IsNullOrWhiteSpace(readMsg), "No se encontró el producto para sincronizar existencias.", readMsg)
                Return
            End If

            current.UnitPrice = model.Value.Value
            current.Stock = model.Stock.Value
            _productService.UpdateProduct(current, Nothing, code, message)
        End Sub

        Public Sub UpsertProductStockAndPrice(model As ProductEditViewModel, ByRef code As Integer, ByRef message As String)
            If model.ProductId > 0 Then
                _productService.UpdateProduct(model, Nothing, code, message)
            Else
                _productService.CreateProduct(model, Nothing, code, message)
            End If
        End Sub

        Private Shared Function SafeInt(row As DataRow, column As String) As Integer
            If Not row.Table.Columns.Contains(column) OrElse row.IsNull(column) Then Return 0
            Return Convert.ToInt32(row(column))
        End Function

        Private Shared Function SafeDecimal(row As DataRow, column As String) As Decimal
            If Not row.Table.Columns.Contains(column) OrElse row.IsNull(column) Then Return 0D
            Return Convert.ToDecimal(row(column))
        End Function

        Private Shared Function SafeDate(row As DataRow, column As String) As Date
            If Not row.Table.Columns.Contains(column) OrElse row.IsNull(column) Then Return Date.Today
            Return Convert.ToDateTime(row(column))
        End Function

        Private Shared Function SafeNullableDate(row As DataRow, column As String) As Date?
            If Not row.Table.Columns.Contains(column) OrElse row.IsNull(column) Then Return Nothing
            Return Convert.ToDateTime(row(column))
        End Function
    End Class
End Namespace
