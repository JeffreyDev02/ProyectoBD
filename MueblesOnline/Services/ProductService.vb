Imports System.Data
Imports Oracle.ManagedDataAccess.Client
Imports MueblesOnline.Infrastructure.Oracle

Namespace Services
    Public Class ProductService
        Private ReadOnly _executor As OracleProcedureExecutor

        Public Sub New(connectionString As String)
            _executor = New OracleProcedureExecutor(connectionString)
        End Sub

        Public Function ListProducts(referenceFilter As String, nameFilter As String, typeFilter As String, ByRef code As Integer, ByRef message As String, Optional materialFilter As String = Nothing) As List(Of ProductSummaryViewModel)
            Dim dt = _executor.ExecuteReader(
                "PKG_MUE_PRODUCTO.PR_PRODUCTO_LISTAR",
                Sub(cmd)
                    cmd.Parameters.Add("P_PRO_REFERENCIA", OracleDbType.Varchar2, referenceFilter, ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRO_NOMBRE", OracleDbType.Varchar2, nameFilter, ParameterDirection.Input)
                    cmd.Parameters.Add("P_CAT_TIPO", OracleDbType.Varchar2, typeFilter, ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRO_MATERIAL", OracleDbType.Varchar2, materialFilter, ParameterDirection.Input)
                    cmd.Parameters.Add("O_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output
                End Sub,
                "O_CURSOR",
                code,
                message
            )

            Return dt.AsEnumerable().Select(Function(r) New ProductSummaryViewModel With {
                .ProductId = SafeInt(r, "PRO_PRODUCTO"),
                .Reference = SafeString(r, "PRO_REFERENCIA"),
                .Name = SafeString(r, "PRO_NOMBRE"),
                .Type = SafeString(r, "CAT_TIPO"),
                .Material = SafeString(r, "PRO_MATERIAL"),
                .UnitPrice = SafeDecimal(r, "PRO_PRECIO_UNITARIO"),
                .Stock = SafeInt(r, "PRO_CANT_EXISTENTE"),
                .Color = SafeString(r, "PRO_COLOR"),
                .HasPhoto = SafeInt(r, "PRO_TIENE_FOTO") = 1
            }).ToList()
        End Function

        Public Function GetProduct(productId As Integer, ByRef code As Integer, ByRef message As String) As ProductDetailViewModel
            Dim dt = _executor.ExecuteReader(
                "PKG_MUE_PRODUCTO.PR_PRODUCTO_OBTENER",
                Sub(cmd)
                    cmd.Parameters.Add("P_PRO_PRODUCTO", OracleDbType.Int32, productId, ParameterDirection.Input)
                    cmd.Parameters.Add("O_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output
                End Sub,
                "O_CURSOR",
                code,
                message
            )

            If dt.Rows.Count = 0 Then
                Return Nothing
            End If

            Dim r = dt.Rows(0)
            Return New ProductDetailViewModel With {
                .ProductId = SafeInt(r, "PRO_PRODUCTO"),
                .Reference = SafeString(r, "PRO_REFERENCIA"),
                .Name = SafeString(r, "PRO_NOMBRE"),
                .Type = SafeString(r, "CAT_TIPO"),
                .Material = SafeString(r, "PRO_MATERIAL"),
                .Description = SafeString(r, "PRO_DESCRIPCION"),
                .UnitPrice = SafeDecimal(r, "PRO_PRECIO_UNITARIO"),
                .Stock = SafeInt(r, "PRO_CANT_EXISTENTE"),
                .Color = SafeString(r, "PRO_COLOR"),
                .HeightCm = SafeNullableDecimal(r, "PRO_ALTO_CM"),
                .WidthCm = SafeNullableDecimal(r, "PRO_ANCHO_CM"),
                .DepthCm = SafeNullableDecimal(r, "PRO_PROF_CM"),
                .WeightGrams = SafeNullableDecimal(r, "PRO_PESO_G"),
                .HasPhoto = SafeBlob(r, "PRO_FOTO") IsNot Nothing
            }
        End Function

        Public Function ListForAdmin(referenceFilter As String, nameFilter As String, typeFilter As String, ByRef code As Integer, ByRef message As String, Optional materialFilter As String = Nothing) As List(Of ProductEditViewModel)
            Dim dt = _executor.ExecuteReader(
                "PKG_MUE_PRODUCTO.PR_PRODUCTO_LISTAR",
                Sub(cmd)
                    cmd.Parameters.Add("P_PRO_REFERENCIA", OracleDbType.Varchar2, referenceFilter, ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRO_NOMBRE", OracleDbType.Varchar2, nameFilter, ParameterDirection.Input)
                    cmd.Parameters.Add("P_CAT_TIPO", OracleDbType.Varchar2, typeFilter, ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRO_MATERIAL", OracleDbType.Varchar2, materialFilter, ParameterDirection.Input)
                    cmd.Parameters.Add("O_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output
                End Sub,
                "O_CURSOR",
                code,
                message
            )

            Return dt.AsEnumerable().Select(Function(r) New ProductEditViewModel With {
                .ProductId = SafeInt(r, "PRO_PRODUCTO"),
                .Reference = SafeString(r, "PRO_REFERENCIA"),
                .Name = SafeString(r, "PRO_NOMBRE"),
                .TypeName = SafeString(r, "CAT_TIPO"),
                .ProductMaterial = SafeString(r, "PRO_MATERIAL"),
                .UnitPrice = SafeDecimal(r, "PRO_PRECIO_UNITARIO"),
                .Stock = SafeInt(r, "PRO_CANT_EXISTENTE"),
                .Color = SafeString(r, "PRO_COLOR"),
                .HasPhoto = SafeInt(r, "PRO_TIENE_FOTO") = 1
            }).ToList()
        End Function

        Public Function GetForEdit(productId As Integer, ByRef code As Integer, ByRef message As String) As ProductEditViewModel
            Dim dt = _executor.ExecuteReader(
                "PKG_MUE_PRODUCTO.PR_PRODUCTO_OBTENER",
                Sub(cmd)
                    cmd.Parameters.Add("P_PRO_PRODUCTO", OracleDbType.Int32, productId, ParameterDirection.Input)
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
            Return New ProductEditViewModel With {
                .ProductId = SafeInt(r, "PRO_PRODUCTO"),
                .CategoryId = SafeInt(r, "CAT_CATEGORIA"),
                .Reference = SafeString(r, "PRO_REFERENCIA"),
                .Name = SafeString(r, "PRO_NOMBRE"),
                .ProductMaterial = SafeString(r, "PRO_MATERIAL"),
                .Description = SafeString(r, "PRO_DESCRIPCION"),
                .UnitPrice = SafeDecimal(r, "PRO_PRECIO_UNITARIO"),
                .Stock = SafeInt(r, "PRO_CANT_EXISTENTE"),
                .HeightCm = SafeDecimal(r, "PRO_ALTO_CM"),
                .WidthCm = SafeDecimal(r, "PRO_ANCHO_CM"),
                .DepthCm = SafeDecimal(r, "PRO_PROF_CM"),
                .Color = SafeString(r, "PRO_COLOR"),
                .WeightGrams = SafeDecimal(r, "PRO_PESO_G"),
                .TypeName = SafeString(r, "CAT_TIPO"),
                .HasPhoto = SafeBlob(r, "PRO_FOTO") IsNot Nothing
            }
        End Function

        Public Sub CreateProduct(model As ProductEditViewModel, photoBytes As Byte(), ByRef code As Integer, ByRef message As String)
            _executor.ExecuteNonQuery(
                "PKG_MUE_PRODUCTO.PR_PRODUCTO_INSERTAR",
                Sub(cmd)
                    cmd.Parameters.Add("P_CAT_CATEGORIA", OracleDbType.Int32, model.CategoryId.Value, ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRO_NOMBRE", OracleDbType.Varchar2, model.Name, ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRO_DESCRIPCION", OracleDbType.Varchar2, model.Description, ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRO_MATERIAL", OracleDbType.Varchar2, If(String.IsNullOrWhiteSpace(model.ProductMaterial), CType(DBNull.Value, Object), CType(model.ProductMaterial.Trim(), Object)), ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRO_PRECIO_UNITARIO", OracleDbType.Decimal, If(model.UnitPrice.HasValue, model.UnitPrice.Value, 0D), ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRO_CANT_EXISTENTE", OracleDbType.Int32, If(model.Stock.HasValue, model.Stock.Value, 0), ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRO_ALTO_CM", OracleDbType.Decimal, model.HeightCm.Value, ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRO_ANCHO_CM", OracleDbType.Decimal, model.WidthCm.Value, ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRO_PROF_CM", OracleDbType.Decimal, model.DepthCm.Value, ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRO_COLOR", OracleDbType.Varchar2, model.Color, ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRO_PESO_G", OracleDbType.Decimal, model.WeightGrams.Value, ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRO_REFERENCIA", OracleDbType.Varchar2, model.Reference, ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRO_FOTO", OracleDbType.Blob, If(photoBytes IsNot Nothing AndAlso photoBytes.Length > 0, CType(photoBytes, Object), DBNull.Value), ParameterDirection.Input)
                    cmd.Parameters.Add("O_PRO_PRODUCTO", OracleDbType.Int32).Direction = ParameterDirection.Output
                End Sub,
                code,
                message
            )
        End Sub

        Public Sub UpdateProduct(model As ProductEditViewModel, photoBytes As Byte(), ByRef code As Integer, ByRef message As String)
            _executor.ExecuteNonQuery(
                "PKG_MUE_PRODUCTO.PR_PRODUCTO_ACTUALIZAR",
                Sub(cmd)
                    cmd.Parameters.Add("P_PRO_PRODUCTO", OracleDbType.Int32, model.ProductId, ParameterDirection.Input)
                    cmd.Parameters.Add("P_CAT_CATEGORIA", OracleDbType.Int32, model.CategoryId.Value, ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRO_NOMBRE", OracleDbType.Varchar2, model.Name, ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRO_DESCRIPCION", OracleDbType.Varchar2, model.Description, ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRO_MATERIAL", OracleDbType.Varchar2, If(String.IsNullOrWhiteSpace(model.ProductMaterial), CType(DBNull.Value, Object), CType(model.ProductMaterial.Trim(), Object)), ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRO_PRECIO_UNITARIO", OracleDbType.Decimal, If(model.UnitPrice.HasValue, model.UnitPrice.Value, 0D), ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRO_CANT_EXISTENTE", OracleDbType.Int32, If(model.Stock.HasValue, model.Stock.Value, 0), ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRO_ALTO_CM", OracleDbType.Decimal, model.HeightCm.Value, ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRO_ANCHO_CM", OracleDbType.Decimal, model.WidthCm.Value, ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRO_PROF_CM", OracleDbType.Decimal, model.DepthCm.Value, ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRO_COLOR", OracleDbType.Varchar2, model.Color, ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRO_PESO_G", OracleDbType.Decimal, model.WeightGrams.Value, ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRO_REFERENCIA", OracleDbType.Varchar2, model.Reference, ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRO_FOTO", OracleDbType.Blob, If(photoBytes IsNot Nothing AndAlso photoBytes.Length > 0, CType(photoBytes, Object), DBNull.Value), ParameterDirection.Input)
                End Sub,
                code,
                message
            )
        End Sub

        Public Sub DeleteProduct(productId As Integer, ByRef code As Integer, ByRef message As String)
            _executor.ExecuteNonQuery(
                "PKG_MUE_PRODUCTO.PR_PRODUCTO_ELIMINAR",
                Sub(cmd)
                    cmd.Parameters.Add("P_PRO_PRODUCTO", OracleDbType.Int32, productId, ParameterDirection.Input)
                End Sub,
                code,
                message
            )
        End Sub

        Public Function GetPhoto(productId As Integer, ByRef code As Integer, ByRef message As String) As Byte()
            Dim dt = _executor.ExecuteReader(
                "PKG_MUE_PRODUCTO.PR_PRODUCTO_OBTENER",
                Sub(cmd)
                    cmd.Parameters.Add("P_PRO_PRODUCTO", OracleDbType.Int32, productId, ParameterDirection.Input)
                    cmd.Parameters.Add("O_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output
                End Sub,
                "O_CURSOR",
                code,
                message
            )

            If code <> 0 OrElse dt.Rows.Count = 0 Then
                Return Nothing
            End If

            Return SafeBlob(dt.Rows(0), "PRO_FOTO")
        End Function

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

        Private Shared Function SafeDecimal(row As DataRow, column As String) As Decimal
            If Not row.Table.Columns.Contains(column) OrElse row.IsNull(column) Then
                Return 0D
            End If
            Return Convert.ToDecimal(row(column))
        End Function

        Private Shared Function SafeNullableDecimal(row As DataRow, column As String) As Decimal?
            If Not row.Table.Columns.Contains(column) OrElse row.IsNull(column) Then
                Return Nothing
            End If
            Return Convert.ToDecimal(row(column))
        End Function

        Private Shared Function SafeBlob(row As DataRow, column As String) As Byte()
            If Not row.Table.Columns.Contains(column) OrElse row.IsNull(column) Then
                Return Nothing
            End If

            If TypeOf row(column) Is Byte() Then
                Return DirectCast(row(column), Byte())
            End If

            Try
                Return DirectCast(row(column), Oracle.ManagedDataAccess.Types.OracleBlob).Value
            Catch
                Return Nothing
            End Try
        End Function
    End Class
End Namespace
