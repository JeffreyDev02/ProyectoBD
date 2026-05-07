Imports Oracle.ManagedDataAccess.Client
Imports MueblesOnline.Infrastructure.Oracle
Imports System.Globalization

Namespace Services
    Public Class OrderService
        Private ReadOnly _executor As OracleProcedureExecutor

        Public Sub New(connectionString As String)
            _executor = New OracleProcedureExecutor(connectionString)
        End Sub

        Public Function CreateOrder(userId As Integer, purchaseDescription As String, paymentMethodId As Integer, items As IList(Of CartItemViewModel), ByRef code As Integer, ByRef message As String) As Integer
            Dim orderId As Integer = 0
            Dim orderDescription = If(String.IsNullOrWhiteSpace(purchaseDescription), "Compra desde portal web", purchaseDescription.Trim())
            Dim serializedItems = String.Join("|", items.Select(Function(i) String.Format(CultureInfo.InvariantCulture, "{0}:{1}:{2:0.00}", i.ProductId, i.Quantity, i.UnitPrice)))

            _executor.ExecuteNonQuery(
                "PKG_MUE_COMPRA.PR_COMPRA_CONFIRMAR",
                Sub(cmd)
                    cmd.Parameters.Add("P_USU_USUARIO", OracleDbType.Int32, userId, ParameterDirection.Input)
                    cmd.Parameters.Add("P_MPA_METODO_PAGO", OracleDbType.Int32, paymentMethodId, ParameterDirection.Input)
                    cmd.Parameters.Add("P_MOV_DESCRIPCION", OracleDbType.Varchar2, orderDescription, ParameterDirection.Input)
                    cmd.Parameters.Add("P_ITEMS_SERIALIZADO", OracleDbType.Clob, serializedItems, ParameterDirection.Input)

                    Dim outOrder = New OracleParameter("O_MOV_ORDEN", OracleDbType.Int32, ParameterDirection.Output)
                    cmd.Parameters.Add(outOrder)
                End Sub,
                code,
                message
            )

            If code = 0 Then
                Dim readCode As Integer
                Dim readMsg As String = ""
                Dim orders = _executor.ExecuteReader(
                    "PKG_MUE_ORDEN_VENTA.PR_ORDEN_LISTAR_POR_USUARIO",
                    Sub(cmd)
                        cmd.Parameters.Add("P_USU_USUARIO", OracleDbType.Int32, userId, ParameterDirection.Input)
                        cmd.Parameters.Add("O_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output
                    End Sub,
                    "O_CURSOR",
                    readCode,
                    readMsg
                )

                If readCode = 0 AndAlso orders.Rows.Count > 0 Then
                    orderId = orders.AsEnumerable().Max(Function(r) Convert.ToInt32(r("MOV_ORDEN_VENTA")))
                End If
            End If

            Return If(code = 0, orderId, 0)
        End Function

        Public Function ListPaymentMethods(ByRef code As Integer, ByRef message As String) As List(Of CheckoutPaymentViewModel)
            Dim dt = _executor.ExecuteReader(
                "PKG_MUE_METODO_PAGO.PR_METODO_PAGO_LISTAR",
                Sub(cmd)
                    cmd.Parameters.Add("P_FILTRO_METODO", OracleDbType.Varchar2, DBNull.Value, ParameterDirection.Input)
                    cmd.Parameters.Add("O_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output
                End Sub,
                "O_CURSOR",
                code,
                message
            )

            Return dt.AsEnumerable().Select(Function(r) New CheckoutPaymentViewModel With {
                .PaymentMethodId = Convert.ToInt32(r("METODO_PAGO_ID")),
                .PaymentMethodName = Convert.ToString(r("METODO"))
            }).ToList()
        End Function
    End Class
End Namespace
